using System;
using System.Windows.Forms;

namespace Presentacion
{
    public class FormBase : Form
    {
        public FormBase()
        {

        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            // Forzar layout cuando se carga
            this.PerformLayout();
        }
    }
}