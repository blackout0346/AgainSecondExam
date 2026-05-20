using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgainSecondExam.Module
{
    public class Suppliers
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public int TypeOrgId {  get; set; }
        [Required]
        public OrgType TypeOrg { get; set; }
        [Required]
        public string INN { get; set; }
        [Required]
        public string Rate {  get; set; }
        [Required]
        public DateTime datework {  get; set; }

        public List<MaterialSuppliers> MaterialSuppliers { get; set; }
    }
}
