using System;
using System.ComponentModel;
using System.IO;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;

namespace AvaloniaApplication3;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }


    private async void Button_OnClick(object? sender, RoutedEventArgs e)
    {
        var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Choose file",
            AllowMultiple = false
        });

        if (files.Count > 0)
        {
            var file = files[0];

            string path = file.Path.LocalPath;

            Dispatcher.Invoke(() =>
            {
                InputFileTextBox.Text = path;
            });
        }
    }
   
    private async void button2_Click(object? sender, RoutedEventArgs e)
    {
        var topLevel = TopLevel.GetTopLevel(this);

        var files = await topLevel.StorageProvider.OpenFilePickerAsync(
            new FilePickerOpenOptions
            {
                Title = "Choose file",
                AllowMultiple = false
            });

        if (files.Count > 0)
        {
            var file = files[0];

            string path = file.Path.LocalPath;

            OutputFileTextBox.Text = path;
        }
    }
    
    private async void button3_Click(object? sender, RoutedEventArgs e)
    {

        string input = InputFileTextBox.Text;
        string output = OutputFileTextBox.Text;

        long totalLength = new FileInfo(input).Length;

        progressBar1.Value = 0;

        await Task.Run(() =>
        {
            using var source = new FileStream(input, FileMode.Open, FileAccess.Read);
            using var dest = new FileStream(output, FileMode.Create, FileAccess.Write);

            byte[] buffer = new byte[81920]; 
            long totalRead = 0;
            int read;

            while ((read = source.Read(buffer, 0, buffer.Length)) > 0)
            {
                dest.Write(buffer, 0, read);
                totalRead += read;

                int percent = (int)(totalRead * 100 / totalLength);

        
                
                Dispatcher.Invoke(() =>
                {
                    progressBar1.Value = percent;
                    TextBox4.Text = percent.ToString();
                });
            }
        });
        long resultSize = new FileInfo(output).Length;

        TextBox3.Text = resultSize.ToString();

    }
}

