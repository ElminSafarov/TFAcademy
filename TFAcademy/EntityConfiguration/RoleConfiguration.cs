using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TFAcademy.Entites;

namespace TFAcademy.EntityConfiguration
{
    public class RoleConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            builder.ToTable("Roles");
            builder.HasKey(r => r.Id);
            builder.Property(r => r.Name).IsRequired().HasMaxLength(50);


            builder.HasData(
                new Role { Id = 1, Name = "Admin", CreatedDate = new DateTime(2025, 9, 18) },
                new Role { Id = 2, Name = "Teacher", CreatedDate = new DateTime(2025, 9, 18) },
                new Role { Id = 3, Name = "Student", CreatedDate = new DateTime(2025, 9, 18) }
  );
        }
    }
}
