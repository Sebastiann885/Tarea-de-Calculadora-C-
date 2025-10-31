using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WeBcalculadora
{
    public partial class Calculadora : System.Web.UI.Page
    {
       
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        

        protected void bcalcular_Click(object sender, EventArgs e)
        {
          lresultado.Text = string.Empty;

          checkBox();
          RadioButton();
          DropDownList();
          List();
        }

        private void List()
        {
            float num1 = float.Parse(tvalor1.Text);
            float num2 = float.Parse(tvalor2.Text);

            foreach (ListItem item in ListBox1.Items)
            {
                if (item.Selected)
                {
                    string operacion = item.Text;

                    if (operacion == "Suma")
                        lresultado.Text += $" [ListBox] Suma: {ClsList.sumar(num1, num2)} ";
                    else if (operacion == "Resta")
                        lresultado.Text += $" [ListBox] Resta: {ClsList.restar(num1, num2)} ";
                    else if (operacion == "Multiplicacion")
                        lresultado.Text += $" [ListBox] Multiplicacion: {ClsList.multiplicar(num1, num2)} ";
                    else if (operacion == "Division")
                    {                         try
                        {
                            lresultado.Text += $" [ListBox] Division: {ClsList.dividir(num1, num2)} ";
                        }
                        catch (DivideByZeroException ex)
                        {
                            lresultado.Text += $" [ListBox] Error: {ex.Message} ";
                        }
                    }
                }
                }
            }
        
        private void checkBox()
        {
            ClsCheckbox operacion = new ClsCheckbox(float.Parse(tvalor1.Text), float.Parse(tvalor2.Text));

            if (Csuma.Checked)
                lresultado1.Text = $"[CheckBox] Suma: {operacion.sumar().ToString()}" + lresultado1.Text;

            if (Cresta.Checked)
                lresultado1.Text = lresultado1.Text + $" [CheckBox] Resta: {operacion.restar().ToString()}"  ;

        }

        private void RadioButton()
        {
            float num1 = float.Parse(tvalor1.Text);
            float num2 = float.Parse(tvalor2.Text);

            ClsRadionButton operacion = new ClsRadionButton();

            if (rsuma.Checked)
                lresultado3.Text = $"[RadioButton] Suma: {operacion.sumar(num1, num2).ToString()}";
            else if (rresta.Checked)
                lresultado3.Text = $"[RadioButton] Resta: {ClsRadionButton.restar(num1, num2).ToString()}";
        }

        public void DropDownList()
        {
            float num1 = float.Parse(tvalor1.Text);
            float num2 = float.Parse(tvalor2.Text);

            ClsDropdonwlist operacion = new ClsDropdonwlist(num1, num2);
            string seleccion = Dlista.SelectedValue;

            if (seleccion == "Suma")
                lresultado.Text += $" [DropDownList] Suma: {operacion.sumar()}";
            else if (seleccion == "Resta")
                lresultado.Text += $" [DropDownList] Resta: {operacion.restar()}";
            else if (seleccion == "Multiplicacion")
                lresultado.Text += $" [DropDownList] Multiplicacion: {operacion.multiplicar()}";
            else if (seleccion == "Division")
            {
                try
                {
                    lresultado2.Text += $" [DropDownList] Division: {operacion.dividir()}";
                }
                catch (DivideByZeroException ex)
                {
                    lresultado2.Text += $" [DropDownList] Error: {ex.Message}";
                }
            }
        }
    }
}