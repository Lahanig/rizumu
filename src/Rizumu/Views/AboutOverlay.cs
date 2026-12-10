using Gtk;
using Rizumu.Utility;

namespace Rizumu.Views;

class AboutOverlay
{
    private readonly Box _backdrop;
    private readonly Revealer _revealer;
    private readonly Picture _coverImage;
    public Box Widget { get; }

    public AboutOverlay(Overlay rootOverlay)
    {
        _backdrop = Box.New(Orientation.Vertical, 0);
        _backdrop.AddCssClass("modal-backdrop");
        _backdrop.Visible = false;

        Widget = Box.New(Orientation.Vertical, 0);
        Widget.MarginTop = 40;
        Widget.MarginBottom = 40;
        Widget.MarginStart = 20;
        Widget.MarginEnd = 20;
        Widget.AddCssClass("modal-card-alt");

        Widget.SetHalign(Align.Center);
        Widget.SetValign(Align.Center);

        // Widget.SetSizeRequest(-1, 470);

        // Widget.Vexpand = true;

        var scrolledWindow = ScrolledWindow.New();
        scrolledWindow.SetPolicy(PolicyType.Never, PolicyType.Automatic);
        scrolledWindow.PropagateNaturalHeight = true;

        scrolledWindow.Hexpand = true;
        scrolledWindow.Vexpand = true;

        scrolledWindow.SetHalign(Align.Fill);
        scrolledWindow.SetValign(Align.Fill);

        // scrolledWindow.MarginTop = -30;

        var containerBox = Box.New(Orientation.Vertical, 0);
        // containerBox.MarginTop = 10;
        containerBox.MarginBottom = 20;
        containerBox.MarginStart = 20;
        containerBox.MarginEnd = 20;
        // containerBox.Hexpand = true;
        // containerBox.Halign = Align.Fill;

        scrolledWindow.SetChild(containerBox);

        PageHeaderWidget pageHeader = new(
            "About",
            showBurgerBtn: false,
            showSortButton: false,
            showSearch: false
        );
        // pageHeader.Widget.MarginBottom = 20;
        pageHeader.Widget.AddCssClass("header-wrapper-alt");
        pageHeader.Widget.MarginBottom = 0;
        // pageHeader.Widget.MarginTop = -20;

        Widget.Append(pageHeader.Widget);

        // Widget.Append(scrolledWindow);

        pageHeader.OnCloseBtnToggled += () =>
        {
            Close();
        };

        _coverImage = Picture.NewForFilename(
            "/usr/share/icons/hicolor/256x256/apps/org.lahanig.rizumu.png"
        );

        _coverImage.GetStyleContext().AddClass("track-cover");

        _coverImage.SetHexpand(false);
        _coverImage.SetVexpand(false);
        _coverImage.SetHalign(Align.Center);
        _coverImage.SetValign(Align.Center);
        _coverImage.SetSizeRequest(256, 256);

        _coverImage.SetContentFit(ContentFit.Cover);
        _coverImage.SetCanShrink(true);

        _coverImage.SetKeepAspectRatio(true);
        _coverImage.SetOverflow(Gtk.Overflow.Hidden);

        containerBox.Append(_coverImage);

        var AppTitleLabel = Label.New("Rizumu");
        AppTitleLabel.AddCssClass("title-1");

        containerBox.Append(AppTitleLabel);

        var versionBtn = Button.NewWithLabel("v0.1.1");
        versionBtn.AddCssClass("rizumu-btn");
        versionBtn.Halign = Align.Center;
        versionBtn.MarginTop = 10;

        containerBox.Append(versionBtn);

        var _listBox = ListBox.New();
        _listBox.MarginTop = 10;
        _listBox.SelectionMode = SelectionMode.None;
        _listBox.AddCssClass("boxed-list");
        _listBox.SetActivateOnSingleClick(true);
        // _listBox.ShowSeparators = true;

        containerBox.Append(_listBox);

        for (int i = 0; i <= 0; i++)
        {
            var contentBox = Box.New(Orientation.Horizontal, 12);
            contentBox.SetHexpand(true);

            contentBox.SetMarginTop(12);
            contentBox.SetMarginBottom(12);
            contentBox.SetMarginStart(16);
            contentBox.SetMarginEnd(16);

            var label = Label.New("GitHub");
            label.SetHalign(Align.Start);
            label.SetHexpand(true);
            contentBox.Append(label);

            var icon = Image.NewFromIconName("go-next-symbolic");
            icon.SetValign(Align.Center);
            icon.AddCssClass("dim-label");
            contentBox.Append(icon);

            var row = ListBoxRow.New();
            row.SetActivatable(true);
            row.SetChild(contentBox);

            var clickController = GestureClick.New();
            clickController.OnReleased += async (sender, args) =>
            {
                var launcher = UriLauncher.New("https://github.com/Lahanig/rizumu");
                try
                {
                    await launcher.LaunchAsync(row.GetRoot() as Window);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Не удалось открыть ссылку: {ex.Message}");
                }
            };

            row.AddController(clickController);

            _listBox.Append(row);
        }

        Widget.Append(scrolledWindow);

        _revealer = Revealer.New();
        _revealer.SetTransitionType(RevealerTransitionType.Crossfade);
        _revealer.SetTransitionDuration(200);
        _revealer.SetHalign(Align.Center);
        _revealer.SetValign(Align.Fill);
        _revealer.SetChild(Widget);

        _revealer.OnNotify += (sender, args) =>
        {
            if (args.Pspec.GetName() == "child-revealed" && !_revealer.GetChildRevealed())
            {
                _backdrop.Visible = false;
            }
        };

        _backdrop.Append(_revealer);

        rootOverlay.AddOverlay(_backdrop);
    }

    public void Popup()
    {
        _backdrop.Visible = true;
        _backdrop.SetCanTarget(true);
        _backdrop.AddCssClass("visible");
        _revealer.SetRevealChild(true);
    }

    public void Close()
    {
        _backdrop.SetCanTarget(false);
        _backdrop.RemoveCssClass("visible");
        _revealer.SetRevealChild(false);
    }
}
