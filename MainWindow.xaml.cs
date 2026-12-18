using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.Windows.Storage.Pickers;
using Windows.Graphics.Imaging;
using Windows.UI.Popups;
namespace Converter
{
    public sealed partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            AppWindow.SetIcon("Assets/AppIcon.ico");
            ImagesPivotItem.IsEnabled = false;
            VideosPivotItem.IsEnabled = false;
            AudiosPivotItem.IsEnabled = false;
            DocumentsPivotItem.IsEnabled = false;
            SpreadsheetsPivotItem.IsEnabled = false;
            PresentationsPivotItem.IsEnabled = false;
            ArchivesPivotItem.IsEnabled = false;
        }
        string targetformat = null;
        PickFileResult file = null;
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
            file = await picker.PickSingleFileAsync();
            if(file != null)
            {
                string fileExtension = Path.GetExtension(file.Path).ToLower();
                string fileName = Path.GetFileName(file.Path);
                if (images.Contains(fileExtension))
                {
                    SourceFileDetailsText.Text = file.Path;
                    SourceFileNameText.Text = fileName;
                    SourceExtensionText.Text = fileExtension.ToUpper();
                    EnablingFormats("Images");
                }
                else if (videos.Contains(fileExtension))
                {
                    SourceFileDetailsText.Text = file.Path;
                    SourceFileNameText.Text = fileName;
                    SourceExtensionText.Text = fileExtension.ToUpper();
                    EnablingFormats("Videos");
                }
                else if (audios.Contains(fileExtension))
                {
                    SourceFileDetailsText.Text = file.Path;
                    SourceFileNameText.Text = fileName;
                    SourceExtensionText.Text = fileExtension.ToUpper();
                    EnablingFormats("Audios");
                }
                else if (documents.Contains(fileExtension))
                {
                    SourceFileDetailsText.Text = file.Path;
                    SourceFileNameText.Text = fileName;
                    SourceExtensionText.Text = fileExtension.ToUpper();
                    EnablingFormats("Documents");
                }
                else if (spreadsheets.Contains(fileExtension))
                {
                    SourceFileDetailsText.Text = file.Path;
                    SourceFileNameText.Text = fileName;
                    SourceExtensionText.Text = fileExtension.ToUpper();
                    EnablingFormats("Spreadsheets");
                }
                else if (presentations.Contains(fileExtension))
                {
                    SourceFileDetailsText.Text = file.Path;
                    SourceFileNameText.Text = fileName;
                    SourceExtensionText.Text = fileExtension.ToUpper();
                    EnablingFormats("Presentations");
                }
                else if (archives.Contains(fileExtension))
                {
                    SourceFileDetailsText.Text = file.Path;
                    SourceFileNameText.Text = fileName;
                    SourceExtensionText.Text = fileExtension.ToUpper();
                    EnablingFormats("Archives");
                }
                else
                {
                    SelectFileInfoBar.IsOpen = true;
                    SelectFileInfoBar.Message = "Unsupported file format.";
                    SelectFileInfoBar.Title = "Format Error";
                    SelectFileInfoBar.Severity = InfoBarSeverity.Error;
                }
            }
            else
            {
                SelectFileInfoBar.IsOpen = true;
                SelectFileInfoBar.Message = "No file selected.";
                SelectFileInfoBar.Title = "Selection Warning";
                SelectFileInfoBar.Severity = InfoBarSeverity.Warning;
            }
            button.IsEnabled = true;
        }
        private void EnablingFormats(string format)
        {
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
        private async void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            button.IsEnabled = false;
            SelectFileInfoBar.IsOpen = false;

            try
            {
                if (file == null || string.IsNullOrWhiteSpace(targetformat))
                {
                    SelectFileInfoBar.IsOpen = true;
                    SelectFileInfoBar.Title = "Warning";
                    SelectFileInfoBar.Message = file == null ? "No file selected." : "Select a target format.";
                    SelectFileInfoBar.Severity = InfoBarSeverity.Warning;
                    return;
                }
                string inputPath = file.Path;
                string inputExt = Path.GetExtension(inputPath).ToLower();
                string targetExt = targetformat.ToLower();
                string outputPath = Path.Combine(
                    Path.GetDirectoryName(inputPath)!,
                    Path.GetFileNameWithoutExtension(inputPath) + "_converted" + targetExt);
                if (images.Contains(inputExt))
                {
                    await ConvertImageAsync(inputPath, outputPath, targetExt);
                    SelectFileInfoBar.IsOpen = true;
                    SelectFileInfoBar.Title = "Success";
                    SelectFileInfoBar.Message = $"Saved as {Path.GetFileName(outputPath)}";
                    SelectFileInfoBar.Severity = InfoBarSeverity.Success;
                }
                else
                {
                    SelectFileInfoBar.IsOpen = true;
                    SelectFileInfoBar.Title = "Not Implemented";
                    SelectFileInfoBar.Message = $"Conversion for {inputExt} is not implemented yet.";
                    SelectFileInfoBar.Severity = InfoBarSeverity.Warning;
                }
            }
            catch (Exception ex)
            {
                SelectFileInfoBar.IsOpen = true;
                SelectFileInfoBar.Title = "Conversion Error";
                SelectFileInfoBar.Message = ex.Message;
                SelectFileInfoBar.Severity = InfoBarSeverity.Error;
            }
            finally
            {
                button.IsEnabled = true;
            }
        }
        private void TargetFormatButton_Click(object sender, RoutedEventArgs e)
        {
            RadioButton button = (RadioButton)sender;
            targetformat = button.Tag.ToString();
        }
        private static async Task ConvertImageAsync(string inputPath, string outputPath, string targetExt)
        {
            Guid encoderId = targetExt switch
            {
                ".png" => BitmapEncoder.PngEncoderId,
                ".jpg" or ".jpeg" => BitmapEncoder.JpegEncoderId,
                ".bmp" => BitmapEncoder.BmpEncoderId,
                ".gif" => BitmapEncoder.GifEncoderId,
                ".tiff" => BitmapEncoder.TiffEncoderId,
                _ => throw new NotSupportedException($"Format {targetExt} is not supported yet.")
            };
            using var inStream = File.OpenRead(inputPath);
            using var raIn = inStream.AsRandomAccessStream();
            var decoder = await BitmapDecoder.CreateAsync(raIn);
            using var bitmap = await decoder.GetSoftwareBitmapAsync(
                BitmapPixelFormat.Bgra8, BitmapAlphaMode.Premultiplied);
            using var outStream = File.Open(outputPath, FileMode.Create, FileAccess.ReadWrite);
            using var raOut = outStream.AsRandomAccessStream();
            var encoder = await BitmapEncoder.CreateAsync(encoderId, raOut);
            encoder.SetSoftwareBitmap(bitmap);
            await encoder.FlushAsync();
        }
    }
}