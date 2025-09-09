namespace AniMarket_app.Bot
{
    public enum RegistrationStep { None, Username, Email, Password }
    public class RegistrationState
    {
        public RegistrationStep Step { get; set; } = RegistrationStep.None;
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
