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

    }
}