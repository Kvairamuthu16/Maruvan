using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using Newtonsoft.Json;

namespace Maruvan.Analytics
{
    [Serializable]
    public sealed class AnalyticsEvent
    {
        public string EventName { get; set; }
        public string PlayerId { get; set; }
        public string SessionId { get; set; }
        public DateTime Timestamp { get; set; }
        public Dictionary<string, string> Properties { get; set; }
        public int GameVersion { get; set; }
        public string Platform { get; set; }
        public string DeviceModel { get; set; }
    }

    [Serializable]
    public sealed class SessionMetrics
    {
        public string SessionId { get; set; }
        public DateTime StartTime { get; set; }
        public float TotalPlayTime { get; set; }
        public int EnemiesDefeated { get; set; }
        public int TransformationsUsed { get; set; }
        public int QuestsCompleted { get; set; }
        public int DeathCount { get; set; }
        public string FavoriteForm { get; set; }
        public string LastRegion { get; set; }
    }

    public sealed class AnalyticsService : MonoBehaviour
    {
        [Header("Configuration")]
        [SerializeField] private string analyticsEndpoint = "https://api.maruvan.game/analytics";
        [SerializeField] private float flushInterval = 60f;
        [SerializeField] private int maxBatchSize = 50;
        [SerializeField] private bool enableInEditor = false;

        private readonly Queue<AnalyticsEvent> _eventQueue = new();
        private string _sessionId;
        private string _playerId;
        private float _flushTimer;
        private SessionMetrics _sessionMetrics;

        // Form usage tracking
        private readonly Dictionary<string, int> _formUsageCount = new();
        private float _sessionStartTime;

        public void Initialize()
        {
            _sessionId = Guid.NewGuid().ToString();
            _sessionStartTime = Time.time;
            _sessionMetrics = new SessionMetrics
            {
                SessionId = _sessionId,
                StartTime = DateTime.UtcNow
            };

            _playerId = SystemInfo.deviceUniqueIdentifier;

#if UNITY_EDITOR
            if (!enableInEditor) return;
#endif
            TrackEvent("session_start");
        }

        private void Update()
        {
            _flushTimer += Time.deltaTime;
            if (_flushTimer >= flushInterval)
            {
                _flushTimer = 0;
                FlushEvents();
            }
        }

        public void TrackEvent(string eventName, string value = null,
            Dictionary<string, string> additionalProps = null)
        {
#if UNITY_EDITOR
            if (!enableInEditor) { Debug.Log($"[Analytics] {eventName}: {value}"); return; }
#endif
            var evt = new AnalyticsEvent
            {
                EventName = eventName,
                PlayerId = _playerId,
                SessionId = _sessionId,
                Timestamp = DateTime.UtcNow,
                Platform = Application.platform.ToString(),
                DeviceModel = SystemInfo.deviceModel,
                Properties = new Dictionary<string, string>()
            };

            if (value != null) evt.Properties["value"] = value;
            if (additionalProps != null)
                foreach (var kv in additionalProps)
                    evt.Properties[kv.Key] = kv.Value;

            _eventQueue.Enqueue(evt);

            // Update session metrics
            UpdateSessionMetrics(eventName, value);

            if (_eventQueue.Count >= maxBatchSize)
                FlushEvents();
        }

        private void UpdateSessionMetrics(string eventName, string value)
        {
            switch (eventName)
            {
                case "enemy_defeated":
                    _sessionMetrics.EnemiesDefeated++;
                    break;
                case "form_unlocked":
                case "transformation_used":
                    _sessionMetrics.TransformationsUsed++;
                    if (value != null)
                    {
                        _formUsageCount.TryGetValue(value, out int count);
                        _formUsageCount[value] = count + 1;
                    }
                    break;
                case "quest_completed":
                    _sessionMetrics.QuestsCompleted++;
                    break;
                case "player_death":
                    _sessionMetrics.DeathCount++;
                    break;
            }
        }

        public void FlushEvents()
        {
            if (_eventQueue.Count == 0) return;

            var batch = new List<AnalyticsEvent>();
            while (_eventQueue.Count > 0 && batch.Count < maxBatchSize)
                batch.Add(_eventQueue.Dequeue());

            StartCoroutine(SendBatch(batch));
        }

        private IEnumerator SendBatch(List<AnalyticsEvent> events)
        {
            string json = JsonConvert.SerializeObject(events);
            byte[] body = System.Text.Encoding.UTF8.GetBytes(json);

            using var request = new UnityWebRequest(analyticsEndpoint + "/events", "POST");
            request.uploadHandler = new UploadHandlerRaw(body);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");
            request.SetRequestHeader("X-Session-Id", _sessionId);

            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                // Re-queue events on failure
                foreach (var evt in events)
                    _eventQueue.Enqueue(evt);
            }
        }

        public void TrackScreenView(string screenName) =>
            TrackEvent("screen_view", screenName);

        public void TrackMissionStart(string missionId) =>
            TrackEvent("mission_start", missionId);

        public void TrackMissionComplete(string missionId, float duration, bool success) =>
            TrackEvent("mission_complete", missionId, new Dictionary<string, string>
            {
                ["duration"] = duration.ToString("F0"),
                ["success"] = success.ToString()
            });

        public void TrackPurchase(string itemId, float price, string currency) =>
            TrackEvent("purchase", itemId, new Dictionary<string, string>
            {
                ["price"] = price.ToString("F2"),
                ["currency"] = currency
            });

        private void FinalizeSession()
        {
            _sessionMetrics.TotalPlayTime = Time.time - _sessionStartTime;

            if (_formUsageCount.Count > 0)
            {
                _sessionMetrics.FavoriteForm = GetMostUsedForm();
            }

            TrackEvent("session_end", null, new Dictionary<string, string>
            {
                ["duration"] = _sessionMetrics.TotalPlayTime.ToString("F0"),
                ["enemies_defeated"] = _sessionMetrics.EnemiesDefeated.ToString(),
                ["quests_completed"] = _sessionMetrics.QuestsCompleted.ToString(),
                ["death_count"] = _sessionMetrics.DeathCount.ToString(),
                ["favorite_form"] = _sessionMetrics.FavoriteForm ?? "none"
            });
        }

        private string GetMostUsedForm()
        {
            string favorite = null;
            int max = 0;
            foreach (var kv in _formUsageCount)
                if (kv.Value > max) { max = kv.Value; favorite = kv.Key; }
            return favorite;
        }

        private void OnApplicationQuit() => FinalizeSession();
        private void OnApplicationPause(bool pause) { if (pause) FlushEvents(); }
    }
}
