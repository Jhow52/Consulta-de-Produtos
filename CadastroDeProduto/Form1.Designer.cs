namespace CadastroDeProduto
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            comboBoxTipoBusca = new ComboBox();
            pictureBox1 = new PictureBox();
            listBox1 = new ListBox();
            splitContainer1 = new SplitContainer();
            labelAte = new Label();
            labelDe = new Label();
            label2 = new Label();
            textBoxBusca = new TextBox();
            dateTimePicker1 = new DateTimePicker();
            dateTimePicker2 = new DateTimePicker();
            buttonBuscar = new Button();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            textBoxQuantidade = new TextBox();
            textBoxData = new TextBox();
            textBoxCusto = new TextBox();
            textBoxNome = new TextBox();
            textBoxId = new TextBox();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.Control;
            label1.Font = new Font("Segoe UI", 25F);
            label1.ForeColor = SystemColors.MenuHighlight;
            label1.Location = new Point(254, 19);
            label1.Name = "label1";
            label1.Size = new Size(295, 46);
            label1.TabIndex = 0;
            label1.Text = "Consulta Produtos";
            // 
            // comboBoxTipoBusca
            // 
            comboBoxTipoBusca.FormattingEnabled = true;
            comboBoxTipoBusca.Items.AddRange(new object[] { "Nome Produto", "ID", "Periodo da Compra" });
            comboBoxTipoBusca.Location = new Point(95, 36);
            comboBoxTipoBusca.Name = "comboBoxTipoBusca";
            comboBoxTipoBusca.Size = new Size(121, 23);
            comboBoxTipoBusca.TabIndex = 1;
            comboBoxTipoBusca.SelectedIndexChanged += comboBoxTipoBusca_SelectedIndexChanged;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(258, 66);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(245, 213);
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(68, 244);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(120, 94);
            listBox1.TabIndex = 3;
            listBox1.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            // 
            // splitContainer1
            // 
            splitContainer1.Location = new Point(-7, 68);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(labelAte);
            splitContainer1.Panel1.Controls.Add(labelDe);
            splitContainer1.Panel1.Controls.Add(label2);
            splitContainer1.Panel1.Controls.Add(listBox1);
            splitContainer1.Panel1.Controls.Add(textBoxBusca);
            splitContainer1.Panel1.Controls.Add(dateTimePicker1);
            splitContainer1.Panel1.Controls.Add(comboBoxTipoBusca);
            splitContainer1.Panel1.Controls.Add(dateTimePicker2);
            splitContainer1.Panel1.Controls.Add(buttonBuscar);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(label7);
            splitContainer1.Panel2.Controls.Add(label6);
            splitContainer1.Panel2.Controls.Add(label5);
            splitContainer1.Panel2.Controls.Add(label4);
            splitContainer1.Panel2.Controls.Add(textBoxQuantidade);
            splitContainer1.Panel2.Controls.Add(textBoxData);
            splitContainer1.Panel2.Controls.Add(textBoxCusto);
            splitContainer1.Panel2.Controls.Add(textBoxNome);
            splitContainer1.Panel2.Controls.Add(textBoxId);
            splitContainer1.Panel2.Controls.Add(label3);
            splitContainer1.Panel2.Controls.Add(pictureBox1);
            splitContainer1.Size = new Size(808, 383);
            splitContainer1.SplitterDistance = 266;
            splitContainer1.TabIndex = 4;
            // 
            // labelAte
            // 
            labelAte.AutoSize = true;
            labelAte.Location = new Point(14, 162);
            labelAte.Name = "labelAte";
            labelAte.Size = new Size(30, 15);
            labelAte.TabIndex = 13;
            labelAte.Text = "ATÉ:";
            // 
            // labelDe
            // 
            labelDe.AutoSize = true;
            labelDe.Location = new Point(20, 122);
            labelDe.Name = "labelDe";
            labelDe.Size = new Size(24, 15);
            labelDe.TabIndex = 10;
            labelDe.Text = "DE:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(8, 39);
            label2.Name = "label2";
            label2.Size = new Size(81, 15);
            label2.TabIndex = 9;
            label2.Text = "Tipo de Busca";
            // 
            // textBoxBusca
            // 
            textBoxBusca.Location = new Point(95, 79);
            textBoxBusca.Name = "textBoxBusca";
            textBoxBusca.Size = new Size(121, 23);
            textBoxBusca.TabIndex = 5;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(50, 117);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(200, 23);
            dateTimePicker1.TabIndex = 6;
            // 
            // dateTimePicker2
            // 
            dateTimePicker2.Location = new Point(50, 157);
            dateTimePicker2.Name = "dateTimePicker2";
            dateTimePicker2.Size = new Size(200, 23);
            dateTimePicker2.TabIndex = 7;
            // 
            // buttonBuscar
            // 
            buttonBuscar.Location = new Point(95, 209);
            buttonBuscar.Name = "buttonBuscar";
            buttonBuscar.Size = new Size(75, 23);
            buttonBuscar.TabIndex = 8;
            buttonBuscar.Text = "Buscar";
            buttonBuscar.UseVisualStyleBackColor = true;
            buttonBuscar.Click += buttonBuscar_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F);
            label7.Location = new Point(31, 244);
            label7.Name = "label7";
            label7.Size = new Size(91, 21);
            label7.TabIndex = 12;
            label7.Text = "Quantidade";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F);
            label6.Location = new Point(20, 200);
            label6.Name = "label6";
            label6.Size = new Size(102, 21);
            label6.TabIndex = 11;
            label6.Text = "Data Compra";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F);
            label5.Location = new Point(12, 162);
            label5.Name = "label5";
            label5.Size = new Size(110, 21);
            label5.TabIndex = 10;
            label5.Text = "Custo Unitario";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.Location = new Point(69, 122);
            label4.Name = "label4";
            label4.Size = new Size(53, 21);
            label4.TabIndex = 9;
            label4.Text = "Nome";
            // 
            // textBoxQuantidade
            // 
            textBoxQuantidade.Location = new Point(128, 242);
            textBoxQuantidade.Name = "textBoxQuantidade";
            textBoxQuantidade.Size = new Size(124, 23);
            textBoxQuantidade.TabIndex = 8;
            // 
            // textBoxData
            // 
            textBoxData.Location = new Point(128, 200);
            textBoxData.Name = "textBoxData";
            textBoxData.Size = new Size(124, 23);
            textBoxData.TabIndex = 7;
            // 
            // textBoxCusto
            // 
            textBoxCusto.Location = new Point(128, 162);
            textBoxCusto.Name = "textBoxCusto";
            textBoxCusto.Size = new Size(124, 23);
            textBoxCusto.TabIndex = 6;
            // 
            // textBoxNome
            // 
            textBoxNome.Location = new Point(128, 122);
            textBoxNome.Name = "textBoxNome";
            textBoxNome.Size = new Size(124, 23);
            textBoxNome.TabIndex = 5;
            // 
            // textBoxId
            // 
            textBoxId.Location = new Point(128, 79);
            textBoxId.Name = "textBoxId";
            textBoxId.Size = new Size(124, 23);
            textBoxId.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(93, 79);
            label3.Name = "label3";
            label3.Size = new Size(23, 21);
            label3.TabIndex = 3;
            label3.Text = "Id";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(splitContainer1);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel1.PerformLayout();
            splitContainer1.Panel2.ResumeLayout(false);
            splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox comboBoxTipoBusca;
        private PictureBox pictureBox1;
        private ListBox listBox1;
        private SplitContainer splitContainer1;
        private TextBox textBoxBusca;
        private DateTimePicker dateTimePicker1;
        private DateTimePicker dateTimePicker2;
        private Button buttonBuscar;
        private Label label2;
        private TextBox textBoxData;
        private TextBox textBoxCusto;
        private TextBox textBoxNome;
        private TextBox textBoxId;
        private Label label3;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private TextBox textBoxQuantidade;
        private Label labelAte;
        private Label labelDe;
    }
}
