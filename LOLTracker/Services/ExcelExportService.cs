using System;
using System.Collections.Generic;
using System.Linq;
using ClosedXML.Excel;
using LOLTracker.Models;

namespace LOLTracker.Services
{
    public static class ExcelExportService
    {
        private static readonly XLColor WinColor = XLColor.FromHtml("#1a472a");
        private static readonly XLColor LoseColor = XLColor.FromHtml("#7b1a1a");
        private static readonly XLColor HeaderBg = XLColor.FromHtml("#1a2744");
        private static readonly XLColor HeaderFg = XLColor.FromHtml("#c89b3c");

        public static string Export(PlayerGamesData data)
        {
            var path = StorageService.GetExportPath(data.PlayerName, data.PlayerTag);
            using var wb = new XLWorkbook();

            AddHistorySheet(wb, data.Games);
            AddStatsSheet(wb, data.Games, data.PlayerName, data.PlayerTag);

            wb.SaveAs(path);
            return path;
        }

        private static void AddHistorySheet(XLWorkbook wb, List<GameRecord> games)
        {
            var ws = wb.Worksheets.Add("Historique");

            string[] headers = { "Date", "Mode", "Champion", "Durée (min)", "Résultat", "Kills", "Deaths", "Assists", "KDA", "CS", "Dégâts" };
            for (int i = 0; i < headers.Length; i++)
            {
                var cell = ws.Cell(1, i + 1);
                cell.Value = headers[i];
                cell.Style.Font.Bold = true;
                cell.Style.Font.FontColor = HeaderFg;
                cell.Style.Fill.BackgroundColor = HeaderBg;
                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            }

            int row = 2;
            foreach (var g in games)
            {
                ws.Cell(row, 1).Value = g.GameDate.ToString("dd/MM/yyyy HH:mm");
                ws.Cell(row, 2).Value = g.QueueLabel;
                ws.Cell(row, 3).Value = g.ChampionName;
                ws.Cell(row, 4).Value = Math.Round(g.GameDuration / 60.0, 1);
                ws.Cell(row, 5).Value = g.Win ? "Win" : "Lose";
                ws.Cell(row, 6).Value = g.Kills;
                ws.Cell(row, 7).Value = g.Deaths;
                ws.Cell(row, 8).Value = g.Assists;
                ws.Cell(row, 9).Value = g.KDA;
                ws.Cell(row, 10).Value = g.CS;
                ws.Cell(row, 11).Value = g.TotalDamageDealt;

                var bgColor = g.Win ? WinColor : LoseColor;
                var rowRange = ws.Range(row, 1, row, headers.Length);
                rowRange.Style.Fill.BackgroundColor = bgColor;
                rowRange.Style.Font.FontColor = XLColor.White;

                row++;
            }

            var tableRange = ws.Range(1, 1, row - 1, headers.Length);
            tableRange.CreateTable();

            for (int i = 1; i <= headers.Length; i++)
                ws.Column(i).AdjustToContents();
        }

        private static void AddStatsSheet(XLWorkbook wb, List<GameRecord> games, string playerName, string tag)
        {
            var ws = wb.Worksheets.Add("Stats Globales");

            void Header(int r, int c, string text)
            {
                var cell = ws.Cell(r, c);
                cell.Value = text;
                cell.Style.Font.Bold = true;
                cell.Style.Font.FontColor = HeaderFg;
                cell.Style.Fill.BackgroundColor = HeaderBg;
            }

            ws.Cell(1, 1).Value = $"Statistiques de {playerName}#{tag}";
            ws.Cell(1, 1).Style.Font.Bold = true;
            ws.Cell(1, 1).Style.Font.FontSize = 14;
            ws.Cell(1, 1).Style.Font.FontColor = HeaderFg;

            int totalGames = games.Count;
            int wins = games.Count(g => g.Win);
            int losses = totalGames - wins;
            double winrate = totalGames == 0 ? 0 : Math.Round((double)wins / totalGames * 100, 1);

            double avgKda = totalGames == 0 ? 0 :
                Math.Round(games.Average(g => g.KDA), 2);

            double bestKda = totalGames == 0 ? 0 :
                Math.Round(games.Max(g => g.KDA), 2);

            int totalSecs = games.Sum(g => g.GameDuration);
            int hours = totalSecs / 3600;
            int minutes = (totalSecs % 3600) / 60;

            Header(3, 1, "Statistique");
            Header(3, 2, "Valeur");

            var stats = new[]
            {
                ("Total Parties", $"{totalGames}"),
                ("Victoires", $"{wins}"),
                ("Défaites", $"{losses}"),
                ("Win %", $"{winrate}%"),
                ("KDA Moyen", $"{avgKda}"),
                ("Meilleur KDA", $"{bestKda}"),
                ("Temps Total Joué", $"{hours}h {minutes}m")
            };

            for (int i = 0; i < stats.Length; i++)
            {
                ws.Cell(4 + i, 1).Value = stats[i].Item1;
                ws.Cell(4 + i, 2).Value = stats[i].Item2;
            }

            int top5Row = 4 + stats.Length + 2;
            Header(top5Row, 1, "Champion");
            Header(top5Row, 2, "Parties");
            Header(top5Row, 3, "Winrate");
            Header(top5Row, 4, "KDA");

            var top5 = games
                .GroupBy(g => g.ChampionName)
                .Select(g => new
                {
                    Name = g.Key,
                    Count = g.Count(),
                    Wins = g.Count(x => x.Win),
                    Kda = g.Average(x => x.KDA)
                })
                .OrderByDescending(x => x.Count)
                .Take(5)
                .ToList();

            for (int i = 0; i < top5.Count; i++)
            {
                var c = top5[i];
                int r = top5Row + 1 + i;
                ws.Cell(r, 1).Value = c.Name;
                ws.Cell(r, 2).Value = c.Count;
                ws.Cell(r, 3).Value = $"{Math.Round((double)c.Wins / c.Count * 100, 1)}%";
                ws.Cell(r, 4).Value = Math.Round(c.Kda, 2);
            }

            ws.Column(1).AdjustToContents();
            ws.Column(2).AdjustToContents();
            ws.Column(3).AdjustToContents();
            ws.Column(4).AdjustToContents();
        }
    }
}
