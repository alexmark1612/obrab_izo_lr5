namespace FourierImageProcessor.App;

using System;
using System.Drawing;
using System.Drawing.Imaging;

/// <summary>
/// Предоставляет утилиты обработки изображений для приложения преобразования Фурье.
/// </summary>
public static class ImageProcessor
{
    /// <summary>
    /// Преобразует цветное изображение в полутоновое.
    /// </summary>
    /// <param name="original">Исходное цветное изображение.</param>
    /// <returns>Полутоновое изображение.</returns>
    public static Bitmap ConvertToGrayscale(Bitmap original)
    {
        Bitmap grayscale = new Bitmap(original.Width, original.Height);
        
        for (int y = 0; y < original.Height; y++)
        {
            for (int x = 0; x < original.Width; x++)
            {
                Color pixel = original.GetPixel(x, y);
                int gray = (int)(pixel.R * 0.299 + pixel.G * 0.587 + pixel.B * 0.114);
                grayscale.SetPixel(x, y, Color.FromArgb(gray, gray, gray));
            }
        }
        
        return grayscale;
    }
    
    /// <summary>
    /// Преобразует цветное изображение в массив данных полутонов.
    /// </summary>
    /// <param name="original">Исходное цветное изображение.</param>
    /// <returns>2D массив значений полутонов (0-255).</returns>
    public static double[,] ConvertToGrayscaleData(Bitmap original)
    {
        int width = original.Width;
        int height = original.Height;
        double[,] data = new double[height, width];
        
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                Color pixel = original.GetPixel(x, y);
                data[y, x] = pixel.R * 0.299 + pixel.G * 0.587 + pixel.B * 0.114;
            }
        }
        
        return data;
    }
    
    /// <summary>
    /// Изменяет размер изображения до ближайшей степени двойки для оптимальной производительности FFT.
    /// </summary>
    /// <param name="original">Исходное изображение.</param>
    /// <returns>Изображение с размерами, кратными степени двойки.</returns>
    public static Bitmap ResizeToPowerOfTwo(Bitmap original)
    {
        int newWidth = NextPowerOfTwo(original.Width);
        int newHeight = NextPowerOfTwo(original.Height);
        
        if (newWidth == original.Width && newHeight == original.Height)
            return original;
        
        Bitmap resized = new Bitmap(newWidth, newHeight);
        using (Graphics g = Graphics.FromImage(resized))
        {
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            g.DrawImage(original, 0, 0, newWidth, newHeight);
        }
        
        return resized;
    }
    
    /// <summary>
    /// Изменяет размер изображения до указанных размеров.
    /// </summary>
    /// <param name="original">Исходное изображение.</param>
    /// <param name="width">Целевая ширина.</param>
    /// <param name="height">Целевая высота.</param>
    /// <returns>Изменённое изображение.</returns>
    public static Bitmap ResizeImage(Bitmap original, int width, int height)
    {
        if (width <= 0 || height <= 0)
            throw new ArgumentException("Ширина и высота должны быть положительными.");
        
        Bitmap resized = new Bitmap(width, height);
        using (Graphics g = Graphics.FromImage(resized))
        {
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            g.DrawImage(original, 0, 0, width, height);
        }
        
        return resized;
    }
    
    /// <summary>
    /// Нормализует данные изображения к диапазону 0-255.
    /// </summary>
    /// <param name="data">Входной массив данных.</param>
    /// <returns>Нормализованный массив данных.</returns>
    public static double[,] NormalizeImageData(double[,] data)
    {
        int height = data.GetLength(0);
        int width = data.GetLength(1);
        
        // Поиск минимума и максимума
        double min = double.MaxValue;
        double max = double.MinValue;
        
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                double value = data[y, x];
                if (value < min) min = value;
                if (value > max) max = value;
            }
        }
        
        // Нормализация к диапазону 0-255
        double range = max - min;
        if (range < 0.001) range = 1;
        
        double[,] normalized = new double[height, width];
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                normalized[y, x] = (data[y, x] - min) / range * 255;
            }
        }
        
        return normalized;
    }
    
    /// <summary>
    /// Преобразует 2D массив данных в полутоновое растровое изображение.
    /// </summary>
    /// <param name="data">2D массив значений интенсивности (0-255).</param>
    /// <returns>Полутоновое растровое изображение.</returns>
    public static Bitmap DataToBitmap(double[,] data)
    {
        int height = data.GetLength(0);
        int width = data.GetLength(1);
        Bitmap bitmap = new Bitmap(width, height);
        
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                int intensity = (int)Math.Clamp(data[y, x], 0, 255);
                bitmap.SetPixel(x, y, Color.FromArgb(intensity, intensity, intensity));
            }
        }
        
        return bitmap;
    }
    
    /// <summary>
    /// Сохраняет изображение в файл с автоматическим определением формата.
    /// </summary>
    /// <param name="image">Изображение для сохранения.</param>
    /// <param name="filePath">Полный путь для сохранения изображения.</param>
    /// <param name="format">Формат изображения (по умолчанию: PNG).</param>
    public static void SaveImage(Image image, string filePath, ImageFormat? format = null)
    {
        if (format == null)
        {
            string extension = System.IO.Path.GetExtension(filePath).ToLower();
            format = extension switch
            {
                ".jpg" or ".jpeg" => ImageFormat.Jpeg,
                ".bmp" => ImageFormat.Bmp,
                ".gif" => ImageFormat.Gif,
                ".tiff" => ImageFormat.Tiff,
                _ => ImageFormat.Png
            };
        }
        
        image.Save(filePath, format);
    }
    
    /// <summary>
    /// Применяет размытие по Гауссу к изображению (простое ядро 3x3).
    /// </summary>
    /// <param name="original">Исходное изображение.</param>
    /// <returns>Размытое изображение.</returns>
    public static Bitmap ApplyGaussianBlur(Bitmap original)
    {
        Bitmap blurred = new Bitmap(original.Width, original.Height);
        double[,] kernel = {
            {1, 2, 1},
            {2, 4, 2},
            {1, 2, 1}
        };
        double kernelSum = 16;
        
        for (int y = 1; y < original.Height - 1; y++)
        {
            for (int x = 1; x < original.Width - 1; x++)
            {
                double r = 0, g = 0, b = 0;
                
                for (int ky = -1; ky <= 1; ky++)
                {
                    for (int kx = -1; kx <= 1; kx++)
                    {
                        Color pixel = original.GetPixel(x + kx, y + ky);
                        double weight = kernel[ky + 1, kx + 1];
                        r += pixel.R * weight;
                        g += pixel.G * weight;
                        b += pixel.B * weight;
                    }
                }
                
                int red = (int)(r / kernelSum);
                int green = (int)(g / kernelSum);
                int blue = (int)(b / kernelSum);
                
                red = Math.Clamp(red, 0, 255);
                green = Math.Clamp(green, 0, 255);
                blue = Math.Clamp(blue, 0, 255);
                
                blurred.SetPixel(x, y, Color.FromArgb(red, green, blue));
            }
        }
        
        // Копирование краёв
        for (int y = 0; y < original.Height; y++)
        {
            blurred.SetPixel(0, y, original.GetPixel(0, y));
            blurred.SetPixel(original.Width - 1, y, original.GetPixel(original.Width - 1, y));
        }
        for (int x = 0; x < original.Width; x++)
        {
            blurred.SetPixel(x, 0, original.GetPixel(x, 0));
            blurred.SetPixel(x, original.Height - 1, original.GetPixel(x, original.Height - 1));
        }
        
        return blurred;
    }
    
    /// <summary>
    /// Находит следующую степень двойки, большую или равную входному значению.
    /// </summary>
    private static int NextPowerOfTwo(int n)
    {
        if (n <= 0) return 1;
        n--;
        n |= n >> 1;
        n |= n >> 2;
        n |= n >> 4;
        n |= n >> 8;
        n |= n >> 16;
        return n + 1;
    }
}