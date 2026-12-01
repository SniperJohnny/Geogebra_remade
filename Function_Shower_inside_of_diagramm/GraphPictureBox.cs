using System.Drawing;
using System.Windows.Forms;

namespace Function_Shower_inside_of_diagramm
{
    /// <summary>
    /// PictureBox mit Doppelpufferung (flimmerfreies Zeichnen) und Tastatur-/Mausrad-Fokus.
    /// </summary>
    public class GraphPictureBox : PictureBox
    {
        public GraphPictureBox()
        {
            SetStyle(
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.ResizeRedraw |
                ControlStyles.Selectable,
                true);

            TabStop = true;
            Cursor = Cursors.Cross;
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            Focus();
            base.OnMouseDown(e);
        }
    }
}
