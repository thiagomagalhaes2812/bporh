namespace Quality.BpoRh.Infrastructure.Identity
{
    public static class PermissionConstants
    {
        // Claim type usado para permissões por cargo (role)
        public const string ClaimType = "perm";

        // Permissões padrão do MVP (podemos expandir facilmente)
        public const string UsersManage   = "Users.Manage";
        public const string RolesManage   = "Roles.Manage";
        public const string VacancyRead   = "Vacancy.Read";
        public const string VacancyWrite  = "Vacancy.Write";

        public static readonly string[] All = new[]
        {
            UsersManage, RolesManage, VacancyRead, VacancyWrite
        };

        // Cargos (roles)
        public const string SystemAdmin    = "SystemAdmin";
        public const string QualityRH      = "QualityRH";
        public const string ClientAdmin    = "ClientAdmin";
        public const string ClientRH       = "ClientRH";
        public const string ClientEmployee = "ClientEmployee";
    }
}
