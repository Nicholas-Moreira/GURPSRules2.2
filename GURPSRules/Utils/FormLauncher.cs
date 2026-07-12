using System;
using System.Windows.Forms;

namespace GURPSRules.Utils
{
    public static class FormLauncher
    {
        public static void AbrirDialogo<T>() where T : Form, new()
        {
            try
            {
                using (var form = new T())
                {
                    form.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao abrir formulário {typeof(T).Name}: {ex.Message}");
            }
        }

        public static void AbrirForm<T>(Form owner = null) where T : Form, new()
        {
            try
            {
                var form = new T();
                if (owner != null) form.Owner = owner;
                form.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao abrir formulário {typeof(T).Name}: {ex.Message}");
            }
        }
    }
}
