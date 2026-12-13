using Gio;
using Gtk;
using Rizumu.Models;
using Rizumu.ViewModels;

namespace Rizumu.Views;

class TrackListWidget
{
    private readonly Box _rootBox;
    private readonly ScrolledWindow _scrolledWindow;
    private readonly ListBox _trackList;
    private readonly Gio.ListStore _trackStore;

    private readonly Dictionary<int, Track> _tracksIndexCache = new();
    private string _currentSearchQuery = string.Empty;

    private string _currentSortCriteria;

    public Widget Widget => _rootBox;

    public event Action<Track>? TrackActivated;

    public TrackListWidget(string currentSortCriteria)
    {
        _currentSortCriteria = currentSortCriteria;

        _rootBox = Box.New(Orientation.Vertical, 0);
        _rootBox.AddCssClass("track-list-wrapper");
        _rootBox.Hexpand = true;
        _rootBox.Halign = Align.Fill;
        _rootBox.Valign = Align.Fill;

        _scrolledWindow = ScrolledWindow.New();
        _scrolledWindow.SetPolicy(PolicyType.Never, PolicyType.Automatic);
        _scrolledWindow.PropagateNaturalHeight = false;
        _scrolledWindow.SetHasFrame(true);
        _scrolledWindow.AddCssClass("rounded-frame");
        // Widget.MaxContentHeight = 400;
        // _scrolledWindow.HeightRequest = 150;
        _scrolledWindow.Hexpand = true;
        _scrolledWindow.Vexpand = true;
        _scrolledWindow.Halign = Align.Fill;
        _scrolledWindow.Valign = Align.Fill;

        _rootBox.Append(_scrolledWindow);

        _trackList = ListBox.New();
        _trackList.SelectionMode = SelectionMode.Single;
        _trackList.AddCssClass("navigation-sidebar");
        _trackList.AddCssClass("track-list");
        // _trackList.AddCssClass("track-list-wrapper");
        // _trackList.AddCssClass("rich-list");

        _trackStore = Gio.ListStore.New(TrackGObject.GetGType());

        _trackList.BindModel(_trackStore, CreateTrackRowWidget);

        _trackList.OnRowActivated += TrackList_OnRowActivated;

        var listWrapper = Gtk.Box.New(Gtk.Orientation.Vertical, 0);

        // listWrapper.AddCssClass("track-list-wrapper");
        listWrapper.SetOverflow(Gtk.Overflow.Hidden);

        listWrapper.Append(_trackList);

        _scrolledWindow.SetChild(listWrapper);

        _trackList.SetFilterFunc(FilterRow);

        _trackList.SetSortFunc(
            (rowA, rowB) =>
            {
                return _currentSortCriteria switch
                {
                    "name" => string.Compare(
                        GetTitleFromRow(rowA),
                        GetTitleFromRow(rowB),
                        StringComparison.OrdinalIgnoreCase
                    ),
                    "name-reverse" => string.Compare(
                        GetTitleFromRow(rowB),
                        GetTitleFromRow(rowA),
                        StringComparison.OrdinalIgnoreCase
                    ),
                    "artist" => string.Compare(
                        GetArtistFromRow(rowA),
                        GetArtistFromRow(rowB),
                        StringComparison.OrdinalIgnoreCase
                    ),
                    "artist-reverse" => string.Compare(
                        GetArtistFromRow(rowB),
                        GetArtistFromRow(rowA),
                        StringComparison.OrdinalIgnoreCase
                    ),

                    "duration" => GetTrackDurationFromRow(rowA)
                        .CompareTo(GetTrackDurationFromRow(rowB)),

                    "duration-reverse" => GetTrackDurationFromRow(rowB)
                        .CompareTo(GetTrackDurationFromRow(rowA)),
                    _ => 0,
                };
            }
        );
    }

    private string GetTitleFromRow(Gtk.ListBoxRow row)
    {
        if (row.Child is Gtk.Box rootBox)
        {
            var currentChild = rootBox.GetFirstChild();
            while (currentChild != null)
            {
                if (currentChild is Gtk.Box vBox)
                {
                    if (vBox.GetFirstChild() is Gtk.Label titleLabel)
                    {
                        return titleLabel.GetText() ?? string.Empty;
                    }
                }
                currentChild = currentChild.GetNextSibling();
            }
        }
        return string.Empty;
    }

    private string GetArtistFromRow(Gtk.ListBoxRow row)
    {
        if (row.Child is Gtk.Box rootBox)
        {
            var currentChild = rootBox.GetFirstChild();
            while (currentChild != null)
            {
                if (currentChild is Gtk.Box vBox)
                {
                    if (vBox.GetFirstChild()?.GetNextSibling() is Gtk.Label artistLabel)
                    {
                        return artistLabel.GetText() ?? string.Empty;
                    }
                }
                currentChild = currentChild.GetNextSibling();
            }
        }
        return string.Empty;
    }

    private TimeSpan GetTrackDurationFromRow(Gtk.ListBoxRow row)
    {
        if (row.Child is Gtk.Box rootBox)
        {
            Gtk.Label? durationLabel = null;
            var currentChild = rootBox.GetFirstChild();
            while (currentChild != null)
            {
                if (currentChild is Gtk.Label label)
                {
                    durationLabel = label;
                }
                currentChild = currentChild.GetNextSibling();
            }

            if (durationLabel != null)
            {
                string timeStr = durationLabel.GetText() ?? "00:00";

                if (TimeSpan.TryParseExact(timeStr, @"mm\:ss", null, out TimeSpan result))
                {
                    return result;
                }
            }
        }
        return TimeSpan.Zero;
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

    public void UpdateTracksWithRebuildIndexCache(List<Track> Tracks)
    {
        _trackStore.RemoveAll();

        for (int i = 0; i < Tracks.Count; i++)
        {
            var track = Tracks[i];

            _trackStore.Append(TrackGObject.Create(track));

            _tracksIndexCache[i] = track;
        }

        RebuildIndexCache();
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

    private void RebuildIndexCache()
    {
        _tracksIndexCache.Clear();

        int totalItems = (int)_trackStore.GetNItems();

        for (int i = 0; i < totalItems; i++)
        {
            Gtk.ListBoxRow? visualRow = _trackList.GetRowAtIndex(i);

            if (visualRow != null)
            {
                string title = GetTitleFromRow(visualRow);
                string artist = GetArtistFromRow(visualRow);

                Track? actualTrack = null;
                for (uint j = 0; j < _trackStore.GetNItems(); j++)
                {
                    var itemHandle = _trackStore.GetItem(j);
                    var gObj = (TrackGObject)
                        GObject.Internal.InstanceWrapper.WrapHandle<TrackGObject>(
                            itemHandle,
                            false
                        );

                    if (
                        string.Equals(gObj.Model.Title, title, StringComparison.OrdinalIgnoreCase)
                        && string.Equals(
                            gObj.Model.Artist,
                            artist,
                            StringComparison.OrdinalIgnoreCase
                        )
                    )
                    {
                        actualTrack = gObj.Model;
                        break;
                    }
                }

                if (actualTrack != null)
                {
                    _tracksIndexCache[i] = actualTrack;
                }
            }
        }
    }

    public int GetTrackIndexByTitleAndArtist(string title, string artist)
    {
        // -1 and not 0: the track that is playing may not be in the list at all
        // (a file opened from Explorer), and returning 0 would highlight the
        // first row as if it were the one playing.
        int result = -1;

        int totalItems = (int)_trackStore.GetNItems();

        for (int i = 0; i < totalItems; i++)
        {
            Gtk.ListBoxRow? visualRow = _trackList.GetRowAtIndex(i);

            if (visualRow != null)
            {
                // string title = GetTitleFromRow(visualRow);
                // string artist = GetArtistFromRow(visualRow);

                Track? actualTrack = null;
                for (uint j = 0; j < _trackStore.GetNItems(); j++)
                {
                    var itemHandle = _trackStore.GetItem(j);
                    var gObj = (TrackGObject)
                        GObject.Internal.InstanceWrapper.WrapHandle<TrackGObject>(
                            itemHandle,
                            false
                        );

                    if (
                        string.Equals(gObj.Model.Title, title, StringComparison.OrdinalIgnoreCase)
                        && string.Equals(
                            gObj.Model.Artist,
                            artist,
                            StringComparison.OrdinalIgnoreCase
                        )
                    )
                    {
                        actualTrack = gObj.Model;
                        return actualTrack.Id;
                    }
                }

                // if (actualTrack != null)
                // {
                //     _tracksIndexCache[i] = actualTrack;
                // }
            }
        }

        return result;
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

    public void SortUIByCriteria(string sortCriteria)
    {
        _currentSortCriteria = sortCriteria;

        _trackList.InvalidateSort();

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
