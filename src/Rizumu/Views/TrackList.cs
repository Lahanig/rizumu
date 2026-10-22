using Gio;
using Gtk;
using Rizumu.Models;
using Rizumu.ViewModels;

namespace Rizumu.Views;

class TrackListWidget
{
    private readonly ListBox _trackList;
    private readonly Gio.ListStore _trackStore;

    private readonly Dictionary<int, Track> _tracksIndexCache = new();
    private string _currentSearchQuery = string.Empty;

    public ScrolledWindow Widget { get; }

    public event Action<Track>? TrackActivated;

    public TrackListWidget()
    {
        Widget = ScrolledWindow.New();
        Widget.SetPolicy(PolicyType.Never, PolicyType.Automatic);
        Widget.PropagateNaturalHeight = false;
        // Widget.MaxContentHeight = 400;
        Widget.HeightRequest = 150;
        Widget.Hexpand = true;
        Widget.Halign = Align.Fill;

        _trackList = ListBox.New();
        _trackList.SelectionMode = SelectionMode.Single;

        _trackStore = Gio.ListStore.New(TrackGObject.GetGType());

        _trackList.BindModel(_trackStore, CreateTrackRowWidget);

        _trackList.OnRowActivated += TrackList_OnRowActivated;

        var listWrapper = Gtk.Box.New(Gtk.Orientation.Vertical, 0);

        listWrapper.GetStyleContext().AddClass("track-list-wrapper");
        listWrapper.SetOverflow(Gtk.Overflow.Hidden);

        listWrapper.Append(_trackList);

        Widget.SetChild(listWrapper);

        _trackList.SetFilterFunc(FilterRow);
    }

    private Widget CreateTrackRowWidget(GObject.Object gobject)
    {
        var trackGObj = (TrackGObject)gobject;

        var trackWidget = new TrackRowRenderer();
        trackWidget.Bind(trackGObj.Model);

        trackWidget.Root.Hexpand = true;
        trackWidget.Root.Halign = Align.Fill;
        trackWidget.Root.Cursor = Gdk.Cursor.NewFromName("pointer", null);

        return trackWidget.Root;
    }

    public void UpdateTracks(List<Track> Tracks)
    {
        _trackStore.RemoveAll();
        _tracksIndexCache.Clear();

        for (int i = 0; i < Tracks.Count; i++)
        {
            var track = Tracks[i];

            _trackStore.Append(TrackGObject.Create(track));

            _tracksIndexCache[i] = track;
        }

        // foreach (var track in tracks)
        // {
        //     _trackStore.Append(TrackGObject.Create(track));
        // }
    }

    private void TrackList_OnRowActivated(ListBox sender, ListBox.RowActivatedSignalArgs args)
    {
        ListBoxRow clickedRow = args.Row;

        int index = clickedRow.GetIndex();

        if (index < 0 || index >= _trackStore.GetNItems())
            return;

        if (_tracksIndexCache.TryGetValue(index, out Track? selectedTrack))
        {
            OnTrackSelected(selectedTrack);
        }
    }

    public void SelectRowByIndex(int index)
    {
        if (index < 0)
            return;

        var currentRow = _trackList.GetRowAtIndex(index);
        if (currentRow != null && currentRow.GetIndex() == index)
        {
            _trackList.SelectRow(currentRow);

            currentRow.GrabFocus();
        }
    }

    private bool FilterRow(ListBoxRow row)
    {
        if (string.IsNullOrEmpty(_currentSearchQuery))
            return true;

        Label? targetLabel = FindFirstLabel(row.GetChild());

        if (targetLabel != null)
        {
            string text = targetLabel.GetText().ToLower();
            return text.Contains(_currentSearchQuery);
        }

        return true;
    }

    private Label? FindFirstLabel(Widget? parent)
    {
        if (parent == null)
            return null;
        if (parent is Label label)
            return label;

        Widget? child = parent.GetFirstChild();
        while (child != null)
        {
            Label? found = FindFirstLabel(child);
            if (found != null)
                return found;

            child = child.GetNextSibling();
        }

        return null;
    }

    public void UpdateSearchQuery(string newQuery)
    {
        _currentSearchQuery = newQuery;
    }

    public void InvalidateFilter()
    {
        _trackList.InvalidateFilter();
    }

    private void OnTrackSelected(Track track)
    {
        TrackActivated?.Invoke(track);
    }
}
