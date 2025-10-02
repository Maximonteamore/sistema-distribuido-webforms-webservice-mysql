using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Net.NetworkInformation;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebAppbrr
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Lista de opciones para el DropDownList
                List<string> opciones = new List<string>
        {
            "-- Seleccione una unidad --",
            "UND",
            "KG",
            "MTS",
            "KMS"
             
        };

                // Asignar la lista de opciones al DropDownList
                DropDownList1.DataSource = opciones;
                DropDownList1.DataBind();
                 
            }
             
        }

         
        protected void Button1_Click(object sender, EventArgs e)
        {
            try
            {     //creo una instancia del servicio web
                WebReference.WebService1 obj = new WebReference.WebService1();
                GridView1.DataSource = obj.GetDatos();
                GridView1.DataBind();

                //pongo los texbox vacios
                TextBoxcodigo.Text = string.Empty;
                TextBoxdescripcion.Text = string.Empty;
                TextBoxstockactual.Text = string.Empty;
                TextBoxstockminimo.Text = string.Empty;
                TextBoxunidamedida.Text = string.Empty;
                TextBoxpreciounitario.Text = string.Empty;
                TextBoxfechaultima.Text = string.Empty;
                TextBoxfechareferencia.Text = string.Empty;
                Label1.Text = string.Empty;  

            }
                catch (Exception ex)
                {
                   Label1.Text = "Error al obtener los datos: " + ex.Message;
                   Label1.ForeColor = System.Drawing.Color.Red;
            }
        }
        protected void Button2_Click(object sender, EventArgs e)
        {
            try
            {
                int codigo = int.Parse(TextBoxcodigo.Text);
                //string codigo = TextBoxcodigo.Text;
                WebReference.WebService1 obj = new WebReference.WebService1();
                //consulto y guardo en datos para ver si existe el el codigo pasado por aprametros.
                DataSet datos = obj.GetDatosparametros(codigo); 
                      //controlo si me devolvio datos
                      //controlo dataset tenga una tabla    dentro de la tabla[0] cuento las filas si es = 0 no existe el codigo
                if (datos.Tables.Count > 0 && datos.Tables[0].Rows.Count == 0)
                {
                    Label1.Text = "El código '" + codigo + "' no existe.";
                    Label1.ForeColor = System.Drawing.Color.Red;
                }
                else
                {  // Si no esta vacio cargo los datos en el GridView
                    GridView1.DataSource = datos;
                    GridView1.DataBind();
                    Label1.Text = string.Empty;
                }

                //pongo los texbox vacios
                TextBoxdescripcion.Text = string.Empty;
                TextBoxstockactual.Text = string.Empty;
                TextBoxstockminimo.Text = string.Empty;
                TextBoxunidamedida.Text = string.Empty;
                TextBoxpreciounitario.Text = string.Empty;
                TextBoxfechaultima.Text = string.Empty;
                TextBoxfechareferencia.Text = string.Empty;
            }
                catch (Exception ex)
                {
                   Label1.Text = "Error al obtener los datos por parámetro: " + ex.Message;
                   Label1.ForeColor = System.Drawing.Color.Red;
            }
        }
        protected void Button3_Click(object sender, EventArgs e)
        {
            try
            {
                int codigo = int.Parse(TextBoxcodigo.Text);
                string descripcion = TextBoxdescripcion.Text.ToUpper();
                int stockactual = int.Parse(TextBoxstockactual.Text);
                int stockminimo = int.Parse(TextBoxstockminimo.Text);
                string unidadmedida = TextBoxunidamedida.Text;
                // Normalizacion y Parseo de Precio Unitario
                float preciounitario = NormalizeAndParseFloat(TextBoxpreciounitario.Text);

                // Obtener el valor seleccionado del DropDownList
                // string unidadmedida = DropDownList1.SelectedValue;
                DateTime fechatultimareposicion = Calendar2.SelectedDate;
                DateTime fechareferenciapreciounitario = Calendar1.SelectedDate;

                WebReference.WebService1 obj = new WebReference.WebService1();
                bool insertado = obj.insertarproducto(codigo, descripcion, stockactual, stockminimo, unidadmedida, preciounitario, fechatultimareposicion, fechareferenciapreciounitario);

                if (insertado)
                {
                    Button1_Click(sender, e);
                    Label1.Text = "Producto '" + descripcion + "' insertado correctamente.";
                    Label1.ForeColor = System.Drawing.Color.Green;
                     
                }
                else
                {
                    Label1.Text = "Error al insertar producto '" + descripcion + "',verifique que el codigo '" + codigo + "'no exista en la tabla";
                    Label1.ForeColor = System.Drawing.Color.Red;
                }
            }
                catch (Exception ex)
                {
                   Label1.Text = "Error al insertar producto: " + ex.Message;
                   Label1.ForeColor = System.Drawing.Color.Red;
            }
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            try
            {
                int codigo = int.Parse(TextBoxcodigo.Text);
                string descripcion = TextBoxdescripcion.Text.ToUpper();
                int stockactual = int.Parse(TextBoxstockactual.Text);
                int stockminimo = int.Parse(TextBoxstockminimo.Text);
                string unidadmedida = TextBoxunidamedida.Text;
                // Obtener el valor seleccionado del DropDownList
               // string unidadmedida = DropDownList1.SelectedValue;

                // Normalizacion y Parseo de Precio Unitario
                float preciounitario = NormalizeAndParseFloat(TextBoxpreciounitario.Text);
                DateTime fechatultimareposicion = Calendar2.SelectedDate;
                DateTime fechareferenciapreciounitario = Calendar1.SelectedDate;

                WebReference.WebService1 obj = new WebReference.WebService1();
                bool actualizar = obj.actualizarproducto(codigo, descripcion, stockactual, stockminimo, unidadmedida, preciounitario, fechatultimareposicion, fechareferenciapreciounitario);

                if (actualizar)
                {
                    Button1_Click(sender, e);
                    Label1.Text = "Producto '" + descripcion + "' se actualizo correctamente.";
                    Label1.ForeColor = System.Drawing.Color.Green;
                     
                }
                else
                {
                    Label1.Text = "Error al actualizar el producto '" + descripcion + "',verifique que los campos sean correctos o que el producto con codigo '" + codigo + "'exista!.";
                    Label1.ForeColor = System.Drawing.Color.Red;
                }
                 
            }     
                catch (Exception ex)
                {
                   Label1.Text = "Error: " + ex.Message;
                   Label1.ForeColor = System.Drawing.Color.Red;
            }
            

        }

        protected void Button5_Click(object sender, EventArgs e)
        {
            try
            {
                WebReference.WebService1 obj = new WebReference.WebService1();
                int codigo = int.Parse(TextBoxcodigo.Text);
                string descripcion = TextBoxdescripcion.Text;
                bool eliminado = obj.deleteproducto(codigo);

                if (eliminado)
                {
                    Button1_Click(sender, e);
                    Label1.Text = "El Producto '" + descripcion + "',se elimino correctamente.";
                    Label1.ForeColor = System.Drawing.Color.Green;
                     
                }
                else
                {
                    Label1.Text = "Error al eliminar producto con codigo '" + codigo + "',ingrese un codigo de producto valido!.";
                    Label1.ForeColor = System.Drawing.Color.Red;
                }
            }
                 catch (Exception ex)
                {
                   Label1.Text = "Error al eliminar producto: " + ex.Message;
                   Label1.ForeColor = System.Drawing.Color.Red;
            }
        }
        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {    
            try
            {   //guardo en la variable filaseleccionada la fila que se seleciono en el gridview.
                GridViewRow filaSeleccionada = GridView1.SelectedRow;
              if (filaSeleccionada != null)
              {
                    // Extraigo los valores de las celdas de la fila.
                string valorColumna1 = filaSeleccionada.Cells[1].Text;
                string valorColumna2 = filaSeleccionada.Cells[2].Text;
                string valorColumna3 = filaSeleccionada.Cells[3].Text;
                string valorColumna4 = filaSeleccionada.Cells[4].Text;
                string valorColumna5 = filaSeleccionada.Cells[5].Text;
                string valorColumna6 = filaSeleccionada.Cells[6].Text;
                string valorColumna7 = filaSeleccionada.Cells[7].Text;
                string valorColumna8 = filaSeleccionada.Cells[8].Text;
                 

                // Asigna los valores a los TextBox.
                TextBoxcodigo.Text = valorColumna1;
                TextBoxdescripcion.Text = valorColumna2;
                TextBoxstockactual.Text = valorColumna3;
                TextBoxstockminimo.Text = valorColumna4;
                TextBoxunidamedida.Text = valorColumna5;
                TextBoxpreciounitario.Text = valorColumna6;
                TextBoxfechaultima.Text = valorColumna7;
                TextBoxfechareferencia.Text = valorColumna8;
              }
            }
                catch (Exception ex)
               {
                  Label1.Text = "Error al seleccionar fila: " + ex.Message;
                  Label1.ForeColor = System.Drawing.Color.Red;
            }
        }

        private float NormalizeAndParseFloat(string input)
        {
            // Reemplazar la coma por punto para asegurar la conversion adecuada.
            string normalizedInput = input.Replace(",", ".");

            // Parsear con InvariantCulture para asegurar el punto como separador decimal.
            return float.Parse(normalizedInput, CultureInfo.InvariantCulture);
        }
        protected void Calendar1_SelectionChanged(object sender, EventArgs e)
        {
            TextBoxfechareferencia.Text= Calendar1.SelectedDate.ToString("dd/MM/yyyy");
             

        }

        protected void Calendar2_SelectionChanged(object sender, EventArgs e)
        {
            TextBoxfechaultima.Text = Calendar2.SelectedDate.ToString("dd/MM/yyyy");
            
        }

        protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string unidadMedidaSeleccionada = DropDownList1.SelectedValue;

            // Asignar el valor al TextBox TextBoxunidamedida
            TextBoxunidamedida.Text = unidadMedidaSeleccionada;
        }
         
    }
}