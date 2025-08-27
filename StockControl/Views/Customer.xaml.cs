using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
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
    /// Interaction logic for Customer.xaml
    /// </summary>
    public partial class Customer : Window
    {
        private AppDbContext _context;
        private MyCustomer? _selectedCustomer;

        private MyCustomer mycustomers;


        public Customer()
        {
            InitializeComponent();
           mycustomers = new MyCustomer();
            _context = new AppDbContext();
            LoadData();
        }
        private void LoadData()
        {
            // MembersDataGrid.ItemsSource = _context.Members.ToList();

            CustomerDataGrid.ItemsSource = _context.Customers.OrderBy(item => item.CustomerId).ToList();

        }
         



        private void close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

         

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var newCustomer = new MyCustomer()
            {
                CustomerName = CustomerName.Text.Trim().ToUpper(),
                Contact = CustomerContact.Text.Trim().ToUpper(),
                Address = CustomerAddress.Text.Trim().ToUpper(),
            };

            if (string.IsNullOrWhiteSpace(newCustomer.CustomerName) || newCustomer.CustomerName.Length < 0)
            {
                MessageBox.Show("Customer Name must be at least 3 characters long.", "Invalid Entry", MessageBoxButton.OK);
                return;
            }
            if (string.IsNullOrWhiteSpace(newCustomer.Contact) || newCustomer.Contact.Length < 0)
            {
                MessageBox.Show("Customer Contact must not be Empty.", "Invalid Entry", MessageBoxButton.OK);
                return;
            }

            if (string.IsNullOrWhiteSpace(newCustomer.Address) || newCustomer.Address.Length < 0)
            {
                MessageBox.Show("Customer Address  must not be Empty", "Invalid Entry", MessageBoxButton.OK);
                return;
            }

            var record = _context.Customers.FirstOrDefault(p => p.CustomerName == CustomerName.Text.ToUpper());




            if (record == null)
            {
                _context.Customers.Add(newCustomer);
                _context.SaveChanges();
                LoadData();
                MessageBox.Show($"{newCustomer.CustomerName} Successfully Added to Customer list", "Save", MessageBoxButton.OK);
                CustomerName.Text = string.Empty;
                CustomerContact.Text = string.Empty;
                CustomerAddress.Text = string.Empty;
                return;
            }
            else
            {
                MessageBox.Show("Product already exists.", "Duplicate Entry", MessageBoxButton.OK);
                return;
            }


        }

        private void CustomerDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CustomerDataGrid.SelectedItem is MyCustomer myCustomer)
            {
                _selectedCustomer = myCustomer;

                CustomerName.Text = _selectedCustomer.CustomerName;
                CustomerContact.Text = _selectedCustomer.Contact;
                CustomerAddress.Text= _selectedCustomer.Address;

            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
    

