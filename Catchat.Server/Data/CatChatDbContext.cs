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

        // protected override void OnModelCreating(ModelBuilder modelBuilder)
        // {
        //     base.OnModelCreating(modelBuilder);

        //     // 1. Seed 3 FavoriteFoodPics
        //     modelBuilder.Entity<FavoriteFoodPic>().HasData(
        //         new FavoriteFoodPic { Id = 1, Index = 0 },
        //         new FavoriteFoodPic { Id = 2, Index = 1 },
        //         new FavoriteFoodPic { Id = 3, Index = 2 }
        //     );

        //     // 2. Seed 4 ProfilePics (2 Male, 2 Female)
        //     modelBuilder.Entity<ProfilePic>().HasData(
        //         new ProfilePic { Id = 1, Gender = GenderSelect.Male, Index = 0 },
        //         new ProfilePic { Id = 2, Gender = GenderSelect.Male, Index = 1 },
        //         new ProfilePic { Id = 3, Gender = GenderSelect.Female, Index = 0 },
        //         new ProfilePic { Id = 4, Gender = GenderSelect.Female, Index = 1 }
        //     );

        //     // 3. Seed 4 ChatRoomLobbyPics
        //     modelBuilder.Entity<ChatRoomLobbyPic>().HasData(
        //         new ChatRoomLobbyPic { Id = 1, Name = "Closet Background", Index = 0 },
        //         new ChatRoomLobbyPic { Id = 2, Name = "Scratchpad Background", Index = 1 },
        //         new ChatRoomLobbyPic { Id = 3, Name = "Lobby Background 3", Index = 2 },
        //         new ChatRoomLobbyPic { Id = 4, Name = "Lobby Background 4", Index = 3 }
        //     );

        //     // Static, hardcoded keys for deterministic mapping
        //     Guid roomClosetId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        //     Guid roomScratchpadId = Guid.Parse("22222222-2222-2222-2222-222222222222");

        //     Guid profileMeowId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
        //     Guid profileGoldId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");
        //     Guid profileJalaId = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc");

        //     Guid msg1Id = Guid.Parse("f1111111-1111-1111-1111-111111111111");
        //     Guid msg2Id = Guid.Parse("f2222222-2222-2222-2222-222222222222");
        //     Guid msg3Id = Guid.Parse("f3333333-3333-3333-3333-333333333333");

        //     DateTime staticSeedTime = new DateTime(2026, 6, 2, 0, 0, 0, DateTimeKind.Utc);

        //     // 4. Seed 2 ChatRooms
        //     modelBuilder.Entity<ChatRoom>().HasData(
        //         new ChatRoom { Id = roomClosetId, Name = "The Closet", ChatRoomLobbyPicId = 1, MaxCatsAllowed = 5 },
        //         new ChatRoom { Id = roomScratchpadId, Name = "The Scratchpad", ChatRoomLobbyPicId = 2, MaxCatsAllowed = 12 }
        //     );

        //     // 5. Seed 3 Profiles
        //     modelBuilder.Entity<Profile>().HasData(
        //         new Profile 
        //         { 
        //             Id = profileMeowId, 
        //             LoginAlias = "Meowtholomew III", 
        //             LoginPassword = "SecurePassword1!", 
        //             Email = "meowtholomew@catchat.com", 
        //             Gender = GenderSelect.Male, 
        //             ProfilePicId = 1, 
        //             FavoriteFoodId = 1 
        //         },
        //         new Profile 
        //         { 
        //             Id = profileGoldId, 
        //             LoginAlias = "Goldsworth", 
        //             LoginPassword = "SecurePassword2!", 
        //             Email = "goldsworth@catchat.com", 
        //             Gender = GenderSelect.Female, 
        //             ProfilePicId = 3, 
        //             FavoriteFoodId = 2 
        //         },
        //         new Profile 
        //         { 
        //             Id = profileJalaId, 
        //             LoginAlias = "Jalapeno", 
        //             LoginPassword = "SecurePassword3!", 
        //             Email = "jalapeno@catchat.com", 
        //             Gender = GenderSelect.Male, 
        //             ProfilePicId = 2, 
        //             FavoriteFoodId = 3 
        //         }
        //     );

        //     // 6. Seed Chat Messages
        //     modelBuilder.Entity<ChatMessage>().HasData(
        //         new ChatMessage 
        //         { 
        //             Id = msg1Id, 
        //             ChatRoomId = roomClosetId, 
        //             ProfileId = profileMeowId, 
        //             Message = "It's dark in here, but the blankets are incredibly soft.", 
        //             DateTimeSent = staticSeedTime 
        //         },
        //         new ChatMessage 
        //         { 
        //             Id = msg2Id, 
        //             ChatRoomId = roomClosetId, 
        //             ProfileId = profileGoldId, 
        //             Message = "Move over, you are hogging the best spot!", 
        //             DateTimeSent = staticSeedTime.AddMinutes(1) 
        //         },
        //         new ChatMessage 
        //         { 
        //             Id = msg3Id, 
        //             ChatRoomId = roomScratchpadId, 
        //             ProfileId = profileJalaId, 
        //             Message = "Has anyone tried the new cardboard flavor? It's amazing.", 
        //             DateTimeSent = staticSeedTime.AddMinutes(2) 
        //         }
        //     );
        // }
    }
}