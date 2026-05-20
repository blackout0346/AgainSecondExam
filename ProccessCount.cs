using AgainSecondExam.Module;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Media3D;

namespace AgainSecondExam
{

    class ProccessCount
    {
        public ProccessCount(MaterialSuppliers materialSuppliers)
        {
            AppDbContext db = new AppDbContext();
            var query = db.MaterialSuppliers.Include(p => p.Materials).Include(p => p.Suppliers).Select(p => new
            {
                p.Materials.MaterialType.procent,
                p.Materials.count,

            });
            foreach (var item in query)
            {
                decimal result = item.count * item.procent;
                counts(result);
            }


            

        }
        public decimal counts(object query)
        {
            //Debug.WriteLine(query);
            return (decimal)query;

        }        



       
    }
}
