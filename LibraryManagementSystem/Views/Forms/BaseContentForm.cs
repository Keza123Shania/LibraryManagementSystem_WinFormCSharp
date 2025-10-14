using System.Windows.Forms;

namespace LibraryManagementSystem
{
    /// <summary>
    /// Base class for all forms that will be loaded into the content panel of the main dashboard.
    /// This ensures they inherit common properties like no border and dock fill.
    /// </summary>
    public partial class BaseContentForm : Form
    {
        public BaseContentForm()
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.Dock = DockStyle.Fill;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ControlBox = false; // Hide default control box
        }
    }
}
