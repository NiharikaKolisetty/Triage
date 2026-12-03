namespace Triage.Infrastructure.Constants;

public static class DatabaseConstants
{
    public const string DefaultSchema = "dbo";
    public const string UsersTable = "Users";

    public static class UserColumns
    {
        public const int NameMaxLength = 120;
        public const int EmailMaxLength = 256;
        public const int PasswordHashMaxLength = 256;
        public const int RoleMaxLength = 32;
        public const int PasswordResetTokenHashMaxLength = 256;
    }
}