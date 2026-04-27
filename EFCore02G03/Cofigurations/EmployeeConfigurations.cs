using EFCore02G03.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace EFCore02G03.Cofigurations
{
    internal class EmployeeConfigurations : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.HasKey(e => e.Id);
            //builder.ToTable
            //builder.Property(e => e.Address).HasColumnType("NVarchar()").HasMaxLength(100);
            builder.Property(e => e.Name).HasColumnType("NVarchar()").HasMaxLength(100);
            builder.Property(e => e.CreatedAt).HasDefaultValueSql("GetDate()");


            //Shadow Properties
            builder.Property<DateTime>("CreationDate").HasDefaultValueSql("GetDate()");
            builder.Property<DateTime>("ModifiedDate").HasDefaultValueSql("GetDate()");
            builder.Property<string>("ModifiedBy").IsRequired(false);

            //Owned Property
            builder.OwnsOne(e => e.HomeAddress, ad =>
            {
                ad.Property(a => a.Street).HasColumnName("HomeStreet");

            });


        }
    }
}
