using System.Windows;

namespace Imagine.Models
{
    public class DetectedSignDetail
    {
        public string SignInfo { get; set; }        // 标签文本内容
        public Rect SignViewbox { get; set; }       // 【核心】在原始图片上的像素矩形区域

        // UI 表现层属性
        public double CanvasPositionX { get; set; } // 目标标志在界面上的中心点 X
        public double CanvasPositionY { get; set; } // 目标标志在界面上的中心点 Y
        public double PopupCanvasX { get; set; }    // 放大镜相对于中心点的水平位移
        public double LineStartX { get; set; }      // 指引线连接点的起始 X
        public double LineStartY { get; set; }      // 指引线连接点的起始 Y
    }
}