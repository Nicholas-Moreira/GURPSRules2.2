using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace GURPSRules
{
    class Pericia
    {
        public Pericia() { }
        public Pericia(int indice, string nome, string tipo, string custo, string usadopara, string tempo, int nh, int pontosgastos)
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
        public override string ToString()
        { 
            if (Tempo.ToLower().Contains("cyber"))
                return Nome.Replace("/NT", "/NT8+") + " (" + Custo + ") " + " NH " + NH + " [" + PontosGastos + "]";
            else
                return Nome.Replace("/NT", "/NT3") + " (" + Custo + ") " + " NH " + NH + " [" + PontosGastos + "]";
        }
    }
    public partial class FormNPCsAleatorios : Form
    {
        DataSet dsBase, dsTraits;
        DataTable periciasMedievaisComuns;
        DataTable periciasCyberpunkComuns;
        DataTable periciasMedievaisCombate;
        DataTable periciasCyberpunkCombate;
        public FormNPCsAleatorios()
        {
            InitializeComponent();

            String arquivoBase = string.Format("{0}\\base.json", Directory.GetCurrentDirectory());
            String arquivoTraits = string.Format("{0}\\traits.json", Directory.GetCurrentDirectory());

            string jsonBase = (new System.Net.WebClient()).DownloadString(arquivoBase);
            string jsonTraits = (new System.Net.WebClient()).DownloadString(arquivoTraits);
            dsBase = JsonConvert.DeserializeObject<DataSet>(jsonBase);
            dsTraits = JsonConvert.DeserializeObject<DataSet>(jsonTraits); // Atenção ao "menos" da pontuação das Desvantagens: é um char estranho e precisa ser substituido no json!

            periciasMedievaisComuns = dsTraits.Tables["Pericias"].Select("Tipo <> 'Combate' AND Tipo <> 'Mestre' AND [Usado para] <> 'Não usar' AND Tipo <> 'Inato' AND Tempo <> 'Cyberpunk'").CopyToDataTable();
            periciasCyberpunkComuns = dsTraits.Tables["Pericias"].Select("Tipo <> 'Combate' AND Tipo <> 'Mestre' AND [Usado para] <> 'Não usar' AND Tipo <> 'Inato' AND Tempo <> 'Medieval'").CopyToDataTable();
            periciasMedievaisCombate = dsTraits.Tables["Pericias"].Select("Tipo = 'Combate' AND [Usado para] <> 'Não usar' AND Tempo <> 'Cyberpunk'").CopyToDataTable();
            periciasCyberpunkCombate = dsTraits.Tables["Pericias"].Select("Tipo = 'Combate' AND [Usado para] <> 'Não usar' AND Tempo <> 'Medieval'").CopyToDataTable();
        }

        // O lance é usar essa função para tirar a complexidade da seleção de pericias
        private Pericia selecionaPericia(string tipoP, decimal dx, decimal iq, decimal ht, decimal per, decimal vont)
        {
            int index = 0;
            Random rnd = new Random();
            DataTable dt = null;
            DataRow dr = null;

            if (tipoP == "CComum")
            {
                dt = periciasCyberpunkComuns.Copy();
            }
            else if (tipoP == "CCombate")
            {
                dt = periciasCyberpunkCombate.Copy();
            }
            else if (tipoP == "MComum")
            {
                dt = periciasMedievaisComuns.Copy();
            }
            else if (tipoP == "MCombate")
            {
                dt = periciasMedievaisCombate.Copy();
            }

            index = rnd.Next(0, dt.Rows.Count);
            dr = dt.Rows[index];

            String nome = dt.Rows[index][2].ToString();
            String tipo = dt.Rows[index][4].ToString().ToLower();
            String custo = dt.Rows[index][5].ToString();
            String atributo = custo.Split(' ')[0];
            String dificuldade = custo.Split(' ')[1];
            String usadopara = dt.Rows[index][6].ToString().ToLower();
            String tempo = dt.Rows[index][7].ToString().ToLower();

            int nhAtributo = 0, nhMinimo = 0;
            if (atributo == "DX") nhAtributo = Convert.ToInt16(dx);
            else if (atributo == "IQ") nhAtributo = Convert.ToInt16(iq);
            else if (atributo == "HT") nhAtributo = Convert.ToInt16(ht);
            else if (atributo == "Per") nhAtributo = Convert.ToInt16(per);
            else if (atributo.Contains("Von")) nhAtributo = Convert.ToInt16(vont);

            if (dificuldade == "F")
                nhMinimo = nhAtributo;
            else if (dificuldade == "M" || dificuldade == "A")
                nhMinimo = nhAtributo - 1;
            else if (dificuldade == "D" || dificuldade == "H")
                nhMinimo = nhAtributo - 2;
            else if (dificuldade == "MD" || dificuldade == "VH")
                nhMinimo = nhAtributo - 3;

            int nh = 0;
            while (true)
            {
                int dado1 = rnd.Next(1, 7);
                int dado2 = rnd.Next(1, 7);
                int dado3 = rnd.Next(1, 7);
                nh = dado1 + dado2 + dado3;

                if (nh < nudNHMinPericias.Value || nh > nudNHMaxPericias.Value || nh <= nhMinimo)
                    continue;
                else
                    break;
            }

            int pontosGastos = 0;
            int[] escala = { 1, 2, 4, 8, 12, 16, 20, 24, 28, 32, 36, 40 };

            int desloc = 0;
            if (dificuldade == "M" || dificuldade == "A")
                desloc = 1;
            else if (dificuldade == "D" || dificuldade == "H")
                desloc = 2;
            else if (dificuldade == "MD" || dificuldade == "VH")
                desloc = 3;

            int dif = nh - nhAtributo + desloc;

            pontosGastos = escala[dif];

            Pericia pericia = new Pericia(index, nome, tipo, custo, usadopara, tempo, nh, pontosGastos);

            return pericia;
        }

        private void btnGerar_Click(object sender, EventArgs e)
        {
            Random rnd = new Random();

            if (ckLimpar.Checked == true) btnLimpa_Click(null, null);

            for (int i = 0; i < Convert.ToInt16(nudPersonagens.Value); i++)
            {
                int custoAtributosBasicos = 0, custoV = 0, custoD = 0, custoP = 0; 

                /*
                 * Nome
                 */
                String nome = "";
                if (rbHomens.Checked == true)
                {
                    nome = dsTraits.Tables["NomesMasculinos"].Rows[rnd.Next(0, dsTraits.Tables["NomesMasculinos"].Rows.Count)][0].ToString() + " " + dsTraits.Tables["Sobrenomes"].Rows[rnd.Next(0, dsTraits.Tables["Sobrenomes"].Rows.Count)][0].ToString() + " (M)";
                }
                else if (rbMulheres.Checked == true)
                {
                    nome = dsTraits.Tables["NomesFemininos"].Rows[rnd.Next(0, dsTraits.Tables["NomesFemininos"].Rows.Count)][0].ToString() + " " + dsTraits.Tables["Sobrenomes"].Rows[rnd.Next(0, dsTraits.Tables["Sobrenomes"].Rows.Count)][0].ToString() + " (F)";
                }
                else
                {
                    int vez = rnd.Next(0, 2);
                    if (vez == 0)
                        nome = dsTraits.Tables["NomesMasculinos"].Rows[rnd.Next(0, dsTraits.Tables["NomesMasculinos"].Rows.Count)][0].ToString() + " " + dsTraits.Tables["Sobrenomes"].Rows[rnd.Next(0, dsTraits.Tables["Sobrenomes"].Rows.Count)][0].ToString() + " (M)";
                    else
                        nome = dsTraits.Tables["NomesFemininos"].Rows[rnd.Next(0, dsTraits.Tables["NomesFemininos"].Rows.Count)][0].ToString() + " " + dsTraits.Tables["Sobrenomes"].Rows[rnd.Next(0, dsTraits.Tables["Sobrenomes"].Rows.Count)][0].ToString() + " (F)";
                }

                /*
                 * Atributos básicos
                 */
                Decimal st, ht, dx, iq, vont, per, pv, fad;
                String atributos, bloq, apar, gdp, bal;

                while (true)
                {
                    st = 0; ht = 0; dx = 0; iq = 0; vont = 0; per = 0; pv = 0; fad = 0;
                    atributos = ""; bloq = ""; apar = ""; gdp = ""; bal = "";

                    foreach (String atr in "ST IQ DX HT Vont Per Fad PV".Split(' '))
                    {
                        int valor = 0;
                        while (true)
                        {
                            int dado1 = rnd.Next(1, 7);
                            int dado2 = rnd.Next(1, 7);
                            int dado3 = rnd.Next(1, 7);
                            valor = dado1 + dado2 + dado3;

                            if (ckABMaioresOriginal.Checked == true && (atr != "ST" && atr != "IQ" && atr != "DX" && atr != "HT"))
                            {
                                if ((atr == "Vont" || atr == "Per") && valor < iq)
                                    continue;
                                else if (atr == "PV" && valor < st)
                                    continue;
                                else if (atr == "Fad" && valor < ht)
                                    continue;
                            }

                            if (valor < nudMinAB.Value || valor > nudMaxAB.Value)
                                continue;
                            else
                                break;
                        }

                        int custoAB = 0;

                        if (atr == "ST")
                        {
                            st = Convert.ToDecimal(valor);
                            Gurps.DanoBasico db = Gurps.DanoBasicoPorST(valor);
                            gdp = db.GdP;
                            bal = db.GeB;
                            custoAB = 10 * (valor - 10);
                        }
                        else if (atr == "DX")
                        {
                            dx = Convert.ToDecimal(valor);
                            custoAB = 20 * (valor - 10);
                        }
                        else if (atr == "IQ")
                        {
                            iq = valor;
                            custoAB = 20 * (valor - 10);
                        }
                        else if (atr == "HT")
                        {
                            ht = Convert.ToDecimal(valor);
                            custoAB = 10 * (valor - 10);
                        }
                        else if (atr == "Vont")
                        {
                            vont = Convert.ToDecimal(valor);
                            custoAB = 5 * (valor - Convert.ToInt16(iq));
                        }
                        else if (atr == "Per")
                        {
                            per = Convert.ToDecimal(valor);
                            custoAB = 5 * (valor - Convert.ToInt16(iq));
                        }
                        else if (atr == "Fad")
                        {
                            fad = Convert.ToDecimal(valor);
                            custoAB = 3 * (valor - Convert.ToInt16(ht));
                        }
                        else if (atr == "PV")
                        {
                            pv = Convert.ToDecimal(valor);
                            custoAB = 2 * (valor - Convert.ToInt16(st));
                        }

                        custoAtributosBasicos = custoAtributosBasicos + custoAB;
                        atributos = atributos + atr + " " + valor + "     ";
                    }

                    if (custoAtributosBasicos > 100 && ckLimite100.Checked == true)
                    {
                        custoAtributosBasicos = 0;
                        continue;
                    }
                    else
                        break;
                }

                decimal velBas = Gurps.VelocidadeBasica(ht, dx);
                decimal esquiva = Math.Floor(velBas + 3);

                String vant = "", desv = "", pericias = "", armas = "", prot = "", equip = "";

                /*
                 * Vantagens
                 */

                int j = 0;
                int qt = rnd.Next(1, Convert.ToInt16(nudVantagens.Value));
                while (true)
                {
                    int index = rnd.Next(0, dsTraits.Tables["Vantagens"].Rows.Count);
                    String vantagem = dsTraits.Tables["Vantagens"].Rows[index][2].ToString();
                    String tipo = dsTraits.Tables["Vantagens"].Rows[index][5].ToString();
                    String custo = dsTraits.Tables["Vantagens"].Rows[index][6].ToString();

                    if ((custo.ToLower().Contains("nível")) || (custo.ToLower().Contains("nivel"))) // Vantagens com nivel, sempre no nivel 1
                    {
                        vantagem = vantagem + " 1";
                    }

                    if (custo.Contains("/"))
                    {
                        custo = custo.Split('/')[0].Replace(",", "");
                    }

                    if (custo.Contains(" "))
                    {
                        custo = custo.Split(' ')[0].Replace(",", "");
                    }

                    if (!custo.ToLower().Contains("variável") && (tipo.ToLower() == "mundano") && (!vant.Contains("vantagem")) && !vantagem.ToLower().Contains("treinado"))
                    {
                        vant = vantagem + " [" + custo + "]" + "\n" + vant;
                        j++;

                        int _custo = 0;
                        if (Int32.TryParse(custo, out _custo))
                            custoV = custoV + _custo;
                    }

                    if (j >= qt) break;
                }

                if (vant.Contains("Reflexos")) esquiva = esquiva + 1;
                if (vant.Contains("Esquiva Ampliada")) esquiva = esquiva + 1;

                /*
                 * Desvantagens
                 */
                j = 0;
                qt = rnd.Next(1, Convert.ToInt16(nudDesvantagens.Value));
                while (true)
                {
                    int index = rnd.Next(0, dsTraits.Tables["Desvantagens"].Rows.Count);
                    String desvantagem = dsTraits.Tables["Desvantagens"].Rows[index][2].ToString();
                    String tipo = dsTraits.Tables["Desvantagens"].Rows[index][5].ToString();
                    String custo = dsTraits.Tables["Desvantagens"].Rows[index][6].ToString();

                    if (custo.ToLower().Contains("nivel"))
                    {
                        desvantagem = desvantagem + " 1";
                    }

                    if (custo.Contains("/"))
                    {
                        custo = custo.Split('/')[0].Replace(",", "");
                    }

                    if (custo.Contains(" "))
                    {
                        custo = custo.Split(' ')[0].Replace(",", "");
                    }

                    if ((!custo.ToLower().Contains("variável")) && (tipo.ToLower() == "mundano") && (!desv.Contains("desvantagem")))
                    {
                        if (custo.Contains("*"))
                        {
                            custo = custo.Replace("*", "").Replace(" ", "").Trim(); 
                            desvantagem = desvantagem + "*";
                        }

                        desv = desvantagem + " [" + custo + "]" + "\n" + desv;
                        j++;

                        int _custo = Int32.Parse(custo);
                        custoD = custoD + _custo;
                    }

                    if (j >= qt) break;
                }

                /*
                 * Pericias
                 */
                j = 0;
                List<int> indicesUtilizados = new List<int>();

                if (rbCyberpunk.Checked == true) // Pericias Cyberpunk
                {
                    // Pericias cyberpunk comuns
                    int p = 0;
                    while (true)
                    {
                        Pericia pericia = selecionaPericia("CComum", dx, iq, ht, per, vont);
                        if (!indicesUtilizados.Contains(pericia.Indice))
                        {
                            indicesUtilizados.Add(pericia.Indice);
                            pericias = pericia.ToString() + "\n" + pericias;
                            custoP = custoP + pericia.PontosGastos;
                            p++;

                            if (p >= nudPericiasComuns.Value)
                                break;
                        }
                    }

                    indicesUtilizados.Clear();
                    p = 0;
                    while (true)
                    {
                        // Pericias cyberpunk de combate
                        Pericia pericia = selecionaPericia("CCombate", dx, iq, ht, per, vont);
                        if (!indicesUtilizados.Contains(pericia.Indice))
                        {
                            indicesUtilizados.Add(pericia.Indice);
                            pericias = pericia.ToString() + "\n" + pericias;
                            custoP = custoP + pericia.PontosGastos;
                            p++;

                            if (p >= nudPericiasCombate.Value)
                                break;
                        }

                        if (pericia.UsadoPara == "bloqueio")
                        {
                            double bloqueio = Math.Floor(Convert.ToDouble(pericia.NH) / 2) + 3;
                            if (vant.Contains("Reflexos")) bloqueio = bloqueio + 1;
                            if (vant.Contains("Bloqueio Ampliado")) bloqueio = bloqueio + 1;

                            bloq = "(" + pericia.Nome + ") " + bloqueio;
                        }
                        else if (pericia.UsadoPara == "aparar")
                        {
                            double aparar = 0;
                            if (pericia.Nome.ToLower() == "faca")
                            {
                                aparar = Math.Floor(Convert.ToDouble(pericia.NH) / 2) + 3 - 1;
                            }
                            else if (pericia.Nome.ToLower() == "bastão")
                            {
                                aparar = Math.Floor(Convert.ToDouble(pericia.NH) / 2) + 3 + 2;
                            }
                            else
                            {
                                aparar = Math.Floor(Convert.ToDouble(pericia.NH) / 2) + 3;
                            }
                            if (vant.Contains("Reflexos")) aparar = aparar + 1;
                            if (vant.Contains("Bloqueio Ampliado")) aparar = aparar + 1;

                            apar = "(" + pericia.Nome + ") " + aparar;
                        }
                    }
                }
                else // Pericias Medievais
                {
                    // Pericias medievais comuns
                    int p = 0;
                    while (true)
                    {
                        Pericia pericia = selecionaPericia("MComum", dx, iq, ht, per, vont);
                        if (!indicesUtilizados.Contains(pericia.Indice))
                        {
                            indicesUtilizados.Add(pericia.Indice);
                            pericias = pericia.ToString() + "\n" + pericias;
                            custoP = custoP + pericia.PontosGastos;
                            p++;

                            if (p >= nudPericiasComuns.Value)
                                break;
                        }
                    }

                    indicesUtilizados.Clear();
                    p = 0;
                    while (true)
                    {
                        // Pericias medievais de combate
                        Pericia pericia = selecionaPericia("MCombate", dx, iq, ht, per, vont);
                        if (!indicesUtilizados.Contains(pericia.Indice))
                        {
                            indicesUtilizados.Add(pericia.Indice);
                            pericias = pericia.ToString() + "\n" + pericias;
                            custoP = custoP + pericia.PontosGastos;
                            p++;

                            if (p >= nudPericiasCombate.Value)
                                break;
                        }

                        if (pericia.UsadoPara == "bloqueio")
                        {
                            double bloqueio = Math.Floor(Convert.ToDouble(pericia.NH) / 2) + 3;
                            if (vant.Contains("Reflexos")) bloqueio = bloqueio + 1;
                            if (vant.Contains("Bloqueio Ampliado")) bloqueio = bloqueio + 1;

                            bloq = "(" + pericia.Nome + ") " + bloqueio;
                        }
                        else if (pericia.UsadoPara == "aparar")
                        {
                            double aparar = 0;
                            if (pericia.Nome.ToLower() == "faca")
                            {
                                aparar = Math.Floor(Convert.ToDouble(pericia.NH) / 2) + 3 - 1;
                            }
                            else if (pericia.Nome.ToLower() == "bastão")
                            {
                                aparar = Math.Floor(Convert.ToDouble(pericia.NH) / 2) + 3 + 2;
                            }
                            else
                            {
                                aparar = Math.Floor(Convert.ToDouble(pericia.NH) / 2) + 3;
                            }
                            if (vant.Contains("Reflexos")) aparar = aparar + 1;
                            if (vant.Contains("Bloqueio Ampliado")) aparar = aparar + 1;

                            apar = "(" + pericia.Nome + ") " + aparar;
                        }
                    }
                }

                if (bloq == "") bloq = "0";
                if (apar == "") apar = "0";

                String defesasAtivas = "Esquiva: " + esquiva + "      Aparar: " + apar + "      Bloqueio: " + bloq;
                
                /*
                 * Armas
                 */
                j = 0;
                while (true)
                {
                    // Todos terão soco, chute e faca
                    DataRow[] dr = dsBase.Tables["ArmasMao"].Select("Arma = 'Soco' OR Arma = 'Chute'");
                    String dano = "";
                    String rowStringado = "";

                    foreach (DataRow drr in dr)
                    {
                        rowStringado = "";
                        dano = "";

                        foreach (DataColumn dc in dsBase.Tables["ArmasMao"].Columns)
                        {
                            if ((dc.ColumnName != "Obs") && (dc.ColumnName != "Tipo") && (dc.ColumnName != "Custo") && (dc.ColumnName != "Peso") && (dc.ColumnName != "Indice") && (dc.ColumnName != "NT") && (dc.ColumnName != "Conjunto") && (dc.ColumnName != "PR"))
                            {
                                if (dc.ColumnName == "Dano")
                                {
                                    dano = drr[dc].ToString();
                                    rowStringado = rowStringado + " " + dc.ColumnName + ":TROCARDEPOISPELODANOCOMPLETO";
                                }
                                else
                                {
                                    rowStringado = rowStringado + " " + dc.ColumnName + ":" + drr[dc].ToString();
                                }
                            }
                        }

                        if (pericias.ToLower().Contains("caratê"))
                        {
                            dano = dano + "+1";
                        }

                        if (pericias.ToLower().Contains("briga"))
                        {
                            dano = dano + "+1";
                        }

                        if (pericias.ToLower().Contains("boxe") && rowStringado.ToLower().Contains("soco"))
                        {
                            dano = dano + "+1";
                        }

                        dano = dano.Replace("GdP", gdp);

                        dano = calculaDano(dano);

                        armas = rowStringado.Replace("Dano:TROCARDEPOISPELODANOCOMPLETO", "\tDano:" + dano + "(cont)").Replace(" Arma:", "- ") + "\n" + armas;
                    }

                    armas = armas + "\nEscolha 1 ou mais armas dentre as armas a seguir:\n";

                    // Parte da faca
                    dr = dsBase.Tables["ArmasMao"].Select("Arma = 'Faca'");

                    String danoGdP = "", danoGeB = "";

                    foreach (DataRow drr in dr)
                    {
                        rowStringado = "";

                        foreach (DataColumn dc in dsBase.Tables["ArmasMao"].Columns)
                        {
                            if ((dc.ColumnName != "Obs") && (dc.ColumnName != "Tipo") && (dc.ColumnName != "Indice") && (dc.ColumnName != "NT") && (dc.ColumnName != "Conjunto") && (dc.ColumnName != "PR"))
                            {
                                if (dc.ColumnName == "Dano")
                                {
                                    dano = drr[dc].ToString();
                                    rowStringado = rowStringado + " " + dc.ColumnName + ":TROCARDEPOISPELODANOCOMPLETO";

                                    if (dano.ToLower().Contains("gdp"))
                                        danoGdP = dano;
                                    else
                                        danoGeB = dano;
                                }
                                else
                                {
                                    rowStringado = rowStringado + " " + dc.ColumnName + ":" + drr[dc].ToString();
                                }
                            }
                        }
                    }

                    danoGdP = danoGdP.Replace("GdP", gdp);

                    danoGeB = danoGeB.Replace("GeB", bal);

                    danoGdP = calculaDano(danoGdP);

                    danoGeB = calculaDano(danoGeB);

                    dano = danoGdP + "(perf)|" + danoGeB + "(corte)";

                    armas = armas + Regex.Replace(rowStringado, @"Dano:TROCARDEPOISPELODANOCOMPLETO", "\tDano:" + dano).Replace(" Arma:", "- ");

                    //
                    // Agora começa o problema
                    // Procuro as pericias de combate, e tento achar as armas mais adequadas

                    armas = armas + "\n";

                    

                    rowStringado = "";
                    String tipo = "";
                    String periciasCombate = "";

                    foreach (String p in periciasCombate.Split('|'))
                    {
                        if (rbMedieval.Checked == true)
                        {
                            dr = dsBase.Tables["ArmasMao"].Select("(Arma = '" + p + "' OR Conjunto = '" + p + "') AND Arma <> 'Faca' AND NT <= 3");
                        }
                        else
                        {
                            dr = dsBase.Tables["ArmasMao"].Select("(Arma = '" + p + "' OR Conjunto = '" + p + "') AND Arma <> 'Faca' AND (NT = '8' OR NT = '^')");
                        }

                        if (dr.Length > 0)
                        {
                            foreach (DataRow drr in dr)
                            {
                                rowStringado = "";
                                danoGdP = "";
                                danoGeB = "";
                                tipo = "";

                                foreach (DataColumn dc in dsBase.Tables["ArmasMao"].Columns)
                                {
                                    if ((dc.ColumnName != "Obs") && (dc.ColumnName != "Indice") && (dc.ColumnName != "NT") && 
                                        (dc.ColumnName != "Conjunto") && (dc.ColumnName != "PR"))
                                    {
                                        if (dc.ColumnName == "Dano")
                                        {
                                            dano = drr[dc].ToString();
                                            rowStringado = rowStringado + " " + dc.ColumnName + ":TROCARDEPOISPELODANOCOMPLETO";

                                            if (dano.ToLower().Contains("gdp"))
                                                danoGdP = dano;
                                            else
                                                danoGeB = dano;
                                        }
                                        else if (dc.ColumnName == "Tipo")
                                        {
                                            tipo = drr[dc].ToString();
                                        }
                                        else
                                        {
                                            rowStringado = rowStringado + " " + dc.ColumnName + ":" + drr[dc].ToString();
                                        }
                                    }
                                }

                                danoGdP = danoGdP.Replace("GdP", gdp + "(" + tipo + ")");

                                danoGeB = danoGeB.Replace("GeB", bal + "(" + tipo + ")");

                                danoGdP = calculaDano(danoGdP);

                                danoGeB = calculaDano(danoGeB);

                                if (danoGeB.Contains("0d"))
                                    dano = danoGdP;
                                else if (danoGdP.Contains("0d"))
                                    dano = danoGeB;
                                else
                                    dano = danoGdP + "|" + danoGeB;

                                if (!armas.Contains(Regex.Replace(rowStringado, @"Dano:TROCARDEPOISPELODANOCOMPLETO", "\tDano:" + dano).Replace(" Arma:", "- ")))
                                {
                                    armas = armas + Regex.Replace(rowStringado, @"Dano:TROCARDEPOISPELODANOCOMPLETO", "\tDano:" + dano).Replace(" Arma:", "- ");
                                }

                                armas = armas + "\n";
                            }
                        }

                        if (rbMedieval.Checked == true)
                        {
                            dr = dsBase.Tables["ArmasLAlcance"].Select("(Arma = '" + p + "' OR Conjunto = '" + p + "') AND Tipo <> 'Especial'");
                            if (dr.Length > 0)
                            {
                                foreach (DataRow drr in dr)
                                {
                                    rowStringado = "";
                                    danoGdP = "";
                                    danoGeB = "";

                                    foreach (DataColumn dc in dsBase.Tables["ArmasLAlcance"].Columns)
                                    {
                                        if ((dc.ColumnName != "Obs") && (dc.ColumnName != "Indice") && (dc.ColumnName != "NT") && (dc.ColumnName != "Conjunto") && (dc.ColumnName != "PR"))
                                        {
                                            if (dc.ColumnName == "Dano")
                                            {
                                                dano = drr[dc].ToString();
                                                rowStringado = rowStringado + " " + dc.ColumnName + ":TROCARDEPOISPELODANOCOMPLETO";

                                                if (dano.ToLower().Contains("gdp"))
                                                    danoGdP = dano;
                                                else
                                                    danoGeB = dano;
                                            }
                                            else
                                            {
                                                rowStringado = rowStringado + " " + dc.ColumnName + ":" + drr[dc].ToString();
                                            }
                                        }
                                    }
                                }

                                danoGdP = danoGdP.Replace("GdP", gdp);

                                danoGeB = danoGeB.Replace("GeB", bal);

                                danoGdP = calculaDano(danoGdP);

                                danoGeB = calculaDano(danoGeB);

                                if (danoGeB.Contains("0d"))
                                    dano = danoGdP + "(perf)";
                                else if (danoGdP.Contains("0d"))
                                    dano = danoGeB + "(corte)";
                                else
                                    dano = danoGdP + "(perf)|" + danoGeB + "(corte)";

                                if (!armas.Contains(Regex.Replace(rowStringado, @"Dano:TROCARDEPOISPELODANOCOMPLETO", "\tDano:" + dano).Replace(" Arma:", "- ")))
                                {
                                    armas = armas + Regex.Replace(rowStringado, @"Dano:TROCARDEPOISPELODANOCOMPLETO", "\tDano:" + dano).Replace(" Arma:", "- ");
                                }

                                armas = armas + "\n";
                            }
                        }
                        else
                        {
                            // Não faz nada, porque localizar as armas de fogo independe das pericias do personagem
                        }

                    }

                    break;
                }


                // Com as armas de fogo é diferente: elas independem se o cara tem pericias de combate ou nao, como era no caso das medievais. 
                // Alem disso, não tenho armas na istagem suficientes para todas as pericias. Então, melhor escolher um numero fixo aleatoriamente,
                // tentando decidir se é do tipo laser ou de fogo.

                if (rbCyberpunk.Checked == true)
                {
                    j = 0;
                    qt = 3;

                    while (true)
                    {
                        int index = rnd.Next(0, dsBase.Tables["ArmasFogoFeixe"].Rows.Count);
                        String arma = dsBase.Tables["ArmasFogoFeixe"].Rows[index][3].ToString();
                        String nt = dsBase.Tables["ArmasFogoFeixe"].Rows[index][1].ToString();
                        String tipo = dsBase.Tables["ArmasFogoFeixe"].Rows[index][4].ToString();
                        String dano = dsBase.Tables["ArmasFogoFeixe"].Rows[index][5].ToString();
                        String rowStringado = "";

                        if (Convert.ToInt16(nt) >= 7 && (!armas.ToLower().Contains(arma.ToLower()))) // Apesar de ser cyberpunk, permito armas nt 7 tambem
                        {
                            rowStringado = "";
                            foreach (DataColumn dc in dsBase.Tables["ArmasFogoFeixe"].Columns)
                            {
                                if ((dc.ColumnName != "Indice") && (dc.ColumnName != "NT") && (dc.ColumnName != "Conjunto") && (dc.ColumnName != "PR") && (dc.ColumnName != "Local") && (dc.ColumnName != "Obs"))
                                {
                                    rowStringado = rowStringado + " " + dc.ColumnName + ":" + dsBase.Tables["ArmasFogoFeixe"].Rows[index][dc].ToString();
                                }
                            }
                        }
                        else
                        {
                            continue;
                        }

                        rowStringado = rowStringado.Replace(" Arma:", "- ");
                        armas = armas + rowStringado + "\n";
                        j++;

                        if (j >= qt) break;
                    }
                }

                /*
                 * Proteçoes
                 */

                j = 0;
                qt = 3; // Até 3 peças de armaduras
                String listaLocais = "";

                prot = "Selecione uma ou mais proteções dentre as listadas abaixo:";

                while (true)
                {
                    int index = rnd.Next(0, dsBase.Tables["Armaduras"].Rows.Count);
                    String armadura = dsBase.Tables["Armaduras"].Rows[index][3].ToString();
                    String nt = dsBase.Tables["Armaduras"].Rows[index][1].ToString();
                    String tipo = dsBase.Tables["Armaduras"].Rows[index][2].ToString();
                    String local = dsBase.Tables["Armaduras"].Rows[index][4].ToString();

                    if (nt == "^") nt = "11";

                    if (rbMedieval.Checked == true)
                    {
                        if (Convert.ToInt16(nt) > 3)
                            continue;
                    }
                    else
                    {
                        if (Convert.ToInt16(nt) < 7)
                            continue;
                    }

                    if ((!local.ToLower().Contains("corpo")) && (!local.ToLower().Contains("completo")) &&
                        (!prot.ToLower().Contains(armadura.ToLower()))) // Apenas peças, e só se o local já não tiver uma protecao
                    {
                        String localProt = "";
                        DataRow[] dr = dsBase.Tables["Armaduras"].Select("Armadura = '" + armadura + "'");

                        String rowStringado = "";
                        foreach (DataColumn dc in dsBase.Tables["Armaduras"].Columns)
                        {
                            if ((dc.ColumnName != "Indice") && (dc.ColumnName != "NT") && (dc.ColumnName != "Conjunto") &&
                                (dc.ColumnName != "PR") && (dc.ColumnName != "Local"))
                                rowStringado = rowStringado + " " + dc.ColumnName + ":" + dr[0][dc].ToString();

                            if (dc.ColumnName == "Local")
                            {
                                localProt = dr[0][dc].ToString();
                            }
                        }

                        if (!listaLocais.Contains(localProt))
                        {
                            prot = prot + "\n" + rowStringado.Replace("Armadura:", "- " + localProt.ToUpper() + ": ");
                            listaLocais = localProt + " " + listaLocais;
                            j++;
                        }
                        else if (rbCyberpunk.Checked == true)
                        {
                            prot = prot + "\n" + rowStringado.Replace("Armadura:", "- " + localProt.ToUpper() + ": ");
                            j++;
                        }
                    }

                    if (j >= qt) break;
                }


                /*
                 * Equipamentos
                 */
                j = 0;
                qt = 10; // Até 10 itens

                equip = "Selecione um ou mais equipamentos dentre os listados abaixo:";

                while (true)
                {
                    int index = rnd.Next(0, dsBase.Tables["Equipamentos"].Rows.Count);
                    String equipamento = dsBase.Tables["Equipamentos"].Rows[index][3].ToString();
                    String nt = dsBase.Tables["Equipamentos"].Rows[index][1].ToString();

                    if (nt == "^") nt = "11";

                    if (rbMedieval.Checked == true)
                    {
                        if (Convert.ToInt16(nt) > 3)
                            continue;
                    }
                    else
                    {
                        if (Convert.ToInt16(nt) < 5) // Para equipamentos, o NT minimo para Cyberpunk é 5
                            continue;
                    }

                    if (!equip.ToLower().Contains(equipamento.ToLower()))
                    {
                        DataRow[] dr = dsBase.Tables["Equipamentos"].Select("Equipamento = '" + equipamento + "'");

                        String rowStringado = "";
                        foreach (DataColumn dc in dsBase.Tables["Equipamentos"].Columns)
                        {
                            if ((dc.ColumnName != "Indice") && (dc.ColumnName != "NT") && (dc.ColumnName != "Conjunto"))
                            {
                                if (dc.ColumnName == "Peso")
                                {
                                    rowStringado = rowStringado + " " + dc.ColumnName + ":" + dr[0][dc].ToString() + "Kg";
                                }
                                else if (dc.ColumnName == "Equipamento")
                                {
                                    rowStringado = rowStringado + " " + dc.ColumnName + ":" + dr[0][dc].ToString();
                                }
                            }
                        }

                        equip = equip + "\n" + rowStringado.Replace("Equipamento:", "- ");
                        j++;
                    }

                    if (j >= qt) break;
                }

                string complementoAtributos = "\nVel. Basica: " + String.Format("{0:0.00}", velBas) + "\t GdP: " + gdp + " \tGeB: " + bal;

                tbxLog.AppendText(nome, Color.Black, false);
                tbxLog.AppendText(" [" + (custoAtributosBasicos + custoD + custoV + custoP) + "]", Color.Blue, true);
                tbxLog.AppendText("", Color.Black, true);
                tbxLog.AppendText(atributos, Color.Black, false);
                tbxLog.AppendText("[" + custoAtributosBasicos + "]", Color.Blue, false);
                tbxLog.AppendText(complementoAtributos, Color.Black, true);
                tbxLog.AppendText(defesasAtivas, Color.Green, true);
                tbxLog.AppendText("", Color.Green, true);
                tbxLog.AppendText("Vantagens", Color.Black, false);
                tbxLog.AppendText(" [" + custoV + "]", Color.Blue, true);
                tbxLog.AppendText(vant, Color.Blue, true);
                tbxLog.AppendText("Desvantagens", Color.Black, false);
                tbxLog.AppendText(" [" + custoD + "]", Color.Red, true);
                tbxLog.AppendText(desv, Color.Red, true);
                tbxLog.AppendText("Pericias", Color.Black, false);
                tbxLog.AppendText(" [" + custoP + "]", Color.Blue, true);
                tbxLog.AppendText(pericias, Color.Blue, true);
                tbxLog.AppendText("Armas:\n", Color.Black, false);
                tbxLog.AppendText(armas, Color.Brown, true);
                tbxLog.AppendText("Roupas e Proteções:\n", Color.Black, false);
                tbxLog.AppendText(prot, Color.Brown, true);
                tbxLog.AppendText("", Color.Black, true);
                tbxLog.AppendText("Objetos Pessoais:\n", Color.Black, false);
                tbxLog.AppendText(equip, Color.BlueViolet, true);
                for (int ii = 0; ii < 200; ii++) tbxLog.AppendText("-", Color.Black, false);
                tbxLog.AppendText("-", Color.Black, true);

                tbxLog.ScrollToCaret();
                lblStatus.Text = nudPersonagens.Value + " personagens gerados com sucesso.";
                btnGerar.Enabled = true;
            }
        }

        private String calculaDano(String dano)
        {
            //dano = "1d-2(cont)x1,5";
            int dados = 0;
            String modificadores = "";
            String adendo = "", tipo = "";

            if (dano.Contains("d"))
            {
                dados = Convert.ToInt16(dano.Split('d')[0]);
                modificadores = dano.Split('d')[1];

                if (modificadores.Contains("("))
                    tipo = "(" + modificadores.Split('(', ')')[1] + ")";

                if (modificadores.Contains("x"))
                {
                    adendo = "x" + dano.Split('x')[1] + adendo;
                    modificadores = modificadores.Split('x')[0];
                }

                modificadores = Regex.Replace(modificadores, @"\(.*\)", "");
            }
            
            String sinal = "", danoFinal;

            modificadores = modificadores.Replace("+", " +").Replace("-", " -").Trim();

            int soma = 0;

            if (modificadores.Length > 0)
            {
                foreach (String mod in modificadores.Split(' '))
                {
                    soma = soma + Convert.ToInt16(mod);
                }

                if (soma > 2)
                {
                    dados = dados + 1;
                    soma = soma - 2;
                }

                if (soma > 0) sinal = "+";
            }

            if (soma == 0)
            {
                danoFinal = dados + "d" + adendo + tipo;
            }
            else
            {
                danoFinal = dados + "d" + sinal + soma + adendo + tipo;
            }

            return danoFinal;
        }


        private void FormNPCsAleatorios_Shown(object sender, EventArgs e)
        {
            /*

            try
            {
                lblStatus.Text = "Carregando vantagens...";
                Application.DoEvents();

                OleDbConnection conexao = new OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + arquivo + ";Extended Properties=\"Excel 8.0;HDR=YES;IMEX=1\";");
                OleDbDataAdapter da = new OleDbDataAdapter("SELECT * FROM [Vantagens$]", conexao);
                DataSet ds = new DataSet();
                da.Fill(tbVantagens);

                lblStatus.Text = "Carregando desvantagens...";
                Application.DoEvents();

                da = new OleDbDataAdapter("SELECT * FROM [Desvantagens$]", conexao);
                ds = new DataSet();
                da.Fill(tbDesvantagens);

                lblStatus.Text = "Carregando perícias...";
                Application.DoEvents();

                da = new OleDbDataAdapter("SELECT * FROM [Pericias$]", conexao);
                ds = new DataSet();
                da.Fill(tbPericias);

                lblStatus.Text = "Carregando nomes (esse é mais demorado)...";
                Application.DoEvents();

                da = new OleDbDataAdapter("SELECT * FROM [NomesMasculinos$]", conexao);
                ds = new DataSet();
                da.Fill(tbNomesMasculinos);
                da = new OleDbDataAdapter("SELECT * FROM [NomesFemininos$]", conexao);
                ds = new DataSet();
                da.Fill(tbNomesFemininos);
                da = new OleDbDataAdapter("SELECT * FROM [Sobrenomes$]", conexao);
                ds = new DataSet();
                da.Fill(tbSobrenomes);


                lblStatus.Text = "Carregando armas, proteções e objetos pessoais...";
                Application.DoEvents();

                conexao = new OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + arquivo2 + ";Extended Properties=\"Excel 8.0;HDR=YES;IMEX=1\";");
                da = new OleDbDataAdapter("SELECT * FROM [ArmasFogoFeixe$]", conexao);
                ds = new DataSet();
                da.Fill(tbArmasFogoFeixe);
                da = new OleDbDataAdapter("SELECT * FROM [Armaduras$]", conexao);
                ds = new DataSet();
                da.Fill(tbArmaduras);
                da = new OleDbDataAdapter("SELECT * FROM [ArmasMao$]", conexao);
                ds = new DataSet();
                da.Fill(tbArmasMao);
                da = new OleDbDataAdapter("SELECT * FROM [ArmasLAlcance$]", conexao);
                ds = new DataSet();
                da.Fill(tbArmasLAlcance);
                da = new OleDbDataAdapter("SELECT * FROM [ArmasLAlcance$]", conexao);
                ds = new DataSet();
                da.Fill(tbArmasLAlcance);
                da = new OleDbDataAdapter("SELECT * FROM [Equipamentos$]", conexao);
                ds = new DataSet();
                da.Fill(tbEquipamentos);

                lblStatus.Text = "Tudo ok.";
                Application.DoEvents();

                btnGerar.Enabled = true;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Não consigo obter os dados!\n\n" + ex);
                lblStatus.Text = "ERRO!";

            }
            */
        }

        private void btnLimpa_Click(object sender, EventArgs e)
        {
            tbxLog.Clear();
        }

        private void nudPericias_DoubleClick(object sender, EventArgs e)
        {
        }

        private void label5_MouseHover(object sender, EventArgs e)
        {
            MessageBox.Show("Observações:\n\nEstão sendo excluídas pericias do tipo 'Treinado por um Mestre', Ataques Inatos e Especiais\n\nTodo personagem possui Soco e Chute");
        }

        private void tbxBusca_TextChanged(object sender, EventArgs e)
        {
            if (tbxBusca.Text.Length > 2)
            {
                tbxLog.SelectAll();
                //tbxLog.SelectionColor = Color.Black;
                tbxLog.SelectionLength = tbxLog.Text.Length;

                int count = 0;
                int startPosition = 0;
                int endPosition = 0;

                for (int i = 0; i < tbxLog.Text.Length; i = startPosition) //creating a loop until ending the article
                {
                    if (i == -1) //if the loop goes to end of the article then stop
                    {
                        break;
                    }
                    startPosition = tbxLog.Find(tbxBusca.Text.Trim(), startPosition, tbxLog.Text.Length, RichTextBoxFinds.None);//using find method get the begining position when find the searching string
                    //if don't match the string then it  return -1

                    if (startPosition >= 0)     //if match the string
                    {
                        count++;
                        tbxLog.SelectionColor = Color.Red;
                        endPosition = tbxBusca.Text.Length;
                        startPosition = startPosition + endPosition; //place the starting position at the next word of previously matching string to continue searching.
                        tbxLog.ScrollToCaret();
                    }
                }

                if (count == 0)
                {
                    lblStatus.Text = "Nenhuma ocorência encontrada.";
                }
                else
                {
                    lblStatus.Text = count.ToString() + " ocorrência(s) encontrada(s).";
                }
            }
            else
            {
                if (tbxLog.Text.Length > 0)
                {
                    tbxLog.SelectAll();
                    //tbxLog.SelectionColor = Color.Black;
                    tbxLog.SelectionLength = tbxLog.Text.Length;
                }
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
