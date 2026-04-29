using System.Collections.Generic;
using System.Windows;

namespace LOLTracker.Views
{
    public partial class ApiKeyDialog : Window
    {
        public string ApiKey { get; set; } = "";
        public string Region { get; set; } = "euw1";
        public string RegionalRoute { get; set; } = "europe";
        public List<string> Regions { get; } = new()
        {
            "euw1", "eun1", "na1", "kr", "br1", "jp1", "la1", "la2", "oc1", "tr1", "ru"
        };

        public ApiKeyDialog()
        {
            InitializeComponent();
        }

        private void OnSave(object sender, RoutedEventArgs e)
        {
            RegionalRoute = Region switch
            {
                "euw1" or "eun1" or "tr1" or "ru" => "europe",
                "na1" or "br1" or "la1" or "la2" => "americas",
                "kr" or "jp1" => "asia",
                _ => "sea"
            };
            DialogResult = true;
        }

        private void OnCancel(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
