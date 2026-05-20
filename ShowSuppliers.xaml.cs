using AgainSecondExam.Module;
using Microsoft.EntityFrameworkCore;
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

namespace AgainSecondExam
{
    /// <summary>
    /// Логика взаимодействия для ShowSuppliers.xaml
    /// </summary>
    public partial class ShowSuppliers : Window
    {
        AppDbContext db;
        public ShowSuppliers()
        {
            db= new AppDbContext();
            InitializeComponent();
            //db.Database.EnsureDeleted();
            db.Database.EnsureCreated();
            ALLload();
        }
        public async Task ALLload()
        {
            if (!db.Suppliers.Any() || !db.MaterialSuppliers.Any() || !db.Materials.Any() || !db.OrgType.Any() || !db.ProductType.Any() || !db.MaterialType.Any())
            {
                await loading();
            }
            await selected();
        }
        public async Task selected()
        {
            displayMaterial.Items.Clear();
            db = new AppDbContext();
            var data = db.Suppliers.Include(p=> p.TypeOrg).AsQueryable();

            foreach (var item in data)
            {
                ItemSuppliers itemSuppliers = new ItemSuppliers(item.Id, item.Name, item.TypeOrg.Name, item.INN, item.Rate, item.datework.ToString() );
                displayMaterial.Items.Add(itemSuppliers);
            }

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
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
