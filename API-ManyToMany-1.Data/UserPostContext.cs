using API_ManyToMany_1.Domain;
using Microsoft.EntityFrameworkCore;

namespace API_ManyToMany_1.Data
{
    public class UserPostContext : DbContext
    {
        public DbSet<User> Users { get; set; }

        public DbSet<Post> Posts { get; set; }

        public DbSet<UserPost> UserPosts {  get; set; }

        public UserPostContext(DbContextOptions<UserPostContext> options) : base(options) { }
            

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("server=DESKTOP-TB2M84A;database=ManyToMany;integrated security=true;trustservercertificate=true;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(
                u=>
                {
                    u.HasKey(x => x.UserId);
                    u.Property(x => x.UserName).IsRequired().HasMaxLength(50);
                    u.HasIndex(x => x.UserId).IsUnique();
                });

            modelBuilder.Entity<Post>(
                p=>
                {
                    p.HasKey(x => x.PostId);
                    p.Property(x => x.Title).IsRequired().HasMaxLength(50);
                });

            modelBuilder.Entity<UserPost>(
                up=>
                { 
                    up.HasKey(x => new {x.UserId, x.PostId});

                    up.HasOne(x=>x.user)
                    .WithMany(x=>x.userposts)
                    .HasForeignKey(x=>x.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                    up.HasOne(x => x.post)
                    .WithMany(x => x.Userposts)
                    .HasForeignKey(x=>x.PostId)
                    .OnDelete(DeleteBehavior.Cascade);
                    
                });
        }


    }
}
