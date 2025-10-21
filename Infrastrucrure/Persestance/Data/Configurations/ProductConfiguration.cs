using Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistance.Data.Configurations
{
    internal class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            #region Product
            builder.Property(e=>e.Price).HasColumnType("decimal(18,3)");
           

            #endregion
            #region ProductBrand
            builder.HasOne(e => e.ProductBrand).WithMany().HasForeignKey(e => e.BrandId);
            #endregion
            #region ProductType
            builder.HasOne(e => e.ProductType).WithMany().HasForeignKey(e => e.TypeId);
            #endregion
        }
    }
}
