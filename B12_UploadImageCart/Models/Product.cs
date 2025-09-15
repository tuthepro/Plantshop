using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace B12_UploadImageCart.Models
{
    public class Product
    {
        [Key]
        public int ProId { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        [DisplayFormat(DataFormatString="{0:N0}")]
        public decimal Price { get; set; }
        public string Image { get; set; }

        public string Category { get; set; }
    }
}