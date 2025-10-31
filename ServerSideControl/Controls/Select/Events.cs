using System;
using System.Web.UI.WebControls;

namespace ServerSideControl.Controls
{
    public partial class Select 
    {
        //Fields
        private static readonly object EventClick;
        private static readonly object EventCommand;

        //Events        
        public event EventHandler Click
        {
            add { Events.AddHandler(EventClick, value); }
            remove { Events.RemoveHandler(EventClick, value); }
        }

        public event CommandEventHandler Command
        {
            add { Events.AddHandler(EventCommand, value); }
            remove { Events.RemoveHandler(EventCommand, value); }
        }

        protected void OnClick(EventArgs e)
        {
            EventHandler handler = (EventHandler)base.Events[EventClick];
            if (handler != null) handler(this, e);
        }

        private void Clear_Click(object sender, EventArgs e)
        {
            ClearSelectedItems();
        }
    }
}
