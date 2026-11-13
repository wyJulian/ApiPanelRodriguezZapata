using Domain.Users;

namespace Application.Users
{
    public static class AccountLock
    {
        public const int MaxAttempts = 5;
        public static readonly TimeSpan LockTime = TimeSpan.FromMinutes(5);

        public static bool IsLocked(User user) => user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTime.UtcNow;

        public static void RegisterFailure(User user)
        {
            user.FailedLoginAttempts++;
            if (user.FailedLoginAttempts >= MaxAttempts)
            {
                user.LockoutEnd = DateTime.UtcNow.Add(LockTime);
                user.FailedLoginAttempts = 0;
            }
        }

        public static void Reset(User user)
        {
            user.FailedLoginAttempts = 0;
            user.LockoutEnd = null;
        }
    }
}
