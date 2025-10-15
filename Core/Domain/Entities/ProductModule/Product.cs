using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities.ProductModule
{
    public class Product: BaseEntity<int> // Inheriting from BaseEntity with int as the primary key type
    {
        public string Name { get; set; }=null!;
        public string Description { get; set; }=null!;
        public string PictureUrl { get; set; }=null!;
        public decimal Price { get; set; }

        // Foreign key for ProductType
        // Navigation property
        // 1-to-many relationship: One ProductType can have many Products
        public ProductType ProductType { get; set; }=null!;
        public int TypeId { get; set; }  // Foreign key property

        // Foreign key for ProductBrand
        // Navigation property
        // 1-to-many relationship: One ProductBrand can have many Products
        public ProductBrand ProductBrand { get; set; }=null!;
        public int BrandId { get; set; } // Foreign key property

    }
}
