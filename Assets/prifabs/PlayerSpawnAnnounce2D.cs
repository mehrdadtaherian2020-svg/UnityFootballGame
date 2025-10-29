using PurrNet;
using PurrNet.Prediction;
using UnityEngine;

public class PlayerSpawnAnnounce2D
    : PredictedIdentity<PlayerSpawnAnnounce2D.Input, PlayerSpawnAnnounce2D.State>
{
    private bool _sentJoin;
    private bool _sentLeave;

    public struct Input : IPredictedData { public void Dispose() { } }
    public struct State : IPredictedData<State> { public void Dispose() { } }

    protected override void LateAwake()
    {
        // شبکه هنوز فعاله؛ این بهترین جا برای اتصال به رویدادهاست
        if (predictionManager?.players != null)
            predictionManager.players.onPlayerRemoved += OnPlayerRemoved;
    }

    protected override void Destroyed()
    {
        if (predictionManager?.players != null)
            predictionManager.players.onPlayerRemoved -= OnPlayerRemoved;
    }

    protected override void GetFinalInput(ref Input input) { /* no-op */ }

    protected override void Simulate(Input input, ref State state, float delta)
    {
        if (!_sentJoin && IsOwner())
        {
            _sentJoin = true;
            NotifyServerPlayerSpawnedRpc(); // static RPC (OK چون هنوز شبکه فعاله)
        }
    }

    private void OnPlayerRemoved(PlayerID player)
    {
        // این رویداد وقتی شبکه هنوز پابرجاست تریگر می‌شه
        if (!_sentLeave && IsOwner() && player.Equals(owner))
        {
            _sentLeave = true;
            TryNotifyDespawnedRpc(); // static RPC امن؛ NetworkManager موجوده
        }
    }

    [ServerRpc]
    private static void NotifyServerPlayerSpawnedRpc()
        => MatchRuntime.Instance?.NotifyPlayerSpawned();

    [ServerRpc]
    private static void TryNotifyDespawnedRpc()
        => MatchRuntime.Instance?.NotifyPlayerDespawned();
}
