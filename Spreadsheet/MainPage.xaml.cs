using Syncfusion.Maui.Spreadsheet;
using Spreadsheet.ViewModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Spreadsheet
{
    public partial class MainPage : ContentPage
    {
        private bool isDataLoaded;
        public MainPage()
        {
            InitializeComponent();
            spreadsheet.Initialized += OnSpreadsheetInitialized;
            GettingStartedViewModel viewModel = new GettingStartedViewModel();
            this.BindingContext = viewModel;
            this.Content = spreadsheet;
        }

        private async void OnSpreadsheetInitialized(object? sender, EventArgs e)
        {
            if (isDataLoaded)
            {
                return;
            }
            
            isDataLoaded = true;
            object?[][] data =
            {
                new object?[] { "ID", "Name", "Department" },
                new object?[] { 101, "John", "Development" },
                new object?[] { 102, "David", "Testing" },
            };

            SpreadsheetOperationResult result = await spreadsheet.SetRangeValuesAsync("A1:C3", data);
        }
    }
}
