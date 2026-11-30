using Personal_Projects_Manager.ViewModels;

namespace Personal_Projects_Manager.Views;

public partial class OverviewPage : ContentPage{

	private readonly OverviewViewModel vm;
	public OverviewPage(OverviewViewModel vm){
		InitializeComponent();
		this.vm = vm;
		BindingContext = vm;
	}

    protected override void OnAppearing() {
        base.OnAppearing();
        vm.LoadCommand.Execute(null);
    }
}