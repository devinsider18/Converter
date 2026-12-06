using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.Windows.Storage.Pickers;
namespace Converter
{
    public sealed partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            ExtendsContentIntoTitleBar = true;
            SetTitleBar(AppTitleBar);
            AppWindow.SetIcon("Assets/AppIcon.ico");
        }
        public string[] images = {".ico",".png",".jpg",".jpeg",".webp",".gif",".bmp",".tiff",".svg"};
        public string[] videos = { ".mp4", ".avi", ".mov", ".mkv",".webm",".wmv",".flv" };
        public string[] audios = { ".mp3", ".wav", ".aac", ".flac",".m4a",".ogg",".wma",".opus" };
        public string[] documents = { ".pdf", ".docx", ".txt" };
        public string[] spreadsheets = { ".xlsx", ".csv",".ods",".xls" };
        public string[] presentations = { ".pptx", ".odp", ".key", ".ppt" };
        public string[] archives = { ".zip", ".rar", ".7z", ".tar", ".gz",".iso",".xz",".bz2",".tar.gz",".tar.xz" };
        private async void SelectFile(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            button.IsEnabled = false;
            var picker = new FileOpenPicker(button.XamlRoot.ContentIslandEnvironment.AppWindowId);
            picker.CommitButtonText = "Pick File";
            picker.SuggestedStartLocation = PickerLocationId.DocumentsLibrary;
            picker.ViewMode = PickerViewMode.List;
            var file = await picker.PickSingleFileAsync();
            PickedSingleFileTextBlock.Text = file != null
                ? "Picked: " + file.Path
                : "No file selected.";
            button.IsEnabled = true;

        }
        private void ConvertFile(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            button.IsEnabled = false;
            ConversionProgressBar.IsIndeterminate = false;
            ConversionProgressBar.Value = 0;

            button.IsEnabled = true;
        }
    }
}
