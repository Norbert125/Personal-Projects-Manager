using Personal_Projects_Manager.ViewModels;

namespace Personal_Projects_Manager.Views;

public partial class ProjectsPage : ContentPage
{
	private readonly ProjectsViewModel vm;
	public ProjectsPage(ProjectsViewModel vm){

		InitializeComponent();
		this.vm = vm;
		BindingContext = vm;

	}

    protected override void OnAppearing() {
        base.OnAppearing();
		vm.LoadCommand.Execute(null);
    }

}