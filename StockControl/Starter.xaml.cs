using StockControl.Views;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace StockControl
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class Starter : Window
    {
        public Starter()
        {
            InitializeComponent();
        }

        

        private void Receive_Click(object sender, RoutedEventArgs e)
        {
            var addnewstock = new Receive();
            addnewstock.Show();
        }

        private void Issue_Click(object sender, RoutedEventArgs e)
        {
            var addnewissue = new Issue();
            addnewissue.Show();
        }

        private void rcp_Click(object sender, RoutedEventArgs e)
        {
            var addnewstock = new Receive();
            addnewstock.Show();
        }

        private void addcustomer_Click(object sender, RoutedEventArgs e)
        {
            var addnewcustomer = new Customer();
            addnewcustomer.Show();
        }

        private void addsupplier_Click(object sender, RoutedEventArgs e)
        {
            var addnewsupplier = new Supplier();
            addnewsupplier.Show();
        }

        private void Product_Click(object sender, RoutedEventArgs e)
        {
            var addnewStock = new Stock();
            addnewStock.Show();
        }

        private void StockCard_Click(object sender, RoutedEventArgs e)
        {
            var Stockcard = new Stockcard();
            Stockcard.Show();   
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            System.Windows.Application.Current.Shutdown();
        }
    }
}