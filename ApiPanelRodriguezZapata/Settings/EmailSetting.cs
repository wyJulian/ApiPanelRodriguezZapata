namespace ApiPanelRodriguezZapata.Settings
{
    public class EmailSetting
    {
        public string Host { get; set; } = "smtp.gmail.com";
        public int Port { get; set; } = 587;
        public string User { get; set; } = "";
        public string Password { get; set; } = "";
        public string FromName { get; set; } = "Panel Rodríguez Zapata";
    }
}
