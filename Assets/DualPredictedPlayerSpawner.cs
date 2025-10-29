using System.Collections.Generic;
using PurrNet;
using PurrNet.Logging;
using PurrNet.Prediction;
using UnityEngine;

public class DualPredictedPlayerSpawner : StatelessPredictedIdentity
{
    [Header("Prefabs")]
    [SerializeField] private GameObject player1Prefab;
    [SerializeField] private GameObject player2Prefab;

    [Header("Spawn Points (index 0 for Player1, 1 for Player2)")]
    [SerializeField] private Transform spawnPointPlayer1;
    [SerializeField] private Transform spawnPointPlayer2;

    [Header("Lifecycle")]
    [SerializeField] private bool destroyOnDisconnect = true;

    // اگر بخواهی به PlayerPrefs احترام بذاره، این رو true کن و TODO پایین رو پیاده کن
    [SerializeField] private bool respectPlayerPrefsRole = false;

    // Track what we spawned for each PlayerID
    private readonly Dictionary<PlayerID, PredictedObjectID> _spawned = new();
    private int _joinedCount; // 1st join -> Player1, 2nd join -> Player2

    protected override void LateAwake()
    {
        _spawned.Clear();
        _joinedCount = 0;

        if (predictionManager?.players != null)
        {
            predictionManager.players.onPlayerAdded += OnPlayerAdded;
            predictionManager.players.onPlayerRemoved += OnPlayerRemoved;
        }
    }

    protected override void Destroyed()
    {
        if (predictionManager && predictionManager.players != null)
        {
            predictionManager.players.onPlayerAdded -= OnPlayerAdded;
            predictionManager.players.onPlayerRemoved -= OnPlayerRemoved;
        }
    }

    private void OnPlayerAdded(PlayerID player)
    {
        if (!enabled) return;
        if (_spawned.ContainsKey(player)) return;

        // تعیین نقش بازیکن
        var role = DecideRoleFor(player);

        // انتخاب پریفب و نقطه اسپاون
        GameObject prefab = (role == Role.Player1) ? player1Prefab : player2Prefab;
        if (prefab == null)
        {
            PurrLogger.LogError($"[{nameof(DualPredictedPlayerSpawner)}] Missing prefab for {role}.", this);
            return;
        }

        Vector3 pos; Quaternion rot;
        if (role == Role.Player1 && spawnPointPlayer1 != null)
        {
            pos = spawnPointPlayer1.position; rot = spawnPointPlayer1.rotation;
        }
        else if (role == Role.Player2 && spawnPointPlayer2 != null)
        {
            pos = spawnPointPlayer2.position; rot = spawnPointPlayer2.rotation;
        }
        else
        {
            // fallback اگر پوینت ست نشده بود
            pos = Vector3.zero; rot = Quaternion.identity;
        }

        // ساخت پلیر پیش‌بینی‌شونده و دادن مالکیت به خودِ PlayerID
        PredictedObjectID? newObj = predictionManager.hierarchy.Create(prefab, pos, rot, player);
        if (!newObj.HasValue)
        {
            PurrLogger.LogError($"[{nameof(DualPredictedPlayerSpawner)}] Failed to create predicted player for {player}.", this);
            return;
        }

        _spawned[player] = newObj.Value;
        predictionManager.SetOwnership(newObj, player);

        PurrLogger.Log($"[{nameof(DualPredictedPlayerSpawner)}] Spawned {role} for PlayerID={player}.", this);
    }

    private void OnPlayerRemoved(PlayerID player)
    {
        if (!destroyOnDisconnect) return;
        if (_spawned.TryGetValue(player, out var objId))
        {
            predictionManager.hierarchy.Delete(objId);
            _spawned.Remove(player);
        }
    }

    // --- نقش بازیکن: Player1 یا Player2 ---
    private enum Role { Player1, Player2 }

    private Role DecideRoleFor(PlayerID player)
    {
        // 1) حالت ساده و پایدار: بر اساس ترتیب ورود
        //    اولین بازیکن Player1، دومی Player2
        int index = _joinedCount;
        _joinedCount = Mathf.Min(_joinedCount + 1, 2); // فقط 2 نفر
        var defaultRoleByOrder = (index == 0) ? Role.Player1 : Role.Player2;

        if (!respectPlayerPrefsRole)
            return defaultRoleByOrder;

        // 2) (اختیاری) احترام به PlayerPrefs نقشِ «خودِ بازیکن محلی»
        //    توجه: برای اینکه همه هم‌نظر شوند، باید نقش هر بازیکن را به سرور بفرستی و برادکست کنی.
        //    اینجا فقط برای همان بازیکنِ لوکال اعمال می‌کنیم (fallback: بقیه با order می‌افتند).
        // --- TODO: این شرط "IsLocal" را با API نسخهٔ PurrNet خودت جایگزین کن ---
        bool isLocal = IsLocalPlayerPlaceholder(player); // <== این متد پایین را ببین
        if (isLocal)
        {
            string choice = PlayerPrefs.GetString("choise_role", "player1");
            if (choice == "player2") return Role.Player2;
            return Role.Player1; // پیش‌فرض
        }

        return defaultRoleByOrder;
    }

    // ====== جایگزین کن با متد درستِ نسخهٔ PurrNet خودت ======
    private bool IsLocalPlayerPlaceholder(PlayerID player)
    {
        // بسته به نسخه:
        // - ممکنه چیزی مثل: predictionManager.players.IsLocal(player)
        // - یا: predictionManager.LocalPlayerID == player
        // - یا: player.IsLocal
        // لطفاً با API صحیح جایگزین کن.
        return false;
    }
}
