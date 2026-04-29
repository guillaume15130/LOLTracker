using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using LOLTracker.ViewModels;

namespace LOLTracker.Views
{
    public partial class SearchView : UserControl
    {
        public SearchView()
        {
            InitializeComponent();
        }

        private void OnKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && DataContext is SearchViewModel vm)
                vm.SearchCommand.Execute(null);
        }

        private void OnConfigureApiKey(object sender, RoutedEventArgs e)
        {
            var dlg = new ApiKeyDialog();
            if (DataContext is SearchViewModel vm)
            {
                dlg.ApiKey = vm.Settings.ApiKey;
                dlg.Region = vm.Settings.Region;
                dlg.RegionalRoute = vm.Settings.RegionalRoute;
            }
            dlg.Owner = Window.GetWindow(this);
            if (dlg.ShowDialog() == true && DataContext is SearchViewModel svm)
            {
                svm.SaveApiKey(dlg.ApiKey, dlg.Region, dlg.RegionalRoute);
            }
        }
    }
}
