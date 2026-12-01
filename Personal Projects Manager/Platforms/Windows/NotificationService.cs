using Microsoft.Windows.AppNotifications;
using Microsoft.Windows.AppNotifications.Builder;

namespace Personal_Projects_Manager.Services;

public partial class NotificationService {

    public partial void Initialize() {
        if (initialized == true) { return; }
        AppNotificationManager.Default.Register();
        initialized = true;
    }

    public partial Task<bool> RequestPermissionAsync() {
        return Task.FromResult(true);
    }

    public partial void Show(int id, string title, string message) {
        var notification = new AppNotificationBuilder().AddText(title).AddText(message).BuildNotification();
        AppNotificationManager.Default.Show(notification);
    }

}