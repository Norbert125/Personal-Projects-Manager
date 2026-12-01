namespace Personal_Projects_Manager.Services;

public partial class NotificationService {

    private bool initialized;

    public partial void Initialize();

    public partial Task<bool> RequestPermissionAsync();

    public partial void Show(int id, string title, string message);

}
