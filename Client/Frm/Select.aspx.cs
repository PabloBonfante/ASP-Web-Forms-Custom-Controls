using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Client.Frm
{
    public partial class Select : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //// Llenar con datos
            ////chkListCategories.DataSource = GetCategories();
            //chkListCategories.DataTextField = "Name";
            //chkListCategories.DataValueField = "Id";
            //chkListCategories.DataBind();

            //// O agregar items manualmente
            //chkListCategories.Items.Add(new ListItem("Tecnología", "1"));
            //chkListCategories.Items.Add(new ListItem("Deportes", "2"));

            //// Obtener items seleccionados
            //foreach (ListItem item in chkListCategories.Items)
            //{
            //    if (item.Selected)
            //    {
            //        // Procesar item seleccionado
            //    }
            //}
        }

        protected void asd_Click(object sender, EventArgs e)
        {
            var asd = 2 * 2;
        }
    }
}