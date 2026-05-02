using MySql.Data.MySqlClient;
using System.Configuration;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace CadastroDeProduto
{
    public partial class Form1 : Form
    {
        string conn = ConfigurationManager.ConnectionStrings["MySQLConnectionString"].ToString();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            textBoxBusca.Visible = false;
            dateTimePicker1.Visible = false;
            dateTimePicker2.Visible = false;
            labelDe.Visible = false;
            labelAte.Visible = false;
        }

        private void comboBoxTipoBusca_SelectedIndexChanged(object sender, EventArgs e)
        {
            textBoxBusca.Visible = false;
            dateTimePicker1.Visible = false;
            dateTimePicker2.Visible = false;
            labelDe.Visible = false;
            labelAte.Visible = false;

            switch (comboBoxTipoBusca.SelectedItem.ToString())
            {
                case "Nome Produto":
                case "ID":
                    textBoxBusca.Visible = true;
                    textBoxBusca.BringToFront();
                    break;

                case "Periodo da Compra":
                    dateTimePicker1.Visible = true;
                    dateTimePicker2.Visible = true;
                    labelDe.Visible = true;
                    labelAte.Visible = true;
                    dateTimePicker1.BringToFront();
                    dateTimePicker2.BringToFront();
                    labelAte.BringToFront();
                    labelDe.BringToFront();
                    break;
            }
        }

        private void buttonBuscar_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();

            MySqlConnection con = new MySqlConnection(conn);
            con.Open();

            MySqlCommand cmd = new MySqlCommand();
            cmd.Connection = con;

            try
            {
                if (comboBoxTipoBusca.SelectedItem == null)
                    throw new Exception("Selecione um tipo de busca!");

                switch (comboBoxTipoBusca.SelectedItem.ToString())
                {
                    case "Nome Produto":
                        if (textBoxBusca.Text == "")
                            throw new Exception("Digite um nome para buscar!");

                        cmd.CommandText = "SELECT * FROM Produto WHERE nome LIKE @busca";
                        cmd.Parameters.Add("@busca", MySqlDbType.VarChar).Value = "%" + textBoxBusca.Text + "%";
                        break;

                    case "ID":
                        if (textBoxBusca.Text == "")
                            throw new Exception("Digite um ID para buscar!");

                        cmd.CommandText = "SELECT * FROM Produto WHERE idProduto = @id";
                        cmd.Parameters.Add("@id", MySqlDbType.Int32).Value = int.Parse(textBoxBusca.Text);
                        break;

                    case "Periodo da Compra":
                        cmd.CommandText = "SELECT * FROM Produto WHERE dataCompra BETWEEN @de AND @ate";
                        cmd.Parameters.Add("@de", MySqlDbType.Date).Value = dateTimePicker1.Value.Date;
                        cmd.Parameters.Add("@ate", MySqlDbType.Date).Value = dateTimePicker2.Value.Date;
                        break;
                }

                MySqlDataReader cs = cmd.ExecuteReader();

                if (!cs.HasRows)
                    throw new Exception("Nenhum produto encontrado!");

                while (cs.Read())
                {
                    listBox1.Items.Add(cs["idProduto"] + " - " + cs["nome"]);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem == null) return;

            // pega o id que está antes do " - "
            string idStr = listBox1.SelectedItem.ToString().Split('-')[0].Trim();

            MySqlConnection con = new MySqlConnection(conn);
            con.Open();

            string comando = "SELECT * FROM Produto WHERE idProduto = @id";
            MySqlCommand cmd = new MySqlCommand(comando, con);
            cmd.Parameters.Add("@id", MySqlDbType.Int32).Value = int.Parse(idStr);

            try
            {
                MySqlDataReader cs = cmd.ExecuteReader();

                if (!cs.HasRows)
                    throw new Exception("Produto não encontrado!");

                cs.Read();

                // preenche os campos do lado direito
                textBoxId.Text = Convert.ToString(cs["idProduto"]);
                textBoxNome.Text = Convert.ToString(cs["nome"]);
                textBoxCusto.Text = Convert.ToString(cs["custoUnitario"]);
                textBoxData.Text = Convert.ToString(cs["dataCompra"]);
                textBoxQuantidade.Text = Convert.ToString(cs["quantidade"]);

                // tenta carregar a imagem pelo caminho salvo no banco
                string caminho = Convert.ToString(cs["imagem"]);

                if (System.IO.File.Exists(caminho))
                {
                    pictureBox1.Image = System.Drawing.Image.FromFile(caminho);
                    pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
                }
                else
                {
                    pictureBox1.Image = null;
                    MessageBox.Show("Imagem não encontrada no caminho: " + caminho);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
