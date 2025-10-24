using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ServerSideControl.Controls
{
    [DefaultProperty("Text")]
    [ToolboxData("<{0}:Select runat=server></{0}:Select>")]
    public class Select : WebControl
    {
        [Bindable(true)]
        [Category("Appearance")]
        [DefaultValue("")]
        [Localizable(true)]
        public string Text
        {
            get => (string)ViewState["Text"] ?? string.Empty;
            set => ViewState["Text"] = value;
        }

        protected override void RenderContents(HtmlTextWriter output)
        {
            output.Write(Text);
        }
    }
}
