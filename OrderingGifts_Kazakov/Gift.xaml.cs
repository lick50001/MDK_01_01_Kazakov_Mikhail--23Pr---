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

namespace OrderingGifts_Kazakov
{
    /// <summary>
    /// Логика взаимодействия для Gift.xaml
    /// </summary>
    public partial class Gift : Window
    {
        public string name;
        public string mess;
        public string adress;
        public DateTime date;
        public string mail;

        public Gift()
        {
            InitializeComponent();
        }
        
        public Gift(string _name, string _mess, string _adress, DateTime _date, string _mail)
        {
            name = _name;
            mess = _mess;
            adress = _adress;
            date = _date;
            mail = _mail;
        }
    }
}
