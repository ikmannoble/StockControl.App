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
    /// Interaction logic for Supplier.xaml
    /// </summary>
    public partial class Supplier : Window
    {
        private AppDbContext _context;
        private MyProductSupplier? _selectedsupplier;

        private MyProductSupplier mysuppliers;
        public Supplier()
        {
            InitializeComponent();
            mysuppliers = new MyProductSupplier();
            _context = new AppDbContext();
            LoadData();
        }
        private void LoadData()
        {
            // MembersDataGrid.ItemsSource = _context.Members.ToList();

            SupplierDataGrid.ItemsSource = _context.Suppliers.OrderBy(item => item.SupplierId).ToList();

        }

        private void close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var newSupplier = new MyProductSupplier()
            {
                SupplierName = SupplierName.Text.Trim().ToUpper(),
                Contact = SupplierContact.Text.Trim().ToUpper(),
                SupplierEmail= SupplierEmail.Text.Trim().ToUpper(), 
            };

            if (string.IsNullOrWhiteSpace(newSupplier.SupplierName) || newSupplier.SupplierName.Length < 0)
            {
                MessageBox.Show("Supplier Name must be at least 3 characters long.", "Invalid Entry", MessageBoxButton.OK);
                return;
            }
            if (string.IsNullOrWhiteSpace(newSupplier.Contact) || newSupplier.Contact.Length < 0)
            {
                MessageBox.Show("Supplier Contact must be a phone number or  address.", "Invalid Entry", MessageBoxButton.OK);
                return;
            }
            if (string.IsNullOrWhiteSpace(newSupplier.SupplierEmail) || newSupplier.SupplierEmail.Length < 0)
            {
                MessageBox.Show("Supplier Emailt must not be Empty.", "Invalid Entry", MessageBoxButton.OK);
                return;
            }

            var record = _context.  Suppliers.FirstOrDefault(p => p.SupplierName == SupplierName.Text.ToUpper());




            if (record == null)
            {
                _context.Suppliers.Add(newSupplier);
                _context.SaveChanges();
                LoadData();
                MessageBox.Show($"{newSupplier.SupplierName} Successfully Added to Supplier list", "Save", MessageBoxButton.OK);
                SupplierName.Text = string.Empty;
                  SupplierContact.Text= string.Empty;
                return;
            }
            else
            {
                MessageBox.Show("Supplier already exists.", "Duplicate Entry", MessageBoxButton.OK);
                return;
            }


        }

        private void SupplierDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (SupplierDataGrid.SelectedItem is MyProductSupplier mySupplier)
            {
                _selectedsupplier = mySupplier;

                SupplierName.Text = _selectedsupplier.SupplierName;
                SupplierContact.Text = _selectedsupplier.Contact;

                SupplierEmail.Text = _selectedsupplier.SupplierEmail;
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }

}
