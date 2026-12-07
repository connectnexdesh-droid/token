using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using TokenExtractor.Services;

namespace TokenExtractor;

public partial class MainWindow : Window
{
    private IReadOnlyList<string> _tokens = Array.Empty<string>();

    public MainWindow()
    {
        InitializeComponent();
        RefreshTokens();
    }

    private void InputTextBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        InputCountText.Text = string.Format("{0:N0} characters", InputTextBox.Text.Length);
        RefreshTokens();

        StatusText.Text = _tokens.Count > 0
            ? string.Format("Live extraction · {0:N0} token(s) found", _tokens.Count)
            : "Waiting for token=...";
    }

    private void ExtractButton_Click(object sender, RoutedEventArgs e)
    {
        RefreshTokens();
        StatusText.Text = _tokens.Count > 0
            ? string.Format("Extracted {0:N0} token(s).", _tokens.Count)
            : "No token= values found.";
    }

    private void RefreshTokens()
    {
        _tokens = TokenParser.Extract(InputTextBox.Text);
        OutputTextBox.Text = string.Join(Environment.NewLine, _tokens);
        TokenCountText.Text = string.Format("{0:N0} tokens found", _tokens.Count);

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
            StatusText.Text = string.Format("Copied {0:N0} token(s) to clipboard.", _tokens.Count);
        }
        catch (Exception)
        {
            MessageBox.Show(
                this,
                "The tokens could not be copied. Please try again.",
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
            Title = "Save extracted tokens",
            Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*",
            DefaultExt = ".txt",
            AddExtension = true,
            FileName = "extracted-tokens.txt"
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

            StatusText.Text = string.Format("Saved {0:N0} token(s).", _tokens.Count);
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
}
