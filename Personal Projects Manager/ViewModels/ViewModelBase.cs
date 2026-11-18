using CommunityToolkit.Mvvm.ComponentModel;
namespace Personal_Projects_Manager.ViewModels;

public abstract partial class ViewModelBase : ObservableObject{

    [ObservableProperty]
    private bool isBusy;


    protected async Task<bool> RunSafeAsync(Func<Task> operation, Func<Task> onCancel) {

        while (true) {

            try {
                await operation();
                return true;
            } catch (Exception ex) {
                bool retry = await Shell.Current.DisplayAlertAsync("Couldn't save",ex.Message,"Retry", "Cancel");
                if (retry) { continue; }
                await onCancel();
                break;
            }
        }
        return false;
    }

}
