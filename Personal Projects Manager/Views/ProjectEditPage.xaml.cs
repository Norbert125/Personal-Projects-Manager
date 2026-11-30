using Personal_Projects_Manager.ViewModels;

namespace Personal_Projects_Manager.Views;

public partial class ProjectEditPage : ContentPage{

	private readonly ProjectEditViewModel vm;

	public ProjectEditPage(ProjectEditViewModel vm){
		InitializeComponent();
		this.vm = vm; 
		BindingContext = vm;
	}
}