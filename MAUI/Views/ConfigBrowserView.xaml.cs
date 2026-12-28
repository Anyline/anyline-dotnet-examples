using Anyline.Examples.MAUI.Models;
using Microsoft.Maui.Controls.Shapes;

namespace Anyline.Examples.MAUI.Views;

/// <summary>
/// Shows the scan modes as chips by group and reports the one the user taps.
/// You can ignore this file for your project.
/// </summary>
public partial class ConfigBrowserView : ContentView
{
    private static readonly Color AccentColor = Color.FromArgb("32ADFF");

    private IReadOnlyList<AnylineScanModeGroup> _groups = [];
    private bool _isCollapsed;

    public ConfigBrowserView()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Raised when the user taps a config chip.
    /// </summary>
    public event EventHandler<AnylineScanMode> ConfigSelected;

    /// <summary>
    /// Hides the row of configs, for example while scanning. Tapping a group shows it again.
    /// </summary>
    public bool IsCollapsed
    {
        get => _isCollapsed;
        set
        {
            // Hide the row rather than set its height to 0: a scroll view does not always measure its
            // content again when its own height changes, so the chips would stay invisible
            _isCollapsed = value;
            svConfigs.IsVisible = !value;
        }
    }

    public void SetGroups(IReadOnlyList<AnylineScanModeGroup> groups)
    {
        _groups = groups;
        ShowGroup(groups.Count > 0 ? groups[0] : null);
    }

    private void ShowGroup(AnylineScanModeGroup selectedGroup)
    {
        hslGroups.Children.Clear();
        foreach (var group in _groups)
        {
            var selected = group == selectedGroup;
            hslGroups.Children.Add(CreateChip(group.Name, selected, () =>
            {
                ShowGroup(group);
                IsCollapsed = false;
            }));
        }

        hslConfigs.Children.Clear();
        foreach (var scanMode in selectedGroup ?? Enumerable.Empty<AnylineScanMode>())
        {
            hslConfigs.Children.Add(CreateChip(scanMode.Name, false, () => ConfigSelected?.Invoke(this, scanMode)));
        }
    }

    private static Border CreateChip(string text, bool selected, Action onTapped)
    {
        var chip = new Border
        {
            BackgroundColor = selected ? AccentColor : Colors.White,
            StrokeThickness = 0,
            StrokeShape = new RoundRectangle { CornerRadius = 16 },
            Padding = new Thickness(12, 6),
            VerticalOptions = LayoutOptions.Center,
            Content = new Label
            {
                Text = text, FontSize = 13,
                TextColor = selected ? Colors.White : Colors.Black,
                FontAttributes = selected ? FontAttributes.Bold : FontAttributes.None
            }
        };

        var tap = new TapGestureRecognizer();
        tap.Tapped += (_, _) => onTapped();
        chip.GestureRecognizers.Add(tap);
        return chip;
    }
}
