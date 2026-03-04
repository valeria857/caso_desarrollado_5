using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace caso_desarrollado_5
{
    public partial class Contado : Form
    {
        //Inicialización del arreglo de productos
        static string[] productos = { "Lavadora","Refrigeradora","Licuadora",
        "Extractora","Radiograbadora","DVD","BluRay"};

        //Creando el objeto de la clase ArrayList
        ArrayList aProductos = new ArrayList(productos);

        //Variable acumuladora de totales
        double tSubtotal = 0;
        public Contado()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void btnAdquirir_Click(object sender, EventArgs e)
        {
            //Objeto de la clase Contado
            Contados objC = new Contados();

            //Datos del cliente
            objC.cliente = txtCliente.Text;
            objC.ruc = txtRuc.Text;
            objC.fecha = DateTime.Parse(lblFecha.Text);
            objC.hora = DateTime.Parse(lblHora.Text);

            //Datos del producto
            objC.producto = cboProducto.Text;
            objC.cantidad = int.Parse(txtCantidad.Text);

            //Imprimiendo en la lista
            ListViewItem fila = new ListViewItem(objC.getN().ToString());
            fila.SubItems.Add(objC.producto);
            fila.SubItems.Add(objC.cantidad.ToString());
            fila.SubItems.Add(objC.asignaPrecio().ToString("C"));
            fila.SubItems.Add(objC.calculaSubtotal().ToString());
            lvDetalle.Items.Add(fila);

            listado(objC);
        }

        private void Contado_Load(object sender, EventArgs e)
        {
            cboProducto.DataSource = aProductos;
            mostrarFecha();
            mostrarHora();
        }
        void mostrarFecha()
        {
            lblFecha.Text = DateTime.Now.ToShortDateString();
        }

        void mostrarHora()
        {
            lblHora.Text = DateTime.Now.ToShortTimeString();
        }
        void listado(Contados objC)
        {
            tSubtotal += objC.calculaSubtotal();
            lstResumen.Items.Clear();
            lstResumen.Items.Add("** RESUMEN DE VENTA **");
            lstResumen.Items.Add("-------------------------------------------------");
            lstResumen.Items.Add("CLIENTE: " + objC.cliente);
            lstResumen.Items.Add("RUC: " + objC.ruc);
            lstResumen.Items.Add("FECHA: " + objC.fecha);
            lstResumen.Items.Add("HORA: " + objC.hora);
            lstResumen.Items.Add("-------------------------------------------------");
            lstResumen.Items.Add("SUBTOTAL: " + tSubtotal.ToString("C"));

            double descuento = objC.calculaDescuento(tSubtotal);
            double neto = objC.calculaNeto(tSubtotal, descuento);

            lstResumen.Items.Add("DESCUENTO: " + descuento.ToString("C"));
            lstResumen.Items.Add("NETO: " + neto.ToString("C"));

            //Hallar el monto total sin descuento
            lblMonto.Text = neto.ToString("C");
        }
    }
}
