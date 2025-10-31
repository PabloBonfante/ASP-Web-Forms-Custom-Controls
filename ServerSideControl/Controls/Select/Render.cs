using System.ComponentModel;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ServerSideControl.Controls
{
    public partial class Select 
    {
        protected override HtmlTextWriterTag TagKey => HtmlTextWriterTag.Div;
        protected override void AddAttributesToRender(HtmlTextWriter writer)
        {
            writer.AddAttribute(HtmlTextWriterAttribute.Class, "zr-select");
            base.AddAttributesToRender(writer);
        }
        protected override void RenderContents(HtmlTextWriter output)
        {
            RenderItems(output);
        }

        //protected internal void RenderItems(HtmlTextWriter writer)
        //{
        //    ListItemCollection liCollection = Items;
        //    int n = liCollection.Count;

        //    if (n > 0)
        //    {
        //        string MainId = $"{ID}_Main";

        //        //writer.AddAttribute(HtmlTextWriterAttribute.Class, "zr-dropdown");
        //        writer.AddAttribute(HtmlTextWriterAttribute.Type, "button");
        //        writer.AddAttribute(HtmlTextWriterAttribute.Onclick, $"{MainId}.hidden^=1");
        //        writer.RenderBeginTag("button");
        //        writer.Write(GetButtonText());
        //        writer.RenderEndTag(); // </button>

        //        writer.AddAttribute(HtmlTextWriterAttribute.Id, MainId);
        //        writer.AddAttribute(HtmlTextWriterAttribute.Class, "zr-select-container");
        //        writer.AddAttribute("hidden", "");
        //        writer.RenderBeginTag(HtmlTextWriterTag.Div);// Container

        //        // --- input ---
        //        writer.AddAttribute(HtmlTextWriterAttribute.Type, "search");
        //        //writer.AddAttribute(HtmlTextWriterAttribute.Class, "form-control");
        //        writer.AddAttribute("placeholder", "Buscar...");
        //        writer.AddAttribute("aria-label", "Ingrese un valor a buscar");
        //        writer.RenderBeginTag(HtmlTextWriterTag.Input);
        //        writer.RenderEndTag();

        //        // <ul class="zr-options dropdown-menu">
        //        //writer.AddAttribute(HtmlTextWriterAttribute.Class, "zr-options");
        //        writer.RenderBeginTag(HtmlTextWriterTag.Ul);

        //        for (int i = 0; i < n; i++)
        //        {
        //            ListItem li = liCollection[i];
        //            if (!li.Enabled) continue;

        //            //writer.AddAttribute(HtmlTextWriterAttribute.Class, "zr-item");
        //            writer.RenderBeginTag(HtmlTextWriterTag.Li); // <li>

        //            string inputId = $"{ID}_Item_{i}";

        //            // --- input ---
        //            writer.AddAttribute(HtmlTextWriterAttribute.Id, inputId);
        //            writer.AddAttribute(HtmlTextWriterAttribute.Name, IsMultiSelect ? $"{UniqueID}_{i}" : UniqueID);
        //            writer.AddAttribute(HtmlTextWriterAttribute.Type, IsMultiSelect ? "checkbox" : "radio");
        //            //writer.AddAttribute(HtmlTextWriterAttribute.Class, "form-check-input me-1");
        //            writer.AddAttribute(HtmlTextWriterAttribute.Value, li.Value ?? string.Empty, true);
        //            if (li.Selected) writer.AddAttribute(HtmlTextWriterAttribute.Checked, "checked");
        //            writer.RenderBeginTag(HtmlTextWriterTag.Input);
        //            writer.RenderEndTag();

        //            // --- label ---
        //            writer.AddAttribute(HtmlTextWriterAttribute.For, inputId);
        //            //writer.AddAttribute(HtmlTextWriterAttribute.Class, "form-check-label stretched-link");
        //            writer.RenderBeginTag(HtmlTextWriterTag.Label);
        //            HttpUtility.HtmlEncode(li.Text, writer);
        //            writer.RenderEndTag();

        //            writer.RenderEndTag(); // </li>

        //            if (Page != null)
        //                Page.ClientScript.RegisterForEventValidation(UniqueID, li.Value);
        //        }

        //        writer.RenderEndTag(); // </ul>
        //        RenderPaginator(writer);
        //        writer.RenderEndTag(); // </div>
        //    }
        //}


        protected internal void RenderItems(HtmlTextWriter writer)
        {
            ListItemCollection liCollection = Items;
            int n = liCollection.Count;

            if (n > 0)
            {
                string MainId = $"{ID}_Main";

                //writer.AddAttribute(HtmlTextWriterAttribute.Class, "zr-dropdown");
                writer.AddAttribute(HtmlTextWriterAttribute.Type, "button");
                writer.AddAttribute(HtmlTextWriterAttribute.Onclick, $"{MainId}.hidden^=1");
                writer.RenderBeginTag("button");
                writer.Write(GetButtonText());
                writer.RenderEndTag(); // </button>

                writer.AddAttribute(HtmlTextWriterAttribute.Id, MainId);
                writer.AddAttribute(HtmlTextWriterAttribute.Class, "zr-select-container");
                if(!Open) writer.AddAttribute("hidden", "");
                writer.RenderBeginTag(HtmlTextWriterTag.Div);// Container

                // --- input ---
                var tb_Search = new TextBox();
                tb_Search.ID = $"Tb_Search_{ID}";
                tb_Search.TextMode = TextBoxMode.Search;
                tb_Search.Attributes.Add("placeholder", "Buscar...");
                tb_Search.Attributes.Add("aria-label", "Ingrese un valor a buscar");
                tb_Search.ToolTip = "Ingrese un valor a buscar.";
                tb_Search.RenderControl(writer);

                var lb = new CheckBoxList();
                lb.ID = $"CBL_{ID}";
                lb.RepeatLayout = RepeatLayout.UnorderedList;
                lb.Items.AddRange(liCollection.Cast<ListItem>().ToArray());
                lb.AutoPostBack = true;
                //lb.SelectedIndexChanged += 
                lb.RenderControl(writer);

                RenderPaginator(writer);
                writer.RenderEndTag(); // </div>
            }
        }
        protected internal void RenderPaginator(HtmlTextWriter writer)
        {
            if (TotalPages <= 0)
                return;

            // <nav aria-label="Page navigation">
            writer.AddAttribute("aria-label", "Page navigation");
            writer.RenderBeginTag("nav");

            // <ul class="pagination">
            //writer.AddAttribute(HtmlTextWriterAttribute.Class, "pagination");
            writer.RenderBeginTag(HtmlTextWriterTag.Ul);

            // --- Botón "Anterior" ---
            if(CurrentPage <= 1) writer.AddAttribute(HtmlTextWriterAttribute.Disabled, "disabled");
            writer.RenderBeginTag(HtmlTextWriterTag.Li);

            string prevUrl = CurrentPage > 1 ? $"page={CurrentPage - 1}" : "#";

            var btn_prev = new LinkButton();
            btn_prev.ID = $"{ID}_btn_prev";
            btn_prev.Text = "&laquo;";
            btn_prev.OnClientClick = prevUrl;
            btn_prev.Attributes.Add("aria-label", "Anterior");
            btn_prev.RenderControl(writer);

            writer.RenderEndTag(); // </li>

            // --- Números de página ---
            for (int i = 1; i <= TotalPages; i++)
            {
                string activeClass = i == CurrentPage ? " active" : string.Empty;
                //writer.AddAttribute(HtmlTextWriterAttribute.Class, $"page-item{activeClass}");
                writer.RenderBeginTag(HtmlTextWriterTag.Li);

                var btn = new LinkButton();
                btn.ID = $"{ID}_btn_next{i}";
                btn.Text = i.ToString();
                btn.OnClientClick = $"page={i}";
                btn.RenderControl(writer);

                writer.RenderEndTag(); // </li>
            }

            // --- Botón "Siguiente" ---
            if (CurrentPage >= TotalPages) writer.AddAttribute(HtmlTextWriterAttribute.Disabled, "disabled");
            writer.RenderBeginTag(HtmlTextWriterTag.Li);

            string nextUrl = CurrentPage < TotalPages ? $"page={CurrentPage + 1}" : "#";
            var btn_next = new LinkButton();
            btn_next.ID = $"{ID}_btn_next";
            btn_next.Text = "&raquo;";
            btn_next.OnClientClick = nextUrl;
            btn_next.Attributes.Add("aria-label", "Siguiente");
            btn_next.RenderControl(writer);

            writer.RenderEndTag(); // </li>

            writer.RenderEndTag(); // </ul>
            writer.RenderEndTag(); // </nav>
        }

        private string GetButtonText() 
        {
            if (Items.Count == 0)
                return "Seleccione";

            return string.Join(", ", Items.Cast<ListItem>()
                                          .Where(item => item.Selected)
                                          .Select(item => item.Text));
        }
    }
}
