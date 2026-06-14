terraform {
  required_version = ">= 1.8.0"
  required_providers {
    azurerm = {
      source  = "hashicorp/azurerm"
      version = "~> 4.0"
    }
  }
  backend "azurerm" {
    resource_group_name  = "maruvan-tfstate"
    storage_account_name = "maruvantfstate"
    container_name       = "tfstate"
    key                  = "production.terraform.tfstate"
  }
}

provider "azurerm" {
  features {
    key_vault {
      purge_soft_delete_on_destroy    = false
      recover_soft_deleted_key_vaults = true
    }
  }
}

variable "environment" {
  type    = string
  default = "production"
}

variable "location" {
  type    = string
  default = "eastasia"
}

variable "db_admin_password" {
  type      = string
  sensitive = true
}

# ============================================================
# RESOURCE GROUP
# ============================================================
resource "azurerm_resource_group" "main" {
  name     = "maruvan-${var.environment}"
  location = var.location

  tags = {
    Project     = "Maruvan"
    Environment = var.environment
    ManagedBy   = "Terraform"
  }
}

# ============================================================
# NETWORKING
# ============================================================
resource "azurerm_virtual_network" "main" {
  name                = "maruvan-vnet"
  address_space       = ["10.0.0.0/16"]
  location            = azurerm_resource_group.main.location
  resource_group_name = azurerm_resource_group.main.name
}

resource "azurerm_subnet" "aks" {
  name                 = "aks-subnet"
  resource_group_name  = azurerm_resource_group.main.name
  virtual_network_name = azurerm_virtual_network.main.name
  address_prefixes     = ["10.0.1.0/24"]
}

resource "azurerm_subnet" "db" {
  name                 = "db-subnet"
  resource_group_name  = azurerm_resource_group.main.name
  virtual_network_name = azurerm_virtual_network.main.name
  address_prefixes     = ["10.0.2.0/24"]
  service_endpoints    = ["Microsoft.Sql"]
  delegation {
    name = "postgresql-delegation"
    service_delegation {
      name    = "Microsoft.DBforPostgreSQL/flexibleServers"
      actions = ["Microsoft.Network/virtualNetworks/subnets/join/action"]
    }
  }
}

# ============================================================
# AZURE KUBERNETES SERVICE
# ============================================================
resource "azurerm_kubernetes_cluster" "main" {
  name                = "maruvan-aks"
  location            = azurerm_resource_group.main.location
  resource_group_name = azurerm_resource_group.main.name
  dns_prefix          = "maruvan"
  kubernetes_version  = "1.30"

  default_node_pool {
    name                = "system"
    node_count          = 2
    vm_size             = "Standard_D4s_v5"
    vnet_subnet_id      = azurerm_subnet.aks.id
    os_disk_size_gb     = 100
    enable_auto_scaling = true
    min_count           = 2
    max_count           = 6
    upgrade_settings {
      max_surge = "33%"
    }
  }

  identity {
    type = "SystemAssigned"
  }

  network_profile {
    network_plugin    = "azure"
    load_balancer_sku = "standard"
    outbound_type     = "loadBalancer"
  }

  oms_agent {
    log_analytics_workspace_id = azurerm_log_analytics_workspace.main.id
  }

  tags = azurerm_resource_group.main.tags
}

resource "azurerm_kubernetes_cluster_node_pool" "app" {
  name                  = "app"
  kubernetes_cluster_id = azurerm_kubernetes_cluster.main.id
  vm_size               = "Standard_D8s_v5"
  node_count            = 3
  enable_auto_scaling   = true
  min_count             = 3
  max_count             = 15
  vnet_subnet_id        = azurerm_subnet.aks.id
  mode                  = "User"

  node_labels = {
    "workload" = "application"
  }

  tags = azurerm_resource_group.main.tags
}

# ============================================================
# CONTAINER REGISTRY
# ============================================================
resource "azurerm_container_registry" "main" {
  name                = "maruvan"
  resource_group_name = azurerm_resource_group.main.name
  location            = azurerm_resource_group.main.location
  sku                 = "Premium"
  admin_enabled       = false
  georeplications {
    location = "westeurope"
    tags     = {}
  }
  georeplications {
    location = "centralindia"
    tags     = {}
  }
}

# Grant AKS pull access
resource "azurerm_role_assignment" "aks_acr" {
  scope                = azurerm_container_registry.main.id
  role_definition_name = "AcrPull"
  principal_id         = azurerm_kubernetes_cluster.main.kubelet_identity[0].object_id
}

# ============================================================
# POSTGRESQL FLEXIBLE SERVER
# ============================================================
resource "azurerm_postgresql_flexible_server" "main" {
  name                   = "maruvan-db"
  resource_group_name    = azurerm_resource_group.main.name
  location               = azurerm_resource_group.main.location
  version                = "16"
  administrator_login    = "maruvanadmin"
  administrator_password = var.db_admin_password
  storage_mb             = 131072
  sku_name               = "GP_Standard_D4s_v3"
  delegated_subnet_id    = azurerm_subnet.db.id
  zone                   = "1"

  high_availability {
    mode                      = "ZoneRedundant"
    standby_availability_zone = "2"
  }

  backup_retention_days = 30

  tags = azurerm_resource_group.main.tags
}

resource "azurerm_postgresql_flexible_server_database" "main" {
  name      = "maruvan"
  server_id = azurerm_postgresql_flexible_server.main.id
  charset   = "UTF8"
  collation = "en_US.utf8"
}

# ============================================================
# REDIS CACHE
# ============================================================
resource "azurerm_redis_cache" "main" {
  name                = "maruvan-redis"
  location            = azurerm_resource_group.main.location
  resource_group_name = azurerm_resource_group.main.name
  capacity            = 2
  family              = "C"
  sku_name            = "Standard"
  enable_non_ssl_port = false
  minimum_tls_version = "1.2"
  redis_configuration {
    maxmemory_policy = "volatile-lru"
  }
}

# ============================================================
# SERVICE BUS
# ============================================================
resource "azurerm_servicebus_namespace" "main" {
  name                = "maruvan-bus"
  location            = azurerm_resource_group.main.location
  resource_group_name = azurerm_resource_group.main.name
  sku                 = "Standard"
  tags                = azurerm_resource_group.main.tags
}

resource "azurerm_servicebus_topic" "domain_events" {
  name         = "domain-events"
  namespace_id = azurerm_servicebus_namespace.main.id
}

# ============================================================
# MONITORING
# ============================================================
resource "azurerm_log_analytics_workspace" "main" {
  name                = "maruvan-logs"
  location            = azurerm_resource_group.main.location
  resource_group_name = azurerm_resource_group.main.name
  sku                 = "PerGB2018"
  retention_in_days   = 90
}

resource "azurerm_application_insights" "main" {
  name                = "maruvan-appinsights"
  location            = azurerm_resource_group.main.location
  resource_group_name = azurerm_resource_group.main.name
  workspace_id        = azurerm_log_analytics_workspace.main.id
  application_type    = "web"
}

# ============================================================
# OUTPUTS
# ============================================================
output "aks_kube_config" {
  value     = azurerm_kubernetes_cluster.main.kube_config_raw
  sensitive = true
}

output "acr_login_server" {
  value = azurerm_container_registry.main.login_server
}

output "app_insights_connection_string" {
  value     = azurerm_application_insights.main.connection_string
  sensitive = true
}

output "redis_connection_string" {
  value     = azurerm_redis_cache.main.primary_connection_string
  sensitive = true
}
