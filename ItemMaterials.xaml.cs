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
    /// Логика взаимодействия для ItemMaterials.xaml
    /// </summary>
    public partial class ItemMaterials : UserControl
    {
        public int Id {  get; set; }
        public ItemMaterials(int id, string type, string name, decimal mincount, decimal countstorage, decimal price, string unitofmaunt)
        {
            InitializeComponent();
            Id = id;
            TypeAndName.Text = $"{type} | {name}";
            this.mincount.Text = $" Минимальное количество: {mincount}";
            this.countinstorage.Text = $"Количество на складе: {countstorage}";
            priceed.Text = $"Цена: {price} p / Единица измерения: {unitofmaunt}";
            pricepartia.Text = $"Стоимость партии: {price * countstorage}";
        }
    }
}
