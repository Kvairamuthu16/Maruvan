-- ============================================================
-- MARUVAN: Shadow of the Siddhars
-- Master Database Schema v1.0
-- PostgreSQL 16+
-- ============================================================

-- Extensions
CREATE EXTENSION IF NOT EXISTS "uuid-ossp";
CREATE EXTENSION IF NOT EXISTS "pg_trgm";
CREATE EXTENSION IF NOT EXISTS "btree_gin";

-- ============================================================
-- IDENTITY SCHEMA
-- ============================================================
CREATE SCHEMA IF NOT EXISTS identity;

CREATE TABLE identity.players (
    id              UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    username        VARCHAR(20) NOT NULL UNIQUE,
    email           VARCHAR(256) NOT NULL UNIQUE,
    password_hash   TEXT NOT NULL,
    display_name    VARCHAR(32) NOT NULL,
    avatar_url      TEXT,
    role            VARCHAR(20) NOT NULL DEFAULT 'Standard',
    status          VARCHAR(20) NOT NULL DEFAULT 'Active',
    region          CHAR(5) NOT NULL DEFAULT 'IN',
    email_verified  BOOLEAN NOT NULL DEFAULT FALSE,
    device_id       VARCHAR(128),
    linked_devices  TEXT,  -- comma-separated device IDs
    refresh_token_hash  TEXT,
    refresh_token_expiry TIMESTAMPTZ,
    failed_login_attempts INT NOT NULL DEFAULT 0,
    lockout_end     TIMESTAMPTZ,
    is_banned       BOOLEAN NOT NULL DEFAULT FALSE,
    ban_reason      TEXT,
    last_login_at   TIMESTAMPTZ,
    version         INT NOT NULL DEFAULT 0,
    created_at      TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at      TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE INDEX idx_players_username ON identity.players USING btree(username);
CREATE INDEX idx_players_email ON identity.players USING btree(email);
CREATE INDEX idx_players_device_id ON identity.players USING btree(device_id);
CREATE INDEX idx_players_region ON identity.players USING btree(region);

-- ============================================================
-- PROGRESSION SCHEMA
-- ============================================================
CREATE SCHEMA IF NOT EXISTS progression;

CREATE TABLE progression.player_progression (
    id                  UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    player_id           UUID NOT NULL UNIQUE REFERENCES identity.players(id) ON DELETE CASCADE,
    level               INT NOT NULL DEFAULT 1 CHECK (level BETWEEN 1 AND 50),
    current_xp          DECIMAL(12,2) NOT NULL DEFAULT 0,
    xp_to_next_level    DECIMAL(12,2) NOT NULL DEFAULT 250,
    skill_points        INT NOT NULL DEFAULT 0,
    form_mastery_tokens INT NOT NULL DEFAULT 0,
    dharma_points       INT NOT NULL DEFAULT 0,
    current_health      DECIMAL(8,2) NOT NULL DEFAULT 100,
    max_health          DECIMAL(8,2) NOT NULL DEFAULT 100,
    currency            INT NOT NULL DEFAULT 0,
    premium_currency    INT NOT NULL DEFAULT 0,
    last_region         VARCHAR(50) NOT NULL DEFAULT 'chennai',
    save_version        VARCHAR(20) NOT NULL DEFAULT '1.0.0',
    version             INT NOT NULL DEFAULT 0,
    created_at          TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at          TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE TABLE progression.unlocked_forms (
    player_id       UUID NOT NULL REFERENCES identity.players(id) ON DELETE CASCADE,
    form_id         VARCHAR(50) NOT NULL,
    mastery_level   INT NOT NULL DEFAULT 0 CHECK (mastery_level BETWEEN 0 AND 5),
    unlocked_at     TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    PRIMARY KEY (player_id, form_id)
);

CREATE TABLE progression.unlocked_skills (
    player_id       UUID NOT NULL REFERENCES identity.players(id) ON DELETE CASCADE,
    skill_id        VARCHAR(100) NOT NULL,
    unlocked_at     TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    PRIMARY KEY (player_id, skill_id)
);

CREATE TABLE progression.quest_completions (
    player_id       UUID NOT NULL REFERENCES identity.players(id) ON DELETE CASCADE,
    quest_id        VARCHAR(100) NOT NULL,
    state           VARCHAR(20) NOT NULL DEFAULT 'Completed',
    completed_at    TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    choice_made     VARCHAR(100),
    PRIMARY KEY (player_id, quest_id)
);

CREATE TABLE progression.story_flags (
    player_id       UUID NOT NULL REFERENCES identity.players(id) ON DELETE CASCADE,
    flag_key        VARCHAR(100) NOT NULL,
    flag_value      BOOLEAN NOT NULL,
    set_at          TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    PRIMARY KEY (player_id, flag_key)
);

CREATE TABLE progression.collected_artifacts (
    player_id       UUID NOT NULL REFERENCES identity.players(id) ON DELETE CASCADE,
    artifact_id     VARCHAR(100) NOT NULL,
    collected_at    TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    PRIMARY KEY (player_id, artifact_id)
);

CREATE TABLE progression.discovered_locations (
    player_id       UUID NOT NULL REFERENCES identity.players(id) ON DELETE CASCADE,
    location_id     VARCHAR(100) NOT NULL,
    discovered_at   TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    PRIMARY KEY (player_id, location_id)
);

CREATE TABLE progression.inventory (
    player_id       UUID NOT NULL REFERENCES identity.players(id) ON DELETE CASCADE,
    item_id         VARCHAR(100) NOT NULL,
    quantity        INT NOT NULL DEFAULT 1 CHECK (quantity > 0),
    acquired_at     TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    PRIMARY KEY (player_id, item_id)
);

-- ============================================================
-- SOCIAL SCHEMA
-- ============================================================
CREATE SCHEMA IF NOT EXISTS social;

CREATE TABLE social.guilds (
    id              UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    name            VARCHAR(50) NOT NULL UNIQUE,
    tag             VARCHAR(6) NOT NULL UNIQUE,
    description     TEXT,
    emblem_url      TEXT,
    region          CHAR(5) NOT NULL DEFAULT 'IN',
    max_members     INT NOT NULL DEFAULT 30,
    level           INT NOT NULL DEFAULT 1,
    total_xp        BIGINT NOT NULL DEFAULT 0,
    is_recruiting   BOOLEAN NOT NULL DEFAULT TRUE,
    owner_id        UUID NOT NULL REFERENCES identity.players(id),
    created_at      TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at      TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE TABLE social.guild_members (
    guild_id        UUID NOT NULL REFERENCES social.guilds(id) ON DELETE CASCADE,
    player_id       UUID NOT NULL REFERENCES identity.players(id) ON DELETE CASCADE,
    role            VARCHAR(20) NOT NULL DEFAULT 'Member',
    joined_at       TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    weekly_xp_contribution BIGINT NOT NULL DEFAULT 0,
    PRIMARY KEY (guild_id, player_id)
);

CREATE TABLE social.friendships (
    id              UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    requester_id    UUID NOT NULL REFERENCES identity.players(id) ON DELETE CASCADE,
    addressee_id    UUID NOT NULL REFERENCES identity.players(id) ON DELETE CASCADE,
    status          VARCHAR(20) NOT NULL DEFAULT 'Pending',
    requested_at    TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    responded_at    TIMESTAMPTZ,
    UNIQUE (requester_id, addressee_id),
    CHECK (requester_id != addressee_id)
);

CREATE INDEX idx_friendships_requester ON social.friendships(requester_id);
CREATE INDEX idx_friendships_addressee ON social.friendships(addressee_id);

CREATE TABLE social.leaderboard_entries (
    id              UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    leaderboard_id  VARCHAR(100) NOT NULL,
    player_id       UUID NOT NULL REFERENCES identity.players(id) ON DELETE CASCADE,
    score           BIGINT NOT NULL DEFAULT 0,
    rank            INT,
    metadata        JSONB,
    period_start    TIMESTAMPTZ NOT NULL,
    period_end      TIMESTAMPTZ NOT NULL,
    updated_at      TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    UNIQUE (leaderboard_id, player_id, period_start)
);

CREATE INDEX idx_leaderboard_score ON social.leaderboard_entries(leaderboard_id, score DESC);

-- ============================================================
-- ANALYTICS SCHEMA
-- ============================================================
CREATE SCHEMA IF NOT EXISTS analytics;

CREATE TABLE analytics.events (
    id              UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    event_name      VARCHAR(100) NOT NULL,
    player_id       UUID REFERENCES identity.players(id) ON DELETE SET NULL,
    session_id      UUID,
    occurred_at     TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    platform        VARCHAR(20),
    device_model    VARCHAR(100),
    game_version    VARCHAR(20),
    properties      JSONB,
    region          VARCHAR(10)
) PARTITION BY RANGE (occurred_at);

-- Monthly partitions
CREATE TABLE analytics.events_2026_01 PARTITION OF analytics.events
    FOR VALUES FROM ('2026-01-01') TO ('2026-02-01');
CREATE TABLE analytics.events_2026_02 PARTITION OF analytics.events
    FOR VALUES FROM ('2026-02-01') TO ('2026-03-01');
CREATE TABLE analytics.events_2026_03 PARTITION OF analytics.events
    FOR VALUES FROM ('2026-03-01') TO ('2026-04-01');

CREATE INDEX idx_events_name_time ON analytics.events(event_name, occurred_at DESC);
CREATE INDEX idx_events_player ON analytics.events(player_id, occurred_at DESC);
CREATE INDEX idx_events_session ON analytics.events(session_id);

CREATE TABLE analytics.sessions (
    id              UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    player_id       UUID REFERENCES identity.players(id) ON DELETE SET NULL,
    started_at      TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    ended_at        TIMESTAMPTZ,
    duration_seconds INT,
    platform        VARCHAR(20),
    device_model    VARCHAR(100),
    region          VARCHAR(10),
    enemies_defeated INT NOT NULL DEFAULT 0,
    transformations  INT NOT NULL DEFAULT 0,
    quests_completed INT NOT NULL DEFAULT 0,
    death_count     INT NOT NULL DEFAULT 0,
    favorite_form   VARCHAR(50)
);

-- ============================================================
-- MONETIZATION SCHEMA
-- ============================================================
CREATE SCHEMA IF NOT EXISTS monetization;

CREATE TABLE monetization.purchases (
    id              UUID PRIMARY KEY DEFAULT uuid_generate_v4(),
    player_id       UUID NOT NULL REFERENCES identity.players(id) ON DELETE CASCADE,
    item_id         VARCHAR(100) NOT NULL,
    item_type       VARCHAR(50) NOT NULL,
    price_amount    DECIMAL(10,2) NOT NULL,
    price_currency  CHAR(3) NOT NULL DEFAULT 'INR',
    platform        VARCHAR(20) NOT NULL,
    store_receipt   TEXT,
    status          VARCHAR(20) NOT NULL DEFAULT 'Completed',
    purchased_at    TIMESTAMPTZ NOT NULL DEFAULT NOW()
);

CREATE INDEX idx_purchases_player ON monetization.purchases(player_id, purchased_at DESC);

CREATE TABLE monetization.season_passes (
    player_id       UUID NOT NULL REFERENCES identity.players(id) ON DELETE CASCADE,
    season_id       VARCHAR(50) NOT NULL,
    tier            VARCHAR(20) NOT NULL DEFAULT 'Free',
    current_tier    INT NOT NULL DEFAULT 0,
    max_tier        INT NOT NULL DEFAULT 60,
    activated_at    TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    expires_at      TIMESTAMPTZ NOT NULL,
    PRIMARY KEY (player_id, season_id)
);

CREATE TABLE monetization.owned_cosmetics (
    player_id       UUID NOT NULL REFERENCES identity.players(id) ON DELETE CASCADE,
    cosmetic_id     VARCHAR(100) NOT NULL,
    cosmetic_type   VARCHAR(50) NOT NULL,
    source          VARCHAR(50) NOT NULL,
    acquired_at     TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    PRIMARY KEY (player_id, cosmetic_id)
);

-- ============================================================
-- TRIGGERS
-- ============================================================
CREATE OR REPLACE FUNCTION update_updated_at()
RETURNS TRIGGER AS $$
BEGIN
    NEW.updated_at = NOW();
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_players_updated_at
    BEFORE UPDATE ON identity.players
    FOR EACH ROW EXECUTE FUNCTION update_updated_at();

CREATE TRIGGER trg_guilds_updated_at
    BEFORE UPDATE ON social.guilds
    FOR EACH ROW EXECUTE FUNCTION update_updated_at();

-- ============================================================
-- SEED DATA
-- ============================================================
INSERT INTO progression.player_progression (player_id, level, current_xp)
SELECT id, 1, 0 FROM identity.players WHERE NOT EXISTS (
    SELECT 1 FROM progression.player_progression pp WHERE pp.player_id = identity.players.id
);
