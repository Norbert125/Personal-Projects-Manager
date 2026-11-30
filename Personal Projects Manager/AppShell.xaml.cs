using Personal_Projects_Manager.Views;
namespace Personal_Projects_Manager
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute("projectdetail", typeof(ProjectDetailPage));
            Routing.RegisterRoute("projectedit", typeof(ProjectEditPage));
            Routing.RegisterRoute("stepedit", typeof(StepEditPage));
            Routing.RegisterRoute("todoedit", typeof(TodoEditPage));
        }
    }
}
