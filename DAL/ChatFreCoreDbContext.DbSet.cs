using ChatFreeCore.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ChatFreeCore.DAL;

public partial class ChatFreCoreDbContext
{
    public virtual DbSet<DeletedMessage> DeletedMessages { get; set; }

    public virtual DbSet<DialogInfo> DialogInfos { get; set; }

    public virtual DbSet<UserFile> Files { get; set; }
    
    public virtual DbSet<Log> Logs { get; set; }

    public virtual DbSet<Message> Messages { get; set; }    

    public virtual DbSet<PushClient> PushClients { get; set; }

    public virtual DbSet<Room> Roums { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserLoginEvent> UserLoginEvents { get; set; }
}