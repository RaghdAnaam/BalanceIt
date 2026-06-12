namespace BalanceIt;

public partial class ExpenseRecord : ContentPage
{
    FirebaseHelper firebaseHelper = new FirebaseHelper();
    // string fileName = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ExpenseRecord.txt");
    protected async override void OnAppearing()
    {
        base.OnAppearing();
        try
        {
            statusLabel.Text = "Loading records...";
            var records = await firebaseHelper.GetAllBudgetRecord();
            displayRecord.ItemsSource = records;
            statusLabel.Text = records.Count == 0 ? "No expense records yet." : string.Empty;
        }
        catch (Exception ex)
        {
            displayRecord.ItemsSource = null;
            statusLabel.Text = $"Could not load records: {ex.Message}";
        }
    }

    public ExpenseRecord()
	{
		InitializeComponent();
      //  displayRecord.Text = File.ReadAllText(fileName); 
    }
}
