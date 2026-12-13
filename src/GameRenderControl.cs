using System.Windows;
using System.Windows.Controls;

namespace CatCraft
{
    public class GameRenderControl : Border
    {
        private System.Windows.Controls.Image _image;
        
        public GameRenderControl()
        {
            _image = new System.Windows.Controls.Image();
            Child = _image;
            Background = System.Windows.Media.Brushes.Black;
        }
        
        public System.Windows.Controls.Image Image => _image;
        
        protected override Size MeasureOverride(Size availableSize)
        {
            return new Size(800, 600);
        }
    }
}