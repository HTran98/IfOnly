using System;
using System.Collections.Generic;
using IfOnly.Core;
using UnityEngine;

namespace IfOnly.Shipper
{
    public class ShipperManager : MonoBehaviour
    {
        [Serializable]
        public class RouteOption
        {
            public string label;
            public int moneyDelta;
            public int energyDelta;
            public int stressDelta;
        }

        [SerializeField] private List<RouteOption> routeOptions = new()
        {
            new RouteOption { label = "Don gan, tien it", moneyDelta = 30000, energyDelta = -8, stressDelta = 5 },
            new RouteOption { label = "Don xa, tien kha", moneyDelta = 70000, energyDelta = -18, stressDelta = 12 },
            new RouteOption { label = "Nghi 10 phut", moneyDelta = 0, energyDelta = 10, stressDelta = -6 }
        };

        public IReadOnlyList<RouteOption> RouteOptions => routeOptions;

        public void ApplyRoute(RouteOption option)
        {
            var state = GlobalStateManager.Instance;
            state.ModifyStat(StatType.Money, option.moneyDelta);
            state.ModifyStat(StatType.Energy, option.energyDelta);
            state.ModifyStat(StatType.Stress, option.stressDelta);
        }
    }
}
