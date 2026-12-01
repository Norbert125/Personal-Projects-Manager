namespace Personal_Projects_Manager.Views;

public partial class SplashPage : ContentPage {

    public SplashPage() { InitializeComponent(); }

    protected override async void OnAppearing() {
        base.OnAppearing();
        await Task.Delay(1200);
        Application.Current.Windows[0].Page = new AppShell();
    }

}
