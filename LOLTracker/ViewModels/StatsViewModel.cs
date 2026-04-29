using System;
using System.Collections.Generic;
using System.Linq;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using LOLTracker.Models;
using SkiaSharp;

namespace LOLTracker.ViewModels
{
    public class StatsViewModel : BaseViewModel
    {
        private int _totalGames;
        public int TotalGames { get => _totalGames; set => Set(ref _totalGames, value); }

        private int _totalWins;
        public int TotalWins { get => _totalWins; set => Set(ref _totalWins, value); }

        private int _totalLosses;
        public int TotalLosses { get => _totalLosses; set => Set(ref _totalLosses, value); }

        private double _winrate;
        public double Winrate { get => _winrate; set => Set(ref _winrate, value); }

        private double _avgKda;
        public double AvgKda { get => _avgKda; set => Set(ref _avgKda, value); }

        private string _totalTimePlayed = "";
        public string TotalTimePlayed { get => _totalTimePlayed; set => Set(ref _totalTimePlayed, value); }

        private ISeries[] _winrateSeries = Array.Empty<ISeries>();
        public ISeries[] WinrateSeries { get => _winrateSeries; set => Set(ref _winrateSeries, value); }

        private Axis[] _winrateXAxes = Array.Empty<Axis>();
        public Axis[] WinrateXAxes { get => _winrateXAxes; set => Set(ref _winrateXAxes, value); }

        private ISeries[] _topChampSeries = Array.Empty<ISeries>();
        public ISeries[] TopChampSeries { get => _topChampSeries; set => Set(ref _topChampSeries, value); }

        private Axis[] _topChampXAxes = Array.Empty<Axis>();
        public Axis[] TopChampXAxes { get => _topChampXAxes; set => Set(ref _topChampXAxes, value); }

        public void Refresh(List<GameRecord> games)
        {
            TotalGames = games.Count;
            TotalWins = games.Count(g => g.Win);
            TotalLosses = TotalGames - TotalWins;
            Winrate = TotalGames == 0 ? 0 : Math.Round((double)TotalWins / TotalGames * 100, 1);
            AvgKda = TotalGames == 0 ? 0 : Math.Round(games.Average(g => g.KDA), 2);

            int totalSecs = games.Sum(g => g.GameDuration);
            TotalTimePlayed = $"{totalSecs / 3600}h {(totalSecs % 3600) / 60}m";

            BuildWinrateChart(games);
            BuildTopChampChart(games);
        }

        private void BuildWinrateChart(List<GameRecord> games)
        {
            if (games.Count == 0)
            {
                WinrateSeries = Array.Empty<ISeries>();
                return;
            }

            var ordered = games.OrderBy(g => g.GameCreation).ToList();

            // Rolling 20-game winrate
            const int window = 20;
            var points = new List<double>();
            var labels = new List<string>();

            for (int i = window - 1; i < ordered.Count; i++)
            {
                var slice = ordered.Skip(i - window + 1).Take(window).ToList();
                double wr = Math.Round((double)slice.Count(x => x.Win) / window * 100, 1);
                points.Add(wr);
                labels.Add(ordered[i].GameDate.ToString("dd/MM"));
            }

            if (points.Count == 0)
            {
                WinrateSeries = Array.Empty<ISeries>();
                return;
            }

            WinrateSeries = new ISeries[]
            {
                new LineSeries<double>
                {
                    Values = points,
                    Name = "Winrate (20 parties)",
                    Stroke = new SolidColorPaint(SKColor.Parse("#c89b3c"), 2),
                    Fill = new SolidColorPaint(SKColor.Parse("#c89b3c").WithAlpha(40)),
                    GeometryFill = new SolidColorPaint(SKColor.Parse("#c89b3c")),
                    GeometryStroke = new SolidColorPaint(SKColor.Parse("#c89b3c"), 1),
                    GeometrySize = 4,
                    LineSmoothness = 0.4
                }
            };

            var step = Math.Max(1, labels.Count / 10);
            WinrateXAxes = new Axis[]
            {
                new Axis
                {
                    Labels = labels.Select((l, i) => i % step == 0 ? l : "").ToArray(),
                    LabelsPaint = new SolidColorPaint(SKColor.Parse("#9aa4b8")),
                    TicksPaint = new SolidColorPaint(SKColor.Parse("#2a3a5a")),
                    SeparatorsPaint = new SolidColorPaint(SKColor.Parse("#1a2744"))
                }
            };
        }

        private void BuildTopChampChart(List<GameRecord> games)
        {
            if (games.Count == 0)
            {
                TopChampSeries = Array.Empty<ISeries>();
                return;
            }

            var top = games
                .GroupBy(g => g.ChampionName)
                .OrderByDescending(g => g.Count())
                .Take(8)
                .ToList();

            var names = top.Select(g => g.Key).ToArray();
            var counts = top.Select(g => (double)g.Count()).ToList();

            TopChampSeries = new ISeries[]
            {
                new ColumnSeries<double>
                {
                    Values = counts,
                    Name = "Parties",
                    Fill = new SolidColorPaint(SKColor.Parse("#2563eb")),
                    MaxBarWidth = 40
                }
            };

            TopChampXAxes = new Axis[]
            {
                new Axis
                {
                    Labels = names,
                    LabelsPaint = new SolidColorPaint(SKColor.Parse("#9aa4b8")),
                    TicksPaint = new SolidColorPaint(SKColor.Parse("#2a3a5a")),
                    SeparatorsPaint = new SolidColorPaint(SKColor.Parse("#1a2744"))
                }
            };
        }
    }
}
