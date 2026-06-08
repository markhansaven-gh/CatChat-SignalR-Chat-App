using System;
using Microsoft.EntityFrameworkCore;
using CatChat.Server.Models;

namespace CatChat.Server.Data
{
    public class CatChatDbContext : DbContext
    {
        public CatChatDbContext(DbContextOptions<CatChatDbContext> options) : base(options)
        {
        }

        public DbSet<ChatMessage> ChatMessages { get; set; }
        public DbSet<ChatRoom> ChatRooms { get; set; }
        public DbSet<ChatRoomLobbyPic> ChatRoomLobbyPics { get; set; }
        public DbSet<FavoriteFoodPic> FavoriteFoodPics { get; set; }
        public DbSet<Profile> Profiles { get; set; }
        public DbSet<ProfilePic> ProfilePics { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Chat Rooms
            modelBuilder.Entity<ChatRoom>().HasData(
                new ChatRoom
                {
                    Id = Guid.Parse("11111111-1111-1111-1111-111111111111"), //NEED FAKE GUID HERE BECAUSE WE CAN'T MAKE NEW ONE EVERY TIME!!!
                    Name = "The Closet",
                    PNGFilePath = "img_chatrooms_thecloset.png",
                    MaxCatsAllowed = 2
                },
                new ChatRoom
                {
                    Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                    Name = "The Scratching Post",
                    PNGFilePath = "img_chatrooms_thescratchingpost.png", 
                    MaxCatsAllowed = 5
                }
            );
            // Profile Pics
            modelBuilder.Entity<ProfilePic>().HasData(
                new ProfilePic
                {
                    Id = 1, 
                    Gender = GenderSelect.Male,
                    PNGFilePath = "Img_CatProfPics_Male_1.png"
                },
                new ProfilePic
                {
                    Id = 2, 
                    Gender = GenderSelect.Male,
                    PNGFilePath = "Img_CatProfPics_Male_2.png"
                }, 
                new ProfilePic
                {
                    Id = 3, 
                    Gender = GenderSelect.Male,
                    PNGFilePath = "Img_CatProfPics_Male_3.png"
                },
                new ProfilePic
                {
                    Id = 4, 
                    Gender = GenderSelect.Male,
                    PNGFilePath = "Img_CatProfPics_Male_4.png"
                },
                new ProfilePic
                {
                    Id = 5, 
                    Gender = GenderSelect.Male,
                    PNGFilePath = "Img_CatProfPics_Male_5.png"
                },
                new ProfilePic
                {
                    Id = 6, 
                    Gender = GenderSelect.Male,
                    PNGFilePath = "Img_CatProfPics_Male_6.png"
                },
                new ProfilePic
                {
                    Id = 7, 
                    Gender = GenderSelect.Male,
                    PNGFilePath = "Img_CatProfPics_Male_7.png"
                }, 
                new ProfilePic
                {
                    Id = 8, 
                    Gender = GenderSelect.Female,
                    PNGFilePath = "Img_CatProfPics_Fem_1.png"
                },
                new ProfilePic
                {
                    Id = 9, 
                    Gender = GenderSelect.Female,
                    PNGFilePath = "Img_CatProfPics_Fem_2.png"
                }, 
                new ProfilePic
                {
                    Id = 10, 
                    Gender = GenderSelect.Female,
                    PNGFilePath = "Img_CatProfPics_Fem_3.png"
                },
                new ProfilePic
                {
                    Id = 11, 
                    Gender = GenderSelect.Female,
                    PNGFilePath = "Img_CatProfPics_Fem_4.png"
                },
                new ProfilePic
                {
                    Id = 12, 
                    Gender = GenderSelect.Female,
                    PNGFilePath = "Img_CatProfPics_Fem_5.png"
                },
                new ProfilePic
                {
                    Id = 13, 
                    Gender = GenderSelect.Female,
                    PNGFilePath = "Img_CatProfPics_Fem_6.png"
                },
                new ProfilePic
                {
                    Id = 14, 
                    Gender = GenderSelect.Female,
                    PNGFilePath = "Img_CatProfPics_Fem_7.png"
                }
            );

            // Favorite Food Pics
            modelBuilder.Entity<FavoriteFoodPic>().HasData(
                new FavoriteFoodPic { 
                    Id = 1, 
                    Name = "Dry Cat Food", 
                    Description = "Just a handful of dry cat food for you.",
                    PNGFilePath = "Img_CatFoodPics_1_DryCatFood.png"
                },
                new FavoriteFoodPic { 
                    Id = 2, 
                    Name = "Squirrel", 
                    Description = "The noble squirrel.",
                    PNGFilePath = "Img_CatFoodPics_2_Squirrel.png"
                },
                new FavoriteFoodPic { 
                    Id = 3, 
                    Name = "Bird", 
                    Description = "This cat likes to eat birds.",
                    PNGFilePath = "Img_CatFoodPics_3_Bird.png"
                },
                new FavoriteFoodPic { 
                    Id = 4, 
                    Name = "Tuna", 
                    Description = "A can of tuna.",
                    PNGFilePath = "Img_CatFoodPics_4_Tuna.png"
                },
                new FavoriteFoodPic { 
                    Id = 5, 
                    Name = "Nya Mix", 
                    Description = "Brand name premium Nya Mix.",
                    PNGFilePath = "Img_CatFoodPics_5_NyaMix.png"
                },
                new FavoriteFoodPic { 
                    Id = 6, 
                    Name = "Field Mouse", 
                    Description = "Crafty lil' fellers aren't they?",
                    PNGFilePath = "Img_CatFoodPics_6_FieldMouse.png"
                }
            );
        }



    }
}