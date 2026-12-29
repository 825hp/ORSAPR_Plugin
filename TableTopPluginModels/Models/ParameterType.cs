namespace TableTopPluginModels.Models
{
    /// <summary>
    /// Перечисление параметров столешницы
    /// </summary>
    public enum ParameterType
    {
        /// <summary>
        /// Длина столешницы
        /// </summary>
        Length,

        /// <summary>
        /// Ширина столешницы
        /// </summary>
        Width,

        /// <summary>
        /// Высота столешницы
        /// </summary>
        Height,

        /// <summary>
        /// Радиус скругления углов
        /// </summary>
        CornerRadius,

        /// <summary>
        /// Радиус фаски
        /// </summary>
        ChamferRadius,

        /// <summary>
        /// Амплитуда волны по периметру
        /// </summary>
        WaveAmplitude,

        /// <summary>
        /// Диаметр отверстия в центре столешницы
        /// </summary>
        HoleDiameter
    }
}