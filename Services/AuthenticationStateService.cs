namespace App5.Services
{
    public class AuthenticationStateService
    {
        public bool IsAuthenticated { get; private set; } = false;
        public string UserName { get; private set; } = string.Empty;

        public event Action? OnChange;

        public void LogIn(string userName)
        {
            IsAuthenticated = true;
            UserName = userName;
            NotifyStateChanged();
        }

        public void LogOut()
        {
            IsAuthenticated = false;
            UserName = string.Empty;
            NotifyStateChanged();
        }

        private void NotifyStateChanged() => OnChange?.Invoke();
    }
}