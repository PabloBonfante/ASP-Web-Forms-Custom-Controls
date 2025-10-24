using System.ComponentModel;

namespace ServerSideControl.Controls
{
    public partial class Select 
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

        [Bindable(true)]
        [Category("Data")]
        [DefaultValue(true)]
        [Localizable(true)]
        public bool IsMultiSelect
        {
            get
            {
                return (bool)(ViewState["IsMultiSelect"] ?? true);
            }
            set
            {
                ViewState["IsMultiSelect"] = value;
            }
        }

        [Bindable(true)]
        [Category("Data")]
        [DefaultValue(0)]
        [Localizable(true)]
        public int CurrentPage
        {
            get
            {
                return (int)(ViewState["CurrentPage"] ?? 0);
            }
            set
            {
                ViewState["CurrentPage"] = value;
            }
        }

        [Bindable(true)]
        [Category("Data")]
        [DefaultValue(0)]
        [Localizable(true)]
        public int TotalPages
        {
            get
            {
                return (int)(ViewState["TotalPages"] ?? 0);
            }
            set
            {
                ViewState["TotalPages"] = value;
            }
        }

        // DataSource
        public string DataSourceID { get; set; } = "";
        public string DataTextField { get; set; } = "Text";
        public string DataValueField { get; set; } = "Value";
    }
}
