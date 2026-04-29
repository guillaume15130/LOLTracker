using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using LOLTracker.Models;
using Newtonsoft.Json.Linq;

namespace LOLTracker.Services
{
    public class RiotApiService
    {
        private readonly HttpClient _http;
        private readonly RateLimiter _rateLimiter = new();
        private string _apiKey;
        private string _region;
        private string _regionalRoute;

        public RiotApiService(string apiKey, string region = "euw1", string regionalRoute = "europe")
        {
            _apiKey = apiKey;
            _region = region;
            _regionalRoute = regionalRoute;
            _http = new HttpClient();
            _http.DefaultRequestHeaders.Add("X-Riot-Token", _apiKey);
        }

        public void UpdateConfig(string apiKey, string region, string regionalRoute)
        {
            _apiKey = apiKey;
            _region = region;
            _regionalRoute = regionalRoute;
            _http.DefaultRequestHeaders.Remove("X-Riot-Token");
            _http.DefaultRequestHeaders.Add("X-Riot-Token", _apiKey);
        }

        private async Task<JObject?> GetJson(string url)
        {
            await _rateLimiter.WaitAsync();
            var response = await _http.GetAsync(url);
            if (!response.IsSuccessStatusCode) return null;
            var content = await response.Content.ReadAsStringAsync();
            return JObject.Parse(content);
        }

        private async Task<JArray?> GetJsonArray(string url)
        {
            await _rateLimiter.WaitAsync();
            var response = await _http.GetAsync(url);
            if (!response.IsSuccessStatusCode) return null;
            var content = await response.Content.ReadAsStringAsync();
            return JArray.Parse(content);
        }

        public async Task<Player?> GetAccountByRiotId(string gameName, string tagLine)
        {
            var url = $"https://{_regionalRoute}.api.riotgames.com/riot/account/v1/accounts/by-riot-id/{Uri.EscapeDataString(gameName)}/{Uri.EscapeDataString(tagLine)}";
            var data = await GetJson(url);
            if (data == null) return null;

            var puuid = data["puuid"]?.ToString();
            if (puuid == null) return null;

            var summoner = await GetSummonerByPuuid(puuid);

            return new Player
            {
                Name = gameName,
                Tag = tagLine,
                Puuid = puuid,
                SummonerId = summoner?["id"]?.ToString(),
                ProfileIconId = summoner?["profileIconId"]?.Value<int>() ?? 0,
                SummonerLevel = summoner?["summonerLevel"]?.Value<long>() ?? 0
            };
        }

        private async Task<JObject?> GetSummonerByPuuid(string puuid)
        {
            var url = $"https://{_region}.api.riotgames.com/lol/summoner/v4/summoners/by-puuid/{puuid}";
            return await GetJson(url);
        }

        public async Task<List<string>> GetMatchIdsByPuuid(string puuid, int start = 0, int count = 100)
        {
            var url = $"https://{_regionalRoute}.api.riotgames.com/lol/match/v5/matches/by-puuid/{puuid}/ids?start={start}&count={count}";
            var arr = await GetJsonArray(url);
            if (arr == null) return new List<string>();
            return arr.Select(x => x.ToString()).ToList();
        }

        public async Task<List<string>> GetAllMatchIds(string puuid, IProgress<string>? progress = null)
        {
            var allIds = new List<string>();
            int start = 0;
            const int pageSize = 100;

            while (true)
            {
                progress?.Report($"Fetching match list... ({allIds.Count} fetched)");
                var ids = await GetMatchIdsByPuuid(puuid, start, pageSize);
                if (ids.Count == 0) break;
                allIds.AddRange(ids);
                if (ids.Count < pageSize) break;
                start += pageSize;
            }

            return allIds;
        }

        public async Task<GameRecord?> GetMatchDetails(string matchId, string puuid)
        {
            var url = $"https://{_regionalRoute}.api.riotgames.com/lol/match/v5/matches/{matchId}";
            var data = await GetJson(url);
            if (data == null) return null;

            try
            {
                var info = data["info"];
                if (info == null) return null;

                var participants = info["participants"] as JArray;
                if (participants == null) return null;

                var participant = participants.FirstOrDefault(p => p["puuid"]?.ToString() == puuid);
                if (participant == null) return null;

                int queueId = info["queueId"]?.Value<int>() ?? 0;

                return new GameRecord
                {
                    MatchId = matchId,
                    GameCreation = info["gameCreation"]?.Value<long>() ?? 0,
                    GameDuration = info["gameDuration"]?.Value<int>() ?? 0,
                    QueueId = queueId,
                    ChampionName = participant["championName"]?.ToString() ?? "",
                    ChampionId = participant["championId"]?.Value<int>() ?? 0,
                    Win = participant["win"]?.Value<bool>() ?? false,
                    Kills = participant["kills"]?.Value<int>() ?? 0,
                    Deaths = participant["deaths"]?.Value<int>() ?? 0,
                    Assists = participant["assists"]?.Value<int>() ?? 0,
                    CS = (participant["totalMinionsKilled"]?.Value<int>() ?? 0)
                       + (participant["neutralMinionsKilled"]?.Value<int>() ?? 0),
                    TotalDamageDealt = participant["totalDamageDealtToChampions"]?.Value<int>() ?? 0,
                    GoldEarned = participant["goldEarned"]?.Value<int>() ?? 0,
                    Role = participant["role"]?.ToString() ?? "",
                    Lane = participant["lane"]?.ToString() ?? ""
                };
            }
            catch { return null; }
        }

        public async Task<(int added, int total)> SyncGames(
            Player player,
            PlayerGamesData existingData,
            IProgress<string>? progress = null)
        {
            var existingIds = new HashSet<string>(existingData.Games.Select(g => g.MatchId));

            progress?.Report("Récupération de la liste des parties...");
            var allIds = await GetAllMatchIds(player.Puuid, progress);

            var newIds = allIds.Where(id => !existingIds.Contains(id)).ToList();
            progress?.Report($"{newIds.Count} nouvelles parties trouvées...");

            int added = 0;
            foreach (var id in newIds)
            {
                progress?.Report($"Fetch partie {added + 1}/{newIds.Count}...");
                var game = await GetMatchDetails(id, player.Puuid);
                if (game != null)
                {
                    existingData.Games.Add(game);
                    added++;
                }
            }

            existingData.Games = existingData.Games
                .OrderByDescending(g => g.GameCreation)
                .ToList();

            existingData.LastSync = DateTime.Now;
            return (added, existingData.Games.Count);
        }
    }
}
