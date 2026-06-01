namespace FourierImageProcessor.App;

using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Numerics;
using System.Windows.Forms;

public partial class Form1 : Form
{
    private PictureBox originalPictureBox;
    private PictureBox fourierMagnitudePictureBox;
    private PictureBox fourierVisualizationPictureBox;
    private Button loadImageButton;
    private Button computeFourierButton;
    private Button saveMagnitudeButton;
    private Button saveVisualizationButton;
    private Label originalLabel;
    private Label magnitudeLabel;
    private Label visualizationLabel;
    private Bitmap? originalImage;
    private Complex[,]? fourierTransform;
    private Bitmap? magnitudeImage;
    private Bitmap? visualizationImage;

    public Form1()
    {
        InitializeComponent();
        SetupUI();
    }

    private void SetupUI()
    {
        this.Text = "Обработчик изображений Фурье";
        this.Size = new Size(1200, 700);
        this.StartPosition = FormStartPosition.CenterScreen;

        // Метки
        originalLabel = new Label
        {
            Text = "Исходное изображение",
            Location = new Point(20, 20),
            Size = new Size(200, 20),
            Font = new Font("Arial", 10, FontStyle.Bold)
        };

        magnitudeLabel = new Label
        {
            Text = "Фурье образ (логарифмический масштаб)",
            Location = new Point(420, 20),
            Size = new Size(300, 20),
            Font = new Font("Arial", 10, FontStyle.Bold)
        };

        visualizationLabel = new Label
        {
            Text = "Визуализация (действительная часть в цветах)",
            Location = new Point(820, 20),
            Size = new Size(300, 20),
            Font = new Font("Arial", 10, FontStyle.Bold)
        };

        // PictureBox'ы
        originalPictureBox = new PictureBox
        {
            Location = new Point(20, 50),
            Size = new Size(350, 350),
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.LightGray
        };

        fourierMagnitudePictureBox = new PictureBox
        {
            Location = new Point(420, 50),
            Size = new Size(350, 350),
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.LightGray
        };

        fourierVisualizationPictureBox = new PictureBox
        {
            Location = new Point(820, 50),
            Size = new Size(350, 350),
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.LightGray
        };

        // Кнопки
        loadImageButton = new Button
        {
            Text = "Загрузить изображение",
            Location = new Point(20, 420),
            Size = new Size(180, 40),
            Font = new Font("Arial", 10)
        };
        loadImageButton.Click += LoadImageButton_Click;

        computeFourierButton = new Button
        {
            Text = "Вычислить преобразование Фурье",
            Location = new Point(220, 420),
            Size = new Size(230, 40),
            Font = new Font("Arial", 10),
            Enabled = false
        };
        computeFourierButton.Click += ComputeFourierButton_Click;

        saveMagnitudeButton = new Button
        {
            Text = "Сохранить фурье образ",
            Location = new Point(470, 420),
            Size = new Size(180, 40),
            Font = new Font("Arial", 10),
            Enabled = false
        };
        saveMagnitudeButton.Click += SaveMagnitudeButton_Click;

        saveVisualizationButton = new Button
        {
            Text = "Сохранить визуализацию",
            Location = new Point(670, 420),
            Size = new Size(180, 40),
            Font = new Font("Arial", 10),
            Enabled = false
        };
        saveVisualizationButton.Click += SaveVisualizationButton_Click;

        // Добавление элементов управления
        this.Controls.Add(originalLabel);
        this.Controls.Add(magnitudeLabel);
        this.Controls.Add(visualizationLabel);
        this.Controls.Add(originalPictureBox);
        this.Controls.Add(fourierMagnitudePictureBox);
        this.Controls.Add(fourierVisualizationPictureBox);
        this.Controls.Add(loadImageButton);
        this.Controls.Add(computeFourierButton);
        this.Controls.Add(saveMagnitudeButton);
        this.Controls.Add(saveVisualizationButton);
    }

    private void LoadImageButton_Click(object? sender, EventArgs e)
    {
        using OpenFileDialog openFileDialog = new OpenFileDialog();
        openFileDialog.Filter = "Изображения|*.bmp;*.jpg;*.jpeg;*.png;*.gif";
        openFileDialog.Title = "Выберите изображение";

        if (openFileDialog.ShowDialog() == DialogResult.OK)
        {
            try
            {
                originalImage = new Bitmap(openFileDialog.FileName);
                originalPictureBox.Image = originalImage;
                computeFourierButton.Enabled = true;

                // Очистка предыдущих результатов
                fourierMagnitudePictureBox.Image = null;
                fourierVisualizationPictureBox.Image = null;
                fourierTransform = null;
                magnitudeImage = null;
                visualizationImage = null;
                
                // Отключение кнопок сохранения
                saveMagnitudeButton.Enabled = false;
                saveVisualizationButton.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки изображения: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void ComputeFourierButton_Click(object? sender, EventArgs e)
    {
        if (originalImage == null)
        {
            MessageBox.Show("Сначала загрузите изображение.", "Предупреждение", 
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            // Преобразование в данные полутонов (без изменения размера, так как изображение 256×256)
            double[,] imageData = ImageProcessor.ConvertToGrayscaleData(originalImage);
            
            // Выполнение 2D FFT с использованием FourierTransformer
            fourierTransform = FourierTransformer.ComputeFFT2D(imageData);
            
            // Сдвиг нулевой частоты в центр для лучшей визуализации
            Complex[,] shifted = FourierTransformer.ShiftZeroFrequency(fourierTransform);
            
            // Отображение амплитуды (логарифмический масштаб) с использованием FourierVisualizer
            magnitudeImage = FourierVisualizer.CreateMagnitudeImage(shifted);
            fourierMagnitudePictureBox.Image = magnitudeImage;
            
            // Отображение визуализации (действительная часть в цветах) с использованием FourierVisualizer
            visualizationImage = FourierVisualizer.CreateRealPartImage(shifted);
            fourierVisualizationPictureBox.Image = visualizationImage;
            
            // Включение кнопок сохранения
            saveMagnitudeButton.Enabled = true;
            saveVisualizationButton.Enabled = true;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка вычисления преобразования Фурье: {ex.Message}", "Ошибка", 
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void SaveMagnitudeButton_Click(object? sender, EventArgs e)
    {
        if (magnitudeImage == null)
        {
            MessageBox.Show("Нет фурье образа для сохранения.", "Предупреждение", 
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        SaveImage(magnitudeImage, "фурье_образ");
    }

    private void SaveVisualizationButton_Click(object? sender, EventArgs e)
    {
        if (visualizationImage == null)
        {
            MessageBox.Show("Нет изображения визуализации для сохранения.", "Предупреждение", 
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        SaveImage(visualizationImage, "визуализация_фурье");
    }

    private void SaveImage(Bitmap image, string defaultName)
    {
        using SaveFileDialog saveFileDialog = new SaveFileDialog();
        saveFileDialog.Filter = "PNG изображение|*.png|JPEG изображение|*.jpg|BMP изображение|*.bmp|GIF изображение|*.gif";
        saveFileDialog.Title = "Сохранить изображение";
        saveFileDialog.FileName = $"{defaultName}_{DateTime.Now:yyyyMMdd_HHmmss}";
        
        if (saveFileDialog.ShowDialog() == DialogResult.OK)
        {
            try
            {
                ImageProcessor.SaveImage(image, saveFileDialog.FileName);
                MessageBox.Show($"Изображение успешно сохранено:\n{saveFileDialog.FileName}", 
                    "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения изображения: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
