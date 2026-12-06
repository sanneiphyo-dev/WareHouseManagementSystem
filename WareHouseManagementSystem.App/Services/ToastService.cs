namespace WareHouseManagementSystem.App.Services;

public sealed record ToastItem(Guid Id, string Message, string Variant);

public class ToastService
{
    private readonly List<ToastItem> _toasts = [];

    public event Action? OnChange;
    public IReadOnlyList<ToastItem> Toasts => _toasts;

    public void Show(string message, string variant = "success")
    {
        var item = new ToastItem(Guid.NewGuid(), message, variant);
        _toasts.Add(item);
        OnChange?.Invoke();

        _ = Task.Run(async () =>
        {
            await Task.Delay(3500);
            Dismiss(item.Id);
        });
    }

    public void Dismiss(Guid id)
    {
        var removed = _toasts.RemoveAll(t => t.Id == id) > 0;
        if (removed) OnChange?.Invoke();
    }
}
