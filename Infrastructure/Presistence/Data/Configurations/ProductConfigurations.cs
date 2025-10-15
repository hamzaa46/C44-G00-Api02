namespace Presistence.Data.Configurations
{
    public class ProductConfigurations : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.HasOne(p => p.ProductType)
                   .WithMany() // Assuming ProductType does not have a navigation property for Products
                   .HasForeignKey(p => p.TypeId)
                   .OnDelete(DeleteBehavior.Restrict); // Prevent cascading deletes

            builder.HasOne(p => p.ProductBrand)
                   .WithMany() // Assuming ProductBrand does not have a navigation property for Products
                   .HasForeignKey(p => p.BrandId)
                   .OnDelete(DeleteBehavior.Restrict); // Prevent cascading deletes

            builder.Property(p =>p.Price)
                   .HasColumnType("decimal(15,2)"); // Define precision and scale for Price
        }
    }
}
