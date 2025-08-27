using StockControl.Data;
using StockControl.Models;
using System;
using System.Collections.Generic;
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
    /// Interaction logic for Stock.xaml
    /// </summary>
    public partial class Stock : Window
    {
        private AppDbContext _context;
        private MyProduct? _selectedProduct;

        private MyProduct products;
        public Stock()
        {
            InitializeComponent();
            InitializeComponent();
            products = new MyProduct();
            _context = new AppDbContext();
            LoadData();
            LoadComboBoxData();
        }
        private void LoadData()
        {
            // MembersDataGrid.ItemsSource = _context.Members.ToList();

            ProductdataGrid.ItemsSource = _context.Products.OrderBy(item => item.ProductId).ToList();

        }

        private void LoadComboBoxData()
        {
            using (var context = new AppDbContext())
            {
                var productC = context.Categories.ToList();
                if (productC.Any())
                {
                    Category.ItemsSource = productC;
                    Category.DisplayMemberPath = "Name"; // Property to show
                    Category.SelectedValuePath = "Id";   // Property to use as value
                }



            }
        }
        private void saveproduct_Click(object sender, RoutedEventArgs e)
        {
            var newProduct = new MyProduct()
            {
                ProductName = ProductName.Text.Trim().ToUpper(),
                ProductDescription = ProductDescription.Text.Trim().ToUpper(),
                ProductQuantity = int.Parse(ProductQuantity.Text.Trim()),
                ProductCategory = Category.Text.Trim().ToUpper(),
            };

            if (string.IsNullOrWhiteSpace(newProduct.ProductName) || newProduct.ProductName.Length < 0)
            {
                MessageBox.Show("Product Name must be at least 3 characters long.", "Invalid Entry", MessageBoxButton.OK);
                return;
            }
            if (string.IsNullOrWhiteSpace(newProduct.ProductDescription) || newProduct.ProductDescription.Length < 0)
            {
                MessageBox.Show("Product Description must be at least 3 characters long.", "Invalid Entry", MessageBoxButton.OK);
                return;
            }
            if (string.IsNullOrWhiteSpace(newProduct.ProductCategory))
            {
                MessageBox.Show("Product Category must not be Empty.", "Invalid Entry", MessageBoxButton.OK);
                return;
            }

            if (newProduct.ProductQuantity < 0)
            {
                MessageBox.Show("Product Quantity cannot be negative.", "Invalid Entry", MessageBoxButton.OK);
                return;
            }

            var record = _context.Products.FirstOrDefault(p => p.ProductName == ProductName.Text.ToUpper());




            if (record == null)
            {
                _context.Products.Add(newProduct);
                _context.SaveChanges();
                LoadData();
                MessageBox.Show($"{newProduct.ProductName} Successfully Added to Inventory list", "Save", MessageBoxButton.OK);
                ProductName.Text = string.Empty;
                 ProductDescription.Text= string.Empty;
                ProductQuantity.Text = "0";
                return;
            }
            else
            {
                MessageBox.Show("Product already exists.", "Duplicate Entry", MessageBoxButton.OK);
                return;
            }
        }

        private void closeme_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void ProductdataGrid_SelectedCellsChanged(object sender, SelectedCellsChangedEventArgs e)
        {
            if (ProductdataGrid.SelectedItem is MyProduct myProduct)
            {
                _selectedProduct = myProduct;

                ProductName.Text = _selectedProduct.ProductName;
                ProductDescription.Text = _selectedProduct.ProductDescription;
                ProductQuantity.Text = _selectedProduct.ProductQuantity.ToString(); // Assuming ProductQuantity is an integer   

            }
        }

        
    }

    
}
