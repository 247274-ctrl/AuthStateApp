namespace AuthStateApp.Services
{
    public class AuthenticationStateService
    {
        public bool IsAuthenticated { get; private set; }
        public string UserName { get; private set; } = "";

        public event Action? OnChange;

        public void LogIn(string userName = "Student User")
        {
            IsAuthenticated = true;
            UserName = userName;
            NotifyStateChanged();
        }

        public void LogOut()
        {
            IsAuthenticated = false;
            UserName = "";
            NotifyStateChanged();
        }

        private void NotifyStateChanged() => OnChange?.Invoke();
    }
}