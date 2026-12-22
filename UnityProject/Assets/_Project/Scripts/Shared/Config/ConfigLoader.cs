using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;

namespace PrimalWildHunt.Shared.Config
{
    [Serializable]
    public sealed class ServerConfigs
    {
        public ServerConfig Server = new ServerConfig();
        public RatesConfig Rates = new RatesConfig();
        public WorldConfig World = new WorldConfig();
    }

    public sealed class ConfigLoadResult
    {
        public ServerConfigs Configs { get; internal set; }
        public IReadOnlyList<string> Diagnostics { get; internal set; }

        public bool HasErrors { get; internal set; }
    }

    public static class ConfigLoader
    {
        public static ConfigLoadResult Load(string configDirectory)
        {
            var diagnostics = new List<string>();
            var configs = new ServerConfigs();

            LoadAndOverwrite(configDirectory, "server.json", configs.Server, diagnostics);
            LoadAndOverwrite(configDirectory, "rates.json", configs.Rates, diagnostics);
            LoadAndOverwrite(configDirectory, "world.json", configs.World, diagnostics);

            ValidateServer(configs.Server, diagnostics);
            ValidateRates(configs.Rates, diagnostics);
            ValidateWorld(configs.World, diagnostics);

            bool hasErrors = diagnostics.Exists(diagnostic =>
                diagnostic.IndexOf("Invalid", StringComparison.OrdinalIgnoreCase) >= 0 ||
                diagnostic.IndexOf("Missing", StringComparison.OrdinalIgnoreCase) >= 0 ||
                diagnostic.IndexOf("Could not", StringComparison.OrdinalIgnoreCase) >= 0);

            return new ConfigLoadResult
            {
                Configs = configs,
                Diagnostics = diagnostics.AsReadOnly(),
                HasErrors = hasErrors
            };
        }

        private static void LoadAndOverwrite<T>(string directory, string fileName, T target,
            List<string> diagnostics) where T : new()
        {
            string path = Path.Combine(directory ?? string.Empty, fileName);
            if (!File.Exists(path))
            {
                diagnostics.Add($"Missing {fileName}; safe defaults are in use.");
                return;
            }

            try
            {
                string json = File.ReadAllText(path);
                if (string.IsNullOrWhiteSpace(json))
                {
                    diagnostics.Add($"Invalid {fileName}; it is empty. Safe defaults are in use.");
                    return;
                }

                var loaded = new T();
                JsonUtility.FromJsonOverwrite(json, loaded);
                JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(loaded), target);
            }
            catch (Exception exception)
            {
                diagnostics.Add($"Could not load {fileName}: {exception.GetType().Name}. Safe defaults are in use.");
            }
        }

        private static void ValidateServer(ServerConfig config, List<string> diagnostics)
        {
            config.serverName = RequiredString(config.serverName, "Primal Wild Hunt",
                "ServerConfig.serverName", diagnostics);
            config.bindAddress = RequiredString(config.bindAddress, "0.0.0.0",
                "ServerConfig.bindAddress", diagnostics);
            config.port = ValidateRange("ServerConfig.port", config.port, 1, 65535, 7777, diagnostics);
            config.maxPlayers = ValidateRange("ServerConfig.maxPlayers", config.maxPlayers, 1, 1000, 32, diagnostics);
            config.tickRate = ValidateRange("ServerConfig.tickRate", config.tickRate, 1, 128, 30, diagnostics);
        }

        private static void ValidateRates(RatesConfig config, List<string> diagnostics)
        {
            config.gatherMultiplier = ValidateRange("RatesConfig.gatherMultiplier",
                config.gatherMultiplier, 0.01f, 100f, 1f, diagnostics);
            config.craftMultiplier = ValidateRange("RatesConfig.craftMultiplier",
                config.craftMultiplier, 0.01f, 100f, 1f, diagnostics);
            config.xpMultiplier = ValidateRange("RatesConfig.xpMultiplier",
                config.xpMultiplier, 0.01f, 100f, 1f, diagnostics);
            config.hungerDecayPerSecond = ValidateRange("RatesConfig.hungerDecayPerSecond",
                config.hungerDecayPerSecond, 0f, 10f, 0.001f, diagnostics);
            config.thirstDecayPerSecond = ValidateRange("RatesConfig.thirstDecayPerSecond",
                config.thirstDecayPerSecond, 0f, 10f, 0.0015f, diagnostics);
            config.staminaRegenPerSecond = ValidateRange("RatesConfig.staminaRegenPerSecond",
                config.staminaRegenPerSecond, 0f, 100f, 12f, diagnostics);
        }

        private static void ValidateWorld(WorldConfig config, List<string> diagnostics)
        {
            config.mapId = RequiredString(config.mapId, "map.base_primordial_valley",
                "WorldConfig.mapId", diagnostics);
            config.worldName = RequiredString(config.worldName, "Primordial Valley",
                "WorldConfig.worldName", diagnostics);
            config.worldSeed = ValidateRange("WorldConfig.worldSeed", config.worldSeed,
                int.MinValue, int.MaxValue, 424242, diagnostics);
            config.dayLengthMinutes = ValidateRange("WorldConfig.dayLengthMinutes",
                config.dayLengthMinutes, 1f, 1440f, 30f, diagnostics);
        }

        private static string RequiredString(string value, string defaultValue, string fieldName,
            List<string> diagnostics)
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                return value.Trim();
            }

            diagnostics.Add($"Invalid {fieldName}; it is empty. Safe default '{defaultValue}' is in use.");
            return defaultValue;
        }

        private static int ValidateRange(string fieldName, int value, int minimum, int maximum,
            int defaultValue, List<string> diagnostics)
        {
            if (value >= minimum && value <= maximum)
            {
                return value;
            }

            diagnostics.Add($"Invalid {fieldName}={value.ToString(CultureInfo.InvariantCulture)}; " +
                            $"expected {minimum} to {maximum}. Safe default {defaultValue} is in use.");
            return defaultValue;
        }

        private static float ValidateRange(string fieldName, float value, float minimum, float maximum,
            float defaultValue, List<string> diagnostics)
        {
            if (!float.IsNaN(value) && !float.IsInfinity(value) && value >= minimum && value <= maximum)
            {
                return value;
            }

            diagnostics.Add($"Invalid {fieldName}; expected {minimum.ToString(CultureInfo.InvariantCulture)} " +
                            $"to {maximum.ToString(CultureInfo.InvariantCulture)}. " +
                            $"Safe default {defaultValue.ToString(CultureInfo.InvariantCulture)} is in use.");
            return defaultValue;
        }
    }
}
