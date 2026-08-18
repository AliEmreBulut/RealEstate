using RealEstate_Dapper_Api.Enums;

namespace RealEstate_Dapper_Api.Helpers
{
    public static class RoleTypeHelper
    {
        public static RoleType Parse(object? roleValue)
        {
            if (roleValue == null)
                throw new InvalidOperationException("Rol değeri boş olamaz.");

            if (roleValue is byte b)
                return ToRoleType(b);

            if (roleValue is int i)
                return ToRoleType(i);

            var text = roleValue.ToString()?.Trim();
            if (string.IsNullOrEmpty(text))
                throw new InvalidOperationException("Rol değeri boş olamaz.");

            if (byte.TryParse(text, out var numeric))
                return ToRoleType(numeric);

            switch (text.ToLowerInvariant())
            {
                case "admin":
                    return RoleType.Admin;
                case "member":
                case "visitor":
                    return RoleType.Member;
                case "agent":
                case "manager":
                case "employee":
                    return RoleType.Agent;
            }

            throw new InvalidOperationException($"Desteklenmeyen rol değeri: {text}");
        }

        private static RoleType ToRoleType(int value)
        {
            switch (value)
            {
                case 1:
                    return RoleType.Admin;
                case 2:
                    return RoleType.Member;
                case 3:
                    return RoleType.Agent;
            }

            throw new InvalidOperationException($"Desteklenmeyen rol değeri: {value}");
        }
    }
}
