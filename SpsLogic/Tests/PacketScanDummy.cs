using System;
using System.Linq;

namespace SpsLogic
{
    /// <summary>Shows the UI without WinDivert: reports a start error and generates pings of fake peers.</summary>
    public sealed class PacketScanDummy : IPacketScan
    {
        private readonly Random random = new Random();
        private readonly PlayerPingHistoryDivert[] peers;

        public PacketScanDummy()
        {
            peers = new[] { "Dummy A", "Dummy B", "Dummy Relay" }
                .Select((name, i) => new PlayerPingHistoryDivert(AppConfig.PacketPatienceLimitMs, name, (ulong)i + 1))
                .ToArray();
            peers[2].Stats.UsingRelay = true;
        }

        /// <summary>Return null here to see the UI without the error.</summary>
        public string StartError
        {
            get { return "58 : 指定されたサーバーは、要求された操作を実行できません。"; }
        }

        public bool IsArchiveUsable()
        {
            return false;
        }

        /// <summary>Adds one ping to each peer. 5% of them are packet losses.</summary>
        public void Update()
        {
            for (int i = 0; i < peers.Length; i++)
            {
                bool lost = random.NextDouble() < 0.05;
                peers[i].Stats.PushPing(lost ? -1 : 20 + 40 * i + random.Next(30));
            }
        }

        public void Register(ulong netId, string name, ulong id, bool usingRelay = false)
        {
        }

        public void Unregister(ulong netId)
        {
        }

        public void ForEachActiveHistory(Action<string, ulong?, BasePlayerPingHistory> action)
        {
            for (int i = 0; i < peers.Length; i++)
            {
                action("Active", (ulong)i + 1, peers[i]);
            }
        }

        public BasePlayerPingHistory[] TakeUnseenOldHistories()
        {
            return new BasePlayerPingHistory[0];
        }

        public void Dispose()
        {
        }
    }
}
