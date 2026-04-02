using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ABCDMall.Models;

public partial class DatabaseContext : DbContext
{
    public DatabaseContext()
    {
    }

    public DatabaseContext(DbContextOptions<DatabaseContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Account> Accounts { get; set; }

    public virtual DbSet<BookedSeat> BookedSeats { get; set; }

    public virtual DbSet<Booking> Bookings { get; set; }

    public virtual DbSet<Brand> Brands { get; set; }

    public virtual DbSet<BrandType> BrandTypes { get; set; }

    public virtual DbSet<Floor> Floors { get; set; }

    public virtual DbSet<Genre> Genres { get; set; }

    public virtual DbSet<Movie> Movies { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<Room> Rooms { get; set; }

    public virtual DbSet<Screening> Screenings { get; set; }

    public virtual DbSet<Seat> Seats { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Account>(entity =>
        {
            entity.ToTable("Account");

            entity.Property(e => e.AccountId).HasColumnName("account_id");
            entity.Property(e => e.AccountCode)
                .HasMaxLength(50)
                .HasColumnName("account_code");
            entity.Property(e => e.AccountEmail)
                .HasMaxLength(50)
                .HasColumnName("account_email");
            entity.Property(e => e.AccountPassword)
                .HasMaxLength(250)
                .HasColumnName("account_password");
            entity.Property(e => e.AccountRole).HasColumnName("account_role");
        });

        modelBuilder.Entity<BookedSeat>(entity =>
        {
            entity.ToTable("BookedSeat");

            entity.Property(e => e.BookedSeatId).HasColumnName("booked_seat_id");
            entity.Property(e => e.BookingId).HasColumnName("booking_id");
            entity.Property(e => e.ScreeningId).HasColumnName("screening_id");
            entity.Property(e => e.SeatId).HasColumnName("seat_id");

            entity.HasOne(d => d.Booking).WithMany(p => p.BookedSeats)
                .HasForeignKey(d => d.BookingId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BookedSeat_Booking");

            entity.HasOne(d => d.Screening).WithMany(p => p.BookedSeats)
                .HasForeignKey(d => d.ScreeningId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BookedSeat_Screening");

            entity.HasOne(d => d.Seat).WithMany(p => p.BookedSeats)
                .HasForeignKey(d => d.SeatId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BookedSeat_Seat");
        });

        modelBuilder.Entity<Booking>(entity =>
        {
            entity.ToTable("Booking");

            entity.Property(e => e.BookingId).HasColumnName("booking_id");
            entity.Property(e => e.AccountId).HasColumnName("account_id");
            entity.Property(e => e.BookingDate)
                .HasColumnType("smalldatetime")
                .HasColumnName("booking_date");
            entity.Property(e => e.BookingTotalPrice).HasColumnName("booking_total_price");

            entity.HasOne(d => d.Account).WithMany(p => p.Bookings)
                .HasForeignKey(d => d.AccountId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Booking_Account");
        });

        modelBuilder.Entity<Brand>(entity =>
        {
            entity.ToTable("Brand");

            entity.Property(e => e.BrandId).HasColumnName("brand_id");
            entity.Property(e => e.BrandDescription)
                .HasColumnType("text")
                .HasColumnName("brand_description");
            entity.Property(e => e.BrandImage)
                .HasMaxLength(50)
                .HasColumnName("brand_image");
            entity.Property(e => e.BrandImageStore)
                .HasMaxLength(50)
                .HasColumnName("brand_image_store");
            entity.Property(e => e.BrandName)
                .HasMaxLength(50)
                .HasColumnName("brand_name");
            entity.Property(e => e.BrandTypeId).HasColumnName("brand_type_id");
            entity.Property(e => e.FloorId).HasColumnName("floor_id");

            entity.HasOne(d => d.BrandType).WithMany(p => p.Brands)
                .HasForeignKey(d => d.BrandTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Brand_BrandType");

            entity.HasOne(d => d.Floor).WithMany(p => p.Brands)
                .HasForeignKey(d => d.FloorId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Brand_Floor");
        });

        modelBuilder.Entity<BrandType>(entity =>
        {
            entity.ToTable("BrandType");

            entity.Property(e => e.BrandTypeId)
                .ValueGeneratedNever()
                .HasColumnName("brand_type_id");
            entity.Property(e => e.BrandTypeName)
                .HasMaxLength(50)
                .HasColumnName("brand_type_name");
        });

        modelBuilder.Entity<Floor>(entity =>
        {
            entity.ToTable("Floor");

            entity.Property(e => e.FloorId).HasColumnName("floor_id");
            entity.Property(e => e.FloorName)
                .HasMaxLength(50)
                .HasColumnName("floor_name");
        });

        modelBuilder.Entity<Genre>(entity =>
        {
            entity.ToTable("Genre");

            entity.Property(e => e.GenreId).HasColumnName("genre_id");
            entity.Property(e => e.GenreName)
                .HasMaxLength(50)
                .HasColumnName("genre_name");
        });

        modelBuilder.Entity<Movie>(entity =>
        {
            entity.ToTable("Movie");

            entity.Property(e => e.MovieId).HasColumnName("movie_id");
            entity.Property(e => e.GenreId).HasColumnName("genre_id");
            entity.Property(e => e.MovieDuration).HasColumnName("movie_duration");
            entity.Property(e => e.MovieName)
                .HasMaxLength(100)
                .HasColumnName("movie_name");
            entity.Property(e => e.MoviePoster)
                .HasMaxLength(100)
                .HasColumnName("movie_poster");
            entity.Property(e => e.MoviePremise)
                .HasColumnType("text")
                .HasColumnName("movie_premise");

            entity.HasOne(d => d.Genre).WithMany(p => p.Movies)
                .HasForeignKey(d => d.GenreId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Movie_Genre");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("Product");

            entity.Property(e => e.ProductId).HasColumnName("product_id");
            entity.Property(e => e.BrandId).HasColumnName("brand_id");
            entity.Property(e => e.ProductImage)
                .HasMaxLength(50)
                .HasColumnName("product_image");
            entity.Property(e => e.ProductName)
                .HasMaxLength(50)
                .HasColumnName("product_name");

            entity.HasOne(d => d.Brand).WithMany(p => p.Products)
                .HasForeignKey(d => d.BrandId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Product_Brand");
        });

        modelBuilder.Entity<Room>(entity =>
        {
            entity.ToTable("Room");

            entity.Property(e => e.RoomId).HasColumnName("room_id");
            entity.Property(e => e.RoomNumber).HasColumnName("room_number");
            entity.Property(e => e.SeatAmount).HasColumnName("seat_amount");
        });

        modelBuilder.Entity<Screening>(entity =>
        {
            entity.ToTable("Screening");

            entity.Property(e => e.ScreeningId).HasColumnName("screening_id");
            entity.Property(e => e.MovieId).HasColumnName("movie_id");
            entity.Property(e => e.RoomId).HasColumnName("room_id");
            entity.Property(e => e.ScreeningPrice).HasColumnName("screening_price");
            entity.Property(e => e.ScreeningTime)
                .HasColumnType("smalldatetime")
                .HasColumnName("screening_time");

            entity.HasOne(d => d.Movie).WithMany(p => p.Screenings)
                .HasForeignKey(d => d.MovieId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Screening_Movie");

            entity.HasOne(d => d.Room).WithMany(p => p.Screenings)
                .HasForeignKey(d => d.RoomId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Screening_Room");
        });

        modelBuilder.Entity<Seat>(entity =>
        {
            entity.HasKey(e => e.SeatId).HasName("PK_seat");

            entity.ToTable("Seat");

            entity.Property(e => e.SeatId).HasColumnName("seat_id");
            entity.Property(e => e.RoomId).HasColumnName("room_id");
            entity.Property(e => e.SeatNumber).HasColumnName("seat_number");
            entity.Property(e => e.SeatRow)
                .HasMaxLength(50)
                .HasColumnName("seat_row");

            entity.HasOne(d => d.Room).WithMany(p => p.Seats)
                .HasForeignKey(d => d.RoomId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Seat_Room");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
