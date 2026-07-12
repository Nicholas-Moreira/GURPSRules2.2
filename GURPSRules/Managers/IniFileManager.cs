using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace GURPSRules.Managers
{
    public static class IniFileManager
    {
        private static readonly string iniPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "gurps.ini");

        public static Dictionary<string, string> LoadIni()
        {
            var dict = new Dictionary<string, string>();

            if (!File.Exists(iniPath))
                return dict;

            var linhas = File.ReadAllLines(iniPath);

            foreach (var linha in linhas)
            {
                if (!linha.Contains("=")) continue;

                var partes = linha.Split(new[] { '=' }, 2);
                var chave = partes[0].Trim();
                var valor = partes[1].Trim();

                // Sobrescreve se a chave já existir (comportamento padrão de INI)
                dict[chave] = valor;
            }

            return dict;
        }

        public static string GetValue(string key)
        {
            var ini = LoadIni();
            return ini.ContainsKey(key) ? ini[key] : null;
        }

        public static void SetValue(string key, string value)
        {
            var linhas = File.Exists(iniPath)
                ? File.ReadAllLines(iniPath).ToList()
                : new List<string>();

            bool atualizada = false;

            for (int i = 0; i < linhas.Count; i++)
            {
                if (linhas[i].StartsWith(key + "=", StringComparison.OrdinalIgnoreCase))
                {
                    linhas[i] = key + "=" + value;
                    atualizada = true;
                    break;
                }
            }

            if (!atualizada)
                linhas.Add(key + "=" + value);

            File.WriteAllLines(iniPath, linhas);
        }

        public static void SetValueForKeyWithPrefix(string key, string prefix, string value)
        {
            var linhas = File.Exists(iniPath)
                ? File.ReadAllLines(iniPath).ToList()
                : new List<string>();

            bool encontrada = false;

            for (int i = 0; i < linhas.Count; i++)
            {
                if (linhas[i].StartsWith(key + "=", StringComparison.OrdinalIgnoreCase) &&
                    linhas[i].Contains(prefix))
                {
                    linhas[i] = key + "=" + value;
                    encontrada = true;
                    break;
                }
            }

            if (!encontrada)
                linhas.Add(key + "=" + value);

            File.WriteAllLines(iniPath, linhas);
        }
    }
}
