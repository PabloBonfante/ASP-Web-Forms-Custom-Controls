using System;
using System.Collections;
using System.ComponentModel;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ServerSideControl.Controls
{
    [DefaultProperty("SearchPlaceholder")]
    [ToolboxData("<{0}:SearchCheckBoxList runat=\"server\"></{0}:SearchCheckBoxList>")]
    [ParseChildren(true, "Items")]
    [PersistChildren(false)]
    public class SearchCheckBoxList : CompositeControl, IRepeatInfoUser
    {
        // Controles hijos
        private TextBox _tbSearch;
        private Button _btnClear;
        private CheckBoxList _checkBoxList;
        private Label _lbItemCount;

        #region Properties

        [Category("Appearance")]
        [DefaultValue("Buscar...")]
        public string SearchPlaceholder
        {
            get { return (string)(ViewState["SearchPlaceholder"] ?? "Buscar..."); }
            set { ViewState["SearchPlaceholder"] = value; }
        }

        [Category("Behavior")]
        [DefaultValue(true)]
        public bool ShowItemCount
        {
            get { return (bool)(ViewState["ShowItemCount"] ?? true); }
            set { ViewState["ShowItemCount"] = value; }
        }

        [Category("Behavior")]
        [DefaultValue(true)]
        public bool ShowClearButton
        {
            get { return (bool)(ViewState["ShowClearButton"] ?? true); }
            set { ViewState["ShowClearButton"] = value; }
        }

        // Propiedad Items que se delega al CheckBoxList interno
        [PersistenceMode(PersistenceMode.InnerDefaultProperty)]
        [MergableProperty(false)]
        public virtual ListItemCollection Items
        {
            get
            {
                EnsureChildControls();
                return _checkBoxList.Items;
            }
        }

        // Propiedades que se delegan al CheckBoxList interno
        [Bindable(true)]
        public object DataSource
        {
            get
            {
                EnsureChildControls();
                return _checkBoxList.DataSource;
            }
            set
            {
                EnsureChildControls();
                _checkBoxList.DataSource = value;
            }
        }

        public string DataTextField
        {
            get
            {
                EnsureChildControls();
                return _checkBoxList.DataTextField;
            }
            set
            {
                EnsureChildControls();
                _checkBoxList.DataTextField = value;
            }
        }

        public string DataValueField
        {
            get
            {
                EnsureChildControls();
                return _checkBoxList.DataValueField;
            }
            set
            {
                EnsureChildControls();
                _checkBoxList.DataValueField = value;
            }
        }

        public RepeatDirection RepeatDirection
        {
            get
            {
                EnsureChildControls();
                return _checkBoxList.RepeatDirection;
            }
            set
            {
                EnsureChildControls();
                _checkBoxList.RepeatDirection = value;
            }
        }

        public RepeatLayout RepeatLayout
        {
            get
            {
                EnsureChildControls();
                return _checkBoxList.RepeatLayout;
            }
            set
            {
                EnsureChildControls();
                _checkBoxList.RepeatLayout = value;
            }
        }

        public int RepeatColumns
        {
            get
            {
                EnsureChildControls();
                return _checkBoxList.RepeatColumns;
            }
            set
            {
                EnsureChildControls();
                _checkBoxList.RepeatColumns = value;
            }
        }

        public string DataTextFormatString
        {
            get
            {
                EnsureChildControls();
                return _checkBoxList.DataTextFormatString;
            }
            set
            {
                EnsureChildControls();
                _checkBoxList.DataTextFormatString = value;
            }
        }

        #endregion

        protected override void CreateChildControls()
        {
            Controls.Clear();

            // Crear el campo de búsqueda
            _tbSearch = new TextBox();
            _tbSearch.ID = "searchTextBox";
            _tbSearch.CssClass = "search-checkboxlist-input";
            _tbSearch.Attributes["placeholder"] = SearchPlaceholder;
            _tbSearch.Attributes["onkeyup"] = "filterCheckBoxList(this)";
            Controls.Add(_tbSearch);

            if (ShowClearButton)
            {
                _btnClear = new Button();
                _btnClear.ID = "Btn_Clear";
                _btnClear.UseSubmitBehavior = false;
                _btnClear.CssClass = "btn-clear";
                _btnClear.Text = "Limpiar";
                _btnClear.ToolTip = "Limpiar";
                _btnClear.Click += Clear_Click;
                Controls.Add(_btnClear);
            }

            // Crear el label del contador
            if (ShowItemCount)
            {
                _lbItemCount = new Label();
                _lbItemCount.ID = "itemCountLabel";
                _lbItemCount.CssClass = "item-count";
                Controls.Add(_lbItemCount);
            }

            // Crear el CheckBoxList interno - este es el control principal
            _checkBoxList = new CheckBoxList();
            _checkBoxList.ID = "checkBoxList";
            Controls.Add(_checkBoxList);
        }

        protected override void Render(HtmlTextWriter writer)
        {
            // Renderizar contenedor principal
            writer.AddAttribute(HtmlTextWriterAttribute.Class, "search-checkboxlist-container");
            writer.RenderBeginTag(HtmlTextWriterTag.Div);

            // Renderizar campo de búsqueda
            writer.AddAttribute(HtmlTextWriterAttribute.Class, "search-box-container");
            writer.RenderBeginTag(HtmlTextWriterTag.Div);
            _tbSearch.RenderControl(writer);

            if (ShowClearButton && _lbItemCount != null)
            {
                _btnClear.RenderControl(writer);
            }
            writer.RenderEndTag(); // div.search-box-container

            if (ShowItemCount && _lbItemCount != null)
            {
                _lbItemCount.RenderControl(writer);
            }

            // Renderizar CheckBoxList
            writer.AddAttribute(HtmlTextWriterAttribute.Class, "checkboxlist-items");
            writer.RenderBeginTag(HtmlTextWriterTag.Div);
            _checkBoxList.RenderControl(writer);
            writer.RenderEndTag(); // div.checkboxlist-items

            writer.RenderEndTag(); // div.search-checkboxlist-container
        }

        protected override void OnPreRender(EventArgs e)
        {
            base.OnPreRender(e);

            EnsureChildControls();

            // Actualizar el contador de items
            if (ShowItemCount && _lbItemCount != null)
            {
                _lbItemCount.Text = $"({_checkBoxList.Items.Count} elementos)";
            }

            // Registrar el script de filtrado
            RegisterClientScript();
        }

        private void RegisterClientScript()
        {
            string scriptKey = "SearchCheckBoxListScript";
            if (Page.ClientScript.IsClientScriptBlockRegistered(GetType(), scriptKey))
                return;

            string script = @"
<script type='text/javascript'>
    function filterCheckBoxList(input) {
        var searchTerm = input.value.toLowerCase();
        var container = input.parentNode.parentNode;
        var checkBoxList = container.querySelector('.checkboxlist-items');
        var checkboxes = checkBoxList.querySelectorAll('input[type=""checkbox""]');
        var labels = checkBoxList.querySelectorAll('label');
        var visibleCount = 0;

        for (var i = 0; i < labels.length; i++) {
            var label = labels[i];
            var text = label.textContent || label.innerText;
            var listItem = label.parentNode;

            if (text.toLowerCase().indexOf(searchTerm) > -1) {
                listItem.style.display = '';
                visibleCount++;
            } else {
                listItem.style.display = 'none';
            }
        }

        // Actualizar contador si existe
        var countElement = container.querySelector('.item-count');
        if (countElement) {
            countElement.textContent = '(' + visibleCount + ' de ' + labels.length + ' elementos)';
        }
    }
</script>";

            Page.ClientScript.RegisterClientScriptBlock(GetType(), scriptKey, script, false);
        }

        #region Métodos delegados al CheckBoxList interno

        public void DataBind()
        {
            EnsureChildControls();
            _checkBoxList.DataBind();
        }

        public ListItem FindItemByValue(string value)
        {
            EnsureChildControls();
            return _checkBoxList.Items.FindByValue(value);
        }

        public ListItem FindItemByText(string text)
        {
            EnsureChildControls();
            return _checkBoxList.Items.FindByText(text);
        }

        public override void Focus()
        {
            EnsureChildControls();
            _tbSearch.Focus();
        }

        #endregion

        #region Implementación de IRepeatInfoUser

        Style IRepeatInfoUser.GetItemStyle(ListItemType itemType, int repeatIndex)
        {
            EnsureChildControls();
            return ((IRepeatInfoUser)_checkBoxList).GetItemStyle(itemType, repeatIndex);
        }

        void IRepeatInfoUser.RenderItem(ListItemType itemType, int repeatIndex, RepeatInfo repeatInfo, HtmlTextWriter writer)
        {
            EnsureChildControls();
            ((IRepeatInfoUser)_checkBoxList).RenderItem(itemType, repeatIndex, repeatInfo, writer);
        }

        bool IRepeatInfoUser.HasFooter
        {
            get
            {
                EnsureChildControls();
                return ((IRepeatInfoUser)_checkBoxList).HasFooter;
            }
        }

        bool IRepeatInfoUser.HasHeader
        {
            get
            {
                EnsureChildControls();
                return ((IRepeatInfoUser)_checkBoxList).HasHeader;
            }
        }

        bool IRepeatInfoUser.HasSeparators
        {
            get
            {
                EnsureChildControls();
                return ((IRepeatInfoUser)_checkBoxList).HasSeparators;
            }
        }

        int IRepeatInfoUser.RepeatedItemCount
        {
            get
            {
                EnsureChildControls();
                return ((IRepeatInfoUser)_checkBoxList).RepeatedItemCount;
            }
        }

        #endregion

        #region Sobrescribir propiedades requeridas por CompositeControl

        [Browsable(false)]
        public override string ClientID
        {
            get { EnsureChildControls(); return _checkBoxList.ClientID; }
        }

        //[Browsable(false)]
        //public override string UniqueID
        //{
        //    get { EnsureChildControls(); return _checkBoxList.UniqueID; }
        //}

        #endregion

        private void Clear_Click(object sender, EventArgs e)
        {
            ClearSelectedItems();
        }

        public void ClearSelectedItems()
        {
             Items
            .Cast<ListItem>()
            .Where(item => item.Selected)
            .ToList()
            .ForEach(item => item.Selected = false);
        }
    }
}