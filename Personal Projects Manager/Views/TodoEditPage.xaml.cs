using Personal_Projects_Manager.ViewModels;

namespace Personal_Projects_Manager.Views;

public partial class TodoEditPage : ContentPage{

	private readonly TodoEditViewModel vm;
	public TodoEditPage(TodoEditViewModel vm){
		InitializeComponent();
		this.vm = vm;
		BindingContext = vm;
	}
}