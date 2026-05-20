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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace AgainSecondExam
{
    /// <summary>
    /// Логика взаимодействия для ItemSuppliers.xaml
    /// </summary>
    public partial class ItemSuppliers : UserControl
    {
        public int Id;
        public ItemSuppliers(int id, string Sup, string Type, string Inn, string rate, string datework)
        {
            Id = id;
            InitializeComponent();
            Suppliers.Text = Sup;
            TypeOrg.Text = Type;
            INN.Text = Inn;
            Rate.Text = rate;
            DateWork.Text = datework;


        }
    }
}
