namespace Rizumu.Utility;

public class Debouncer
{
    private uint _timeoutId = 0;

    public void Run(uint ms, System.Action action)
    {
        if (_timeoutId != 0)
        {
            GLib.Functions.SourceRemove(_timeoutId);
            _timeoutId = 0;
        }

        _timeoutId = GLib.Functions.TimeoutAdd(
            0,
            ms,
            () =>
            {
                action();

                _timeoutId = 0;

                return false;
            }
        );
    }

    public void Cancel()
    {
        if (_timeoutId != 0)
        {
            GLib.Functions.SourceRemove(_timeoutId);
            _timeoutId = 0;
        }
    }
}
