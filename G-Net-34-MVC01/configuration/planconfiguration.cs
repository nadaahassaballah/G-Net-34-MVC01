using G_Net_34_MVC01.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace G_Net_34_MVC01.configuration
{
    public class planconfiguration:IEntityTypeConfiguration<Plan>
    {

        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.Property(x => x.name).HasColumnType("varchar")
                            .HasMaxLength(50);
            builder.Property(x => x.description).HasMaxLength(200);
            builder.Property(x => x.price).HasPrecision(10, 2);
            builder.Property(x => x.createdat).HasDefaultValueSql("getdate()");
            builder.ToTable(tb =>
            {
                tb.HasCheckConstraint("planDurationCheck","DurationInDays between 1 and 365");
            });
        }
    }
}
