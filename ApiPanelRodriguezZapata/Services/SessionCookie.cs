namespace ApiPanelRodriguezZapata.Services
{
    public static class SessionCookie
    {
        public const string Name = "pz_session";
        public const string RequestedWithHeader = "X-Requested-With";
        public const string RequestedWithValue = "pz";

        public static void Append(HttpResponse response, string token, DateTime expiresAt, bool secure)
        {
            response.Cookies.Append(Name, token, Options(secure, new DateTimeOffset(DateTime.SpecifyKind(expiresAt, DateTimeKind.Utc))));
        }

        public static void Delete(HttpResponse response, bool secure)
        {
            response.Cookies.Delete(Name, Options(secure, null));
        }

        private static CookieOptions Options(bool secure, DateTimeOffset? expires) => new()
        {
            HttpOnly = true,
            Secure = secure,
            SameSite = SameSiteMode.Lax,
            Path = "/",
            Expires = expires
        };
    }
}
