using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgainSecondExam.Module
{
    public class OrgType
    {
        [Key]
        public int Id { get; set; }
        [Required]
        
        public string Name { get; set; }

        public List<Suppliers> Suppliers { get; set; }
    }
}
