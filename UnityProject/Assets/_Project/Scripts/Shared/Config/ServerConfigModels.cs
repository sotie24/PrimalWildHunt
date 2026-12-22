using System;

namespace PrimalWildHunt.Shared.Config
{
    [Serializable]
    public sealed class ServerConfig
    {
        public string serverName = "Primal Wild Hunt";
        public string bindAddress = "0.0.0.0";
        public int port = 7777;
        public int maxPlayers = 32;
        public int tickRate = 30;
    }

    [Serializable]
    public sealed class RatesConfig
    {
        public float gatherMultiplier = 1f;
        public float craftMultiplier = 1f;
        public float xpMultiplier = 1f;
        public float hungerDecayPerSecond = 0.001f;
        public float thirstDecayPerSecond = 0.0015f;
        public float staminaRegenPerSecond = 12f;
    }

    [Serializable]
    public sealed class WorldConfig
    {
        public string mapId = "map.base_primordial_valley";
        public string worldName = "Primordial Valley";
        public int worldSeed = 424242;
        public float dayLengthMinutes = 30f;
        public bool enableDynamicWeather = true;
    }
}
