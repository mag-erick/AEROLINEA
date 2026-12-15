using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AEROLINEA_232310094
{
    public partial class Form1 : Form
    {
        Pasajero pasajero;
        Boleto boleto;
        public Form1()
        {
            InitializeComponent();
        }

        string asiento;
        int asientosClaseA = 8, asientosClaseB = 12;
        double costoBoleto;
        DateTime fecha_hora_Actual, horaSalida, horaLlegada;

        private void Form1_Load(object sender, EventArgs e)
        {
            fecha_hora_Actual = DateTime.Now;
            horaSalida = fecha_hora_Actual.AddMinutes(5);
            lb_hrSalida.Text = horaSalida.ToString("t");
            horaLlegada = horaSalida.AddHours(2);
            lb_hrLlegada.Text = horaLlegada.ToString("t");
            tm_fecha_hora.Start();
        }

        private void tm_fecha_hora_Tick(object sender, EventArgs e)
        {
            lb_fecha_hora.Text = DateTime.Now.ToString("G");
            if (DateTime.Now.ToString("g") == horaSalida.ToString("g"))
            {
                tm_fecha_hora.Stop();
                MessageBox.Show("El vuelo a salido a su destino, espere al siguiente vuelo","INFO. DEL VUELO", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Application.Restart();
            }
        }

        private void cb_clase_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cb_clase.Text == "CLASE - A" && asientosClaseA == 0)
            {
                MessageBox.Show("Los asientos CLASE - A se han agotado", "ASIENTOS AGOTADOS", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cb_clase.Text = "";
            }
            else if (cb_clase.Text == "CLASE - B" && asientosClaseB == 0)
            {
                MessageBox.Show("Los asientos CLASE - B se han agotado", "ASIENTOS AGOTADOS", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cb_clase.Text = "";
            }

            switch (cb_clase.Text)
            {
                case "CLASE - A":
                    costoBoleto = 3000;
                    #region claseA
                    rb_asientoA1.Visible = true; rb_asientoA2.Visible = true;
                    rb_asientoB1.Visible = true; rb_asientoB2.Visible = true;
                    rb_asientoC1.Visible = true; rb_asientoC2.Visible = true;
                    rb_asientoD1.Visible = true; rb_asientoD2.Visible = true;
                    rb_asientoE1.Visible = false; rb_asientoE2.Visible = false;
                    rb_asientoF1.Visible = false; rb_asientoF2.Visible = false;
                    rb_asientoG1.Visible = false; rb_asientoG2.Visible = false;
                    rb_asientoH1.Visible = false; rb_asientoH2.Visible = false;
                    rb_asientoI1.Visible = false; rb_asientoI2.Visible = false;
                    rb_asientoJ1.Visible = false; rb_asientoJ2.Visible = false;
                    #endregion
                    break;
                case "CLASE - B":
                    costoBoleto = 2300;
                    #region claseB
                    rb_asientoA1.Visible = false; rb_asientoA2.Visible = false;
                    rb_asientoB1.Visible = false; rb_asientoB2.Visible = false;
                    rb_asientoC1.Visible = false; rb_asientoC2.Visible = false;
                    rb_asientoD1.Visible = false; rb_asientoD2.Visible = false;
                    rb_asientoE1.Visible = true; rb_asientoE2.Visible = true;
                    rb_asientoF1.Visible = true; rb_asientoF2.Visible = true;
                    rb_asientoG1.Visible = true; rb_asientoG2.Visible = true;
                    rb_asientoH1.Visible = true; rb_asientoH2.Visible = true;
                    rb_asientoI1.Visible = true; rb_asientoI2.Visible = true;
                    rb_asientoJ1.Visible = true; rb_asientoJ2.Visible = true;
                    #endregion
                    break;
                default:
                    costoBoleto = 0;
                    #region default
                    rb_asientoA1.Visible = true; rb_asientoA2.Visible = true;
                    rb_asientoB1.Visible = true; rb_asientoB2.Visible = true;
                    rb_asientoC1.Visible = true; rb_asientoC2.Visible = true;
                    rb_asientoD1.Visible = true; rb_asientoD2.Visible = true;
                    rb_asientoE1.Visible = true; rb_asientoE2.Visible = true;
                    rb_asientoF1.Visible = true; rb_asientoF2.Visible = true;
                    rb_asientoG1.Visible = true; rb_asientoG2.Visible = true;
                    rb_asientoH1.Visible = true; rb_asientoH2.Visible = true;
                    rb_asientoI1.Visible = true; rb_asientoI2.Visible = true;
                    rb_asientoJ1.Visible = true; rb_asientoJ2.Visible = true;
                    #endregion
                    break;
            }
            lb_costo.Text = costoBoleto.ToString("C");
        }

        private void asientoComprado()
        {
            var asientoComprado = tp_comprarBoleto.Controls.OfType<RadioButton>().FirstOrDefault(r => r.Checked);
            asiento = asientoComprado.Text;
            asientoComprado.Checked = false;
            asientoComprado.Enabled = false;
            asientoComprado.BackColor = Color.Red;
        }

        private void imprimirBoleto()
        {
            lvb_boleto.Items.Add("*******************************************************************************************");
            lvb_boleto.Items.Add("BOLETO AEROMEXICO                                                          BOLETO AEROMEXICO");
            lvb_boleto.Items.Add("                                                                 " + DateTime.Now.ToString("d"));
            lvb_boleto.Items.Add("                          ID: " + pasajero.ine);
            lvb_boleto.Items.Add("                  Nombre: " + pasajero.nombre + "                                              TORREON");
            lvb_boleto.Items.Add("      Correo Electronico: " + pasajero.correoElectronico + "                           " + boleto.hrSalida.ToString("g"));
            lvb_boleto.Items.Add("");
            lvb_boleto.Items.Add("                          " + boleto.viaje + "                                                          CDMX");
            lvb_boleto.Items.Add("                    " + boleto.clase + "    Asiento: " + boleto.asiento + "                                    " + boleto.hrLlegada.ToString("g"));
            lvb_boleto.Items.Add("");
            lvb_boleto.Items.Add("                          Costo: " + boleto.costoBoleto.ToString("C") + "                                                      " + pasajero.ine);
            lvb_boleto.Items.Add("*******************************************************************************************");


        }

        private void btn_comprarBoleto_Click(object sender, EventArgs e)
        {
            if (txt_ine.Text=="" || txt_nombre.Text=="" || cb_clase.Text == "" || (rb_efectivo.Checked==false && rb_tarjeta.Checked==false))
            {
                MessageBox.Show("DEBE LLENAR todos los campos requeridos", "CAMPOS VACIOS", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (tp_comprarBoleto.Controls.OfType<RadioButton>().All(a => a.Checked == false))
            {
                MessageBox.Show("DEBE SELECCIONAR un asiento", "ASIENTO SIN SELECCIONAR", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                asientoComprado();

                if (cb_clase.Text == "CLASE - A")
                {
                    asientosClaseA--;
                }
                else if (cb_clase.Text == "CLASE - B")
                {
                    asientosClaseB--;
                }

                if (rb_efectivo.Checked)
                {
                    costoBoleto = costoBoleto * 1.13;
                }
                else if (rb_tarjeta.Checked)
                {
                    costoBoleto = (costoBoleto * 1.13)+(costoBoleto*.05);
                }

                MessageBox.Show("Su costo es de: " + costoBoleto.ToString("C"), "COSTO DEL BOLETO", MessageBoxButtons.OK, MessageBoxIcon.Information);
                pasajero = new Pasajero(long.Parse(txt_ine.Text), txt_nombre.Text, txt_correoElectronico.Text.ToString());
                boleto = new Boleto(lb_viaje.Text, cb_clase.Text, asiento, horaSalida, horaLlegada, costoBoleto);
                imprimirBoleto();
                tp_comprarBoleto.Hide();
                tp_boleto.Show();
                #region limpiarCampos
                ts_btn_imprimirBoleto.Enabled = true;
                ts_btn_limpiar.Enabled = true;
                txt_ine.Clear();
                txt_nombre.Clear();
                txt_correoElectronico.Clear();
                cb_clase.Text = "";
                rb_efectivo.Checked = false;
                rb_tarjeta.Checked = false;
                #endregion
            }
        }

        private void ts_btn_imprimirBoleto_Click(object sender, EventArgs e)
        {
            imprimirBoleto();
        }

        private void ts_btn_limpiar_Click(object sender, EventArgs e)
        {
            lvb_boleto.Items.Clear();
        }
    }
}