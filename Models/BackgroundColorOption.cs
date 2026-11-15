using System.Windows.Media;

namespace KfuPet_Tool.Models
{
    /// <summary>
    /// 桌宠窗口背景色的预设选项，供工具栏下拉框选择。
    /// </summary>
    public class BackgroundColorOption
    {
        /// <summary>
        /// 下拉框中显示的名称。
        /// </summary>
        public string Name { get; init; } = string.Empty;

        /// <summary>
        /// 发送给 KfuPet 的颜色值（#AARRGGBB 或 Transparent）。
        /// </summary>
        public string Value { get; init; } = string.Empty;

        /// <summary>
        /// 下拉框中的色块预览。
        /// </summary>
        public Brush Preview { get; init; } = Brushes.Transparent;
    }
}
