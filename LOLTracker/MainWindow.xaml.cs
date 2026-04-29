using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using LOLTracker.ViewModels;

namespace LOLTracker
{
    public partial class MainWindow : Window
    {
        private readonly MainViewModel _vm;
        private readonly DoubleAnimation _spinAnimation;

        public MainWindow()
        {
            InitializeComponent();
            _vm = new MainViewModel();
            DataContext = _vm;

            _spinAnimation = new DoubleAnimation(0, 360, TimeSpan.FromSeconds(1))
            {
                RepeatBehavior = RepeatBehavior.Forever
            };

            _vm.PropertyChanged += OnVmPropertyChanged;
        }

        private void OnVmPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(MainViewModel.CurrentView) ||
                e.PropertyName == nameof(MainViewModel.IsPlayerLoaded))
            {
                UpdateViewVisibility();
            }

            if (e.PropertyName == nameof(MainViewModel.IsBusy))
            {
                LoadingOverlay.Visibility = _vm.IsBusy ? Visibility.Visible : Visibility.Collapsed;
                if (_vm.IsBusy)
                    SpinnerText.RenderTransform.BeginAnimation(
                        System.Windows.Media.RotateTransform.AngleProperty, _spinAnimation);
                else
                    SpinnerText.RenderTransform.BeginAnimation(
                        System.Windows.Media.RotateTransform.AngleProperty, null);
            }
        }

        private void UpdateViewVisibility()
        {
            bool isMain = _vm.IsPlayerLoaded;
            ViewSearch.Visibility = !isMain ? Visibility.Visible : Visibility.Collapsed;
            ViewMain.Visibility = isMain ? Visibility.Visible : Visibility.Collapsed;

            if (isMain)
            {
                RbChamps.IsChecked = true;
                ShowTab(0);
            }
        }

        private void OnNavClick(object sender, RoutedEventArgs e)
        {
            if (sender is RadioButton rb && rb.Tag is string tagStr && int.TryParse(tagStr, out int idx))
                ShowTab(idx);
        }

        private void ShowTab(int idx)
        {
            _vm.SelectedTabIndex = idx;
            ViewChampions.Visibility = idx == 0 ? Visibility.Visible : Visibility.Collapsed;
            ViewGames.Visibility = idx == 1 ? Visibility.Visible : Visibility.Collapsed;
            ViewStats.Visibility = idx == 2 ? Visibility.Visible : Visibility.Collapsed;
            ViewSettings.Visibility = idx == 3 ? Visibility.Visible : Visibility.Collapsed;
        }

        private void OnPlayerMenuClick(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn)
            {
                var menu = BuildPlayerContextMenu();
                menu.PlacementTarget = btn;
                menu.Placement = System.Windows.Controls.Primitives.PlacementMode.Bottom;
                menu.IsOpen = true;
            }
        }

        private ContextMenu BuildPlayerContextMenu()
        {
            var menu = new ContextMenu
            {
                Background = (System.Windows.Media.Brush)FindResource("BgCard"),
                BorderBrush = (System.Windows.Media.Brush)FindResource("Border"),
                Foreground = (System.Windows.Media.Brush)FindResource("TextPrimary")
            };

            var disconnect = new MenuItem { Header = "Se déconnecter", Command = _vm.DisconnectCommand };
            disconnect.SetResourceReference(MenuItem.ForegroundProperty, "TextPrimary");
            menu.Items.Add(disconnect);

            if (_vm.RecentPlayers.Count > 1)
            {
                menu.Items.Add(new Separator());
                var subMenu = new MenuItem { Header = "Changer de joueur" };
                subMenu.SetResourceReference(MenuItem.ForegroundProperty, "TextPrimary");

                foreach (var recent in _vm.RecentPlayers)
                {
                    if (recent.Name == _vm.CurrentPlayer?.Name && recent.Tag == _vm.CurrentPlayer?.Tag)
                        continue;
                    var r = recent;
                    var item = new MenuItem { Header = $"{r.Name}#{r.Tag}" };
                    item.SetResourceReference(MenuItem.ForegroundProperty, "TextPrimary");
                    item.Click += async (_, _) => await _vm.SearchPlayerAsync(r.Name, r.Tag);
                    subMenu.Items.Add(item);
                }

                if (subMenu.Items.Count > 0)
                    menu.Items.Add(subMenu);
            }

            return menu;
        }
    }
}
