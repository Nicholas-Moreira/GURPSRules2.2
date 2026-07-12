using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using Newtonsoft.Json;
using System.Globalization;
using System.Linq;

namespace GURPSRules
{
    public partial class FormNPCsAleatorios : Form
    {
        private readonly Random random = new Random();
        DataSet dsBase, dsTraits;
        DataTable periciasMedievaisComuns;
        DataTable periciasCyberpunkComuns;
        DataTable periciasMedievaisCombate;
        DataTable periciasCyberpunkCombate;
        NumberFormatInfo nfi = new NumberFormatInfo();
        double pesoTotal = 0, custoTotal = 0;
        int db = 0;
        private decimal minABAnterior;
        private decimal maxABAnterior;

        public FormNPCsAleatorios()
        {
            InitializeComponent();

            nfi.NumberGroupSeparator = ",";
            nfi.NumberDecimalSeparator = ".";

            String arquivoBase = string.Format("{0}\\config\\base.json", Directory.GetCurrentDirectory());
            String arquivoTraits = string.Format("{0}\\config\\traits.json", Directory.GetCurrentDirectory());

            string jsonBase = (new System.Net.WebClient()).DownloadString(arquivoBase);
            string jsonTraits = (new System.Net.WebClient()).DownloadString(arquivoTraits);
            dsBase = JsonConvert.DeserializeObject<DataSet>(jsonBase);
            dsTraits = JsonConvert.DeserializeObject<DataSet>(jsonTraits); // Atenção ao "menos" da pontuação das Desvantagens: é um char estranho e precisa ser substituido no json!

            periciasMedievaisComuns = dsTraits.Tables["Pericias"].Select("Tipo <> 'Combate' AND Tipo <> 'Mestre' AND [Usado para] <> 'Não usar' AND Tipo <> 'Inato' AND Tempo <> 'Cyberpunk'").CopyToDataTable();
            periciasCyberpunkComuns = dsTraits.Tables["Pericias"].Select("Tipo <> 'Combate' AND Tipo <> 'Mestre' AND [Usado para] <> 'Não usar' AND Tipo <> 'Inato' AND Tempo <> 'Medieval'").CopyToDataTable();
            periciasMedievaisCombate = dsTraits.Tables["Pericias"].Select("Tipo = 'Combate' AND [Usado para] <> 'Não usar' AND Tempo <> 'Cyberpunk'").CopyToDataTable();
            periciasCyberpunkCombate = dsTraits.Tables["Pericias"].Select("Tipo = 'Combate' AND [Usado para] <> 'Não usar' AND Tempo <> 'Medieval'").CopyToDataTable();
        }

        private string buscaObjetos(Pericia pericia)
        {
            string resultado = "";
            List<DataRow> resultados = new List<DataRow>();

            if (pericia.Nome.ToLower() == "broquel" || pericia.Nome.ToLower() == "escudo" || pericia.Nome.ToLower() == "capa")
            {
                DataRow[] encontrados = dsBase.Tables[1].Select("Nome LIKE '%" + pericia.Nome + "%'");
                if (encontrados.Length > 0)
                    resultados.AddRange(encontrados);
                else
                    MessageBox.Show("Não encontrei o objeto da perícia " + pericia.Nome);
            }
            else
            {
                for (int i = 2; i < 5; i++) // Armas tabelas
                {
                    foreach (string raw in pericia.Objetos.Split('!'))
                    {
                        string o = raw.Trim();
                        if (string.IsNullOrEmpty(o) || o == "fio") continue;

                        DataRow[] encontrados = null;

                        if (o.Contains(":"))
                        {
                            string conjunto = o.Replace(":", "");
                            encontrados = rbMedieval.Checked
                                ? dsBase.Tables[i].Select("Conjunto LIKE '%" + conjunto + "%' AND (NT = '0' OR NT = '1' OR NT = '2' OR NT = '3')")
                                : dsBase.Tables[i].Select("Conjunto LIKE '%" + conjunto + "%'");
                        }
                        else
                        {
                            encontrados = dsBase.Tables[i].Select("Nome LIKE '%" + o + "%'");
                        }

                        if (encontrados.Length > 0)
                            resultados.AddRange(encontrados);
                    }
                }
            }

            if (resultados.Count == 0)
                return ""; // sem resultado

            DataRow linha = resultados[random.Next(resultados.Count)];

            if (pericia.Nome.ToLower() == "broquel" || pericia.Nome.ToLower() == "escudo" || pericia.Nome.ToLower() == "capa")
            {
                string nome = linha[1].ToString();
                string DB = linha[2].ToString();
                double custo = Convert.ToDouble(linha[3], nfi);
                double peso = Convert.ToDouble(linha[4], nfi);
                string RD = linha[5].ToString();
                string HP = linha[6].ToString();
                db = Convert.ToInt16(DB);

                custoTotal += custo;
                pesoTotal += peso;

                resultado += nome + ": DB " + DB + "|RD " + RD + "|HP " + HP + ": $" + custo + " / " + peso + "kg\n";
            }
            else
            {
                for (int i = 2; i < 5; i++)
                {
                    string nome = linha[3].ToString();
                    string conjunto = linha[2].ToString();

                    DataRow[] detalhados = dsBase.Tables[i].Select("Nome LIKE '%" + nome.Trim() + "%' AND Conjunto LIKE '%" + conjunto.Trim() + "%'");
                    if (detalhados.Length == 0) continue;

                    double custo = Convert.ToDouble(linha[6], nfi);
                    double peso = Convert.ToDouble(linha[7], nfi);

                    string danoFinal = "";
                    foreach (DataRow drr in detalhados)
                    {
                        string tipo = drr[5].ToString();
                        string dano = drr[4].ToString();
                        danoFinal += "|" + dano + " " + tipo;
                    }

                    if (danoFinal.StartsWith("|"))
                        danoFinal = danoFinal.Substring(1);

                    custoTotal += custo;
                    pesoTotal += peso;
                    resultado += nome + ": " + danoFinal + ": $" + custo + " / " + peso + "kg\n";
                    break;
                }
            }

            return resultado;
        }
        private Pericia selecionaPericia(string tipoP, decimal dx, decimal iq, decimal ht, decimal per, decimal vont)
        {
            Random rnd = random;
            DataTable dt = null;

            if (tipoP == "CComum") dt = periciasCyberpunkComuns;
            else if (tipoP == "CCombate") dt = periciasCyberpunkCombate;
            else if (tipoP == "MComum") dt = periciasMedievaisComuns;
            else if (tipoP == "MCombate") dt = periciasMedievaisCombate;

            DataRow dr = dt.Rows[rnd.Next(dt.Rows.Count)];
            string nome = dr["Nome"].ToString();
            string tipo = dr["Tipo"].ToString().ToLower();
            string custo = dr["Custo"].ToString();
            string usadopara = dr["Usado Para"].ToString().ToLower();
            string tempo = dr["Tempo"].ToString().ToLower();
            string objetos = dr["Objetos"].ToString().ToLower();

            string atributo = custo.Split(' ')[0];
            string dificuldade = custo.Split(' ')[1];

            int nhAtributo = 10;
            if (atributo == "DX") nhAtributo = (int)dx;
            else if (atributo == "IQ") nhAtributo = (int)iq;
            else if (atributo == "HT") nhAtributo = (int)ht;
            else if (atributo == "Per") nhAtributo = (int)per;
            else if (atributo.Contains("Von")) nhAtributo = (int)vont;

            int desloc = 0;
            if (dificuldade == "F" || dificuldade == "E") desloc = 0;
            else if (dificuldade == "M" || dificuldade == "A") desloc = 1;
            else if (dificuldade == "D" || dificuldade == "H") desloc = 2;
            else if (dificuldade == "MD" || dificuldade == "VH") desloc = 3;

            int nhMinimo = nhAtributo - desloc;

            // Restrições do usuário
            int nhMinConfig = (int)Math.Max(nudNHMinPericias.Value, nhMinimo + 1);
            int nhMaxConfig = (int)nudNHMaxPericias.Value;

            // Tentativa de NH dentro da faixa
            int nh = nhMinConfig;
            int tentativas = 0;
            int limite = 1000;

            do
            {
                nh = rnd.Next(3, 19); // 3d6 range
                tentativas++;

                if (tentativas >= limite)
                {
                    // Fallback seguro
                    nh = Math.Min(nhMaxConfig, Math.Max(nhMinConfig, nhMinimo + 1));
                    break;
                }
            }
            while (nh < nhMinConfig || nh > nhMaxConfig);

            int dif = nh - nhAtributo + desloc;
            int[] escala = { 1, 2, 4, 8, 12, 16, 20, 24, 28, 32, 36, 40 };
            int pontosGastos = (dif >= 0 && dif < escala.Length) ? escala[dif] : 0;

            return new Pericia(dt.Rows.IndexOf(dr), nome, tipo, custo, usadopara, tempo, nh, pontosGastos, objetos);
        }
        private void btnGerar_Click(object sender, EventArgs e)
        {
            //if (!ValidarParametros()) return;

            btnGerar.Enabled = false;
            tbxLog.Clear();

            int numPersonagens = (int)nudPersonagens.Value;

            for (int i = 0; i < numPersonagens; i++)
            {
                lblStatus.Text = "Gerando personagem " + (i + 1);
                Application.DoEvents();

                // Reset variáveis acumuladoras
                custoTotal = 0;
                pesoTotal = 0;
                db = 0;

                // Rolagem de nome
                string nome = GerarNome();

                // Atributos básicos
                string atributos = "";
                string gdp = "", bal = "";
                string complemento = "";
                decimal st = 10, dx = 10, iq = 10, ht = 10, per = 10, vont = 10, pv = 10, fad = 10;
                int custoAB = 0;

                GerarAtributosBasicos(ref atributos, ref gdp, ref bal, ref st, ref dx, ref iq, ref ht, ref per, ref vont, ref pv, ref fad, ref custoAB);
                complemento = "\nVel. Basica: " + String.Format("{0:0.00}", Gurps.VelocidadeBasica(ht, dx)) + "\t GdP: " + gdp + " \tGeB: " + bal;

                // Defesas
                int esquiva = (int)Math.Floor((double)(Gurps.VelocidadeBasica(ht, dx) + 3));
                string defesas = "", apar = "", bloq = "";

                // Traits
                string vant = "", desv = "";
                int custoV = 0, custoD = 0;
                int qtdVant = (int)nudVantagens.Value;
                int qtdDesv = (int)nudDesvantagens.Value;

                GerarListaTraits("Vantagens", qtdVant, "mundano", out vant, out custoV);
                GerarListaTraits("Desvantagens", qtdDesv, "mundano", out desv, out custoD);

                if (vant.Contains("Reflexos")) esquiva++;
                if (vant.Contains("Esquiva Ampliada")) esquiva++;

                // Perícias + Armas
                string pericias = "", armas = "";
                int custoP = 0;

                GerarPericiasCompleto(
                    rbCyberpunk.Checked ? "Cyberpunk" : "Medieval",
                    dx, iq, ht, per, vont,
                    vant, gdp, bal,
                    out pericias, out armas,
                    out apar, out bloq,
                    out custoP);

                // Cálculo de defesa final
                string esquivaStr = esquiva.ToString();
                int redCarga = Gurps.RedutorCarga(st, (decimal)pesoTotal);
                if (redCarga != 0)
                    esquivaStr += " (-carga=" + (esquiva + redCarga) + ")";

                if ((armas.ToLower().Contains("escudo") || armas.ToLower().Contains("broquel") || armas.ToLower().Contains("capa")) && db > 0)
                    bloq += "(+DB=" + (Convert.ToInt32(bloq.Split(' ').Last()) + db) + ")";

                defesas = "Esquiva: " + esquivaStr + "      Aparar: " + (apar == "" ? "0" : apar) + "      Bloqueio: " + (bloq == "" ? "0" : bloq);

                // Proteções
                string prot = GerarProtecoes(rbMedieval.Checked, ref custoTotal, ref pesoTotal);

                // Equipamentos
                string equip = GerarEquipamentos(rbMedieval.Checked, ref custoTotal, ref pesoTotal);

                // Dinheiro
                double dinheiro = rbMedieval.Checked ? random.Next(10, 100) : random.Next(10, 1000);

                // Pontuação final
                int somaTotal = custoAB + custoV + custoD + custoP;

                // Exibição
                ExibirPersonagemNoLog(
                    nome, somaTotal, atributos, complemento,
                    defesas, vant, custoV, desv, custoD,
                    pericias, custoP, armas, prot, equip,
                    pesoTotal, custoTotal, dinheiro
                );
            }

            lblStatus.Text = numPersonagens + " personagem(ns) gerado(s) com sucesso.";
            btnGerar.Enabled = true;
        }
        private string calculaDano(string dano)
        {
            // Exemplo: "1d-2(cont)x1.5"
            int dados = 0;
            int soma = 0;
            string tipo = "";
            string adendo = "";

            if (!dano.Contains("d")) return dano.Trim(); // não é formato esperado

            string[] partes = dano.Split('d');
            int.TryParse(partes[0], out dados);

            string mod = partes[1];
            string modificadores = mod;

            // Extrair tipo de dano (ex: contusão, cortante, etc)
            if (mod.Contains("("))
            {
                int ini = mod.IndexOf('(');
                int fim = mod.IndexOf(')');
                if (ini >= 0 && fim > ini)
                {
                    tipo = mod.Substring(ini, fim - ini + 1);
                }
            }

            // Extrair multiplicador (ex: x1.5)
            if (mod.Contains("x"))
            {
                string[] splitX = mod.Split('x');
                modificadores = splitX[0];
                adendo = "x" + splitX[1];
            }

            // Remove qualquer coisa entre parênteses
            modificadores = Regex.Replace(modificadores, @"\(.*?\)", "").Trim();

            // Soma dos modificadores numéricos (+2, -1 etc)
            if (!string.IsNullOrWhiteSpace(modificadores))
            {
                string[] tokens = modificadores.Replace("+", " +").Replace("-", " -").Trim().Split(' ');
                foreach (string token in tokens)
                {
                    int val = 0;
                    if (int.TryParse(token, out val))
                    {
                        soma += val;
                    }
                }

                // Adição de 1d se exceder +2
                if (soma > 2)
                {
                    dados += 1;
                    soma -= 2;
                }
            }

            string sinal = soma > 0 ? "+" : (soma < 0 ? "-" : "");
            string modFinal = soma != 0 ? sinal + Math.Abs(soma).ToString() : "";

            return string.Format("{0}d{1}{2}{3}", dados, modFinal, adendo, tipo);
        }
        private void btnLimpa_Click(object sender, EventArgs e)
        {
            tbxLog.Clear();
        }
        private void label5_MouseHover(object sender, EventArgs e)
        {
            MessageBox.Show("Observações:\n\nEstão sendo excluídas pericias do tipo 'Treinado por um Mestre', Ataques Inatos e Especiais\n\nTodo personagem possui Soco e Chute");
        }
        private void tbxBusca_TextChanged(object sender, EventArgs e)
        {
            string termo = tbxBusca.Text.Trim();
            int count = 0;

            // Limpa cores anteriores
            tbxLog.SelectAll();
            tbxLog.SelectionColor = tbxLog.ForeColor;

            if (termo.Length > 2)
            {
                int pos = 0;
                while ((pos = tbxLog.Find(termo, pos, RichTextBoxFinds.None)) >= 0)
                {
                    tbxLog.SelectionStart = pos;
                    tbxLog.SelectionLength = termo.Length;
                    tbxLog.SelectionColor = Color.Red;

                    pos += termo.Length;
                    count++;
                }

                lblStatus.Text = (count > 0)
                    ? count + " ocorrência(s) encontrada(s)."
                    : "Nenhuma ocorrência encontrada.";
            }
            else
            {
                lblStatus.Text = "";
            }
        }

        // funções novas, sugeridas pelo ChatGPT para reduzir btnGerar_Click

        // Usando out para devolver os valores diretamente, como ponteiros, já que return só permite devolver um, ou me forçaria 
        // a usar uma estrutura de dados qualquer. Daí retorno mesmo apenas uma string que será usada na resposta
        private string GerarNome()
        {
            string nome = "";
            Random rnd = random;

            if (rbHomens.Checked)
            {
                nome = dsTraits.Tables["NomesMasculinos"].Rows[rnd.Next(dsTraits.Tables["NomesMasculinos"].Rows.Count)][0].ToString()
                     + " " +
                       dsTraits.Tables["Sobrenomes"].Rows[rnd.Next(dsTraits.Tables["Sobrenomes"].Rows.Count)][0].ToString()
                     + " (M)";
            }
            else if (rbMulheres.Checked)
            {
                nome = dsTraits.Tables["NomesFemininos"].Rows[rnd.Next(dsTraits.Tables["NomesFemininos"].Rows.Count)][0].ToString()
                     + " " +
                       dsTraits.Tables["Sobrenomes"].Rows[rnd.Next(dsTraits.Tables["Sobrenomes"].Rows.Count)][0].ToString()
                     + " (F)";
            }
            else
            {
                bool masculino = rnd.Next(2) == 0;
                if (masculino)
                {
                    nome = dsTraits.Tables["NomesMasculinos"].Rows[rnd.Next(dsTraits.Tables["NomesMasculinos"].Rows.Count)][0].ToString()
                         + " " +
                           dsTraits.Tables["Sobrenomes"].Rows[rnd.Next(dsTraits.Tables["Sobrenomes"].Rows.Count)][0].ToString()
                         + " (M)";
                }
                else
                {
                    nome = dsTraits.Tables["NomesFemininos"].Rows[rnd.Next(dsTraits.Tables["NomesFemininos"].Rows.Count)][0].ToString()
                         + " " +
                           dsTraits.Tables["Sobrenomes"].Rows[rnd.Next(dsTraits.Tables["Sobrenomes"].Rows.Count)][0].ToString()
                         + " (F)";
                }
            }

            return nome;
        }

        private void GerarAtributosBasicos(
            ref string atributos, ref string gdp, ref string bal, ref decimal st, ref decimal dx, ref decimal iq,
            ref decimal ht, ref decimal per, ref decimal vont, ref decimal pv, ref decimal fad, ref int custoAB)
        {
            while (true)
            {
                atributos = "";
                custoAB = 0;
                gdp = bal = "";

                st = dx = iq = ht = per = vont = pv = fad = 0;

                // 1. Gera ST, DX, IQ, HT primeiro
                string[] principais = { "ST", "DX", "IQ", "HT" };
                foreach (string atr in principais)
                {
                    int valor = RolarAtributoSeguro();

                    int custo = 0;
                    if (atr == "ST")
                    {
                        st = valor;
                        Gurps.DanoBasico db = Gurps.DanoBasicoPorST(valor);
                        gdp = db.GdP;
                        bal = db.GeB;
                        custo = 10 * (valor - 10);
                    }
                    else if (atr == "DX")
                    {
                        dx = valor;
                        custo = 20 * (valor - 10);
                    }
                    else if (atr == "IQ")
                    {
                        iq = valor;
                        custo = 20 * (valor - 10);
                    }
                    else if (atr == "HT")
                    {
                        ht = valor;
                        custo = 10 * (valor - 10);
                    }

                    custoAB += custo;
                    atributos += atr + " " + valor + "     ";
                }

                // 2. Gera Vont, Per, Fad, PV depois
                string[] derivados = { "Vont", "Per", "Fad", "PV" };
                foreach (string atr in derivados)
                {
                    int valor = 0;
                    int tentativas = 0;
                    const int limite = 1000;

                    while (tentativas < limite)
                    {
                        valor = RolarAtributoSeguro();

                        if (ckABMaioresOriginal.Checked)
                        {
                            if ((atr == "Vont" || atr == "Per") && valor < iq) { tentativas++; continue; }
                            if (atr == "PV" && valor < st) { tentativas++; continue; }
                            if (atr == "Fad" && valor < ht) { tentativas++; continue; }
                        }

                        break;
                    }

                    int custo = 0;
                    if (atr == "Vont")
                    {
                        vont = valor;
                        custo = 5 * (valor - (int)iq);
                    }
                    else if (atr == "Per")
                    {
                        per = valor;
                        custo = 5 * (valor - (int)iq);
                    }
                    else if (atr == "Fad")
                    {
                        fad = valor;
                        custo = 3 * (valor - (int)ht);
                    }
                    else if (atr == "PV")
                    {
                        pv = valor;
                        custo = 2 * (valor - (int)st);
                    }

                    custoAB += custo;
                    atributos += atr + " " + valor + "     ";
                }

                // Pensar melhor! Ele está fazendo personagens com mais de 100 pontos nos atributos basicos, e dando loop
                // infinito aqui
                //----
                //if (ckLimite100.Checked && custoAB > 100)
                //    continue;

                break;
            }
        }

        private void GerarListaTraits(string tabela, int maxQtd, string tipoFiltro, out string lista, out int custoTotal)
        {
            lista = "";
            custoTotal = 0;
            int adicionados = 0;
            HashSet<string> usados = new HashSet<string>();

            while (adicionados < maxQtd)
            {
                int index = random.Next(dsTraits.Tables[tabela].Rows.Count);
                DataRow row = dsTraits.Tables[tabela].Rows[index];

                string nome = row["Nome portugues"].ToString();
                string tipo = row["Tipo"].ToString().ToLower();
                string custoRaw = row["Custo"].ToString();
                string custoLimpo = custoRaw.Split(new[] { '/', ' ' })[0].Replace(",", "").Replace("*", "").Trim();

                // Ignorar variáveis, tipos errados, duplicados, ou "treinado"
                if (custoRaw.ToLower().Contains("variável") ||
                    tipo != tipoFiltro ||
                    usados.Contains(nome.ToLower()) ||
                    nome.ToLower().Contains("treinado") ||
                    nome.ToLower().Contains("mestre"))
                {
                    continue;
                }

                // Adiciona nível 1 se tiver "nível"
                if (custoRaw.ToLower().Contains("nível") || custoRaw.ToLower().Contains("nivel"))
                    nome += " 1";

                int custo;
                if (!int.TryParse(custoLimpo, out custo)) continue;

                usados.Add(nome.ToLower());
                lista = nome + " [" + custo + "]\n" + lista;
                custoTotal += custo;
                adicionados++;
            }
        }

        private void GerarPericiasCompleto(
            string contexto,
            decimal dx, decimal iq, decimal ht, decimal per, decimal vont,
            string vantagens, string gdp, string bal,
            out string pericias, out string armas,
            out string apar, out string bloq,
            out int custoTotalPericias)
        {
            pericias = "";
            armas = "";
            apar = "";
            bloq = "";
            custoTotalPericias = 0;

            List<int> indicesUsados = new List<int>();
            bool isCyberpunk = contexto == "Cyberpunk";

            int comuns = Convert.ToInt32(nudPericiasComuns.Value);
            int combate = Convert.ToInt32(nudPericiasCombate.Value);

            // Comuns
            int p = 0;
            while (p < comuns)
            {
                Pericia pericia = selecionaPericia(isCyberpunk ? "CComum" : "MComum", dx, iq, ht, per, vont);
                if (!indicesUsados.Contains(pericia.Indice))
                {
                    indicesUsados.Add(pericia.Indice);
                    pericias += pericia.ToString() + "\n";
                    custoTotalPericias += pericia.PontosGastos;
                    p++;
                }
            }

            // Combate
            p = 0;
            indicesUsados.Clear();
            while (p < combate)
            {
                Pericia pericia = selecionaPericia(isCyberpunk ? "CCombate" : "MCombate", dx, iq, ht, per, vont);
                if (!indicesUsados.Contains(pericia.Indice))
                {
                    indicesUsados.Add(pericia.Indice);
                    pericias += pericia.ToString() + "\n";
                    custoTotalPericias += pericia.PontosGastos;

                    // Armas
                    if (!string.IsNullOrEmpty(pericia.Objetos))
                    {
                        string obj = buscaObjetos(pericia);
                        if (!string.IsNullOrEmpty(obj))
                            armas += obj;
                    }

                    // Defesa ativa
                    if (pericia.UsadoPara == "bloqueio")
                    {
                        double bloqBase = Math.Floor(pericia.NH / 2.0) + 3;
                        if (vantagens.Contains("Reflexos")) bloqBase += 1;
                        if (vantagens.Contains("Bloqueio Ampliado")) bloqBase += 1;
                        bloq = "(" + pericia.Nome + ") " + bloqBase;
                    }
                    else if (pericia.UsadoPara == "aparar")
                    {
                        double aparBase = Math.Floor(pericia.NH / 2.0) + 3;
                        string nome = pericia.Nome.ToLower();
                        if (nome == "faca") aparBase -= 1;
                        else if (nome == "bastão") aparBase += 2;
                        if (vantagens.Contains("Reflexos")) aparBase += 1;
                        if (vantagens.Contains("Bloqueio Ampliado")) aparBase += 1;
                        apar = "(" + pericia.Nome + ") " + aparBase;
                    }

                    p++;
                }
            }

            // Soco e Chute
            DataRow[] corpoACorpo = dsBase.Tables["ArmasMao"].Select("Nome = 'Soco' OR Nome = 'Chute'");
            foreach (DataRow row in corpoACorpo)
            {
                string nome = row["Nome"].ToString();
                string dano = row["Dano"].ToString();
                string tipo = row["Tipo"].ToString();

                if (pericias.ToLower().Contains("caratê") ||
                    pericias.ToLower().Contains("boxe") && nome.ToLower() == "soco" ||
                    pericias.ToLower().Contains("briga"))
                {
                    dano += "+1";
                }

                armas += nome + ": " + dano + " " + tipo + "\n";
            }

            // Alinhar danos das armas (GdP / GeB)
            string armasFinal = "";
            foreach (string linha in armas.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries))
            {
                if (!linha.Contains(":")) continue;
                string[] partes = linha.Split(':');
                string nome = partes[0].Trim();
                string danoRaw = partes[1].Trim();

                string custoPeso = (partes.Length > 2) ? partes[2].Trim() : "";
                string danoFinal = "";

                foreach (string trecho in danoRaw.Split('|'))
                {
                    string[] dp = trecho.Trim().Split(' ');
                    if (dp.Length < 2) continue;

                    string baseDano = dp[0];
                    string tipoDano = dp[1];
                    string convertido = baseDano;

                    if (baseDano.Contains("GdP"))
                        convertido = baseDano.Replace("GdP", gdp);
                    else if (baseDano.Contains("GeB"))
                        convertido = baseDano.Replace("GeB", bal);

                    string calc = calculaDano(convertido);
                    danoFinal += "|" + calc + " " + tipoDano;
                }

                if (danoFinal.StartsWith("|"))
                    danoFinal = danoFinal.Substring(1);

                armasFinal += nome + ": " + danoFinal + (string.IsNullOrEmpty(custoPeso) ? "" : "\t" + custoPeso) + "\n";
            }

            armas = armasFinal;
        }

        private string GerarProtecoes(bool medieval, ref double custoTotal, ref double pesoTotal)
        {
            string protecao = "";
            int quantidade = random.Next(1, 4); // 1 a 3 peças de armadura
            int count = 0;
            string locaisUsados = "";

            while (count < quantidade)
            {
                int index = random.Next(dsBase.Tables["Armaduras"].Rows.Count);
                DataRow row = dsBase.Tables["Armaduras"].Rows[index];

                string nome = row["Nome"].ToString();
                string ntStr = row["NT"].ToString();
                string tipo = row["Conjunto"].ToString();
                string local = row["Local"].ToString();
                string rd = row["RD"].ToString();

                if (ntStr == "^") ntStr = "11";
                int nt;
                if (!int.TryParse(ntStr, out nt)) continue;

                // Filtro de NT
                if (medieval && nt > 3) continue;
                if (!medieval && nt < 4) continue;

                double custo = Convert.ToDouble(row["Custo"], nfi);
                double peso = Convert.ToDouble(row["Peso"], nfi);

                // Conjuntos completos só podem entrar sozinhos
                if (local.ToLower().Contains("completo") || local.ToLower().Contains("inteiro"))
                {
                    if (count > 0) continue;
                    count = quantidade; // força sair do loop depois
                }
                else
                {
                    // Evita sobreposição de locais
                    string[] partes = local.ToLower().Split(' ');
                    bool conflito = false;
                    foreach (string parte in partes)
                    {
                        if (locaisUsados.Contains(parte))
                        {
                            conflito = true;
                            break;
                        }
                    }
                    if (conflito) continue;
                    locaisUsados += " " + local;
                }

                // Evita repetição literal
                if (protecao.Contains(nome)) continue;

                protecao += nome + ": RD " + rd + " (" + local + ")\t $" + custo + " / " + peso + "kg\n";

                custoTotal += custo;
                pesoTotal += peso;
                count++;
            }

            return protecao;
        }

        private string GerarEquipamentos(bool medieval, ref double custoTotal, ref double pesoTotal)
        {
            string equipamentos = "";
            int qtd = random.Next(1, 6); // 1 a 5 objetos
            int adicionados = 0;

            while (adicionados < qtd)
            {
                int index = random.Next(dsBase.Tables["Equipamentos"].Rows.Count);
                DataRow row = dsBase.Tables["Equipamentos"].Rows[index];

                if (row["Custo"] == DBNull.Value || row["Peso"] == DBNull.Value)
                    continue;

                string ntStr = row["NT"].ToString();
                if (ntStr == "^") ntStr = "11";

                int nt;
                if (!int.TryParse(ntStr, out nt)) continue;

                if (medieval && nt > 3) continue;
                if (!medieval && nt < 4) continue;

                string nome = row["Nome"].ToString();
                double custo = Convert.ToDouble(row["Custo"], CultureInfo.InvariantCulture);
                double peso = Convert.ToDouble(row["Peso"], CultureInfo.InvariantCulture);

                if (peso > 30) continue; // Apenas itens portáteis

                equipamentos += nome + "\t $" + custo + " / " + peso + "Kg\n";

                custoTotal += custo;
                pesoTotal += peso;
                adicionados++;
            }

            return equipamentos;
        }

        private void nudMinAB_ValueChanged(object sender, EventArgs e)
        {
            if (nudMaxAB.Value - nudMinAB.Value < 3)
            {
                MessageBox.Show("A diferença entre o mínimo e máximo de atributos deve ser de pelo menos 3 pontos.", "Faixa inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudMinAB.Value = minABAnterior;
            }
            else
            {
                minABAnterior = nudMinAB.Value;
            }
        }

        private void nudMaxAB_ValueChanged(object sender, EventArgs e)
        {
            if (nudMaxAB.Value - nudMinAB.Value < 3)
            {
                MessageBox.Show("A diferença entre o máximo e mínimo de atributos deve ser de pelo menos 3 pontos.", "Faixa inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudMaxAB.Value = maxABAnterior;
            }
            else
            {
                maxABAnterior = nudMaxAB.Value;
            }
        }

        private int RolarAtributoSeguro()
        {
            int tentativas = 0;
            int limite = 1000;
            int min = (int)nudMinAB.Value;
            int max = (int)nudMaxAB.Value;

            while (tentativas < limite)
            {
                int valor = random.Next(1, 7) + random.Next(1, 7) + random.Next(1, 7);
                if (valor >= min && valor <= max)
                    return valor;

                tentativas++;
            }

            // Fallback se falhar após 1000 tentativas
            return (min + max) / 2;
        }
        private void FormNPCsAleatorios_Load(object sender, EventArgs e)
        {
            minABAnterior = nudMinAB.Value;
            maxABAnterior = nudMaxAB.Value;
        }

        private void ExibirPersonagemNoLog(
            string nome, int pontuacaoTotal, string atributos, string complementoAtributos,
            string defesas, string vantagens, int custoV, string desvantagens, int custoD,
            string pericias, int custoP, string armas, string protecao, string equipamentos,
            double pesoTotal, double custoTotal, double dinheiro)
                {
                    tbxLog.AppendText(nome, Color.Black, false);
                    tbxLog.AppendText(" [" + pontuacaoTotal + "]", Color.Blue, true);
                    tbxLog.AppendText("", Color.Black, true);

                    tbxLog.AppendText(atributos + "[" + (pontuacaoTotal - custoD - custoV - custoP) + "]", Color.Black, false);
                    tbxLog.AppendText(complementoAtributos, Color.Black, true);

                    tbxLog.AppendText(defesas, Color.Green, true);
                    tbxLog.AppendText("", Color.Green, true);

                    tbxLog.AppendText("Vantagens [" + custoV + "]", Color.Black, true);
                    tbxLog.AppendText(vantagens, Color.Blue, true);

                    tbxLog.AppendText("Desvantagens [" + custoD + "]", Color.Black, true);
                    tbxLog.AppendText(desvantagens, Color.Red, true);

                    tbxLog.AppendText("Perícias [" + custoP + "]", Color.Black, true);
                    tbxLog.AppendText(pericias, Color.Blue, true);

                    tbxLog.AppendText("Armas:\n", Color.Black, false);
                    tbxLog.AppendText(armas, Color.Brown, true);

                    tbxLog.AppendText("Roupas e Proteções:\n", Color.Black, false);
                    tbxLog.AppendText(protecao, Color.Brown, true);

                    tbxLog.AppendText("Objetos Pessoais:\n", Color.Black, false);
                    tbxLog.AppendText(equipamentos, Color.Brown, true);

                    tbxLog.AppendText("Peso Total: " + pesoTotal + "Kg\n", Color.Black, false);
                    tbxLog.AppendText("Custo Total: $" + custoTotal + "\n", Color.Black, false);
                    tbxLog.AppendText("Dinheiro: $" + dinheiro + "\n", Color.Black, false);

                    for (int i = 0; i < 200; i++) tbxLog.AppendText("-", Color.Black, false);
                    tbxLog.AppendText("-", Color.Black, true);

                    tbxLog.ScrollToCaret();
                }

        class Pericia
        {
            public Pericia() { }
            public Pericia(int indice, string nome, string tipo, string custo, string usadopara, string tempo, int nh, int pontosgastos, string objetos)
            {
                Indice = indice;
                Nome = nome;
                Tipo = tipo;
                Custo = custo;
                UsadoPara = usadopara;
                Tempo = tempo;
                Atributo = custo.Split(' ')[1];
                Dificuldade = custo.Split(' ')[1];
                NH = nh;
                PontosGastos = pontosgastos;
                Objetos = objetos;
            }

            // Properties.
            public int Indice { get; set; }
            public int NH { get; set; }
            public string Nome { get; set; }
            public string Tipo { get; set; }
            public string Custo { get; set; }
            public string UsadoPara { get; set; }
            public string Tempo { get; set; }
            public string Atributo { get; set; }
            public string Dificuldade { get; set; }
            public int PontosGastos { get; set; }
            public string Objetos { get; set; }
            public override string ToString()
            {
                if (Tempo.ToLower().Contains("cyber"))
                    return Nome.Replace("/NT", "/NT8+") + " (" + Custo + ") " + " NH " + NH + " [" + PontosGastos + "]";
                else
                    return Nome.Replace("/NT", "/NT3") + " (" + Custo + ") " + " NH " + NH + " [" + PontosGastos + "]";
            }
        }
    }


    public static class RichTextBoxExtensions
    {
        public static void AppendText(this RichTextBox box, string text, Color color, bool AddNewLine = false)
        {
            if (AddNewLine)
            {
                text += Environment.NewLine;
            }

            box.SelectionStart = box.TextLength;
            box.SelectionLength = 0;

            box.SelectionColor = color;
            box.AppendText(text);
            box.SelectionColor = box.ForeColor;
        }
    }

}
