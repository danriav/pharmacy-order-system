// Actualmente, no se utilizan directamente en este archivo, pero pueden ser útiles para futuras expansiones del código
using System;
using System.Windows.Forms;

namespace Des._de_aplicaciones_en_.NET
{
    public partial class Form1 : Form
    {
        // Variables globales para el almacén de los datos del pedido
        string nombreMedicamento;
        string tipoMedicamento;
        int cantidadProducto;
        string distribuidorSeleccionado;
        string direccionFarmacia;
        public Form1()

        // Datos del alumno
        // Nombre: Daniel
        // Día de nacimiento: 28 de diciembre
        {
            // Valores predeterminados
            InitializeComponent();
            nombreMedicamento = "Dexketoprofeno";
            tipoMedicamento = "Analgésico";
            cantidadProducto = 28;
            distribuidorSeleccionado = "Cemefar";
            direccionFarmacia = "Calle de la Rosa núm. 28 y Calle Alcazabilla núm. 3";

            textNombreMedicamento.Text = nombreMedicamento;
            // Agregar elementos al ComboBox solo si está vacío
            if (comboTipoMedicamento.Items.Count == 0)
            {
                comboTipoMedicamento.Items.AddRange(new object[] { "Analgésico", "Analéptico", "Anestésico", "Antiácido", "Antidepresivo", "Antibiótico" });
            }

            textNombreMedicamento.Text = nombreMedicamento;
            comboTipoMedicamento.SelectedItem = tipoMedicamento;
            textCantidad.Text = cantidadProducto.ToString();
            radioButtonCemefar.Checked = true;
            checkBoxPrincipal.Checked = true;
            checkBoxSecundaria.Checked = true;

        }

        // Evento para ingresar el nombre del medicamento
        private void textBox1_NombreMedicamento_TextChanged(object sender, EventArgs e)
        {
            // Evento lanzado cuando el texto en el cuadro de texto de Nombre del Medicamento cambia.
            // Puede utilizarse para validar la entrada o actualizar otros elementos de la interfaz en tiempo real.
        }

        // Evento para ingresar la cantidad del medicamento
        private void textBox2_CantidadProducto_TextChanged(object sender, EventArgs e)
        {
            // Evento lanzado cuando el texto en el cuadro de texto de Cantidad de Producto cambia.
            // Puede utilizarse para validar que el usuario ingrese una cantidad válida o para otros propósitos relacionados con la entrada de datos.
        }

        // Evento para el botón Confirmar
        private void buttonConfirmar_Click(object sender, EventArgs e)
        {
            // Validar que el nombre del medicamento no esté vacío
            if (string.IsNullOrWhiteSpace(textNombreMedicamento.Text))
            {
                MessageBox.Show("Por favor, ingrese el nombre del medicamento.");
                return;
            }
            // Validar que se haya seleccionado el tipo de medicamento
            if (comboTipoMedicamento.SelectedIndex == -1)
            {
                MessageBox.Show("Por favor, seleccione el tipo de medicamento.");
                return;
            }
            // Validar que la cantidad sea un número positivo
            if (!int.TryParse(textCantidad.Text, out cantidadProducto) || cantidadProducto <= 0)
            {
                MessageBox.Show("Por favor, ingrese una cantidad válida.");
                return;
            }
            // Validar que se haya seleccionado un distribuidor
            if (radioButtonCofarma.Checked)
                distribuidorSeleccionado = "Cofarma";
            else if (radioButtonEmpsephar.Checked)
                distribuidorSeleccionado = "Empsephar";
            else if (radioButtonCemefar.Checked)
                distribuidorSeleccionado = "Cemefar";
            else
            {
                MessageBox.Show("Por favor, seleccione un distribuidor.");
                return;
            }

            // Validar que se haya seleccionado al menus una sucursal
            if (checkBoxPrincipal.Checked && checkBoxSecundaria.Checked)
                direccionFarmacia = "Calle de la Rosa núm. 28 y Calle Alcazabilla núm. 3";
            else if (checkBoxPrincipal.Checked)
                direccionFarmacia = "Calle de la Rosa núm. 28";
            else if (checkBoxSecundaria.Checked)
                direccionFarmacia = "Calle Alcazabilla núm. 3";
            else
            {
                MessageBox.Show("Por favor, seleccione al menos una sucursal.");
                return;
            }

            // Asignación de valores a variables globales
            nombreMedicamento = textNombreMedicamento.Text ?? string.Empty;
            tipoMedicamento = comboTipoMedicamento.SelectedItem?.ToString() ?? string.Empty;

            // Mostrar como va el resumen del pedido
            ShowResume();
        }
        // Evento para el botón Borrar
        private void buttonBorrar_Click(object sender, EventArgs e)
        {
            textNombreMedicamento.Clear();
            comboTipoMedicamento.SelectedIndex = -1;
            textCantidad.Clear();
            radioButtonCofarma.Checked = false;
            radioButtonEmpsephar.Checked = false;
            radioButtonCemefar.Checked = false;
            checkBoxPrincipal.Checked = false;
            checkBoxSecundaria.Checked = false;
        }

        // Mostrar el resumen del pedido
        private void ShowResume()
        {
            // Ventana para mostrar el resumen
            Form resumenForm = new Form();
            resumenForm.Text = "Pedido al distribuidor " + distribuidorSeleccionado;

            // resumen del texto
            string resumenTexto;
            if (checkBoxPrincipal.Checked && checkBoxSecundaria.Checked)
            {
                resumenTexto = $"{cantidadProducto} unidades del {tipoMedicamento} {nombreMedicamento}\nPara las farmacias situadas en: {direccionFarmacia}";
            }
            else
            {
                resumenTexto = $"{cantidadProducto} unidades del {tipoMedicamento} {nombreMedicamento}\nPara la farmacia situada en: {direccionFarmacia}";
            }

            string resumenPedido = "Resumen del pedido\n\n" + resumenTexto;

            // Etiqueta para mostrar resumen
            Label labelResumen = new Label();
            labelResumen.Text = resumenPedido;
            labelResumen.AutoSize = true;
            labelResumen.Location = new Point(10, 10);
            resumenForm.Controls.Add(labelResumen);

            // Ajustar tamaño de la ventana
            resumenForm.AutoSize = true; 
            resumenForm.AutoSizeMode = AutoSizeMode.GrowAndShrink; 
            resumenForm.ClientSize = new Size(400, 150);

            // Botón para cancelar pedido
            Button buttonCancelar = new Button();
            buttonCancelar.Text = "Cancelar";
            buttonCancelar.Location = new Point(10, 80);
            buttonCancelar.Click += (s, e) => { resumenForm.Close(); };
            resumenForm.Controls.Add(buttonCancelar);

            // Botón para enviar el pedido
            Button bottonEnviar = new Button();
            bottonEnviar.Text = "Enviar";
            bottonEnviar.Location = new Point(100, 80);
            bottonEnviar.Click += (s, e) => { MessageBox.Show("Pedido enviado"); resumenForm.Close(); };
            resumenForm.Controls.Add(bottonEnviar);

            // Mostrar ventana resumen
            resumenForm.ClientSize = new Size(300, 150);
            resumenForm.ShowDialog();
        } 
    }
}


