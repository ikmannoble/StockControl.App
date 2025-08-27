using Microsoft.EntityFrameworkCore;
using StockControl.Data;
using StockControl.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection.Metadata;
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
    public partial class Receive : Window
    {

        private AppDbContext context;
        int myproductid;
        public Receive()
        {
            InitializeComponent();
            context = new AppDbContext();
            LoadComboBoxData();
        }
        private void LoadComboBoxData()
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


            using (var context = new AppDbContext())
            {
                var suppliername = context.Suppliers.ToList();
                if (suppliername.Any())
                {
                    Suppliername.ItemsSource = suppliername;
                    Suppliername.DisplayMemberPath = "SupplierName"; // Property to show
                    Suppliername.SelectedValuePath = "SupplierId";   // Property to use as value
                }



            }
             
            
        }

        private void ProductName_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ProductName.SelectedValue is int selectedId)
            {
                
                myproductid= int.Parse(selectedId.ToString());

                //*********************
                using (var context = new AppDbContext())
                {

                    var productBalance = context.Products
                                             .Where(p => p.ProductId == myproductid)
                                             .Select(p => p.ProductQuantity)
                                             .FirstOrDefault();

                    if (productBalance != null)
                    {
                        Balancereceived.Text = productBalance.ToString();
                        

                    }
                    else
                    {
                        Balancereceived.Text = "Product not found";
                    }
                }

                //*********************
            }

        }

        private void SaveProduct_Click(object sender, RoutedEventArgs e)
        {
             
            DateOnly Pdate = DateOnly.Parse(DateReceived.Text);
             

            var newProduct = new MyReceivedstock()
            {
                Productname = ProductName.Text.ToUpper(),
                Suppliername = Suppliername.Text.ToUpper(),
                Quantityreceived = int.Parse(Quantity.Text),
                PrevBalancereceived = int.Parse(Balancereceived.Text),
                Balancereceived = int.Parse(Balancereceived.Text) + int.Parse(Quantity.Text),
                Date = Pdate


            };

            

            var record = context.MyReceivedstocks.FirstOrDefault(p => p.Productname == ProductName.Text.ToUpper() && p.ProductId == myproductid);

           if (record == null)
            {
                context.MyReceivedstocks.Add(newProduct);
                context.SaveChanges();

                //update stock
                

                using var db = new AppDbContext();
                var stock = db.Products.Find(myproductid);

                if (stock != null)
                {
                    stock.ProductQuantity = int.Parse(Balancereceived.Text) + int.Parse(Quantity.Text);
                     

                    db.SaveChanges();

                    var stocks = new StockCard()
                    {


                        Customername = "",
                        Suppliername = Suppliername.Text.ToUpper(),
                        Productname = ProductName.Text.ToUpper(),
                        WaybillNo = "",

                        LpoNo = "",

                        Quantityissued = 0,
                        Quantityreceived = int.Parse(Quantity.Text),
                        Balance = int.Parse(Balancereceived.Text) + int.Parse(Quantity.Text),

                        Date = Pdate
                    };
                    context.StockCards.Add(stocks);
                    context.SaveChanges();

                } 
               



                

            }
            else
            {
                MessageBox.Show("Product already exists.", "Duplicate Entry", MessageBoxButton.OK);
                return;
            }
        }
    }
}
