using System.Collections.ObjectModel;
using ShareTrader.Models;
namespace ShareTrader
{
    public partial class MainPage : ContentPage
    {
        // Collection displayed in the CollectionView
        public ObservableCollection<CompanyItem> Portfolio { get; } = new();

        public MainPage()
        {
            InitializeComponent();

            // Connect the CollectionView to the Portfolio collection
            cvPortfolio.ItemsSource = Portfolio;

            // Sample data
            Portfolio.Add(new CompanyItem { Company = "BHP", Price = 52.31m });
            Portfolio.Add(new CompanyItem { Company = "CBA", Price = 187.40m });
            Portfolio.Add(new CompanyItem { Company = "TLS", Price = 4.71m });

            // Display placeholder information
            lblCompany.Text = "Company:";
            lblPrice.Text = "Price:";
            lblTrend.Text = "Trend:";
            lblSignal.Text = "Signal:";
            lblConfidence.Text = "Confidence:";
        }

        private void btnAddCompany_Clicked(object sender, EventArgs e)
        {
            DisplayAlert("Add Company", "Feature coming soon.", "OK");
        }

        private void btnBuySell_Clicked(object sender, EventArgs e)
        {
            DisplayAlert("Buy / Sell", "Feature coming soon.", "OK");
        }

        private void btnFunctions_Clicked(object sender, EventArgs e)
        {
            DisplayAlert("Functions", "Feature coming soon.", "OK");
        }

        private void cvPortfolio_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is CompanyItem company)
            {
                lblCompany.Text = $"Company: {company.Company}";
                lblPrice.Text = $"Price: {company.Price:C}";
                lblTrend.Text = "Trend: Unknown";
                lblSignal.Text = "Signal: None";
                lblConfidence.Text = "Confidence: 0%";

                txtAnalysis.Text =
                    $"Analysis for {company.Company}\n\n" +
                    "Technical analysis will be displayed here.";
            }
        }

    }
}
