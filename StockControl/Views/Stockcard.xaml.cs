using StockControl.Data;
using StockControl.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using ClosedXML.Excel;
using System.Diagnostics;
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
    /// Interaction logic for Stockcard.xaml
    /// </summary>
    public partial class Stockcard : Window
    {
        private readonly AppDbContext _context;
         
         
        public Stockcard()
        {
            InitializeComponent();
            _context = new AppDbContext();
           
            LoadCombobox();
           
        }
         

         private void LoadCombobox()
        {
            using (var context = new AppDbContext())
            {
                var productname = context.Products.ToList();
                if (productname.Any())
                {
                    ProductName.ItemsSource = productname;
                    ProductName.DisplayMemberPath = "ProductName"; // Property to show
                    ProductName.SelectedValuePath = "ProductId";   // Property to use as value
                }
            }

        }

        private void ProductName_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ProductName.SelectedItem != null)
            {
                // Get the displayed text (ProductName)
                string selectedText = (ProductName.SelectedItem as dynamic).ProductName;

                // Or simply use:
                // string selectedText = ProductName.Text;

                // Get the value (ProductId) if needed
                var selectedValue = ProductName.SelectedValue;
                Myissued.ItemsSource = _context.StockCards.Where(item => item.Productname == selectedText).ToList();

               // MessageBox.Show($"You selected: {selectedText} (ID: {selectedValue})");
            }


             
        }
             
             
        

      

        private void Export_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using (var db = new AppDbContext())
                {
                    var data = db.StockCards.Where(item => item.Productname == ProductName.Text).ToList();

                    if (data.Count == 0)
                    {
                        MessageBox.Show("No records found in database!");
                        return;
                    }

                    // Create Excel workbook
                    using (var workbook = new XLWorkbook())
                    {
                        var worksheet = workbook.Worksheets.Add("Received Stock");

                        // Add header row
                        
                                     worksheet.Cell(1, 1).Value = "Customername";
                                     worksheet.Cell(1, 2).Value = "Suppliername";
                                     worksheet.Cell(1, 3).Value = "Productname";
                                     worksheet.Cell(1, 4).Value = "Quantityissued";
                                     worksheet.Cell(1, 5).Value = "Quantityreceived";
                                     worksheet.Cell(1, 6).Value = "Balance";
                                      

                        // Add data
                        int row = 2;
                        foreach (var item in data)
                        {
                            
                            worksheet.Cell(row, 1).Value = item.Customername;
                            worksheet.Cell(row, 2).Value = item.Suppliername;
                            worksheet.Cell(row, 3).Value = item.Productname;
                            worksheet.Cell(row, 4).Value = item.Quantityissued;
                            worksheet.Cell(row,5).Value =  item.Quantityreceived;
                            worksheet.Cell(row, 6).Value = item.Balance;
                            
                            row++;
                        }

                        // Format table
                        var rngTable = worksheet.RangeUsed();
                        rngTable.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                        rngTable.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                        worksheet.Columns().AdjustToContents();

                        // Save file
                        string filePath = System.IO.Path.Combine(
                            Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                            "ReceivedStock.xlsx");

                        workbook.SaveAs(filePath);

                        MessageBox.Show("Data exported successfully!");

                        // Open the Excel file
                        Process.Start(new ProcessStartInfo(filePath) { UseShellExecute = true });
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error exporting: " + ex.Message);
            }
        }
        private void OpenExcelFile(string filePath)
        {
            //try
            //{
            //    Process.Start(new ProcessStartInfo(filePath) { UseShellExecute = true });
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show($"Error opening Excel file: {ex.Message}");
            //}
        }
    }
}
