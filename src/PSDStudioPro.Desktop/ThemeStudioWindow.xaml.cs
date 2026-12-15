using System.Windows;
using System.Windows.Controls;
using PSDStudioPro.Core.Contracts;

namespace PSDStudioPro.Desktop;

/// <summary>1,050+ Theme Browser and Custom Theme JSON Studio.</summary>
public partial class ThemeStudioWindow : Window
{
    private readonly Action<ThemeDefinition> _applyCallback;

    public ThemeStudioWindow(Action<ThemeDefinition> applyCallback)
    {
        _applyCallback = applyCallback;
        InitializeComponent();
        ThemesList.ItemsSource = App.Themes.Themes;
        LoadEditor(App.Themes.CurrentTheme);
    }

    private void LoadEditor(ThemeDefinition t)
    {
        NameBox.Text = t.Name;
        BgBox.Text = t.BackgroundHex;
        SurfaceBox.Text = t.SurfaceHex;
        PanelBox.Text = t.PanelHex;
        AccentBox.Text = t.AccentHex;
        TextBoxHex.Text = t.TextPrimaryHex;
        JsonBox.Text = App.Themes.ExportCustomThemeJson(t);
    }

    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        ThemesList.ItemsSource = App.Themes.Search(SearchBox.Text, 300);
    }

    private void ThemesList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ThemesList.SelectedItem is ThemeDefinition t)
        {
            App.Themes.SelectTheme(t.Id);
            App.Preferences.SelectedThemeId = t.Id;
            App.Preferences.Save(App.PathResolver.SettingsDirectory);
            LoadEditor(t);
            _applyCallback(t);
        }
    }

    private void ApplyCustom_Click(object sender, RoutedEventArgs e)
    {
        var cur = App.Themes.CurrentTheme;
        var custom = cur with
        {
            Id = "custom-" + Guid.NewGuid().ToString("N")[..8],
            Name = NameBox.Text.Trim(),
            BackgroundHex = BgBox.Text.Trim(),
            SurfaceHex = SurfaceBox.Text.Trim(),
            PanelHex = PanelBox.Text.Trim(),
            AccentHex = AccentBox.Text.Trim(),
            TextPrimaryHex = TextBoxHex.Text.Trim()
        };
        string json = App.Themes.ExportCustomThemeJson(custom);
        App.Themes.ImportCustomThemeJson(json);
        JsonBox.Text = json;
        _applyCallback(custom);
    }

    private void ExportJson_Click(object sender, RoutedEventArgs e)
    {
        JsonBox.Text = App.Themes.ExportCustomThemeJson(App.Themes.CurrentTheme);
    }

    private void ImportJson_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            ThemeDefinition imported = App.Themes.ImportCustomThemeJson(JsonBox.Text);
            LoadEditor(imported);
            _applyCallback(imported);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Theme Import Error", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void FontFamilyCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!IsLoaded || FontFamilyCombo.SelectedItem is not ComboBoxItem item)
            return;
        string? name = item.Content?.ToString();
        if (!string.IsNullOrWhiteSpace(name))
            Application.Current.Resources["StudioFontFamily"] = new System.Windows.Media.FontFamily(name);
    }
}
