using OrderingGifts_Kazakov.Windows;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Linq;
using System.Security.Cryptography;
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
using System.Xml.Linq;

namespace OrderingGifts_Kazakov
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private string connString = $@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=acces.accdb;Persist Security Info=False;";

        public MainWindow()
        {
            InitializeComponent();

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
            AddWin addWin = new AddWin(Convert.ToInt32(null), "", "","", DateTime.Now, "");

            if (addWin.ShowDialog() == true)
            {
                LoadGiftsData();
            }
        }
        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (giftsDataGrid.SelectedItem is DataRowView selectedRow)
            {
                int id = Convert.ToInt32(selectedRow["Код"]);
                string name = selectedRow["ФИО"].ToString();
                string mess = selectedRow["Сообщение"].ToString();
                string adress = selectedRow["Адрес"].ToString();
                DateTime date = Convert.ToDateTime(selectedRow["Дата отправки"]);
                string mail = selectedRow["ЭлПочта"].ToString();
                Gift gift = new Gift(id, name, mess, adress, date, mail);


                if (gift.ShowDialog() == true)
                {
                    LoadGiftsData();
                }
                
            }
            else
            {
                MessageBox.Show("Выберите строку.");
            }
            
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (giftsDataGrid.SelectedItem is DataRowView selectedRow)
            {
                int id = Convert.ToInt32(selectedRow["Код"]);

                using (var ole = new OleDbConnection(connString))
                {
                    ole.Open();

                    string query = "Delete From [Gift] where [Код] =?";

                    using (var cmd = new OleDbCommand(query, ole))
                    {
                        cmd.Parameters.AddWithValue("@p1", id);

                        int rowws = cmd.ExecuteNonQuery();
                        if (rowws > 0) { }
                        else
                        {
                            MessageBox.Show("Запись не найдена или уже удалена.", "Ошибка",
                                            MessageBoxButton.OK, MessageBoxImage.Warning);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите запись для удаления.", "Удаление",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            LoadGiftsData();
        }

        private void giftsDataGrid_RowEditEnding(object sender, DataGridRowEditEndingEventArgs e)
        {

        }
    }
}
