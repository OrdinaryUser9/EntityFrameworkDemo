using EntityFrameworkCode.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace EntityFrameworkCore.Data.Configurations;

internal class TeamConfiguration : IEntityTypeConfiguration<Team>
{
    public void Configure(EntityTypeBuilder<Team> builder)
    {

        builder.HasData(
                new Team
                {
                    Id = 1,
                    Name = "Neftchi",
                    CreatedTime = new DateTime(2026, 1, 15)
                },
                new Team
                {
                    Id = 2,
                    Name = "Qarabagh",
                    CreatedTime = new DateTime(2026, 1, 17)
                },
                new Team
                {
                    Id = 3,
                    Name = "Sabah",
                    CreatedTime = new DateTime(2026, 2, 15)
                }
            );
    }
}
