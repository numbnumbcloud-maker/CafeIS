#nullable enable

using System.ComponentModel;
using System.Windows.Forms;

namespace CafeIS
{
    partial class IngredientsForm
    {
        private IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                components?.Dispose();

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new Container();
            SuspendLayout();

            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1100, 700);
            MinimumSize = new System.Drawing.Size(900, 600);
            Name = "IngredientsForm";
            Text = "Ингредиенты и закупки";
            StartPosition = FormStartPosition.CenterScreen;

            ResumeLayout(false);
        }

        #endregion
    }
}
