// MatchRuntime.cs
using PurrNet;
using PurrNet.Prediction;
using UnityEngine;

public class MatchRuntime : StatelessPredictedIdentity
{
    public static MatchRuntime Instance { get; private set; }

    [Header("Assign in Inspector")]
    [Tooltip("Prefab توپ که دارای BallPredicted و (در صورت نیاز) PredictedRigidbody2D است")]
    [SerializeField] private GameObject ballPrefab;      // دیگه NetworkIdentity نیست
    [SerializeField] private Transform ballSpawnPoint;   // اختیاری

    [Header("Ball Lifetime")]
    [Tooltip("اگر فعال باشد، توپ حتی با خروج همه‌ی بازیکن‌ها باقی می‌ماند.")]
    [SerializeField] private bool persistBall = true;

    private int _players;
    private bool _ballEverSpawned;
    private PredictedObjectID? _ballId; // شناسه‌ی آبجکت در Predicted Hierarchy

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        Debug.Log("[MatchRuntime] Awake. Ready.");
    }

    // این متدها را از اسکریپت‌های دیگر (مثل PlayerSpawnAnnounce2D) صدا می‌زنی
    public void NotifyPlayerSpawned()
    {
        _players++;
        Debug.Log($"[MatchRuntime] PlayerSpawned. count={_players}");

        // فقط یک‌بار و اگر وجود ندارد، بساز
        if (!_ballEverSpawned || !BallExists())
            SpawnBallIfNeeded();
    }

    public void NotifyPlayerDespawned()
    {
        _players = Mathf.Max(0, _players - 1);
        Debug.Log($"[MatchRuntime] PlayerDespawned. count={_players}");

        if (persistBall)
            return;

        if (_players == 0)
            DespawnBallIfExists();
    }

    private bool BallExists()
    {
        if (!_ballId.HasValue)
            return false;

        // اگر قبلاً ساخته شده ولی آبجکت از بین رفته باشد، شناسه را پاک می‌کنیم
        if (!predictionManager.hierarchy.TryGetGameObject(_ballId.Value, out var _))
        {
            _ballId = null;
            return false;
        }
        return true;
    }

    private void SpawnBallIfNeeded()
    {
        if (BallExists())
        {
            Debug.Log("[MatchRuntime] Ball already exists, skip.");
            _ballEverSpawned = true;
            return;
        }

        if (ballPrefab == null)
        {
            Debug.LogError("[MatchRuntime] ballPrefab is NOT assigned!");
            return;
        }

        var pos = ballSpawnPoint ? ballSpawnPoint.position : Vector3.zero;
        var rot = ballSpawnPoint ? ballSpawnPoint.rotation : Quaternion.identity;

        // ساخت در Predicted Hierarchy (نه Instantiate معمولی شبکه‌ای)
        var id = predictionManager.hierarchy.Create(ballPrefab, pos, rot);
        if (!id.HasValue)
        {
            Debug.LogError("[MatchRuntime] Failed to create ball via PredictedHierarchy. " +
                           "Is the prefab registered for prediction and has BallPredicted?");
            return;
        }

        _ballId = id.Value;
        _ballEverSpawned = true;

        if (predictionManager.hierarchy.TryGetGameObject(_ballId.Value, out var go))
            Debug.Log($"[MatchRuntime] Ball spawned at {pos}. name={go.name}");
        else
            Debug.Log("[MatchRuntime] Ball spawned (id acquired), but GameObject not resolved yet.");
    }

    private void DespawnBallIfExists()
    {
        if (!_ballId.HasValue) return;

        Debug.Log("[MatchRuntime] Despawn ball (PredictedHierarchy.Delete).");
        predictionManager.hierarchy.Delete(_ballId.Value);
        _ballId = null;
        // _ballEverSpawned را دست نمی‌زنیم تا بدانیم یکبار ساخته شده
    }
}
