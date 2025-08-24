namespace Des._de_aplicaciones_en_.NET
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
            textNombreMedicamento = new TextBox();
            comboTipoMedicamento = new ComboBox();
            textCantidad = new TextBox();
            radioButtonCofarma = new RadioButton();
            radioButtonEmpsephar = new RadioButton();
            radioButtonCemefar = new RadioButton();
            checkBoxPrincipal = new CheckBox();
            checkBoxSecundaria = new CheckBox();
            buttonBorrar = new Button();
            buttonConfirmar = new Button();
            groupBoxDistribuidores = new GroupBox();
            groupBoxDistribuidores.SuspendLayout();
            SuspendLayout();
            // 
            // textNombreMedicamento
            // 
            textNombreMedicamento.Location = new Point(29, 30);
            textNombreMedicamento.Name = "textNombreMedicamento";
            textNombreMedicamento.Size = new Size(150, 23);
            textNombreMedicamento.TabIndex = 0;
            textNombreMedicamento.Text = "Nombre del medicamento";
            textNombreMedicamento.TextChanged += textBox1_NombreMedicamento_TextChanged;
            // 
            // comboTipoMedicamento
            // 
            comboTipoMedicamento.FormattingEnabled = true;
            comboTipoMedicamento.Items.AddRange(new object[] { "Analgésico", "Analéptico", "Anestésico", "Antiácido", "Antidepresivo", "Antibiótico" });
            comboTipoMedicamento.Location = new Point(196, 30);
            comboTipoMedicamento.Name = "comboTipoMedicamento";
            comboTipoMedicamento.Size = new Size(140, 23);
            comboTipoMedicamento.TabIndex = 1;
            comboTipoMedicamento.Text = "Tipo de medicamento";
            // 
            // textCantidad
            // 
            textCantidad.Location = new Point(29, 71);
            textCantidad.Name = "textCantidad";
            textCantidad.Size = new Size(130, 23);
            textCantidad.TabIndex = 2;
            textCantidad.Text = "Cantidad de producto";
            textCantidad.TextChanged += textBox2_CantidadProducto_TextChanged;
            // 
            // radioButtonCofarma
            // 
            radioButtonCofarma.AutoSize = true;
            radioButtonCofarma.Location = new Point(6, 20);
            radioButtonCofarma.Name = "radioButtonCofarma";
            radioButtonCofarma.Size = new Size(71, 19);
            radioButtonCofarma.TabIndex = 3;
            radioButtonCofarma.TabStop = true;
            radioButtonCofarma.Text = "Cofarma";
            radioButtonCofarma.UseVisualStyleBackColor = true;
            // 
            // radioButtonEmpsephar
            // 
            radioButtonEmpsephar.AutoSize = true;
            radioButtonEmpsephar.Location = new Point(6, 45);
            radioButtonEmpsephar.Name = "radioButtonEmpsephar";
            radioButtonEmpsephar.Size = new Size(84, 19);
            radioButtonEmpsephar.TabIndex = 4;
            radioButtonEmpsephar.TabStop = true;
            radioButtonEmpsephar.Text = "Empsephar";
            radioButtonEmpsephar.UseVisualStyleBackColor = true;
            // 
            // radioButtonCemefar
            // 
            radioButtonCemefar.AutoSize = true;
            radioButtonCemefar.Location = new Point(6, 70);
            radioButtonCemefar.Name = "radioButtonCemefar";
            radioButtonCemefar.Size = new Size(70, 19);
            radioButtonCemefar.TabIndex = 5;
            radioButtonCemefar.TabStop = true;
            radioButtonCemefar.Text = "Cemefar";
            radioButtonCemefar.UseVisualStyleBackColor = true;
            // 
            // checkBoxPrincipal
            // 
            checkBoxPrincipal.AutoSize = true;
            checkBoxPrincipal.Location = new Point(29, 115);
            checkBoxPrincipal.Name = "checkBoxPrincipal";
            checkBoxPrincipal.Size = new Size(72, 19);
            checkBoxPrincipal.TabIndex = 6;
            checkBoxPrincipal.Text = "Principal";
            checkBoxPrincipal.UseVisualStyleBackColor = true;
            // 
            // checkBoxSecundaria
            // 
            checkBoxSecundaria.AutoSize = true;
            checkBoxSecundaria.Location = new Point(29, 140);
            checkBoxSecundaria.Name = "checkBoxSecundaria";
            checkBoxSecundaria.Size = new Size(84, 19);
            checkBoxSecundaria.TabIndex = 7;
            checkBoxSecundaria.Text = "Secundaria";
            checkBoxSecundaria.UseVisualStyleBackColor = true;
            // 
            // buttonBorrar
            // 
            buttonBorrar.Location = new Point(29, 174);
            buttonBorrar.Name = "buttonBorrar";
            buttonBorrar.Size = new Size(75, 23);
            buttonBorrar.TabIndex = 8;
            buttonBorrar.Text = "Borrar";
            buttonBorrar.UseVisualStyleBackColor = true;
            buttonBorrar.Click += buttonBorrar_Click;
            // 
            // buttonConfirmar
            // 
            buttonConfirmar.Location = new Point(196, 174);
            buttonConfirmar.Name = "buttonConfirmar";
            buttonConfirmar.Size = new Size(75, 23);
            buttonConfirmar.TabIndex = 9;
            buttonConfirmar.Text = "Confirmar";
            buttonConfirmar.UseVisualStyleBackColor = true;
            buttonConfirmar.Click += buttonConfirmar_Click;
            // 
            // groupBoxDistribuidores
            // 
            groupBoxDistribuidores.Controls.Add(radioButtonEmpsephar);
            groupBoxDistribuidores.Controls.Add(radioButtonCofarma);
            groupBoxDistribuidores.Controls.Add(radioButtonCemefar);
            groupBoxDistribuidores.Location = new Point(196, 59);
            groupBoxDistribuidores.Name = "groupBoxDistribuidores";
            groupBoxDistribuidores.Size = new Size(200, 100);
            groupBoxDistribuidores.TabIndex = 10;
            groupBoxDistribuidores.TabStop = false;
            groupBoxDistribuidores.Text = "Distribuidores";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonConfirmar);
            Controls.Add(buttonBorrar);
            Controls.Add(checkBoxSecundaria);
            Controls.Add(checkBoxPrincipal);
            Controls.Add(textCantidad);
            Controls.Add(comboTipoMedicamento);
            Controls.Add(textNombreMedicamento);
            Controls.Add(groupBoxDistribuidores);
            Name = "Form1";
            Text = "Formulario para pedido de medicamentos";
            groupBoxDistribuidores.ResumeLayout(false);
            groupBoxDistribuidores.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textNombreMedicamento;
        private ComboBox comboTipoMedicamento;
        private TextBox textCantidad;
        private RadioButton radioButtonCofarma;
        private RadioButton radioButtonEmpsephar;
        private RadioButton radioButtonCemefar;
        private CheckBox checkBoxPrincipal;
        private CheckBox checkBoxSecundaria;
        private Button buttonBorrar;
        private Button buttonConfirmar;
        private GroupBox groupBoxDistribuidores;
    }
}
