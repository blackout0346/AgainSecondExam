using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgainSecondExam.Module
{
    public class Materials
    {
        [Key]
        public int Id {  get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public int TypeMaterialId {  get; set; }
        [Required]
        public MaterialType MaterialType { get; set; }
        [Required]
        public decimal priceone {  get; set; }
        [Required]
        public decimal count {  get; set; }

        [Required]
        public decimal mincount { get; set; }

        [Required]

        public decimal countinbox { get; set; }
        [Required]

        public string unitofmeasurement { get; set; }

        public List<MaterialSuppliers> MaterialSuppliers  { get; set; }



    }
}
