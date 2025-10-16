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
    public class TeacherConfiguration : IEntityTypeConfiguration<Teacher>
    {
        public void Configure(EntityTypeBuilder<Teacher> builder)
        {
            builder.ToTable("Teachers");
            builder.HasKey(t => t.Id);
            builder.Property(t => t.Name).IsRequired().HasMaxLength(50);
            builder.Property(t => t.Surname).IsRequired().HasMaxLength(50);

            builder.HasMany(t => t.Groups)
                   .WithMany(c => c.Teachers)
                   .UsingEntity<Dictionary<string, object>>(
                       "TeacherGroup",
                       j => j.HasOne<Group>().WithMany().HasForeignKey("GroupId").OnDelete(DeleteBehavior.Restrict),
                       j => j.HasOne<Teacher>().WithMany().HasForeignKey("TeacherId").OnDelete(DeleteBehavior.Restrict),
                       j =>
                       {
                           j.HasKey("TeacherId", "GroupId");
                           j.ToTable("TeacherGroups");
                       });


            builder.HasMany(t => t.Students)
                   .WithMany(s => s.Teachers)
                   .UsingEntity<Dictionary<string, object>>(
                        "TeacherStudent",
                        j => j.HasOne<Student>().WithMany().HasForeignKey("StudentId").OnDelete(DeleteBehavior.Restrict),
                        j => j.HasOne<Teacher>().WithMany().HasForeignKey("TeacherId").OnDelete(DeleteBehavior.Restrict),
                        j =>
                        {
                            j.HasKey("TeacherId", "StudentId");
                            j.ToTable("TeacherStudents");
                        });


            builder.HasOne(t => t.User)
                   .WithOne(u => u.Teacher)
                   .HasForeignKey<Teacher>(t => t.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
