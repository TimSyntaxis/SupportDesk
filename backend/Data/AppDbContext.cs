using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using SupportDesk.Api.Auth;
using SupportDesk.Api.Models;

namespace SupportDesk.Api.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Status> Statuses => Set<Status>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Ticket> Tickets => Set<Ticket>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Conventions.Remove(typeof(ForeignKeyIndexConvention));
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var roles = modelBuilder.Entity<Role>();
        roles.ToTable("roles");
        roles.HasKey(role => role.Code).HasName("roles_pkey");
        roles.Property(role => role.Code).HasColumnName("code").HasMaxLength(32);
        roles.HasData(
            new Role(TicketRoles.Dispatcher),
            new Role(TicketRoles.Specialist),
            new Role(TicketRoles.Supervisor));

        var statuses = modelBuilder.Entity<Status>();
        statuses.ToTable("statuses");
        statuses.HasKey(status => status.Code).HasName("statuses_pkey");
        statuses.Property(status => status.Code).HasColumnName("code").HasConversion<string>().HasMaxLength(16).ValueGeneratedNever();
        statuses.HasData(
            new Status(TicketStatus.New),
            new Status(TicketStatus.InProgress),
            new Status(TicketStatus.Closed),
            new Status(TicketStatus.Cancelled));

        var categories = modelBuilder.Entity<Category>();
        categories.ToTable("categories", table => table.HasCheckConstraint("categories_id_check", "id > 0"));
        categories.HasKey(category => category.Id).HasName("categories_pkey");
        categories.Property(category => category.Id).HasColumnName("id").UseIdentityByDefaultColumn().HasIdentityOptions(startValue: 4);
        categories.Property(category => category.Name).HasColumnName("name").HasMaxLength(150);
        categories.HasIndex(category => category.Name).IsUnique().HasDatabaseName("categories_name_key");
        categories.HasData(
            new Category(1, "Ошибка в приложении"),
            new Category(2, "Проблема с доступом"),
            new Category(3, "Консультация"));

        var users = modelBuilder.Entity<User>();
        users.ToTable("users", table => table.HasCheckConstraint("users_id_check", "id > 0"));
        users.HasKey(user => user.Id).HasName("users_pkey");
        users.Property(user => user.Id).HasColumnName("id").UseIdentityByDefaultColumn().HasIdentityOptions(startValue: 8);
        users.Property(user => user.Login).HasColumnName("login").HasMaxLength(100);
        users.Property(user => user.DisplayName).HasColumnName("display_name").HasMaxLength(150);
        users.Property(user => user.Role).HasColumnName("role").HasMaxLength(32);
        users.Property(user => user.PasswordHash).HasColumnName("password_hash").HasMaxLength(256);
        users.HasOne<Role>().WithMany().HasForeignKey(user => user.Role)
            .OnDelete(DeleteBehavior.NoAction).HasConstraintName("users_role_fkey");
        users.HasIndex(user => user.Login).IsUnique().HasDatabaseName("users_login_key");
        users.HasData(
            new User(TicketCatalog.DispatcherId, TicketCatalog.DispatcherLogin, "Учебный диспетчер", TicketRoles.Dispatcher, null),
            new User(5, TicketCatalog.SpecialistLogin, "Специалист первой линии", TicketRoles.Specialist, null),
            new User(6, TicketCatalog.OnCallLogin, "Дежурный специалист", TicketRoles.Specialist, null),
            new User(7, TicketCatalog.SupervisorLogin, "Руководитель поддержки", TicketRoles.Supervisor, null));

        var tickets = modelBuilder.Entity<Ticket>();
        tickets.ToTable("tickets", table =>
        {
            table.HasCheckConstraint("tickets_id_check", "id > 0");
            table.HasCheckConstraint("tickets_title_length_check", "char_length(btrim(title)) BETWEEN 5 AND 80");
            table.HasCheckConstraint("tickets_description_length_check", "char_length(btrim(description)) BETWEEN 10 AND 500");
            table.HasCheckConstraint("tickets_priority_check", "priority IN ('Normal', 'Urgent')");
            table.HasCheckConstraint("tickets_assignee_required_check", "status NOT IN ('InProgress', 'Closed') OR assignee_user_id IS NOT NULL");
            table.HasCheckConstraint("tickets_first_response_required_check", "status <> 'Closed' OR first_response_at IS NOT NULL");
            table.HasCheckConstraint("tickets_first_response_time_check", "first_response_at IS NULL OR first_response_at >= created_at");
        });
        tickets.HasKey(ticket => ticket.Id).HasName("tickets_pkey");
        tickets.Property(ticket => ticket.Id).HasColumnName("id").UseIdentityByDefaultColumn();
        tickets.Property(ticket => ticket.Number).HasColumnName("number").HasMaxLength(32);
        tickets.Property(ticket => ticket.Title).HasColumnName("title").HasMaxLength(80);
        tickets.Property(ticket => ticket.Description).HasColumnName("description").HasMaxLength(500);
        tickets.Property(ticket => ticket.CategoryId).HasColumnName("category_id");
        tickets.Property(ticket => ticket.Priority).HasColumnName("priority").HasMaxLength(16).HasDefaultValue("Normal");
        tickets.Property(ticket => ticket.Status).HasColumnName("status").HasConversion<string>().HasMaxLength(16).HasDefaultValue(TicketStatus.New);
        tickets.Property(ticket => ticket.CreatedByUserId).HasColumnName("created_by_user_id");
        tickets.Property(ticket => ticket.AssigneeUserId).HasColumnName("assignee_user_id");
        tickets.Property(ticket => ticket.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("CURRENT_TIMESTAMP");
        tickets.Property(ticket => ticket.FirstResponseAt).HasColumnName("first_response_at");
        tickets.HasOne<Status>().WithMany().HasForeignKey(ticket => ticket.Status)
            .OnDelete(DeleteBehavior.NoAction).HasConstraintName("tickets_status_fkey");
        tickets.HasOne<Category>().WithMany().HasForeignKey(ticket => ticket.CategoryId)
            .OnDelete(DeleteBehavior.NoAction).HasConstraintName("tickets_category_id_fkey");
        tickets.HasOne<User>().WithMany().HasForeignKey(ticket => ticket.CreatedByUserId)
            .OnDelete(DeleteBehavior.NoAction).HasConstraintName("tickets_created_by_user_id_fkey");
        tickets.HasOne<User>().WithMany().HasForeignKey(ticket => ticket.AssigneeUserId)
            .OnDelete(DeleteBehavior.NoAction).HasConstraintName("tickets_assignee_user_id_fkey");
        tickets.HasIndex(ticket => ticket.Number).IsUnique().HasDatabaseName("tickets_number_key");
        tickets.HasIndex(ticket => ticket.Status).HasDatabaseName("tickets_status_idx");
        tickets.HasIndex(ticket => ticket.CategoryId).HasDatabaseName("tickets_category_id_idx");
    }
}
