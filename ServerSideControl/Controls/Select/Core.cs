using System.ComponentModel;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ServerSideControl.Controls
{
    /// <devdoc>
    ///    <para>Creates a control that allows the user to select a single or multiple items from a
    ///       drop-down list.</para>
    /// </devdoc>
    [
    SupportsEventValidation,
    ValidationProperty("SelectedItem")
    ]
    [DefaultProperty("Text")]
    [ToolboxData("<{0}:Select runat=server></{0}:Select>")]
    public partial class Select : ListControl
    {
        //protected override void AddAttributesToRender(HtmlTextWriter writer)
        //{
        //    writer.AddAttribute(HtmlTextWriterAttribute.Class, "zr-select");
        //    base.AddAttributesToRender(writer);
        //}

        //protected override void RenderContents(HtmlTextWriter output)
        //{
        //    output.Write(Text);
        //}

        public void ClearSelectedItems() 
        {
            Items
            .Cast<ListItem>()
            .ToList()
            .Where(item => item.Selected)
            .ToList()
            .ForEach(item => item.Selected = false);
        }
    }
}
