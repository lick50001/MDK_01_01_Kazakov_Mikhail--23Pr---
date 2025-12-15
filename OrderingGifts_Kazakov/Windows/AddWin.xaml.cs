using System;
using System.Collections.Generic;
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
using System.Windows.Shapes;

namespace OrderingGifts_Kazakov.Windows
{
    /// <summary>
    /// Логика взаимодействия для AddWin.xaml
    /// </summary>
    public partial class AddWin : Window
    {
        public int id;
        public string name;
        public string mess;
        public string adress;
        public DateTime date;
        public string mail;

        public string connString = $@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=acces.accdb;Persist Security Info=False;";

        public AddWin(int _id, string _name, string _mess, string _adress, DateTime _date, string _mail)
        {
            InitializeComponent();

            id = _id;
            name = _name;
            mess = _mess;
            adress = _adress;
            date = _date;
            mail = _mail;

            txtFio.Text = name;
            txtMessage.Text = mess;
            txtAdress.Text = adress;
            dtpDate.SelectedDate = date;
            txtEmail.Text = mail;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string newName = txtFio.Text;
            string newMess = txtMessage.Text;
            string newAdress = txtAdress.Text;
            DateTime newDate = dtpDate.SelectedDate ?? DateTime.Now;
            string newMail = txtEmail.Text;

            using (var Ole = new OleDbConnection(connString))
            {
                Ole.Open();

                string query = @"
                    INSERT INTO [Gift] ([ФИО], [Сообщение], [Адрес], [Дата отправки], [ЭлПочта])
                        VALUES (?, ?, ?, ?, ?)";

                using (var cmd = new OleDbCommand(query, Ole))
                {
                    cmd.Parameters.AddWithValue("@p1", newName);
                    cmd.Parameters.AddWithValue("@p2", newMess);
                    cmd.Parameters.AddWithValue("@p3", newAdress);
                    cmd.Parameters.AddWithValue("@p4", newDate);
                    cmd.Parameters.AddWithValue("@p5", newMail);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    this.DialogResult = true;

                    if (rowsAffected > 0)
                    {
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Не удалось обновить запись. Возможно, запись не найдена.");
                    }
                }

            }
            this.Close();
        }
    }
}
