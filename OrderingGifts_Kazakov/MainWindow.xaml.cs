using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using MySql.Data.MySqlClient;

namespace OrderingGifts_Kazakov
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private string dbPath = "acces.accdb";
        private string connString;

        public MainWindow()
        {
            InitializeComponent();
            connString = $@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={dbPath};Persist Security Info=False;";

            LoadGiftsData();
        }

        private void LoadGiftsData()
        {
            using (var conn = new OleDbConnection(connString))
            {
                conn.Open();
                string query = "SELECT * FROM Gift";
                var adapter = new OleDbDataAdapter(query, conn);
                var dataTable = new DataTable();
                adapter.Fill(dataTable);

                giftsDataGrid.ItemsSource = dataTable.DefaultView;
            }
        }
        private void AddButton_Click(object sender, RoutedEventArgs e)
        {

        }
        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (giftsDataGrid.SelectedItem is DataRowView selectedRow)
            {
                string name = selectedRow["ФИО"].ToString();
                string mess = selectedRow["Сообщение"].ToString();
                string adress = selectedRow["Адрес"].ToString();
                DateTime date = Convert.ToDateTime(selectedRow["Дата отправления"]);
                string mail = selectedRow["ЭлПочта"].ToString();
            }
            else
            {
                MessageBox.Show("Выберите строку.");
            }
            
        }
        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
