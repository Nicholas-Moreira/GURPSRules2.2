using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace GURPSRules.Managers
{
    public static class DynamicButtonBuilder
    {
        public static void CriarBotoes(
            IEnumerable<string> arquivos,
            Control painel,
            int maxLinhas,
            int largura,
            string prefixoNomeBotao,
            EventHandler eventoClick)
        {
            painel.Controls.Clear();

            int top = 5;
            int left = 5;
            int coluna = 1;
            int i = 1;

            foreach (string caminhoCompleto in arquivos)
            {
                string nome = System.IO.Path.GetFileNameWithoutExtension(caminhoCompleto);

                Button botao = new Button
                {
                    Name = $"{prefixoNomeBotao}{i}",
                    Text = nome,
                    Font = new Font(SystemFonts.DefaultFont.FontFamily, 7),
                    Size = new Size(largura, 23),
                    Left = left,
                    Top = top
                };

                botao.Click += eventoClick;
                painel.Controls.Add(botao);

                top += botao.Height + 2;

                if (i % maxLinhas == 0)
                {
                    top = 5;
                    left = (botao.Width * coluna) + 5;
                    coluna++;
                }

                i++;
            }
        }
    }
}
