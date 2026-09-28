using Rizumu.Models;

namespace Rizumu.ViewModels;

public class AppViewModel
{
    private readonly AppModel _model;

    public string LabelText => $"Click count {_model.Counter}";

    public event Action? OnStateChanged;

    public AppViewModel(AppModel model)
    {
        _model = model;
    }

    public void IncrementCounter()
    {
        _model.Counter++;

        OnStateChanged?.Invoke();
    }
}
