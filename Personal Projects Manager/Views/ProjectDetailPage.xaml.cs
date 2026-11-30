using Personal_Projects_Manager.ViewModels;

namespace Personal_Projects_Manager.Views;

public partial class ProjectDetailPage : ContentPage {
    private readonly ProjectDetailViewModel vm;
    public ProjectDetailPage(ProjectDetailViewModel vm) {

        InitializeComponent();
        this.vm = vm;
        BindingContext = vm;

    }

    protected override void OnAppearing() {
        base.OnAppearing();
        vm.LoadCommand.Execute(null);
    }

}