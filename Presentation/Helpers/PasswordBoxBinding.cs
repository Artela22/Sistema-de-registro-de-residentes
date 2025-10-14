using System.Security;
using System.Windows;
using System.Windows.Controls;

namespace Presentation.Helpers
{
    /// <summary>
    /// Permite bindear PasswordBox.SecurePassword a una propiedad SecureString del ViewModel
    /// sin exponer Password como string en memoria.
    /// </summary>
    public static class PasswordBoxBinding
    {
        public static readonly DependencyProperty BindSecureProperty =
            DependencyProperty.RegisterAttached(
                "BindSecure",
                typeof(bool),
                typeof(PasswordBoxBinding),
                new PropertyMetadata(false, OnBindSecureChanged));

        public static bool GetBindSecure(DependencyObject obj) => (bool)obj.GetValue(BindSecureProperty);
        public static void SetBindSecure(DependencyObject obj, bool value) => obj.SetValue(BindSecureProperty, value);

        public static readonly DependencyProperty SecurePasswordProperty =
            DependencyProperty.RegisterAttached(
                "SecurePassword",
                typeof(SecureString),
                typeof(PasswordBoxBinding),
                new PropertyMetadata(null));

        public static SecureString GetSecurePassword(DependencyObject obj) => (SecureString)obj.GetValue(SecurePasswordProperty);
        public static void SetSecurePassword(DependencyObject obj, SecureString value) => obj.SetValue(SecurePasswordProperty, value);

        private static void OnBindSecureChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is not PasswordBox pb) return;

            if ((bool)e.NewValue)
            {
                pb.PasswordChanged += PasswordChanged;
                // Inicializa el SecureString en la DP si no existe
                if (GetSecurePassword(pb) == null)
                    SetSecurePassword(pb, new SecureString());
                SyncSecureString(pb);
            }
            else
            {
                pb.PasswordChanged -= PasswordChanged;
            }
        }

        private static void PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (sender is PasswordBox pb)
            {
                SyncSecureString(pb);
            }
        }

        private static void SyncSecureString(PasswordBox pb)
        {
            // Actualiza la DP SecurePassword con el contenido actual del PasswordBox
            var secure = new SecureString();
            foreach (var c in pb.Password)
                secure.AppendChar(c);
            secure.MakeReadOnly();
            SetSecurePassword(pb, secure);
        }
    }
}
