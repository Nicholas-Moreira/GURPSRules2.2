using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace GURPSRules
{
    partial class AboutBox : Form
    {
        public AboutBox()
        {
            InitializeComponent();
            this.Text = String.Format("Sobre o {0}", AssemblyTitle);
            this.richTextBox1.Text = "GURPS is a trademark of Steve Jackson Games, and its rules and art are copyrighted by Steve Jackson Games. All rights are reserved by Steve Jackson Games. This game aid is a original creation from a fan, and it is released for free distribution and not for resale, under the permissions granted in the Steve Jackson Games Online Policy in http://www.sjgames.com/general/online_policy.html.";
            richTextBox1.AppendText("\n");
            richTextBox1.AppendText("\n");
            richTextBox1.AppendText("Tradução");
            richTextBox1.AppendText("\n");
            richTextBox1.AppendText("\n");
            richTextBox1.AppendText("O sistema GURPS é propriedade da Steve Jackson Games, e esse software não tem nada a ver com os caras. Seja legal, use sabiamente e não comercialize o GURPS RULES, ou você poderá me dar uma puta dor de cabeça. Dúvidas e sugestões, escrevam para nikkolaus@gmail.com. Obrigado! :)");
            richTextBox1.AppendText("\n");
            richTextBox1.AppendText("\n");
            richTextBox1.AppendText("Últimas atualizações:\n");
            richTextBox1.AppendText("\n");
            richTextBox1.AppendText("02/2016.\n");
            richTextBox1.AppendText("- Clicar no mapa entre duas distâncias agora dá a distância entre dois pontos no mapa, de acordo com a escala selecionada em \"Cenários e Ambientação -> Alterar Escala...\". O padrão para o mapa oficial de Yrth é 200 milhas para cada 7,5 hex, em linha reta. Meça os pixels na sua resolução de tela e configure como ficar melhor.\n");
            richTextBox1.AppendText("- O módulo de Controle de Turnos agora registra a perda de PV dos personagens envolvidos nos combates e salva no arquivo de inicialização as informações de personagens. Além disso corrigimos alguns bugs corrigidos e melhoramos a interface, que ficou mais amigável e explicativa do processo.\n");
            richTextBox1.AppendText("- O módulo de Mapas Corporais agora imprime bem melhor no modo foto e salva as imagens sem bagunçar os labels. Já no modo paisagem... Precisamos comer mais feijão.\n");
            richTextBox1.AppendText("- O módulo de impressão de Mapas Hexagonais não imprimia no tamanho definido pelo cliente. Esse problema foi resolvido. O problema aqui (ainda) é que certos valores geram mapas hexagonais irregulares, e esse ajuste depende da resolução de tela de cada cliente. Assim, talvez se faça necessário tentar mais de um valor até se obter o resultado desejado.\n");
            richTextBox1.AppendText("\n");
            richTextBox1.AppendText("06/2016.\n");
            richTextBox1.AppendText("- No menu de Vantagens e Desvantagens foram incluídos módulos para cálculo de Velocidade Básica e Deslocamento, Dor Crônica, Audição e Constituição Física. \n");
            richTextBox1.AppendText("- Foi incluído um módulo para geração de personagens aleatórios, mas o algoritmo ainda não está redondo. Espero aprimorá-lo aos poucos, nos próximos meses. \n");
            richTextBox1.AppendText("\n");
            richTextBox1.AppendText("01/2017.\n");
            richTextBox1.AppendText("- Foi incluído um módulo na parte de Cenário para cálculo de modificador para Verificações e Pânico, agregado a uma tabela de resultados.\n");
            richTextBox1.AppendText("- Foi incluído um pequeno módulo em separado para verificação de Sucessos Decisivos e Falhas Críticas. É algo mais educacional que necessário, mas pensei... Por que não? :)\n");
            richTextBox1.AppendText("\n");
            richTextBox1.AppendText("07/2019.\n");
            richTextBox1.AppendText("- Inserido um gerador de anagramas.\n");
            richTextBox1.AppendText("\n");
            richTextBox1.AppendText("08/2019.\n");
            richTextBox1.AppendText("- Inserida uma tabela de mundos por Quantum do cenário Infinite Worlds.\n");
            richTextBox1.AppendText("\n");
            richTextBox1.AppendText("09/2019.\n");
            richTextBox1.AppendText("- Atualizado o módulo de Atribulações.\n");
            richTextBox1.AppendText("\n");
            richTextBox1.AppendText("10/2019.\n");
            richTextBox1.AppendText("- Inseridos módulos para cálculos da Ampliações e Limitações.\nEles não substituem o livro, mas ajudam um pouco.\n");
            richTextBox1.AppendText("\n");
            richTextBox1.AppendText("11/2019.\n");
            richTextBox1.AppendText("- O módulo de sons e músicas foi inserido na tela principal, de modo a facilitar a experiência de usar os sons e os módulos de regras durante as sessões.\n");
            richTextBox1.AppendText("- O módulo de rolagem de dados foi recauchutado e transformado numa aplicação à parte, para facilitar utilizá-lo com o sistema em background.\n");
            richTextBox1.AppendText("- A ferramenta de turnos foi removida, e será transformada num projeto à parte.\n");
            richTextBox1.AppendText("\n");
            richTextBox1.AppendText("12/2019.\n");
            richTextBox1.AppendText("- Adicionados 3 módulos (no item de Menu \"Dano\") para armas de fogo: Fogo Contínuo, Fodo de Retenção e Espingardas.\n");
            richTextBox1.AppendText("\n");
            richTextBox1.AppendText("08/2021.\n");
            richTextBox1.AppendText("- Adicionado módulo de Magia Sintática em Atributos -> Magias\n- Adicionadas novas Limitações e Ampliações do GURPS Powers àquelas já existentes.\n- Adicionados módulos de cálculos para Dobra, Ataque Inato, Crescimento, Encolhimento e Aptidão Mágica nas Vantagens.\n");
            richTextBox1.AppendText("- Adicionado um módulo para calcular Forma Alternativa e Morfose, provavelmente algumas das Vantagens mais chatas de se trabalhar no sistema GURPS. Foram feitas seleções de modelos de animais graças ao site http://http://panoptesv.com/RPGs/animalia/animalia.html, recomendo fortemente a todos os amantes do sistema uma visita. :)\n");
            richTextBox1.AppendText("\n");
            richTextBox1.AppendText("09/2021.\n");
            richTextBox1.AppendText("- Substituídas as bases de dados por JSON, em detrimento dos XLS que estavam chateando todo mundo. Fiz a conversão das bases rapidamente usando o site https://beautifytools.com/excel-to-json-converter.php. Maravilhoso!\n");
            richTextBox1.AppendText("- Corrigidos uma porrada de bugs.\n");
            richTextBox1.AppendText("- Substituída a imagem do AboutBox pelos Cavaleiros da Tavola Goiana, meu antigo grupo de RPG. Ainda temos material das nossas melhores aventuras aqui, em http://www.tavolagoiana.com. Sempre teremos Caithness, pessoal. Saudades eternas!\n");
            richTextBox1.AppendText("\n");
            richTextBox1.AppendText("10/2021.\n");
            richTextBox1.AppendText("- Melhorado o gerador de personagens aleatórios -- ainda não dá pra fazer um mago. Lamento! \n");
            richTextBox1.AppendText("- Em Cenários e Ambientação, criado um módulo para calcular o redutor de Carga por ST com ST de Levantamento. Bobinho, mas pode ser útil algum dia.\n");
            richTextBox1.AppendText("- Em Cenários e Ambientação -> Infinite Worlds, foi criada uma calculadora para deslocamento de cronologias de ecos. Pensa num negócio chato, que ninguém sabe calcular! Vamos torcer pra eu ter acertado. :)\n");
            richTextBox1.AppendText("\n");
            richTextBox1.AppendText("11/2021.\n");
            richTextBox1.AppendText("- Adicionadas as armas do Infinite Worlds, e corrigidos bugs do módulo de tabelas.\n");
            richTextBox1.AppendText("- Adicionada uma espécie de \"Calculadora Paracrônica\", que serve para calcular o custo em energia e recursos associados à viagem interdimensional. A parte da recarga caseira é uma encrenca, e ainda não consegui entender o cálculo. Quem puder me ajudar nisso, me escreva!\n");
            richTextBox1.AppendText("- Adicionado um módulo em Atributos -> Vantagens e Desvantagens para Vícios.\n");
            richTextBox1.AppendText("- Adicionados os exemplos do GURPS Powers nas Atribulações em Atributos -> Vantagens e Desvantagens.\n");
            richTextBox1.AppendText("\n");
            richTextBox1.AppendText("03/2021.\n");
            richTextBox1.AppendText("- Adicionada a Vantagem Voo, com informações sobre Deslocamento e controle de seleção... Convenhamos, as modificações desse atributo são muito confusas.\n");
            richTextBox1.AppendText("- Infelizmente, as Limitações e Ampliações tinham alguns erros de contagem -- alguns casos foram pura desatenção, enquanto em outros eu simplesmente não conhecia a regra direito. Também adicionei algumas coisas novas, e deixei os módulos ligeiramente melhores de serem utilizados. A próxima etapa é gerar a lista das Limitações e Ampliações, e talvez (bem no futuro!) unificar todas essas características num módulo só, permitindo obter a contagem total da habilidade. Um sujeito pode sonhar, não pode? :) De qualquer forma, espero que esteja tudo bem agora:\n");
            richTextBox1.AppendText("* Agora quando se escolhe Imprecação nas Ampliações, Base Sensorial vira Limitação.\n");
            richTextBox1.AppendText("* A Ampliação Teleguiado não contabilizava o valor para 0 Vantagem (visão).\n");
            richTextBox1.AppendText("* A Ampliação Interligação só contemplava 2 Vantagens. Agora contempla mais.\n");
            richTextBox1.AppendText("* A Ampliação Prazo Extendido não estava 100% aderente às regras do MB. Isso foi resolvido.\n");
            richTextBox1.AppendText("* A Ampliação Retardo tinha um erro na contagem, que foi corrigido.\n");
            richTextBox1.AppendText("* As novas ampliações do GURPS Powers foram remodeladas para ganhar mais didatismo.\n");
            richTextBox1.AppendText("* A Limitação Ataque Corpo a Corpo tinha um erro de contagem. Foi corrigida.\n");
            richTextBox1.AppendText("* A Limitação Atraso também tinha um erro de contagem. Foi corrigida.\n");
            richTextBox1.AppendText("* A Limitação Efeito Incômodo não permitia mais de um efeito. Agora permite.\n");
            richTextBox1.AppendText("* A Limitação Impreciso estava contabilizando errado. Foi refeita.\n");
            richTextBox1.AppendText("* A Limitação Mitigador estava contabilizando errado. Foi refeita.\n");
            richTextBox1.AppendText("* A Limitação Uso Limitado estava contabilizando errado. Foi refeita.\n");
            richTextBox1.AppendText("* As Limitações de Instrumentos foram tornadas mais didáticas.\n");
            richTextBox1.AppendText("* As Novas Limitações do GURPS Powers que faltavam foram adicionadas, e tudo foi deixado mais didático.\n");
            richTextBox1.AppendText("- O GURPS Rules tem um rolador de dados bem simplório, que eu achei que ninguém usasse. Mas descobri -- para minha surpresa! --  que algumas pessoas tentaram usá-lo e, obviamente, o negócio estava cheio de bugs, pois eu nunca mais havia mexido naquilo. Assim, resolvi os bugs. Caso alguém precise usá-lo, basta entrar os nomes dos personagens, mexer na notação de rolagem (se necessário) e mandar rolar. Se precisar salvar o histórico das rolagens, copie e cole.\n");
            richTextBox1.AppendText("\n");
            richTextBox1.AppendText("04/2021.\n");
            richTextBox1.AppendText("- A Ampliação Alcance Ampliado tinha um bug que impedia a divisão correta se o tipo de Alcance fosse selecionado mais de uma vez. Foi resolvido.\n");
            richTextBox1.AppendText("- Agora é possível selecionar a Ampliação Efeito de Área com Emanação -- uma possibiidade óbvia, já que Emanação só pode ser usado com Efeito de Área.\n");
            richTextBox1.AppendText("- Efeito de Área e Cone podem ser usados com Bombardeio -- assim como na situação anterior, uma possibiidade óbvia, já que essa Limitação só pode ser usado com Efeito de Área ou Cone.\n\n");
            richTextBox1.AppendText("04/2023.\n");
            richTextBox1.AppendText("- Metamorfose e Morfose foram corrigidos e melhorados -- ninguém conseguia usar da forma que estava antes. Nem eu!\n");
            richTextBox1.AppendText("- Todas as deficiências físicas adicionadas num só módulo... Deforme-se o quanto quiser!\n");
            richTextBox1.AppendText("- Criado um módulo para cálculo da desvantagem Dependência.\n");
            richTextBox1.AppendText("\n");
            richTextBox1.AppendText("09/2024.\n");
            richTextBox1.AppendText("- Bem-vindos ao GURPS Rules 2.0! Criei, refiz, consertei e melhorei muitas coisas, e refiz os menus de uma forma que eu considerei mais pedagógica. Também adicionei algumas facilidades para o cenário de Amet-Su. Sério, foi bastante tempo gasto nisso, espero que alguém diferente de mim use:\n");
            richTextBox1.AppendText("\nMódulos novos: Vantagens e Desvantagens Auditivas, Desvantagem Dependência, Desvantagem Tolerância a Temperatura, Colisão e Atropelamento, Modificadores de Vontade para Esforço Adicional, Modificadores para Ataques Corpo a Corpo e Ataques a Distância (antes era um módulo só, agora são módulos diferentes, e as armas ficam listadas), Dano por Calor e Frio, a Tabela de Objetos Vivos e Não-Vivos, o Gerador de Nomes e o Aleatorizador de Rumos no Verde para a ambientação de Amet-Su (não conhece ainda? veja em http://www.ametsu.org).\n");
            richTextBox1.AppendText("\nMódulos corrigidos ou melhorados: Vantagens Ataque Inato, Aptidão Mágica, Crescimento, Encolhimento, Metamorfose (sempre será um dos mais complicados de lidar, aceito sugestões de como melhorar esse aqui) e Vôo, e a Desvantagem Vícios. Também melhoramos a Calculadora de Modificador por Situação de Equipamentos (para testes de habilidades), a explicação sobre Fadiga, Arremesso e Movimentação de Objetos, Escavação, Queda, Salto e Super-Salto, a Calculadora de Modificador para Defesas Ativas, Dano por Colisão, Queda e Explosão, o Gerador de PdMs Aleatórios e as calculadoras de Modificadores para Testes de Reação e Verificações de Pânico.\n");
            richTextBox1.AppendText("\nAlém disso, o sistema agora salva os fundos de tela e a escala configurada para cada um. Para definir uma escala, você precisa da informação de escala no próprio mapa (no mapa de Yrth, por exemplo, aparece lá, 1:200 milhas). Com essa informação, clique em Configurações, carregue a imagem, e depois clique em \"Alterar escala do plano de fundo\". Quando o painel de configuração da escala aparecer, trace uma linha reta (ou o mais reto que voce conseguir) usando o botão direito do mouse no tamanho da escala, e veja quantos pixels cabem nessa reta (no mapa de Yrth, por exemplo, dá uns 59 pixels as 200 milhas apontadas na escala). Daí, preencha os campos com esses valores, selecionando a unidade de medida (no caso aqui, só temos milhas e km), e clique em \"Aceitar\". Pronto! Agora, cada mapa vai ter sua escala configurada, sempre que você carregar no sistema.\n");
            richTextBox1.AppendText("\nÉ isso. Divirtam-se!\n");
            richTextBox1.AppendText("\n");
            richTextBox1.AppendText("10/2025.\n");
            richTextBox1.AppendText("- Corrigido o módulo de Tempo de Operação da Magia Sintática.\n");
            richTextBox1.AppendText("- Adicionada uma função extra no módulo de Combate de Longo Alcance que contabiliza os tiros acertados.\n");
            richTextBox1.AppendText("- Feitas pequenas correções nos módulos de Magia Cerimonial e Dano por Colisão.\n");
            richTextBox1.AppendText("\n");
            richTextBox1.AppendText("07/2026.\n");
            richTextBox1.AppendText("- Magia Sintática melhorada; foi adicionado também o limite para Efeitos de Informação na magia caótica.\n");
            richTextBox1.AppendText("- Criado o módulo para Combate Desarmado, dotado de várias opções e suas regras.\n");
            richTextBox1.AppendText("- Criada uma tabela para Sucessos Decisivos, Falhas Críticas e Ferimentos Especiais no menu Combate.\n");
            richTextBox1.AppendText("- Pequenas correções.\n");

            int index = richTextBox1.Find("10/2025");

            if (index >= 0) // Se o texto for encontrado
            {
                // Posiciona o caret na posição do texto encontrado
                richTextBox1.SelectionStart = index;
                richTextBox1.SelectionLength = 0; // Remove qualquer seleção
                                                 // Move o scroll até o caret
                richTextBox1.ScrollToCaret();
            }            // Move o scroll até o caret
            richTextBox1.ScrollToCaret();
        }

        #region Assembly Attribute Accessors

        public string AssemblyTitle
        {
            get
            {
                object[] attributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyTitleAttribute), false);
                if (attributes.Length > 0)
                {
                    AssemblyTitleAttribute titleAttribute = (AssemblyTitleAttribute)attributes[0];
                    if (titleAttribute.Title != "")
                    {
                        return titleAttribute.Title;
                    }
                }
                return System.IO.Path.GetFileNameWithoutExtension(Assembly.GetExecutingAssembly().CodeBase);
            }
        }

        public string AssemblyVersion
        {
            get
            {
                return Assembly.GetExecutingAssembly().GetName().Version.ToString();
            }
        }

        public string AssemblyDescription
        {
            get
            {
                object[] attributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyDescriptionAttribute), false);
                if (attributes.Length == 0)
                {
                    return "";
                }
                return ((AssemblyDescriptionAttribute)attributes[0]).Description;
            }
        }

        public string AssemblyProduct
        {
            get
            {
                object[] attributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyProductAttribute), false);
                if (attributes.Length == 0)
                {
                    return "";
                }
                return ((AssemblyProductAttribute)attributes[0]).Product;
            }
        }

        public string AssemblyCopyright
        {
            get
            {
                object[] attributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyCopyrightAttribute), false);
                if (attributes.Length == 0)
                {
                    return "";
                }
                return ((AssemblyCopyrightAttribute)attributes[0]).Copyright;
            }
        }

        public string AssemblyCompany
        {
            get
            {
                object[] attributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyCompanyAttribute), false);
                if (attributes.Length == 0)
                {
                    return "";
                }
                return ((AssemblyCompanyAttribute)attributes[0]).Company;
            }
        }
        #endregion

        private void okButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void tableLayoutPanel_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
