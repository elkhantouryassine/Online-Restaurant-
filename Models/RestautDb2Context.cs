using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace RestautAppFinal.Models;

public partial class RestautDb2Context : DbContext
{
    public RestautDb2Context()
    {
    }

    public RestautDb2Context(DbContextOptions<RestautDb2Context> options)
        : base(options)
    {
    }

    public virtual DbSet<Dish> Dishes { get; set; }

    public virtual DbSet<DishProduct> DishProducts { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Stock> Stocks { get; set; }

    public virtual DbSet<Table> Tables { get; set; }

    public virtual DbSet<Task> Tasks { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=YASSUO;Database=RestautDB2;Trusted_Connection=true;TrustServerCertificate=true;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Dish>(entity =>
        {
            entity.HasKey(e => e.Name).HasName("PK__Dish__72E12F1A963A25BB");

            entity.ToTable("Dish");

            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Image).HasColumnName("image");
            entity.Property(e => e.Ispromotion).HasColumnName("ispromotion");
            entity.Property(e => e.Price)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("price");
        });

        modelBuilder.Entity<DishProduct>(entity =>
        {
            entity.HasKey(e => new { e.DishName, e.StockProduct });

            entity.ToTable("DishProduct");

            entity.Property(e => e.DishName)
                .HasMaxLength(255)
                .HasColumnName("dish_name");
            entity.Property(e => e.StockProduct)
                .HasMaxLength(255)
                .HasColumnName("stock_product");
            entity.Property(e => e.QuantityUsed)
                .HasDefaultValue(1)
                .HasColumnName("quantity_used");

            entity.HasOne(d => d.DishNameNavigation).WithMany(p => p.DishProducts)
                .HasForeignKey(d => d.DishName)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DishProduct_Dish");

            entity.HasOne(d => d.StockProductNavigation).WithMany(p => p.DishProducts)
                .HasForeignKey(d => d.StockProduct)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DishProduct_Stock");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Order__3213E83FC5ED2DA1");

            entity.ToTable("Order");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Date)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("date");
            entity.Property(e => e.DishName)
                .HasMaxLength(255)
                .HasColumnName("dish_name");
            entity.Property(e => e.Istakeaway).HasColumnName("istakeaway");
            entity.Property(e => e.Price)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("price");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.DishNameNavigation).WithMany(p => p.Orders)
                .HasForeignKey(d => d.DishName)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Order_Dish");

            entity.HasOne(d => d.User).WithMany(p => p.Orders)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Order_User");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Name).HasName("PK__Role__72E12F1A1637C886");

            entity.ToTable("Role");

            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Stock>(entity =>
        {
            entity.HasKey(e => e.Product).HasName("PK__Stock__583517CEED1AC690");

            entity.ToTable("Stock");

            entity.Property(e => e.Product)
                .HasMaxLength(255)
                .HasColumnName("product");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Image).HasColumnName("image");
            entity.Property(e => e.Price)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("price");
            entity.Property(e => e.Quantity).HasColumnName("quantity");
        });

        modelBuilder.Entity<Table>(entity =>
        {
            entity.HasKey(e => e.TableNum).HasName("PK__Table__D7828F986B740F35");

            entity.ToTable("Table");

            entity.Property(e => e.TableNum)
                .ValueGeneratedNever()
                .HasColumnName("table_num");
            entity.Property(e => e.Isavailable)
                .HasDefaultValue(true)
                .HasColumnName("isavailable");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.User).WithMany(p => p.Tables)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Table_User");
        });

        modelBuilder.Entity<Task>(entity =>
        {
            entity.HasKey(e => new { e.StartDate, e.UserId });

            entity.ToTable("Task");

            entity.Property(e => e.StartDate).HasColumnName("start_date");
            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.EndDate).HasColumnName("end_date");
            entity.Property(e => e.State)
                .HasDefaultValue("todo")
                .HasColumnName("state");

            entity.HasOne(d => d.User).WithMany(p => p.Tasks)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Task_User");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__User__3213E83F6F62862E");

            entity.ToTable("User");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .HasColumnName("email");
            entity.Property(e => e.Isemployee).HasColumnName("isemployee");
            entity.Property(e => e.Password)
                .HasMaxLength(255)
                .HasColumnName("password");
            entity.Property(e => e.PhoneNum)
                .HasMaxLength(20)
                .HasColumnName("phone_num");
            entity.Property(e => e.Role)
                .HasMaxLength(255)
                .HasColumnName("role");
            entity.Property(e => e.Username)
                .HasMaxLength(255)
                .HasColumnName("username");

            entity.HasOne(d => d.RoleNavigation).WithMany(p => p.Users)
                .HasForeignKey(d => d.Role)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_User_Role");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
