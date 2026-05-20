using AgainSecondExam.Module;
using CsvHelper;
using CsvHelper.Configuration.Attributes;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
namespace AgainSecondExam
{
    class MaterialsParse
    {
        [Index(0)]
        public string Name { get; set; }
        [Index(1)]
        public string MaterialType { get; set; }
        [Index(2)]
        public decimal priceone { get; set; }
        [Index(3)]
        public decimal count { get; set; }
        [Index(4)]
        public decimal mincount { get; set; }

        [Index(5)]

        public decimal countinbox { get; set; }
        [Index(6)]

        public string unitofmeasurement { get; set; }




    }
    class MaterialSuppliersParse
    {
        [Index(0)]
      
        public string Materials { get; set; }
        [Index(1)]
        public string Suppliers { get; set; }

    
    }
    class MaterialTypeParse
    {

        [Index(0)]
        public string Name { get; set; }
        [Index(1)]
        public decimal procent { get; set; }

    }
    class OrgTypeParse
    {

        [Index(1)]
        public string Name { get; set; }

    }
    class SuppliersParse
    {
        [Index(0)]
        public string Name { get; set; }
        [Index(1)]
        public string TypeOrg { get; set; }
        [Index(2)]
        public string INN { get; set; }
        [Index(3)]
        public string Rate { get; set; }
        [Index(4)]
        public DateTime datework { get; set; }

    }
    class ProductTypeParse
    {

        [Index(0)]
        public string Name { get; set; }
        [Index(1)]
        public decimal procent { get; set; }
    }
    class Parse
    {
        AppDbContext db;
        public Parse(AppDbContext context)
        {
            db = context;

        }
        public void AddOrgType()
        {
            using (var reader = new StreamReader("Suppliers_import - Suppliers_import.csv"))
            {
                using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
                {
                    var data = csv.GetRecords<OrgTypeParse>();
                    var unig = data.Select(p => p.Name).Distinct();
                    foreach (var item in unig)
                    {
                        var execute = db.OrgType.FirstOrDefault(p => p.Name == item);
                        if (execute == null)
                        {
                            var orgtype = new OrgType() { Name = item };


                            db.OrgType.AddRange(orgtype);
                        }
                 


                    }
                    db.SaveChanges();

                }
            }
        }
        public void AddMaterialType()
        {
            using (var reader = new StreamReader("Material_type_import - Material_type_import.csv"))
            {
                using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
                {
                    var data = csv.GetRecords<MaterialTypeParse>();
                    foreach (var item in data)
                    {
                        var materialType = new MaterialType() { Name = item.Name, procent = item.procent };
                        db.AddRange(materialType);
                    }
                    db.SaveChanges();

                }
            }
        }
        public void AddProductType()
        {
            using (var reader = new StreamReader("Product_type_import - Product_type_import.csv"))
            {
                using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
                {
                    var data = csv.GetRecords<ProductTypeParse>();
                    foreach (var item in data)
                    {
                        var productType = new ProductType() { Name = item.Name, procent = item.procent };
                        db.AddRange(productType);
                    }
                    db.SaveChanges();

                }
            }
        }
        public void AddMaterial()
        {
            using (var reader = new StreamReader("Materials_import - Materials_import.csv"))
            {
                using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
                {
                    var data = csv.GetRecords<MaterialsParse>();
                    foreach (var item in data)
                    {
                        var materialtype = db.MaterialType.FirstOrDefault(p => p.Name == item.MaterialType);
                        if (materialtype != null)
                        {
                            var execute = db.Materials.FirstOrDefault(p => p.MaterialType.Id == materialtype.Id);
                            if (execute == null)
                            {
                                var mat = new Materials() { MaterialType = materialtype, countinbox = item.countinbox, count = item.count, mincount = item.mincount, Name = item.Name, priceone = item.priceone, unitofmeasurement = item.unitofmeasurement };
                                db.Materials.Add(mat);

                            }

                        }

                    }
                    db.SaveChanges();

                }
            }
        }
        public void AddSuppliers()
        {
            using (var reader = new StreamReader("Suppliers_import - Suppliers_import.csv"))
            {
                using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
                {
                    var data = csv.GetRecords<SuppliersParse>();
                    foreach (var item in data)
                    {
                        var OrgType = db.OrgType.FirstOrDefault(p => p.Name == item.TypeOrg);
                        if (OrgType != null)
                        {
                            var execute = db.Suppliers.FirstOrDefault(p => p.INN == item.INN);
                            if (execute == null)
                            {
                                var mat = new Suppliers() { INN = item.INN, TypeOrg = OrgType, Name = item.Name, Rate = item.Rate, datework = item.datework };
                                db.Suppliers.AddRange(mat);
                            }
                        }
                      
                    }
                    db.SaveChanges();

                }
            }
        }
        public void AddMaterialSuppliers()
        {
            try
            {


                using (var reader = new StreamReader("Material_suppliers_import - Material_suppliers_import.csv"))
                {
                    using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
                    {
                        var data = csv.GetRecords<MaterialSuppliersParse>();
                        foreach (var item in data)
                        {
                            var materialsf = db.Materials.FirstOrDefault(p => p.Name == item.Materials.Trim());
                            var sup = db.Suppliers.FirstOrDefault(p => p.Name == item.Suppliers.Trim());
       
                            if (sup != null && materialsf != null)
                            {
                                var execute = db.MaterialSuppliers.FirstOrDefault(p => p.SupplierId == sup.Id && p.MaterialId == materialsf.Id);
                                if (execute != null)
                                {
                                    continue;

                                }
                                var mat = new MaterialSuppliers() { SupplierId = sup.Id, MaterialId = materialsf.Id };
                                db.MaterialSuppliers.Add(mat);
                            }

                        }
                        db.SaveChanges();

                    }
                }
            }catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
     
    }
}
