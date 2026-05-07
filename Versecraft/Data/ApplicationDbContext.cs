using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Versecraft.Models;

namespace Versecraft.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Product> Products { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Cart>(e =>
            {
                e.HasOne(c => c.User).WithMany()
                    .HasForeignKey(c => c.UserId).OnDelete(DeleteBehavior.Cascade);
                e.HasIndex(c => c.UserId).IsUnique();
            });

            builder.Entity<CartItem>(e =>
            {
                e.HasOne(ci => ci.Cart).WithMany(c => c.Items)
                    .HasForeignKey(ci => ci.CartId).OnDelete(DeleteBehavior.Cascade);
                e.HasOne(ci => ci.Product).WithMany(p => p.CartItems)
                    .HasForeignKey(ci => ci.ProductId).OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<Order>(e =>
            {
                e.HasOne(o => o.User).WithMany(u => u.Orders)
                    .HasForeignKey(o => o.UserId).OnDelete(DeleteBehavior.Cascade);
                e.HasIndex(o => o.OrderNumber).IsUnique();
            });

            builder.Entity<OrderItem>(e =>
            {
                e.HasOne(oi => oi.Order).WithMany(o => o.Items)
                    .HasForeignKey(oi => oi.OrderId).OnDelete(DeleteBehavior.Cascade);
                e.HasOne(oi => oi.Product).WithMany(p => p.OrderItems)
                    .HasForeignKey(oi => oi.ProductId).OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<Product>().HasData(
                new Product { Id=1, Title="The Raven", Type=ProductType.Poem, AuthorName="Edgar Allan Poe", AuthorDates="1809-1849", Description="Once upon a midnight dreary, while I pondered, weak and weary, over many a quaint and curious volume of forgotten lore.", Price=299.00m, IsActive=true, CreatedAt=new DateTime(2026,1,1) },
                new Product { Id=2, Title="Leaves of Grass", Type=ProductType.Anthology, AuthorName="Walt Whitman", AuthorDates="1819-1892", Description="A monumental collection celebrating democracy, nature, love, and friendship - the soul of America rendered in free verse.", Price=549.00m, IsActive=true, CreatedAt=new DateTime(2026,1,2) },
                new Product { Id=3, Title="I Know Why the Caged Bird Sings", Type=ProductType.Poem, AuthorName="Maya Angelou", AuthorDates="1928-2014", Description="A poem of longing, freedom, and the enduring human spirit - one of the most resonant works of the 20th century.", Price=349.00m, IsActive=true, CreatedAt=new DateTime(2026,1,3) },
                new Product { Id=4, Title="Complete Works", Type=ProductType.Poet, AuthorName="Emily Dickinson", AuthorDates="1830-1886", Description="Nearly 1,800 poems exploring death, immortality, nature, and the inner life - written in near-perfect isolation, now timeless.", Price=699.00m, IsActive=true, CreatedAt=new DateTime(2026,1,4) },
                new Product { Id=5, Title="Ode to a Nightingale", Type=ProductType.Poem, AuthorName="John Keats", AuthorDates="1795-1821", Description="Thou wast not born for death, immortal Bird! No hungry generations tread thee down.", Price=249.00m, IsActive=true, CreatedAt=new DateTime(2026,1,5) },
                new Product { Id=6, Title="The Waste Land", Type=ProductType.Poem, AuthorName="T.S. Eliot", AuthorDates="1888-1965", Description="April is the cruellest month, breeding lilacs out of the dead land, mixing memory and desire.", Price=379.00m, IsActive=true, CreatedAt=new DateTime(2026,1,6) },
                new Product { Id=7, Title="Sonnets from the Portuguese", Type=ProductType.Anthology, AuthorName="Elizabeth Barrett Browning", AuthorDates="1806-1861", Description="How do I love thee? Let me count the ways. A collection of 44 sonnets charting a soul's journey through love.", Price=449.00m, IsActive=true, CreatedAt=new DateTime(2026,1,7) },
                new Product { Id=8, Title="Selected Poems", Type=ProductType.Poet, AuthorName="Pablo Neruda", AuthorDates="1904-1973", Description="Passionate, earthly, and luminous - Neruda's bilingual collection spanning his odes, love poems, and political verse.", Price=589.00m, IsActive=true, CreatedAt=new DateTime(2026,1,8) },
                new Product { Id=9, Title="The Road Not Taken", Type=ProductType.Poem, AuthorName="Robert Frost", AuthorDates="1874-1963", Description="Two roads diverged in a yellow wood, and sorry I could not travel both and be one traveler, long I stood.", Price=179.00m, IsActive=true, CreatedAt=new DateTime(2026,1,9) },
                new Product { Id=10, Title="Ariel", Type=ProductType.Anthology, AuthorName="Sylvia Plath", AuthorDates="1932-1963", Description="Raw, confessional, blazing with imagery - Plath's posthumous masterpiece that changed the course of modern poetry.", Price=499.00m, IsActive=true, CreatedAt=new DateTime(2026,1,10) }
            );
        }
    }
}
