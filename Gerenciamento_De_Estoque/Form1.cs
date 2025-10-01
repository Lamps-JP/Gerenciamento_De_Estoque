using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gerenciamento_De_Estoque
{ // Define a calsse do formulário 'Estoque', que herda da classe 'form' do windows forms.
  // 'Partial' indica que a definição da classe pode estar dividida em mais de um arquivo.
    public partial class Estoque : Form
    {
        // Declara um DataTable chamado 'estoque'. Ele funcionará como um banco de dados temporário em memória
        // Para armazenar as informações ds produtos.
        DataTable estoque = new DataTable();

        // Este é o construtor do formulário. É executado quando o formulário é criado.
        public Estoque()
        {
            // Método gerado automaticamnete pelo windows forms para inicializar
            // todos os componentes visuais(bot'oes, caixas de texto, etc.).
            InitializeComponent();
        }

        // Evento acionado quando o botão "Novo" é cliclado.
        private void NovoBotao_Click(object sender, EventArgs e)
        {
            // Limpa o conteúdo da caixa de texto de referência.
            refCaixa.Text = "";
            // Limpa o conteúdo da caixa de texto de tamanho.
            tamCaixa.Text = "";
            // Define o item selecionado na caixa de combinação de material como nenhum (-1)
            materialCaixa.SelectedIndex = -1;
            // Limpa o conteúdo da caixa de texto de valor.
            valorCaixa.Text = "";
            // Limpa o conteúdo da caixa de texto de quantidade.
            quantCaixa.Text = "";
        }
        // Evento acionado quando o botão "Salvar" é cliclado.
        private void BotaoSalvar_Click(object sender, EventArgs e)
        {
            // Pega o texto dos campos de entrada e armazena em variáveis locais.
            string referencia = refCaixa.Text;
            string tamanho = tamCaixa.Text;
            string material = (string)materialCaixa.SelectedItem;
            string valor = valorCaixa.Text;
            string quantidade = quantCaixa.Text;

            // Adiciona uma nova linha(Row) ao nosso DataTable 'estoque'
            estoque.Rows.Add(referencia, tamanho, material, valor, quantidade);

            // Chama o método do botão "Novo" para limpar os campos após salvar,
            // deixando o formulário pronto para uma nova inserção.
            NovoBotao_Click(sender, e);

        }
        // Evento acionado quando o botão "Excluir" é cliclado.
        private void BotaoExcluir_Click(object sender, EventArgs e)
        {
            // Usa um bloco try-catch para evitar erros caso o usúario clique em excluir
            // sem ter uma linha selecionada na tabela.
            try
            {
                // Pega o índice da linha da célula atualmente selecionada no DataGridView
                // e usa esse índice para deletar a linha correspondente no DataTable 'estoque'.
                estoque.Rows[EstoqueGridView.CurrentCell.RowIndex].Delete();

            }
            catch (Exception erro)
            {
                // Em caso de erro, imprime uma mensagem no console de depuração.
                Console.WriteLine("Erro! " + erro);
            }

        }
        // evento acionado quando o usúario dá um clique duplo em uma célula do DataGridVView.
        private void EstoqueGridView_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // Bloco try-catch para previnir erros, por exemplo, se o clique duplo for no cabeçalho.
            try
            {
                //Pega os dados da linha que sofreu o duplo clique e preenche os campos do formulário.
                // ItemArray[0] corresponde à primeira coluna ("Referência").
                refCaixa.Text = estoque.Rows[EstoqueGridView.CurrentCell.RowIndex].ItemArray[0].ToString();
                // ItemArray[1] corresponde à segunda coluna ("Tamanho").
                tamCaixa.Text = estoque.Rows[EstoqueGridView.CurrentCell.RowIndex].ItemArray[1].ToString();
                // Pega o valor do material da terceira coluna.
                string procuraritem2 = estoque.Rows[EstoqueGridView.CurrentCell.RowIndex].ItemArray[2].ToString();
                // Procura o índice do item na caixa de combinação e o seleciona.
                materialCaixa.SelectedIndex = materialCaixa.Items.IndexOf(procuraritem2);
                // Preenche o valor com o dado da quarta coluna.
                valorCaixa.Text = estoque.Rows[EstoqueGridView.CurrentCell.RowIndex].ItemArray[3].ToString();
                // Preenche a quantidade com o dado da quinta coluna.
                quantCaixa.Text = estoque.Rows[EstoqueGridView.CurrentCell.RowIndex].ItemArray[4].ToString();

            }
            catch (Exception erro)
            {
                // Em caso de erro, imprime uma mensagem no console de depuração.
                Console.WriteLine("Ocorreu um erro!" + erro);
            }
        }
        // Evento acionado quando o formulário 'Estoque' é carregado pela primeira vez.
        private void Estoque_Load(object sender, EventArgs e)
        {
            estoque.Columns.Add("Referência");
            estoque.Columns.Add("Tamanho");
            estoque.Columns.Add("Material");
            estoque.Columns.Add("Valor");
            estoque.Columns.Add("Quantidade");
            // Define a fonte de dados (DataSource) do componente visual DataGridView
            // como o nosso DataTable 'estoque'. Isso conecta os dados à tabela na tela.
            EstoqueGridView.DataSource = estoque;
        }

    }
}





       