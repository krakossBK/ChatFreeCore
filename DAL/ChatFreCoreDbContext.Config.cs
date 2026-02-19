using ChatFreeCore.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ChatFreeCore.DAL;

public partial class ChatFreCoreDbContext
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.UseCollation("Cyrillic_General_CI_AS");

        modelBuilder.Entity<DeletedMessage>(entity =>
        {
            entity.Property(e => e.MessageId).HasComment("Id комнаты сообщений в которой общаются Юзеры");

            // entity.HasOne(d => d.Message).WithMany(p => p.DeletedMessages)
            //     .HasForeignKey(d => d.MessageId)
            //     .OnDelete(DeleteBehavior.ClientSetNull)
            //     .HasConstraintName("DeletedMessages_Messages_FK");
            //
            // entity.HasOne(d => d.Room).WithMany(p => p.DeletedMessages)
            //     .HasForeignKey(d => d.RoomId)
            //     .OnDelete(DeleteBehavior.ClientSetNull)
            //     .HasConstraintName("DeletedMessages_Roums_FK");
            //
            // entity.HasOne(d => d.User).WithMany(p => p.DeletedMessages)
            //     .HasForeignKey(d => d.UserId)
            //     .OnDelete(DeleteBehavior.ClientSetNull)
            //     .HasConstraintName("DeletedMessages_Users_FK");
        });

        modelBuilder.Entity<DialogInfo>(entity =>
        {
            entity.Property(e => e.ShowMessagesFromId).HasComment("Id комнаты сообщений в которой общаются Юзеры");
        });

        modelBuilder.Entity<Room>(entity => { entity.ToTable("Roums"); });
        modelBuilder.Entity<Message>(entity =>
        {
            // entity.HasQueryFilter(e => e.IsDeleted == false);

            entity.HasKey(e => e.Id).HasName("PK_Messages4");

           // entity.HasIndex(e => e, "Messages_RoomId_IDX");

            entity.Property(e => e.Date).HasColumnName("Created");
            entity.Property(e => e.IsRequestRegularClientStatus).HasComment("Статус принятого решения по запросу на добавление в Партнеры\r\nSent = 1 (Запрос отправлен),\r\nDenied = 2 (Отказано),\r\nConfirmed = 3 (Запрос подтвержден),\r\nIsDelete = 4 (Пользователь удалил самостоятельно клиента из списка Партнеров),\r\nDeleteRequest = 5 (Запрос на добавление в партнеры удален инициатором запроса)");
            entity.Property(e => e.MessageStatusId).HasComment("статус Сообщения\r\nотправлено   (sent) = 0\r\nдоставлено    (delivered) = 1\r\nпрочитано     (readed) = 2");
            entity.Property(e => e.RequestProfileUserId).HasComment("Id Пользователя который отправил Запрос на добавление  в Постоянные Клиенты для получателя этого Сообщения (RecipientId)");
            //entity.Property(e => e.RoomId).HasComment("Id комнаты сообщений в которой общаются Юзеры \r\nпример - from 50, to 32, ad 0");
           
        });

        modelBuilder.Entity<PushClient>(entity =>
        {
            entity.Property(e => e.Client);
            entity.Property(e => e.P256DH).HasColumnName("P256DH");
        });
      
        modelBuilder.Entity<Room>(entity =>
        {
            entity.Property(e => e.Created).HasColumnType("datetime");
            entity.Property(e => e.RoomName)
                .HasMaxLength(40);
        });

        modelBuilder.Entity<UserLoginEvent>(entity =>
        {
            entity.Property(e => e.BrowserName).HasMaxLength(1000);
            entity.Property(e => e.Created).HasColumnType("datetime");
            entity.Property(e => e.IP).HasMaxLength(15).HasColumnName("IP");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}