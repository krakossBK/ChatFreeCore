using ChatFreeCore.Models.Entities;
using Mapster;

namespace ChatFreeCore
{
    public class Mapping : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<Companion, int>()
           .MapWith(e => e.UserId);
        }
        public static string GetUserEmailConfirmedString(User user) =>
          user.EmailConfirmed
              ? "email confirmed"
              : "email not confirmed";
    }
}
