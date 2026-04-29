using System;
using System.IO;
using LOLTracker.Models;
using Newtonsoft.Json;

namespace LOLTracker.Services
{
    public static class StorageService
    {
        private static readonly string BaseDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "LoLTracker");

        private static readonly string SettingsPath = Path.Combine(BaseDir, "settings.json");
        private static readonly string PlayersDir = Path.Combine(BaseDir, "players");

        public static string GetPlayersRootDir() => PlayersDir;

        static StorageService()
        {
            Directory.CreateDirectory(BaseDir);
            Directory.CreateDirectory(PlayersDir);
        }

        public static AppSettings LoadSettings()
        {
            if (!File.Exists(SettingsPath)) return new AppSettings();
            try
            {
                var json = File.ReadAllText(SettingsPath);
                return JsonConvert.DeserializeObject<AppSettings>(json) ?? new AppSettings();
            }
            catch { return new AppSettings(); }
        }

        public static void SaveSettings(AppSettings settings)
        {
            File.WriteAllText(SettingsPath, JsonConvert.SerializeObject(settings, Formatting.Indented));
        }

        public static PlayerGamesData LoadPlayerGames(string playerName, string playerTag)
        {
            var playerDir = GetPlayerDir(playerName, playerTag);
            var gamesPath = Path.Combine(playerDir, "games.json");
            if (!File.Exists(gamesPath))
                return new PlayerGamesData { PlayerName = playerName, PlayerTag = playerTag };
            try
            {
                var json = File.ReadAllText(gamesPath);
                return JsonConvert.DeserializeObject<PlayerGamesData>(json)
                    ?? new PlayerGamesData { PlayerName = playerName, PlayerTag = playerTag };
            }
            catch { return new PlayerGamesData { PlayerName = playerName, PlayerTag = playerTag }; }
        }

        public static void SavePlayerGames(PlayerGamesData data)
        {
            var playerDir = GetPlayerDir(data.PlayerName, data.PlayerTag);
            Directory.CreateDirectory(playerDir);
            var gamesPath = Path.Combine(playerDir, "games.json");
            File.WriteAllText(gamesPath, JsonConvert.SerializeObject(data, Formatting.Indented));
        }

        public static void DeletePlayer(string playerName, string playerTag)
        {
            var playerDir = GetPlayerDir(playerName, playerTag);
            if (Directory.Exists(playerDir))
                Directory.Delete(playerDir, recursive: true);
        }

        public static string GetPlayerDir(string playerName, string playerTag)
        {
            var safeName = $"{playerName}#{playerTag}"
                .Replace(":", "_").Replace("/", "_").Replace("\\", "_")
                .Replace("*", "_").Replace("?", "_").Replace("\"", "_")
                .Replace("<", "_").Replace(">", "_").Replace("|", "_");
            return Path.Combine(PlayersDir, safeName);
        }

        public static string GetExportPath(string playerName, string playerTag)
        {
            return Path.Combine(GetPlayerDir(playerName, playerTag), $"export_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
        }
    }
}
