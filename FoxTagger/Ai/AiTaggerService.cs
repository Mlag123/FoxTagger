using System.IO;
using System.Windows.Media;
using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;
using System.Windows.Media.Imaging;
using System.Linq;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FoxTagger.Ai;

public class AiTaggerService
{
    public static string csv_tags = "./models/selected_tags.csv";
    public static string onnx_model = "./models/model.onnx";
    public static InferenceSession session = new InferenceSession(onnx_model);

    public static async Task<String[]> GetPrompt(BitmapSource image)
    {
        try
        {
            Console.WriteLine("Входные имена: " + string.Join(", ", session.InputMetadata.Keys));
            var inputTensor = new DenseTensor<float>(TransformAndGetTensor(image), new[] { 1, 448, 448, 3 });
            var inputs = new List<NamedOnnxValue> { NamedOnnxValue.CreateFromTensor("input", inputTensor) };
            using var results = session.Run(inputs);
            var outputs = results.First().AsTensor<float>();

            var tags = File.ReadAllLines(csv_tags)
                .Skip(1)
                .Select(line => line.Split(',')[1]) // <-- ИНДЕКС 1 (имя тега)
                .ToArray();

            // 7. Фильтрация
            var result = new List<string>();
            float threshold = 0.35f;
            for (int i = 0; i < tags.Length; i++)
            {
                if (outputs[0, i] > threshold)
                {
                    result.Add(tags[i]);
                }
            }

            return result.ToArray();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }


    private static float[] TransformAndGetTensor(BitmapSource image)
    {
        try
        {
            var transformed =
                new TransformedBitmap(image, new ScaleTransform(448.0 / image.PixelWidth, 448.0 / image.PixelHeight));
            var converted = new FormatConvertedBitmap(transformed, PixelFormats.Bgra32, null, 0);
            converted.Freeze();
            int width = converted.PixelWidth; // Будет 448
            int height = converted.PixelHeight; // Будет 448
            int stride = width * 4;
            byte[] pixels = new byte[height * stride];
            converted.CopyPixels(pixels, stride, 0);

            var inputData = new float[1 * 448 * 448 * 3];
            for (int y = 0; y < 448; y++)
            {
                for (int x = 0; x < 448; x++)
                {
                    int pixelIndex = (y * width + x) * 4;

                    // Bgra32: B, G, R, A
                    float b = pixels[pixelIndex + 0];
                    float g = pixels[pixelIndex + 1];
                    float r = pixels[pixelIndex + 2];

                    // Записываем в порядке RGB (как ждет модель)
                    inputData[(y * 448 + x) * 3 + 0] = r; // <-- R
                    inputData[(y * 448 + x) * 3 + 1] = g; // <-- G
                    inputData[(y * 448 + x) * 3 + 2] = b; // <-- B
                }
            }

            return inputData;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }


    /*public static async Task<string[]> test()
    {
        try
        {
            Console.WriteLine("Старт");
            // 1. Загрузка картинки
            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.UriSource = new Uri("./test/test.jpg", UriKind.RelativeOrAbsolute);
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.EndInit();
            bitmap.Freeze();


            // 2. Ресайз до 448x448 (КРИТИЧЕСКИ ВАЖНО)
            var transformed = new TransformedBitmap(bitmap, new ScaleTransform(
                448.0 / bitmap.PixelWidth,
                448.0 / bitmap.PixelHeight));

            // 3. Конвертация в Bgra32
            var converted = new FormatConvertedBitmap(transformed, PixelFormats.Bgra32, null, 0);
            converted.Freeze();

            int width = converted.PixelWidth; // Будет 448
            int height = converted.PixelHeight; // Будет 448
            int stride = width * 4;
            byte[] pixels = new byte[height * stride];
            converted.CopyPixels(pixels, stride, 0);


            // 4. Заполнение тензора
            var inputData = new float[1 * 448 * 448 * 3];
            for (int y = 0; y < 448; y++)
            {
                for (int x = 0; x < 448; x++)
                {
                    int pixelIndex = (y * width + x) * 4;

                    // Bgra32: B, G, R, A
                    float b = pixels[pixelIndex + 0];
                    float g = pixels[pixelIndex + 1];
                    float r = pixels[pixelIndex + 2];

                    // Записываем в порядке RGB (как ждет модель)
                    inputData[(y * 448 + x) * 3 + 0] = r; // <-- R
                    inputData[(y * 448 + x) * 3 + 1] = g; // <-- G
                    inputData[(y * 448 + x) * 3 + 2] = b; // <-- B
                }
            }

            // 5. Запуск модели
            using var session = new InferenceSession("./models/model.onnx");
            Console.WriteLine("Входные имена: " + string.Join(", ", session.InputMetadata.Keys));
            var inputTensor = new DenseTensor<float>(inputData, new[] { 1, 448, 448, 3 });
            var inputs = new List<NamedOnnxValue> { NamedOnnxValue.CreateFromTensor("input", inputTensor) };
            using var results = session.Run(inputs);
            var outputs = results.First().AsTensor<float>();

            // 6. Чтение тегов (ВТОРОЙ СТОЛБЕЦ, а не первый!)
            var tags = File.ReadAllLines("./models/selected_tags.csv")
                .Skip(1)
                .Select(line => line.Split(',')[1]) // <-- ИНДЕКС 1 (имя тега)
                .ToArray();

            // 7. Фильтрация
            var result = new List<string>();
            float threshold = 0.35f;
            for (int i = 0; i < tags.Length; i++)
            {
                if (outputs[0, i] > threshold)
                {
                    result.Add(tags[i]);
                }
            }

            return result.ToArray();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }

        return null;
    }*/
}