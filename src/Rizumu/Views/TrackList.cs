using Gio;
using Gtk;
using Rizumu.Models;
using Rizumu.ViewModels;

namespace Rizumu.Views;

class TrackListWidget
{
    private readonly ScrolledWindow _rootBox;
    private readonly ListBox _trackList;
    private readonly Gio.ListStore _trackStore;

    private readonly Dictionary<int, Track> _tracksIndexCache = new();
    private string _currentSearchQuery = string.Empty;

    public Widget Widget => _rootBox;

    public event Action<Track>? TrackActivated;

    public TrackListWidget()
    {
        _rootBox = ScrolledWindow.New();
        _rootBox.SetPolicy(PolicyType.Never, PolicyType.Automatic);
        _rootBox.PropagateNaturalHeight = false;
        // Widget.MaxContentHeight = 400;
        _rootBox.HeightRequest = 150;
        _rootBox.Hexpand = true;
        _rootBox.Halign = Align.Fill;

        _trackList = ListBox.New();
        _trackList.SelectionMode = SelectionMode.Single;

        _trackStore = Gio.ListStore.New(TrackGObject.GetGType());

        _trackList.BindModel(_trackStore, CreateTrackRowWidget);

        _trackList.OnRowActivated += TrackList_OnRowActivated;

        var listWrapper = Gtk.Box.New(Gtk.Orientation.Vertical, 0);

        listWrapper.GetStyleContext().AddClass("track-list-wrapper");
        listWrapper.SetOverflow(Gtk.Overflow.Hidden);

        listWrapper.Append(_trackList);

        _rootBox.SetChild(listWrapper);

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

        string allRowText = CollectAllText(row.GetChild()).ToLower();

        string query = _currentSearchQuery.ToLower();

        return allRowText.Contains(query);
    }

    private void RebuildIndexCache()
    {
        _tracksIndexCache.Clear();

        for (uint i = 0; i < _trackStore.GetNItems(); i++)
        {
            nint itemHandle = _trackStore.GetItem(i);

            var gObj = (TrackGObject)
                GObject.Internal.InstanceWrapper.WrapHandle<TrackGObject>(itemHandle, false);

            _tracksIndexCache[(int)i] = gObj.Model;
        }
    }

    public void SortUIByName()
    {
        _trackStore.Sort(
            (objA, objB) =>
            {
                var gObjA = (TrackGObject)
                    GObject.Internal.InstanceWrapper.WrapHandle<TrackGObject>(objA, false);
                var gObjB = (TrackGObject)
                    GObject.Internal.InstanceWrapper.WrapHandle<TrackGObject>(objB, false);

                var trackA = gObjA.Model;
                var trackB = gObjB.Model;

                return string.Compare(
                    trackA.Title,
                    trackB.Title,
                    StringComparison.OrdinalIgnoreCase
                );
            }
        );

        RebuildIndexCache();
    }

    public void SortUIByNameReverse()
    {
        _trackStore.Sort(
            (objA, objB) =>
            {
                var gObjA = (TrackGObject)
                    GObject.Internal.InstanceWrapper.WrapHandle<TrackGObject>(objA, false);
                var gObjB = (TrackGObject)
                    GObject.Internal.InstanceWrapper.WrapHandle<TrackGObject>(objB, false);

                var trackA = gObjA.Model;
                var trackB = gObjB.Model;

                return string.Compare(
                    trackB.Title,
                    trackA.Title,
                    StringComparison.OrdinalIgnoreCase
                );
            }
        );

        RebuildIndexCache();
    }

    public void SortUIByArtist()
    {
        _trackStore.Sort(
            (objA, objB) =>
            {
                var gObjA = (TrackGObject)
                    GObject.Internal.InstanceWrapper.WrapHandle<TrackGObject>(objA, false);
                var gObjB = (TrackGObject)
                    GObject.Internal.InstanceWrapper.WrapHandle<TrackGObject>(objB, false);

                var trackA = gObjA.Model;
                var trackB = gObjB.Model;

                return string.Compare(
                    trackA.Artist,
                    trackB.Artist,
                    StringComparison.OrdinalIgnoreCase
                );
            }
        );

        RebuildIndexCache();
    }

    public void SortUIByDuration()
    {
        _trackStore.Sort(
            (objA, objB) =>
            {
                var gObjA = (TrackGObject)
                    GObject.Internal.InstanceWrapper.WrapHandle<TrackGObject>(objA, false);
                var gObjB = (TrackGObject)
                    GObject.Internal.InstanceWrapper.WrapHandle<TrackGObject>(objB, false);

                return gObjA.Model.Duration.CompareTo(gObjB.Model.Duration);
            }
        );

        RebuildIndexCache();
    }

    private string CollectAllText(Widget? parent)
    {
        if (parent == null)
            return string.Empty;

        string combinedText = string.Empty;

        if (parent is Label label)
        {
            combinedText += label.GetText() + " ";
        }

        Widget? child = parent.GetFirstChild();
        while (child != null)
        {
            combinedText += CollectAllText(child);
            child = child.GetNextSibling();
        }

        return combinedText;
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
