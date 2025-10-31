using System;
using System.Web;
using System.Web.UI;

// El nombre del recurso debe coincidir con el 'Namespace.FileName.Extension'
// asumiendo que el Build Action de los archivos es "Embedded Resource".
[assembly: WebResource("ServerSideControl.CSS.Select.css", "text/css")]
[assembly: WebResource("ServerSideControl.JS.Select.js", "application/javascript")]

namespace ServerSideControl.Controls
{
    public partial class Select
    {
        protected override void OnPreRender(EventArgs e)
        {
            base.OnPreRender(e);
            RegisterClientResource();
        }

        private void RegisterClientResource()
        {
            string cssResource = "ServerSideControl.CSS.Select.css",
                   jsResource = "ServerSideControl.JS.Select.js";

            // Registrar JS
            if (!Page.ClientScript.IsClientScriptIncludeRegistered(jsResource))
            {
                Page.ClientScript.RegisterClientScriptInclude(jsResource,
                    Page.ClientScript.GetWebResourceUrl(this.GetType(), jsResource));
            }

            // Registro el CSS
            if (HttpContext.Current.Items[cssResource] == null)
            {
                string cssUrl = Page.ClientScript.GetWebResourceUrl(this.GetType(), cssResource);
                Page.Header.Controls.Add(
                    new LiteralControl($"<link href=\"{cssUrl}\" rel=\"stylesheet\" type=\"text/css\" />")
                );

                // Marcamos como registrado en el contexto actual
                HttpContext.Current.Items[cssResource] = true;
            }
        }
    }
}
