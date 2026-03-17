namespace MinMauiProjekt;

public partial class MainPage : ContentPage {
    
    public MainPage() {
        InitializeComponent();
    }
    
    private void OnNuclearButtonClicked(object sender, EventArgs e) {
       //går af når knappen er trykket
            DisplayAlertAsync("Nuclear Launch Detected",
                "A nuclear launch has been detected. Please take cover immediately.", "OK");
            VisKnapCheckBox.IsChecked = true;
            MinKnap.TextColor = Colors.Red;
            MinKnap.Text = "LAUNCHED";
            MinKnap.IsEnabled = false; //kan ikke trykke igen
            
            //Start timer på 10 sek
        
            Dispatcher.StartTimer(TimeSpan.FromSeconds(10), () => {
                //når timeren er færdig, nulstil knappen og checkboxen
                VisKnapCheckBox.IsChecked = false;

                ResetUi();

                return false; 
            });
            
    }

    private void ResetUi() {
        VisKnapCheckBox.IsChecked = false;
        MinKnap.TextColor = Colors.Blue;
        MinKnap.Text = "LAUNCH";
        MinKnap.IsEnabled = true;   
    }
}
