using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using TokenExtractor.Services;

namespace TokenExtractor;

public partial class MainWindow : Window
{
    private const string DefaultKeysText = "labib_token, oathh_token, rad_token";
    private IReadOnlyList<string> _tokens = Array.Empty<string>();
    private bool _isInitializing = true;

    private static string SettingsFilePath =>
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "TokenExtractor",
            "keys.txt");

    public MainWindow()
    {
        // TextChanged events can fire while InitializeComponent is still building
        // the visual tree. Ignore them until every named control exists.
        InitializeComponent();

        KeyNamesTextBox.Text = LoadKeySettings();

        UpdateKeyCount();
        RefreshTokens();

        _isInitializing = false;
    }

    private static string LoadKeySettings()
    {
        try
        {
            return File.Exists(SettingsFilePath)
                ? File.ReadAllText(SettingsFilePath)
                : DefaultKeysText;
        }
        catch (Exception)
        {
            return DefaultKeysText;
        }
    }

    private bool TrySaveKeySettings()
    {
        try
        {
            var directory = Path.GetDirectoryName(SettingsFilePath);
            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            File.WriteAllText(
                SettingsFilePath,
                KeyNamesTextBox.Text,
                new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));

            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    private void KeyNamesTextBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (_isInitializing)
        {
            return;
        }

        UpdateKeyCount();
        RefreshTokens();
        StatusText.Text = "Key list changed · click Save keys to keep it";
    }

    private void UpdateKeyCount()
    {
        var count = TokenParser.ParseKeys(KeyNamesTextBox.Text).Count;
        KeyCountText.Text = string.Format("{0:N0} key(s) configured", count);
    }

    private void SaveKeysButton_Click(object sender, RoutedEventArgs e)
    {
        if (TrySaveKeySettings())
        {
            StatusText.Text = "Custom keys saved on this computer.";
        }
        else
        {
            MessageBox.Show(
                this,
                "The key list could not be saved. Check your Windows user-folder permissions.",
                "Settings error",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }
    }

    private void ResetKeysButton_Click(object sender, RoutedEventArgs e)
    {
        KeyNamesTextBox.Text = DefaultKeysText;

        if (TrySaveKeySettings())
        {
            StatusText.Text = "Default keys restored and saved.";
        }
        else
        {
            StatusText.Text = "Default keys restored for this session.";
        }
    }

    private void InputTextBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (_isInitializing)
        {
            return;
        }

        InputCountText.Text = string.Format("{0:N0} characters", InputTextBox.Text.Length);
        RefreshTokens();

        StatusText.Text = _tokens.Count > 0
            ? string.Format("Live extraction · {0:N0} value(s) found", _tokens.Count)
            : "Waiting for a configured key...";
    }

    private void ExtractButton_Click(object sender, RoutedEventArgs e)
    {
        RefreshTokens();
        StatusText.Text = _tokens.Count > 0
            ? string.Format("Extracted {0:N0} value(s).", _tokens.Count)
            : "No matching key values found.";
    }

    private void RefreshTokens()
    {
        _tokens = TokenParser.Extract(InputTextBox.Text, KeyNamesTextBox.Text);
        OutputTextBox.Text = string.Join(Environment.NewLine, _tokens);
        TokenCountText.Text = string.Format("{0:N0} values found", _tokens.Count);

        CopyButton.IsEnabled = _tokens.Count > 0;
        SaveButton.IsEnabled = _tokens.Count > 0;
    }

    private void CopyButton_Click(object sender, RoutedEventArgs e)
    {
        if (_tokens.Count == 0)
        {
            return;
        }

        try
        {
            Clipboard.SetText(string.Join(Environment.NewLine, _tokens));
            StatusText.Text = string.Format("Copied {0:N0} value(s) to clipboard.", _tokens.Count);
        }
        catch (Exception)
        {
            MessageBox.Show(
                this,
                "The values could not be copied. Please try again.",
                "Clipboard error",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        if (_tokens.Count == 0)
        {
            return;
        }

        var dialog = new SaveFileDialog
        {
            Title = "Save extracted values",
            Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*",
            DefaultExt = ".txt",
            AddExtension = true,
            FileName = "extracted-values.txt"
        };

        if (dialog.ShowDialog(this) != true)
        {
            return;
        }

        try
        {
            File.WriteAllText(
                dialog.FileName,
                string.Join(Environment.NewLine, _tokens),
                new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));

            StatusText.Text = string.Format("Saved {0:N0} value(s).", _tokens.Count);
        }
        catch (Exception)
        {
            MessageBox.Show(
                this,
                "The file could not be saved. Check the folder permissions and try again.",
                "Save error",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }
    }

    private void ClearButton_Click(object sender, RoutedEventArgs e)
    {
        InputTextBox.Clear();
        InputTextBox.Focus();
        StatusText.Text = "Input cleared.";
    }

    private void Window_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        TrySaveKeySettings();
    }
}
