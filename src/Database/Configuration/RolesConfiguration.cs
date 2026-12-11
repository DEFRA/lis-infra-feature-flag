// <copyright file="RolesConfiguration.cs" company="Defra">
// Copyright (c) Defra. All rights reserved.
// </copyright>

namespace Defra.Livestock.Infra.FeatureFlag.Database.Configuration;

public class RolesConfiguration : IEntityTypeConfiguration<Roles>
{
    public void Configure(EntityTypeBuilder<Roles> builder)
    {
        builder.ToTable(nameof(Roles).ToSnakeCase());

        builder.HasKey(role => role.Id);

        builder.Property(role => role.Id)
            .HasColumnName(nameof(Roles.Id).ToSnakeCase())
            .HasColumnType(ColumnTypes.UniqueIdentifier)
            .HasDefaultValueSql("uuid_generate_v4()");

        builder.Property(role => role.Name)
            .HasColumnName(nameof(Roles.Name).ToSnakeCase())
            .HasColumnType(ColumnTypes.Text)
            .IsRequired();

        builder.Property(role => role.Description)
            .HasColumnName(nameof(Roles.Description).ToSnakeCase())
            .HasColumnType(ColumnTypes.Text);

        builder.HasIndex(role => role.Name)
            .IsUnique();
    }
}
