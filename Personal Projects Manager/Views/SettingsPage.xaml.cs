using Personal_Projects_Manager.ViewModels;

namespace Personal_Projects_Manager.Views;

public partial class SettingsPage : ContentPage{

	private readonly SettingsViewModel vm;
	public SettingsPage(SettingsViewModel vm){
		InitializeComponent();
		this.vm = vm;
		BindingContext = vm;
	}
}