using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgainSecondExam.Module
{
    public class MaterialSuppliers
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public int MaterialId { get; set; }
        [Required]
        public int SupplierId { get; set; }
     
        public Suppliers Suppliers { get; set; }
        public Materials Materials { get; set; }
    }
}
