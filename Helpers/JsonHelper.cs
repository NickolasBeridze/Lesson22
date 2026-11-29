using Lesson22.Enums;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

namespace Lesson22.Helpers //მასწ მე მაქვს დესკტოპზე ჩემი ფოლდერი და თქვენ თქვენთან "Hotel_Files" დაამატეთ , მეც ავტვირთავ  Github-ზე და გადმოიწერეთ :) <3
{
    internal static class JsonHelper<T>
    {
        private static readonly string _folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
            "Hotel_Files");

        private static readonly string[] _files = new string[]
        {
            Path.Combine(_folder, "Hotels.json"),
            Path.Combine(_folder, "Rooms.json"),
            Path.Combine(_folder, "Users.json")
        };

        private static readonly JsonSerializerOptions _options =
            new JsonSerializerOptions()
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
            };

        public static void WriteInFile(FILE_TYPE fileType, T entity)
        {
            Directory.CreateDirectory(_folder);

            string json = JsonSerializer.Serialize(entity, _options);

            File.WriteAllText(_files[Convert.ToInt32(fileType)], json);
        }

        public static void WriteInFile(FILE_TYPE fileType, List<T> values)
        {
            Directory.CreateDirectory(_folder);

            string json = JsonSerializer.Serialize(values, _options);

            File.WriteAllText(_files[Convert.ToInt32(fileType)], json);
        }

        public static void ReadFromFile(
            FILE_TYPE fileType, out T? entity, out List<T>? entities)
        {
            entity = default;
            entities = null;

            string path = _files[Convert.ToInt32(fileType)];

            if (!File.Exists(path))
            {
                Console.WriteLine("File not found: " + path);
                return;
            }

            string json = File.ReadAllText(path).Trim();

            if (json.StartsWith("["))
            {
                entities = JsonSerializer.Deserialize<List<T>>(json, _options);
            }
            else
            {
                entity = JsonSerializer.Deserialize<T>(json, _options);
            }
        }
    }
}
