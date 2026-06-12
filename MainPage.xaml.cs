namespace BalanceIt
{
    public partial class MainPage : ContentPage
    {
        FirebaseHelper firebaseHelper = new FirebaseHelper();
        // string fileName = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ExpenseRecord.txt");
        public MainPage()
        {
            InitializeComponent();

        }

        void onDatePickerSelected(object sender, DateChangedEventArgs e)
        {
            var selectedDate = e.NewDate.ToString();
        }

        void OnCalculateBalance(object sender, EventArgs e)
        {
            var budget = 0.0;
            var amount = 0.0;
            var balanceresult = 0.0;

            if ((Double.TryParse(inputBudget.Text, out budget)) && (Double.TryParse(inputAmount.Text, out amount)))
            { 
                balanceresult= budget - amount ;
                outputResult.Text = string.Format("{0:##.00}", balanceresult);
            }
            else
            {
                outputResult.Text = "Please enter a valid value";
            }
            if (balanceresult > 0)
            {
                outputBudgetStatus.Text = "Within Budget"; // Example status
                outputBudgetStatus.TextColor = Colors.Green; // Use colors if desired
            }
            else if (balanceresult == 0)
            {
                outputBudgetStatus.Text = "Budget Fully Used";
                outputBudgetStatus.TextColor = Colors.Orange;
            }
            else // balanceresult < 0
            {
                outputBudgetStatus.Text = "Over Budget";
                outputBudgetStatus.TextColor = Colors.Red;
            }
        }
        void OnReset(object sender, EventArgs e)
        {
            inputBudget.Text = null;
            inputAmount.Text = null;
            outputResult.Text = "0.00";
            inputCategory.Text = null;
            outputBudgetStatus.Text = "Not Available";
            outputBudgetStatus.BackgroundColor = Colors.Transparent;
            outputBudgetStatus.TextColor = Colors.Black;

        }

        async void OnSaveRecord(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(inputCategory.Text) ||
                !Double.TryParse(inputAmount.Text, out var amount) ||
                !Double.TryParse(outputResult.Text, out var result))
            {
                await DisplayAlert("Missing details", "Please enter a category and amount, then calculate the balance before saving.", "OK");
                return;
            }

            string Category = inputCategory.Text.Trim();
            string Date = selectDate.Date.ToString("dd/MM/yyyy");
            string BudgetStatus = outputBudgetStatus.Text;

            await firebaseHelper.AddRecord(Category, amount, Date, result, BudgetStatus);


            // Optional: Display a confirmation message
            await DisplayAlert("Success", "Record saved successfully!", "OK");
        }



    }

}
        


    
