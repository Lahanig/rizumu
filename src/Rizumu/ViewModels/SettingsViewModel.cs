using Rizumu.Models;

namespace Rizumu.ViewModels;

public class SettingsViewModel
{
    private readonly AppModel _model;

    public string LabelText => $"Counter count: {_model.Counter}";

    public event Action? OnStateChanged;

    public SettingsViewModel(AppModel model)
    {
        _model = model;
    }

    public void IncrementCounter()
    {
        _model.Counter++;
        OnStateChanged?.Invoke();
    }

    public void LoadPage()
    {
        OnStateChanged?.Invoke();
    }
}
