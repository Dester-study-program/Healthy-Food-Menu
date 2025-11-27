using System;

namespace KursFinal
{
    public static class AppTheme
    {
        public static bool IsDark { get; private set; } = false;
        public static event Action? ThemeChanged;

        public static void ToggleTheme()
        {
            IsDark = !IsDark;
            ThemeChanged?.Invoke();
        }
    }
}
