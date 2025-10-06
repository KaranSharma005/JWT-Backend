namespace JWT_Backend.Modals
{
    public class RegisterModal
    {
        public string name { get; set; }
        public string email { get; set; }
        public string password { get; set; }
        public string confirmPassword { get; set; }
    }

    public class LoginModal
    {
        public string email { get; set; }
        public string password { get; set; }
    }
}
