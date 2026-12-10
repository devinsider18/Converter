using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.Windows.Storage.Pickers;
using Windows.UI.Popups;
namespace Converter
{
    public sealed partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            AppWindow.SetIcon("Assets/AppIcon.ico");
        }
        string[] images = { ".ico", ".png", ".jpg", ".jpeg", ".webp", ".gif", ".bmp", ".tiff", ".svg" };
        string[] videos = { ".mp4", ".avi", ".mov", ".mkv", ".webm", ".wmv", ".flv" };
        string[] audios = { ".mp3", ".wav", ".aac", ".flac", ".m4a", ".ogg", ".wma", ".opus" };
        string[] documents = { ".pdf", ".docx", ".txt" };
        string[] spreadsheets = { ".xlsx", ".csv", ".ods", ".xls" };
        string[] presentations = { ".pptx", ".odp", ".key", ".ppt" };
        string[] archives = { ".zip", ".rar", ".7z", ".tar", ".gz", ".iso", ".xz", ".bz2", ".tar.gz", ".tar.xz" };
        
        private async void SelectFile(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            button.IsEnabled = false;
            var picker = new FileOpenPicker(button.XamlRoot.ContentIslandEnvironment.AppWindowId);
            picker.CommitButtonText = "Pick File";
            picker.SuggestedStartLocation = PickerLocationId.DocumentsLibrary;
            picker.ViewMode = PickerViewMode.List;
            var file = await picker.PickSingleFileAsync();
            string fileExtension = Path.GetExtension(file.Path).ToLower();
            
        }
        private void TargetFormatButton_Click(object sender, RoutedEventArgs e)
        {
            
        }
        private void ConvertFile(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            button.IsEnabled = false;
            
            button.IsEnabled = true;
        }
    }
}
