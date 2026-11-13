namespace ApiPanelRodriguezZapata.Settings
{
    public class JwtSetting
    {
        public string Issuer { get; set; } = "PanelRodriguezZapata";
        public string Audience { get; set; } = "PanelRodriguezZapataWeb";
        public string Key { get; set; } = "";
        public int AccessTokenMinutes { get; set; } = 15;
        public int MaxSessionHours { get; set; } = 7;
    }
}
