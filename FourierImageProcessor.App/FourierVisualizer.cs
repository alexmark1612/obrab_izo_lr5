namespace FourierImageProcessor.App;

using System;
using System.Drawing;
using System.Numerics;

/// <summary>
/// Предоставляет методы для визуализации результатов преобразования Фурье.
/// </summary>
public static class FourierVisualizer
{
    /// <summary>
    /// Создает растровое изображение, представляющее амплитудный спектр (логарифмический масштаб).
    /// </summary>
    /// <param name="fourierData">2D массив комплексных коэффициентов Фурье.</param>
    /// <returns>Полутоновое изображение амплитудного спектра.</returns>
    public static Bitmap CreateMagnitudeImage(Complex[,] fourierData)
    {
        // Узнаем размеры картинки: сколько строк (высота) и столбцов (ширина)
        int height = fourierData.GetLength(0);
        int width = fourierData.GetLength(1);
        // Создаем пустую картинку такого же размера
        Bitmap bitmap = new Bitmap(width, height);
        
        // Вычисление амплитуды (силы сигнала) для каждой точки
        double[,] magnitude = FourierTransformer.ComputeMagnitude(fourierData);
        // Применяем логарифмическое масштабирование, чтобы слабые сигналы стали виднее
        double[,] logMagnitude = FourierTransformer.ApplyLogScaling(magnitude);
        // Поиск максимума для нормализации (самого яркого пикселя)
        double max = FindMax(logMagnitude);
        if (max < 0.001) max = 1; // Если максимум почти ноль, чтобы не делить на ноль
        
        // Создание полутонового изображения (оттенки серого)
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                
                // Нормализуем значение: делим на максимум, получаем число от 0 до 1
                double normalized = logMagnitude[y, x] / max;
                // Преобразуем в яркость от 0 (черный) до 255 (белый)
                int intensity = (int)(normalized * 255);
                // Убеждаемся, что яркость не вышла за границы
                intensity = Math.Clamp(intensity, 0, 255);
                // Устанавливаем пиксель в оттенке серого (R=G=B)

                bitmap.SetPixel(x, y, Color.FromArgb(intensity, intensity, intensity));
            }
        }
        
        return bitmap;
    }
    
    /// <summary>
    /// Создает растровое изображение, где действительная часть коэффициентов Фурье отображается в цветах.
    /// </summary>
    /// <param name="fourierData">2D массив комплексных коэффициентов Фурье.</param>
    /// <returns>Цветное изображение, представляющее действительную часть.</returns>
    public static Bitmap CreateRealPartImage(Complex[,] fourierData)
    {
        int height = fourierData.GetLength(0);
        int width = fourierData.GetLength(1);
        Bitmap bitmap = new Bitmap(width, height);
        
        // Поиск минимального и максимального значения действительной части
        // Действительная часть - это как "реальная" составляющая числа
        double minReal = double.MaxValue; // Начинаем с очень большого числа
        double maxReal = double.MinValue; // Начинаем с очень маленького числа
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                double real = fourierData[y, x].Real; // Берем действительную часть
                if (real < minReal) minReal = real; // Если нашли меньше - запоминаем
                if (real > maxReal) maxReal = real; // Если нашли больше - запоминаем
            }
        }
        
        // Диапазон - разница между максимумом и минимумом
        double range = maxReal - minReal;
        if (range < 0.001) range = 1; // Если диапазон почти нулевой, чтобы не делить на ноль
        
        // Отображение действительной части в цвета HSV
        // HSV - это модель цвета: Оттенок (Hue), Насыщенность (Saturation), Яркость (Value)
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                double real = fourierData[y, x].Real;
                // Нормализуем: превращаем значение в диапазон от 0 до 1
                double normalized = (real - minReal) / range;
                
                // Использование оттенка на основе нормализованного значения (0-360 градусов)
                // 0° - красный, 120° - зеленый, 240° - синий
                int hue = (int)(normalized * 360) % 360;
                Color color = HsvToRgb(hue, 1.0, 1.0); // Полная насыщенность и яркость
                bitmap.SetPixel(x, y, color);
            }
        }
        
        return bitmap;
    }
    
    /// <summary>
    /// Создает растровое изображение, где мнимая часть коэффициентов Фурье отображается в цветах.
    /// </summary>
    /// <param name="fourierData">2D массив комплексных коэффициентов Фурье.</param>
    /// <returns>Цветное изображение, представляющее мнимую часть.</returns>
    public static Bitmap CreateImaginaryPartImage(Complex[,] fourierData)
    {
        int height = fourierData.GetLength(0);
        int width = fourierData.GetLength(1);
        Bitmap bitmap = new Bitmap(width, height);
        
        // Поиск минимального и максимального значения мнимой части
        // Мнимая часть - это как "воображаемая" составляющая числа (содержит символ i)
        double minImag = double.MaxValue; // Начинаем с очень большого числа
        double maxImag = double.MinValue; // Начинаем с очень маленького числа
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                double imag = fourierData[y, x].Imaginary; // Берем мнимую часть
                if (imag < minImag) minImag = imag; // Если нашли меньше - запоминаем
                if (imag > maxImag) maxImag = imag; // Если нашли больше - запоминаем
            }
        }
        
        // Диапазон - разница между максимумом и минимумом
        double range = maxImag - minImag;
        if (range < 0.001) range = 1; // Если диапазон почти нулевой, чтобы не делить на ноль
        
        // Отображение мнимой части в холодную цветовую палитру
        // Холодные цвета: синий, голубой, фиолетовый
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                double imag = fourierData[y, x].Imaginary;
                // Нормализуем: превращаем значение в диапазон от 0 до 1
                double normalized = (imag - minImag) / range;
                
                // Градиент от синего к голубому:
                // - Синий компонент всегда максимальный (255)
                // - Зеленый компонент растет от 0 до 255 в зависимости от normalized
                // - Красный компонент уменьшается от 128 до 0
                int blue = 255; // Всегда синий на максимуме
                int green = (int)(normalized * 255); // Чем больше normalized, тем зеленее
                int red = (int)((1 - normalized) * 128); // Чем меньше normalized, тем краснее (но не сильно)
                
                // Убеждаемся, что значения цвета не выходят за пределы 0-255
                red = Math.Clamp(red, 0, 255);
                green = Math.Clamp(green, 0, 255);
                blue = Math.Clamp(blue, 0, 255);
                
                // Устанавливаем цвет пикселя
                bitmap.SetPixel(x, y, Color.FromArgb(red, green, blue));
            }
        }
        
        return bitmap;
    }
    
    /// <summary>
    /// Создает растровое изображение, представляющее фазовый спектр.
    /// </summary>
    /// <param name="fourierData">2D массив комплексных коэффициентов Фурье.</param>
    /// <returns>Цветное изображение, представляющее фазовые углы.</returns>
    public static Bitmap CreatePhaseImage(Complex[,] fourierData)
    {
        int height = fourierData.GetLength(0);
        int width = fourierData.GetLength(1);
        Bitmap bitmap = new Bitmap(width, height);
        
        // Вычисление фазы (угла) для каждого комплексного числа
        // Фаза показывает "направление" сигнала в комплексной плоскости
        double[,] phase = FourierTransformer.ComputePhase(fourierData);
        
        // Фаза находится в диапазоне от -π до π, преобразуем в 0-2π затем в оттенок
        // π (пи) ≈ 3.14, 2π ≈ 6.28 - полный круг
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                double angle = phase[y, x]; // в радианах
                // Преобразование в диапазон 0-2π (от 0 до полного круга)
                // Если угол отрицательный, добавляем 2π, чтобы он стал положительным
                if (angle < 0) angle += 2 * Math.PI;
                
                // Отображение в оттенок (0-360 градусов)
                // Умножаем на 180/π чтобы перевести радианы в градусы
                int hue = (int)(angle * 180 / Math.PI) % 360;
                // Преобразуем оттенок в цвет с полной насыщенностью и яркостью
                Color color = HsvToRgb(hue, 1.0, 1.0);
                bitmap.SetPixel(x, y, color);
            }
        }
        
        return bitmap;
    }
    
    /// <summary>
    /// Создает составную визуализацию, показывающую и амплитуду, и фазу.
    /// </summary>
    /// <param name="fourierData">2D массив комплексных коэффициентов Фурье.</param>
    /// <returns>Цветное изображение, объединяющее информацию об амплитуде и фазе.</returns>
    public static Bitmap CreateCompositeImage(Complex[,] fourierData)
    {
        int height = fourierData.GetLength(0);
        int width = fourierData.GetLength(1);
        Bitmap bitmap = new Bitmap(width, height);
        
        // Вычисление амплитуды и фазы
        // Амплитуда - это "сила" сигнала, фаза - это "направление"
        double[,] magnitude = FourierTransformer.ComputeMagnitude(fourierData);
        double[,] logMagnitude = FourierTransformer.ApplyLogScaling(magnitude); // Логарифмическое масштабирование
        double[,] phase = FourierTransformer.ComputePhase(fourierData);
        
        // Нормализация амплитуды (приводим к диапазону 0-1)
        double maxMag = FindMax(logMagnitude);
        if (maxMag < 0.001) maxMag = 1; // Защита от деления на ноль
        
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                // Значение из амплитуды (яркость)
                // Чем больше амплитуда, тем ярче пиксель
                double value = logMagnitude[y, x] / maxMag;
                value = Math.Clamp(value, 0, 1); // Ограничиваем от 0 до 1
                
                // Оттенок из фазы
                // Разные фазы дают разные цвета
                double angle = phase[y, x];
                if (angle < 0) angle += 2 * Math.PI; // Преобразуем в положительный угол
                int hue = (int)(angle * 180 / Math.PI) % 360; // Переводим радианы в градусы
                
                // Насыщенность фиксирована на 1.0 (максимальная насыщенность)
                // Яркость (value) берется из амплитуды
                Color color = HsvToRgb(hue, 1.0, value);
                bitmap.SetPixel(x, y, color);
            }
        }
        
        return bitmap;
    }
    
    /// <summary>
    /// Преобразует цвет HSV в RGB.
    /// </summary>
    private static Color HsvToRgb(int hue, double saturation, double value)
    {
        // HSV: Hue (оттенок), Saturation (насыщенность), Value (яркость)
        // Это популярная модель цвета, похожая на цветовой круг
        
        // c - хрома (цветность) = яркость * насыщенность
        double c = value * saturation;
        // x - промежуточное значение для вычисления RGB компонентов
        double x = c * (1 - Math.Abs((hue / 60.0) % 2 - 1));
        // m - минимальное значение, которое нужно добавить к каждому компоненту
        double m = value - c;
        
        // В зависимости от оттенка (hue) определяем, какие компоненты (R,G,B) будут максимальными
        double r1 = 0, g1 = 0, b1 = 0;
        if (hue < 60) { r1 = c; g1 = x; b1 = 0; }      // От красного к желтому
        else if (hue < 120) { r1 = x; g1 = c; b1 = 0; } // От желтого к зеленому
        else if (hue < 180) { r1 = 0; g1 = c; b1 = x; } // От зеленого к голубому
        else if (hue < 240) { r1 = 0; g1 = x; b1 = c; } // От голубого к синему
        else if (hue < 300) { r1 = x; g1 = 0; b1 = c; } // От синего к пурпурному
        else { r1 = c; g1 = 0; b1 = x; }                // От пурпурного к красному
        
        // Добавляем m к каждому компоненту и масштабируем до диапазона 0-255
        int r = (int)((r1 + m) * 255);
        int g = (int)((g1 + m) * 255);
        int b = (int)((b1 + m) * 255);
        
        // Убеждаемся, что значения не выходят за пределы 0-255
        r = Math.Clamp(r, 0, 255);
        g = Math.Clamp(g, 0, 255);
        b = Math.Clamp(b, 0, 255);
        
        return Color.FromArgb(r, g, b);
    }
    
    /// <summary>
    /// Находит максимальное значение в 2D массиве.
    /// </summary>
    private static double FindMax(double[,] data)
    {
        int height = data.GetLength(0); // Количество строк
        int width = data.GetLength(1);  // Количество столбцов
        double max = double.MinValue;   // Начинаем с самого маленького возможного числа
        
        // Проходим по всем элементам массива (как по таблице)
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                // Если текущий элемент больше текущего максимума, обновляем максимум
                if (data[y, x] > max) max = data[y, x];
            }
        }
        
        return max; // Возвращаем найденное максимальное значение
    }
}