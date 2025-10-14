using IFSPStore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IFSPStore.Repository.Mapping
{
    public class SaleMap : IEntityTypeConfiguration<Sale>
    {
        public void Configure(EntityTypeBuilder<Sale> builder)
        {
            builder.ToTable("Sale");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Data);
            builder.Property(x => x.TotalPrice);
            builder.HasOne(x => x.Customer);
            builder.HasMany(x => x.SaleItems).WithOne(x => x.Sale).OnDelete(DeleteBehavior.Cascade);
        }
    }

    public class SaleItemMap : IEntityTypeConfiguration<SaleItem>
    {
        public void Configure(EntityTypeBuilder<SaleItem> builder)
        {
            builder.ToTable("SaleItem");
            builder.HasKey(x => x.Id);

            builder.Property(x => x.Quantity);
            builder.Property(x => x.UnitPrice);
            builder.Property(x => x.TotalPrice);
            builder.HasOne(x => x.Product);
            builder.HasOne(x => x.Sale).WithMany(x => x.SaleItems).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
