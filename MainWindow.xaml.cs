using AgainSecondExam.Module;
using Microsoft.EntityFrameworkCore;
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
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        AppDbContext db;
        public MainWindow()
        {
            InitializeComponent();
            db =new AppDbContext();
            MaterialSuppliers materialSuppliers = new MaterialSuppliers();
            //var rr = new ProccessCount(materialSuppliers);
           

            //db.Database.Migrate();
            //db.Database.EnsureDeleted();
            db.Database.EnsureCreated();
      
            ALLload();
        }
        public async Task ALLload()
        {
            if(!db.Suppliers.Any() || !db.MaterialSuppliers.Any() || !db.Materials.Any() || !db.OrgType.Any() || !db.ProductType.Any() || !db.MaterialType.Any())
            {
                await loading();
            }
            selected();
        }
        public async Task loading()
        {
           
            Parse parse = new Parse(db);
            parse.AddMaterialType();
            parse.AddProductType();
            parse.AddOrgType();
            parse.AddMaterial();
            parse.AddSuppliers();
            parse.AddMaterialSuppliers();

        }
        public async Task selected()
        {
            db= new AppDbContext();
            displayMaterial.Items.Clear();
            var data = await db.Materials.Include(P=>P.MaterialType).AsQueryable().ToListAsync();
            foreach (var material in data)
            {
                ItemMaterials itemMaterials = new ItemMaterials(material.Id, material.MaterialType.Name, material.Name, material.mincount, material.count, material.priceone, material.unitofmeasurement);
                displayMaterial.Items.Add(itemMaterials);
            }
       
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            addingMaterial addingMaterial = new addingMaterial(this,null);
            addingMaterial.ShowDialog();
        }

        private async void displayMaterial_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var selectingitem = displayMaterial.SelectedItem as ItemMaterials;
            if (selectingitem == null) 
            {
                MessageBox.Show("Не выбран материал");
                return;
            }
            var material = db.Materials.FirstOrDefault(p => p.Id == selectingitem.Id);
            addingMaterial addingMaterial = new addingMaterial(this,material);
            addingMaterial.ShowDialog();
     
        }

        private async void Button_Click_1(object sender, RoutedEventArgs e)
        {
          await selected();
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            ShowSuppliers showSuppliers = new ShowSuppliers();
            showSuppliers.Show();
        }
    }
}