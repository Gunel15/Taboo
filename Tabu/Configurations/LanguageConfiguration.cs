using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Reflection.Emit;
using Tabu.Entities;

namespace Tabu.Configurations
{
    public class LanguageConfiguration : IEntityTypeConfiguration<Language>
    {
        public void Configure(EntityTypeBuilder<Language> builder)
        {

            builder.HasKey(x => x.Code);
            builder.Property(x => x.Code).IsRequired().HasMaxLength(2);
            builder.HasIndex(x => x.Name).IsUnique();
            builder.Property(x => x.Name).IsRequired().HasMaxLength(64);
            builder.Property(x => x.Icon).IsRequired().HasMaxLength(500);
            builder.HasData(new Language
            {
                Code = "az",
                Icon = "https://www.google.com/url?sa=i&url=https%3A%2F%2Fts.wikipedia.org%2Fwiki%2FFile%3AFlag_of_Azerbaijan.svg&psig=AOvVaw3nmOcMLTZUEIhyn_JoJget&ust=1754322649646000&source=images&cd=vfe&opi=89978449&ved=0CBEQjRxqFwoTCNC_n6L_7o4DFQAAAAAdAAAAABAe",
                Name = "Azərbaycan"
            },
            new Language
            {
                Code = "en",
                Icon = "https://www.google.com/url?sa=i&url=https%3A%2F%2Fcommons.wikimedia.org%2Fwiki%2FFile%3AUnited-kingdom_flag_icon_round.svg&psig=AOvVaw0uNOhaEMOc0S_C5dv2GNqS&ust=1754319277072000&source=images&cd=vfe&opi=89978449&ved=0CBEQjRxqFwoTCLiF_9ry7o4DFQAAAAAdAAAAABAE",
                Name = "English"
            }
            );

        }
    }
}
