using System;
using System.Collections.Generic;
using System.Text;

namespace FourStore.Ul.Helpers
{
    public static class Mensagens
    {
        public static void Erro(string texto)
        {
            MessageBox.Show(texto, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static void Sucesso(string texto)
        {
            MessageBox.Show(texto, "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

}
