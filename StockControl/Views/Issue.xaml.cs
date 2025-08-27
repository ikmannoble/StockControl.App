using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;
using StockControl.Data;
using StockControl.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace StockControl.Views
{
    /// <summary>
    /// Interaction logic for Receive.xaml
    /// </summary>
    public partial class Issue : Window
    {
        private const long MAX_FILE_SIZE = 10 * 1024 * 1024; // 10MB limit
        private string selectedFilePath = string.Empty;

        private AppDbContext _context;
        int myproductid;
        public Issue()
        {
            InitializeComponent();
            _context = new AppDbContext();

            try
            {
                using var _context = new AppDbContext();
                _context.Database.EnsureCreated();
               // StatusText.Text = "Database initialized successfully.";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database initialization failed: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }

            LoadComboBoxData();
        }
        private void LoadComboBoxData()
        {
            using (var context = new AppDbContext())
            {
                var productname = context.Products.ToList();
                Productname.ItemsSource = productname;
                Productname.DisplayMemberPath = "ProductName"; // Property to show
                Productname.SelectedValuePath = "ProductId";   // Property to use as value


            }

            using (var context = new AppDbContext())
            {
                var customerrname = context.Customers.ToList();
                Customername.ItemsSource = customerrname;
                Customername.DisplayMemberPath = "CustomerName"; // Property to show
                Customername.SelectedValuePath = "CustomerId";   // Property to use as value
            }

        }

        private void ProductName_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (Productname.SelectedValue is int selectedId)
            {

                myproductid = int.Parse(selectedId.ToString());

                //*********************
                using (var context = new AppDbContext())
                {

                    var productName = context.Products
                                             .Where(p => p.ProductId == myproductid)
                                             .Select(p => p.ProductQuantity)
                                             .FirstOrDefault();

                    if (productName != null)
                    {
                        Balanceissued.Text = productName.ToString();

                    }
                    else
                    {
                        Balanceissued.Text = "Product not found";
                    }
                }

                //*********************
            }

        }

        private void save_Click(object sender, RoutedEventArgs e)
        {
            DateOnly Issueddate = DateOnly.Parse(tdissued.Text);
            var newIssue = new Myissuedstock()
            {
                Customername = Customername.Text.Trim().ToUpper(),
                Productname = Productname.Text.Trim().ToUpper(),
                GitNumber = GitNumber.Text.Trim().ToUpper(),
                WaybillNo = WaybillNo.Text.Trim(),
                Quantityissued = int.Parse(Quantityissued.Text.Trim()),
                Balanceissued = int.Parse(Balanceissued.Text.Trim()),
                Date = Issueddate
            };


            if (string.IsNullOrWhiteSpace(newIssue.Productname) || newIssue.Productname.Length < 0)
            {
                MessageBox.Show("Product Name must be at least 3 characters long.", "Invalid Entry", MessageBoxButton.OK);
                return;
            }
            if (string.IsNullOrWhiteSpace(newIssue.Customername) || newIssue.Customername.Length < 0)
            {
                MessageBox.Show("Customer Name must be at least 3 characters long.", "Invalid Entry", MessageBoxButton.OK);
                return;
            }
            if (string.IsNullOrWhiteSpace(newIssue.GitNumber) || newIssue.GitNumber.Length < 0)
            {
                MessageBox.Show("LPO NO. must be at least 3 characters long.", "Invalid Entry", MessageBoxButton.OK);
                return;
            }
            if (newIssue.Balanceissued < 0)
            {
                MessageBox.Show("Balance cannot be a negative value.", "Invalid Entry", MessageBoxButton.OK);
                return;
            }
            if (newIssue.Quantityissued < 0)
            {
                MessageBox.Show("Quantity issued cannot be negative.", "Invalid Entry", MessageBoxButton.OK);
                return;
            }
            


           



            var record = _context.Myissuedstocks.FirstOrDefault(p => p.Productname == Productname.Text.ToUpper() && p.ProductId == myproductid);

            if (record == null)
            {
                _context.Myissuedstocks.Add(newIssue);
                _context.SaveChanges();

                //update stock


                using var db = new AppDbContext();
                var stock = db.Products.Find(myproductid);

                if (stock != null)
                {
                    stock.ProductQuantity = int.Parse(Balanceissued.Text) - int.Parse(Quantityissued.Text);


                    db.SaveChanges();

                }

               
                var stocks = new StockCard()
                {


                    Customername = Customername.Text.Trim().ToUpper(),
                    Suppliername = "",
                    Productname = Productname.Text.Trim().ToUpper(),
                    LpoNo = GitNumber.Text.Trim().ToUpper(),
                    WaybillNo = WaybillNo.Text.Trim(),

                    Quantityissued = int.Parse(Quantityissued.Text.Trim()),
                    Quantityreceived = 0,
                    Balance = int.Parse(Balanceissued.Text) - int.Parse(Quantityissued.Text),

                    Date = Issueddate
                };
                _context.StockCards.Add(stocks);
                _context.SaveChanges();


                //***************


                save.IsEnabled = false;


            }
        }

        private void close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "PDF Files (*.pdf)|*.pdf|All Files (*.*)|*.*",
                Title = "Select a PDF File"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                selectedFilePath = openFileDialog.FileName;
                FilePathTextBox.Text = selectedFilePath;
                UpdateFileInfo();
            }

        }
        private void UpdateFileInfo()
        {
            if (!string.IsNullOrEmpty(selectedFilePath) && File.Exists(selectedFilePath))
            {
                var fileInfo = new FileInfo(selectedFilePath);
                FileNameText.Text = fileInfo.Name;
                FileSizeText.Text = FormatFileSize(fileInfo.Length);

                // Validate file size
                if (fileInfo.Length > MAX_FILE_SIZE)
                {
                    StatusText.Text = $"❌ File size exceeds the maximum limit of {FormatFileSize(MAX_FILE_SIZE)}";
                    StatusText.Foreground = System.Windows.Media.Brushes.Red;
                }
                else
                {
                    StatusText.Text = "✅ File is ready for upload";
                    StatusText.Foreground = System.Windows.Media.Brushes.Green;
                }
            }
        }

        private string FormatFileSize(long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB" };
            int order = 0;
            double len = bytes;
            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len /= 1024;
            }
            return $"{len:0.##} {sizes[order]}";
        }
        private async void UploadButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(selectedFilePath) || !File.Exists(selectedFilePath))
            {
                MessageBox.Show("Please select a valid PDF file first.", "Warning",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var fileInfo = new FileInfo(selectedFilePath);
            if (fileInfo.Length > MAX_FILE_SIZE)
            {
                MessageBox.Show($"File size exceeds the maximum limit of {FormatFileSize(MAX_FILE_SIZE)}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                // Show progress bar
                UploadProgressBar.Visibility = Visibility.Visible;
                UploadProgressBar.Value = 0;

                // Read file data
                StatusText.Text = "Reading file...";
                UploadProgressBar.Value = 25;

                byte[] fileData;
                using (var fileStream = new FileStream(selectedFilePath, FileMode.Open, FileAccess.Read))
                {
                    fileData = new byte[fileStream.Length];
                    await fileStream.ReadAsync(fileData, 0, (int)fileStream.Length);
                }

                UploadProgressBar.Value = 50;
                StatusText.Text = "Uploading to database...";

                // Create PDF file entity
                var pdfFile = new PdfFile
                {
                    FileName = fileInfo.Name,
                    SizeBytes = fileInfo.Length,
                    ContentType = "application/pdf",
                    Data = fileData,
                    WaybillNo= WaybillNo.Text.ToUpper(),    
                    UploadedAt = DateTime.UtcNow
                };

                // Save to database
                await SavePdfFileAsync(pdfFile);

                UploadProgressBar.Value = 100;
                StatusText.Text = "✅ File uploaded successfully!";
                StatusText.Foreground = System.Windows.Media.Brushes.Green;

                // Reset UI
                await Task.Delay(2000);
                ResetUI();
            }
            catch (Exception ex)
            {
                StatusText.Text = $"❌ Upload failed: {ex.Message}";
                StatusText.Foreground = System.Windows.Media.Brushes.Red;
                MessageBox.Show($"Upload failed: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                UploadProgressBar.Visibility = Visibility.Collapsed;
            }
        }
        private async Task SavePdfFileAsync(PdfFile pdfFile)
        {
            await using var context = new AppDbContext();
            await context.PdfFiles.AddAsync(pdfFile);
            await context.SaveChangesAsync();
        }

        private void ResetUI()
        {
            selectedFilePath = string.Empty;
            FilePathTextBox.Text = string.Empty;
            FileNameText.Text = string.Empty;
            FileSizeText.Text = string.Empty;
            WaybillNo.Text = string.Empty;  
            StatusText.Text = "Select a PDF file to upload (max 10MB)";
            StatusText.Foreground = System.Windows.Media.Brushes.Gray;
        }

        private void New_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
            var addnewissue = new Issue();

        }
    }
}
