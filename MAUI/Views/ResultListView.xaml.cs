using System.Collections.ObjectModel;
using Anyline.Examples.MAUI.Models;

namespace Anyline.Examples.MAUI.Views;

/// <summary>
/// Shows the scan results as cards and reports the card the user taps and the Stop button.
/// You can ignore this file for your project.
/// </summary>
public partial class ResultListView : ContentView
{
    // The cards keep their images in memory, so a long continuous scan keeps only the most recent ones
    private const int MaxCards = 100;

    private readonly ObservableCollection<ScanResultCard> _cards = [];

    public ResultListView()
    {
        InitializeComponent();
        cvResults.ItemsSource = _cards;
        _cards.CollectionChanged += (_, _) => lblTitle.Text = $"Results ({_cards.Count})";
        IsScanning = false;
    }

    /// <summary>
    /// Raised when the user taps a result card.
    /// </summary>
    public event EventHandler<ScanResultCard> CardSelected;

    /// <summary>
    /// Raised when the user taps Stop.
    /// </summary>
    public event EventHandler StopRequested;

    /// <summary>
    /// Shows the Stop button while a scan runs on the main page.
    /// </summary>
    public bool IsScanning
    {
        get => btStop.IsVisible;
        set
        {
            btStop.IsVisible = value;
            lblEmpty.Text = value ? "No results yet" : "No results yet.\nTap a config chip to start scanning.";
        }
    }

    public void Add(ScanResultCard card)
    {
        _cards.Insert(0, card);
        if (_cards.Count > MaxCards)
        {
            _cards.RemoveAt(_cards.Count - 1);
        }

        // The newest card is first: scroll back to it, in case the list was scrolled
        cvResults.ScrollTo(0, position: ScrollToPosition.Start, animate: true);
    }

    public void ShowMessage(string message) => lblEmpty.Text = message;

    private void BtStop_Clicked(object sender, EventArgs e) => StopRequested?.Invoke(this, EventArgs.Empty);

    private void CvResults_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.Count == 0 || e.CurrentSelection[0] is not ScanResultCard card)
        {
            return;
        }

        cvResults.SelectedItem = null;
        CardSelected?.Invoke(this, card);
    }
}
