using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace app1.Models
{
    internal class products
    {
        public int Id { get; set; }
        [Column(TypeName ="varchar(50)")]
        public string ProductName { get; set; }
        public string ProductDescription { get; set; }
        public int price { get; set; }
        public int ?rate { get; set; }



    }
}
