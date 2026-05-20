using AgainSecondExam.Module;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Shapes;

namespace AgainSecondExam
{
    /// <summary>
    /// Логика взаимодействия для addingMaterial.xaml
    /// </summary>
    public partial class addingMaterial : Window
    {
        AppDbContext db;
        Materials Material;
        MainWindow MainWindow;
        public string NameWindow { get; set; } 
        bool ischeck = false;
        public addingMaterial(MainWindow mainWindow, Materials? materials)
        {
            Material = materials;
            MainWindow = mainWindow;
     
            db = new AppDbContext();
            InitializeComponent();
            if (materials == null)
            {

                ischeck = false;
                NameWindow = "Добавления материалов";
                addingoredit.Text = "Добавления материалов";
            }
            else
            {

                NameWindow = "Редактированмя материалов";
                ischeck = true;
                addingoredit.Text = "Редактированмя материалов";
                PriceOne.Text = materials.priceone.ToString();
                Countsinbox.Text = materials.countinbox.ToString();
                CountsinStorage.Text = materials.count.ToString();
                NameMaterial.Text = materials.Name;
                EdMin.Text = materials.unitofmeasurement;
                TypeMaterial.Text = materials.MaterialType.Name;
                MinCounts.Text = materials.mincount.ToString();

            }
        }
        void Add()
        {
            try
            {


                Material = new Materials();

                var type = new MaterialType() { Name = TypeMaterial.Text };
                var materialadd = new Materials()
                {
                    countinbox = decimal.Parse(Countsinbox.Text),
                    count = decimal.Parse(CountsinStorage.Text),
                    mincount = decimal.Parse(MinCounts.Text),
                    Name = NameMaterial.Text,
                    MaterialType = type,
                    priceone = decimal.Parse(PriceOne.Text),
                    unitofmeasurement = EdMin.Text
                };
                db.Materials.Add(materialadd);

                db.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        void edit()
        {
            try
            {

                var data = db.Materials.FirstOrDefault(p => p.Id == Material.Id);
                if (data != null)
                {
                    data.priceone = decimal.Parse(PriceOne.Text);
                    data.unitofmeasurement = EdMin.Text;
                    data.countinbox = decimal.Parse(Countsinbox.Text);
                    data.Name = NameMaterial.Text;
                    data.mincount = decimal.Parse(MinCounts.Text);
                    data.count = decimal.Parse(CountsinStorage.Text);

                }
                var type = db.MaterialType.FirstOrDefault(p => p.Name == TypeMaterial.Text);
                if (type == null)
                {
                    type = new MaterialType()
                    {
                        Name = TypeMaterial.Text,
                    };
                    db.MaterialType.Add(type);
                }
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(NameMaterial.Text) ||
                !string.IsNullOrWhiteSpace(EdMin.Text) ||
                !string.IsNullOrWhiteSpace(CountsinStorage.Text) ||
                !string.IsNullOrWhiteSpace(MinCounts.Text) ||
                !string.IsNullOrWhiteSpace(Countsinbox.Text) ||
                !string.IsNullOrWhiteSpace(PriceOne.Text) ||
                !string.IsNullOrWhiteSpace(TypeMaterial.Text))
            {

                if (!ischeck)
                {

                    Add();

                    MessageBox.Show("Успешно Добавлено!");
                    TypeMaterial.Text = "";
                    PriceOne.Text = "";
                    Countsinbox.Text = "";
                    MinCounts.Text = "";
                    CountsinStorage.Text = "";
                    EdMin.Text = "";
                    NameMaterial.Text = "";
                }
                else
                {


                    edit();

                    MessageBox.Show("Успешно редактировано!");
                    TypeMaterial.Text = "";
                    PriceOne.Text = "";
                    Countsinbox.Text = "";
                    MinCounts.Text = "";
                    CountsinStorage.Text = "";
                    EdMin.Text = "";
                    NameMaterial.Text = "";
                }
                MainWindow.selected();
            }
            else
            {
                MessageBox.Show("Заполните поля!");
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            this.Close();
        }


        private void PriceOne_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
          
        }
    }
}
