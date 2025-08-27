using Microsoft.EntityFrameworkCore;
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
    /// Interaction logic for ProductCat.xaml
    /// </summary>
    public partial class ProductCat : Window
    {
        private AppDbContext _context;
        

        private Category mycategory;
        public ProductCat()
        {
            InitializeComponent();
            mycategory = new Category();
            _context = new AppDbContext();
            LoadData();
            
        }
        
        private void LoadData()
        {
            // MembersDataGrid.ItemsSource = _context.Members.ToList();

            CategoryDataGrid.ItemsSource = _context.Categories.OrderBy(item => item.Id).ToList();

        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var newcategory = new Category()
            {
                Name = CategoryName.Text.Trim().ToUpper(),
                 
            };

            if (string.IsNullOrWhiteSpace(newcategory.Name) || newcategory.Name.Length < 0)
            {
                MessageBox.Show("Category Name must be at least 3 characters long.", "Invalid Entry", MessageBoxButton.OK);
                return;
            }
             

            var record = _context.Categories.FirstOrDefault(p => p.Name== CategoryName.Text.ToUpper());




            if (record == null)
            {
                _context.Categories.Add(newcategory);
                _context.SaveChanges();
                LoadData();
            }
            else
            {
                MessageBox.Show("Product already exists.", "Duplicate Entry", MessageBoxButton.OK);
                return;
            }


        }

        private void CustomerDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}

