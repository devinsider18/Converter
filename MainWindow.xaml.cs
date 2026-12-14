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
        string[] archives = { ".zip", ".rar", ".7z", ".iso" };
        
        private async void SelectFile(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            button.IsEnabled = false;
            FileOpenPicker picker = new FileOpenPicker(button.XamlRoot.ContentIslandEnvironment.AppWindowId);
            picker.CommitButtonText = "Pick File";
            picker.SuggestedStartLocation = PickerLocationId.DocumentsLibrary;
            picker.ViewMode = PickerViewMode.List;
            PickFileResult file = await picker.PickSingleFileAsync();
            if(file != null)
            {
                string fileExtension = Path.GetExtension(file.Path).ToLower();
                if(images.Contains(fileExtension))
                {
                    DisablingFormats("Images");
                }
                else if (videos.Contains(fileExtension))
                {
                    DisablingFormats("Videos");
                }
                else if (audios.Contains(fileExtension))
                {
                    DisablingFormats("Audios");
                }
                else if (documents.Contains(fileExtension))
                {
                    DisablingFormats("Documents");
                }
                else if (spreadsheets.Contains(fileExtension))
                {
                    DisablingFormats("Spreadsheets");
                }
                else if (presentations.Contains(fileExtension))
                {
                    DisablingFormats("Presentations");
                }
                else if (archives.Contains(fileExtension))
                {
                    DisablingFormats("Archives");
                }
            }
            else
            {
                MessageDialog dialog = new MessageDialog("No file was selected.");
                await dialog.ShowAsync();
            }
        }
        private void DisablingFormats(string format)
        {
            ImagesPivotItem.IsEnabled = false;
            VideosPivotItem.IsEnabled = false;
            AudiosPivotItem.IsEnabled = false;
            DocumentsPivotItem.IsEnabled = false;
            SpreadsheetsPivotItem.IsEnabled = false;
            PresentationsPivotItem.IsEnabled = false;
            ArchivesPivotItem.IsEnabled = false;
            switch (format)
            {
                case "Images":
                    ImagesPivotItem.IsEnabled = true;
                    break;
                case "Videos":
                    VideosPivotItem.IsEnabled = true;
                    break;
                case "Audios":
                    AudiosPivotItem.IsEnabled = true;
                    break;
                case "Documents":
                    DocumentsPivotItem.IsEnabled = true;
                    break;
                case "Spreadsheets":
                    SpreadsheetsPivotItem.IsEnabled = true;
                    break;
                case "Presentations":
                    PresentationsPivotItem.IsEnabled = true;
                    break;
                case "Archives":
                    ArchivesPivotItem.IsEnabled = true;
                    break;
            }
        }
        private void TargetFormatButton_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            string targetFormat = button.Tag.ToString();
            
        }
    }
}
