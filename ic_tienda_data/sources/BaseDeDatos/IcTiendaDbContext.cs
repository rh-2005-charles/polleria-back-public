using ic_tienda_data.sources.BaseDeDatos.Models;
using ic_tienda_data.sources.BaseDeDatos.Models.ActivityLogs;
using ic_tienda_data.sources.BaseDeDatos.Seeds;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace ic_tienda_data.sources.BaseDeDatos
{
    public class IcTiendaDbContext : DbContext
    {
        // Acceso al contexto HTTP actual.
        private readonly IHttpContextAccessor _httpContextAccessor;
        // Configuraciones de la aplicación.
        private readonly IConfiguration _configuration;

        public IcTiendaDbContext(IHttpContextAccessor httpContextAccessor, IConfiguration configuration)
        {
            _httpContextAccessor = httpContextAccessor;
            _configuration = configuration;
        }

        public IcTiendaDbContext(DbContextOptions<IcTiendaDbContext> opts,
        IHttpContextAccessor httpContextAccessor,
        IConfiguration configuration) : base(opts)
        {
            _httpContextAccessor = httpContextAccessor;
            _configuration = configuration;
        }
        // AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);


        // Sobrescribe SaveChangesAsync para establecer campos de auditoría antes de guardar.
        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            // Establece los campos de auditoría.
            // SetAuditFields();
            // Llama al método base.
            return await base.SaveChangesAsync(cancellationToken);
        }

        // Sobrescribe SaveChanges para incluir auditoría en operaciones síncronas.
        public override int SaveChanges()
        {
            // Establece los campos de auditoría.
            //SetAuditFields();
            // Llama al método base.
            return base.SaveChanges();
        }


        // Obtiene el ID del usuario actual a partir del contexto HTTP.
        private int GetCurrentUserId()
        {
            // Busca el claim "sub".
            var userIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst("sub")?.Value;
            // Devuelve el ID o 0 si no es válido.
            return int.TryParse(userIdClaim, out var userId) ? userId : 0;
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            //Relacion de 1 a muchos de Product y Categoria
            modelBuilder.Entity<Category>()
                    .HasMany(p => p.Products)
                    .WithOne(p => p.Category)
                    .HasForeignKey(p => p.CategoryId)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Discount>()
                    .HasMany(p => p.Products)
                    .WithOne(d => d.Discount)
                    .HasForeignKey(p => p.DiscountId)
                    .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Option>()
                    .HasMany(p => p.OptionDetails)
                    .WithOne(p => p.Option)
                    .HasForeignKey(p => p.OptionId)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Cascade);


            //Relacion de muchos a muchos
            // Configura la relación entre Product y OptionGroup
            modelBuilder.Entity<OptionProduct>()
                .HasKey(po => new { po.ProductId, po.OptionId });

            modelBuilder.Entity<OptionProduct>()
                .HasOne(po => po.Product)
                .WithMany(p => p.OptionProducts)
                .HasForeignKey(po => po.ProductId);

            modelBuilder.Entity<OptionProduct>()
                .HasOne(po => po.Option)
                .WithMany(o => o.OptionProducts)
                .HasForeignKey(po => po.OptionId);

            // Configura la relación entre MenuCard y Product
            modelBuilder.Entity<CardProduct>()
                .HasKey(mp => new { mp.CardId, mp.ProductId });

            modelBuilder.Entity<CardProduct>()
                .HasOne(mp => mp.Card)
                .WithMany(m => m.CardProducts)
                .HasForeignKey(mp => mp.CardId);

            modelBuilder.Entity<CardProduct>()
                .HasOne(mp => mp.Product)
                .WithMany(p => p.CardProducts)
                .HasForeignKey(mp => mp.ProductId);

            modelBuilder.Entity<Customer>()
                .HasMany(p => p.Addresses)
                .WithOne(p => p.Customer)
                .HasForeignKey(p => p.CustomerId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Customer>()
                .HasOne(c => c.CustomerDetail)
                .WithOne(a => a.Customer)
                .HasForeignKey<CustomerDetail>(a => a.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Customer>()
                .HasMany(p => p.Receipts)
                .WithOne(p => p.Customer)
                .HasForeignKey(p => p.CustomerId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            // Configura la relación entre Customer y Favorite
            modelBuilder.Entity<Favorite>()
                .HasKey(f => new { f.CustomerId, f.ProductId });

            modelBuilder.Entity<Favorite>()
                .HasOne(f => f.Customer)
                .WithMany(c => c.Favorites)
                .HasForeignKey(f => f.CustomerId);

            modelBuilder.Entity<Favorite>()
                .HasOne(f => f.Product)
                .WithMany(p => p.Favorites)
                .HasForeignKey(f => f.ProductId);

            // Customer to Order relationship
            modelBuilder.Entity<Customer>()
                .HasMany(c => c.Orders)
                .WithOne(o => o.Customer)
                .HasForeignKey(o => o.CustomerId);

            modelBuilder.Entity<Order>()
               .HasMany(o => o.OrderDetails)
               .WithOne(od => od.Order)
               .HasForeignKey(od => od.OrderId);
            //.HasForeignKey(od => od.ProductId);

            modelBuilder.Entity<OrderDetail>()
                .HasOne(od => od.Product)
                .WithMany(p => p.OrderDetails)
                .HasForeignKey(od => od.ProductId);

            modelBuilder.Entity<Company>()
                .HasMany(p => p.Receipts)
                .WithOne(p => p.Company)
                .HasForeignKey(p => p.CompanyId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Payment)
                .WithOne(p => p.Order)
                .HasForeignKey<Payment>(p => p.OrderId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Receipt)
                .WithOne(p => p.Order)
                .HasForeignKey<Receipt>(p => p.OrderId)
                .OnDelete(DeleteBehavior.Restrict);

            //user and rol relationship
            modelBuilder.Entity<PermissionUser>()
                .HasKey(po => new { po.PermissionId, po.UserId });

            modelBuilder.Entity<PermissionUser>()
                .HasOne(po => po.Permission)
                .WithMany(p => p.PermissionUsers)
                .HasForeignKey(po => po.PermissionId);

            modelBuilder.Entity<PermissionUser>()
                .HasOne(po => po.User)
                .WithMany(o => o.PermissionUsers)
                .HasForeignKey(po => po.UserId);

            modelBuilder.Entity<Company>()
                .HasMany(p => p.Users)
                .WithOne(p => p.Company)
                .HasForeignKey(p => p.CompanyId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Company>()
                .HasMany(p => p.Receipts)
                .WithOne(p => p.Company)
                .HasForeignKey(p => p.CompanyId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            // Seeders
            modelBuilder.Seed();
        }
        //public DbSet<CategoryTable> categories { get; set; }
        // Propiedades que representan tablas de la base de datos.
        public DbSet<Card> Cards { get; set; }
        public DbSet<CardProduct> CardProducts { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Discount> Discounts { get; set; }
        public DbSet<Option> Options { get; set; }
        public DbSet<OptionDetail> OptionDetails { get; set; }
        public DbSet<OptionProduct> OptionProducts { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<CustomerDetail> CustomerDetails { get; set; }
        public DbSet<Address> Addresses { get; set; }
        public DbSet<Favorite> Favorites { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Receipt> Receipts { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Company> Companies { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<PermissionUser> PermissionUsers { get; set; }

        // Tabla de errores.
        public virtual DbSet<Error> Errors { get; set; }
        public DbSet<VerificationCodeCustomer> VerificationCodes { get; set; }


        // Configuración del proveedor de base de datos y cadena de conexión.
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Configuración para MySQL.
            var connectionString = _configuration.GetConnectionString("DbCloudMySQL");
            optionsBuilder.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString),
            x => x.MigrationsAssembly("ic_tienda"));

            // Configuración para SQLite (comentada).
            //var connectionString = _configuration.GetConnectionString("DbCloudSQLite");
            //optionsBuilder.UseSqlite(connectionString);

            // Para SQL Server
            //var connectionString = _configuration.GetConnectionString("DbCloudSQLServer");
            //optionsBuilder.UseSqlServer(connectionString);
        }
    }
}