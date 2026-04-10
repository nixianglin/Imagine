using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Imagine.Views
{
    public partial class DetectionView : UserControl
    {
        private bool _isZoomed = false;

        public DetectionView()
        {
            InitializeComponent();
        }

        private void Image_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (ResultImageHolder.Source == null) return;

            if (!_isZoomed)
            {
                // 1. 获取点击位置
                Point clickPoint = e.GetPosition(ImageControlGrid);
                ZoomOverlay.Visibility = Visibility.Visible;

                // 2. 参数设置
                double boxWidth = InImageZoomBorder.Width;
                double boxHeight = InImageZoomBorder.Height;
                double scale = 4.0; // 放大倍率

                // 3. 计算放大框的显示位置 (智能避让逻辑)
                double boxLeft = clickPoint.X - boxWidth / 2;
                double boxTop = clickPoint.Y - boxHeight - 30; // 默认在上方 30px

                // --- 边界与避让检测 ---
                // 如果上方空间不足，显示在下方
                if (boxTop < 5)
                {
                    boxTop = clickPoint.Y + 30;
                }
                // 如果下方空间也不足（靠底部了），强制贴顶
                if (boxTop + boxHeight > ImageControlGrid.ActualHeight)
                {
                    boxTop = ImageControlGrid.ActualHeight - boxHeight - 5;
                }
                // 左右边界修正
                if (boxLeft < 5) boxLeft = 5;
                if (boxLeft + boxWidth > ImageControlGrid.ActualWidth)
                    boxLeft = ImageControlGrid.ActualWidth - boxWidth - 5;

                // 应用位置
                Canvas.SetLeft(InImageZoomBorder, boxLeft);
                Canvas.SetTop(InImageZoomBorder, boxTop);

                // 4. 核心：计算 VisualBrush 的 Viewbox (取景范围)
                double viewboxW = boxWidth / scale;
                double viewboxH = boxHeight / scale;
                double viewboxX = clickPoint.X - viewboxW / 2;
                double viewboxY = clickPoint.Y - viewboxH / 2;

                InImgBrush.Viewbox = new Rect(viewboxX, viewboxY, viewboxW, viewboxH);

                // 5. 绘制连接线
                // 根据框在鼠标上方还是下方，决定连线的起点
                Point lineStart = (boxTop < clickPoint.Y)
                    ? new Point(boxLeft + boxWidth / 2, boxTop + boxHeight) // 线从框底出
                    : new Point(boxLeft + boxWidth / 2, boxTop);             // 线从框顶出

                ConnectorLine.Data = Geometry.Parse($"M {lineStart.X},{lineStart.Y} L {clickPoint.X},{clickPoint.Y}");

                _isZoomed = true;
            }
            else
            {
                // 再次点击关闭
                ZoomOverlay.Visibility = Visibility.Collapsed;
                _isZoomed = false;
            }
        }
    }
}