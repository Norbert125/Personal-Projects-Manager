using Personal_Projects_Manager.ViewModels;

namespace Personal_Projects_Manager.Views;

public partial class StepEditPage : ContentPage{

	private readonly StepEditViewModel vm;
	public StepEditPage(StepEditViewModel vm){
		InitializeComponent();
		this.vm = vm;
		BindingContext = vm;
	}
}