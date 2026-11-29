using Lesson22.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lesson22.Helpers
{
    internal static class FileHelper<T>
    {
        private static readonly string _folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
            "Hotel_Files");

        private static readonly string[] _files = new string[]
        {
            Path.Combine(_folder, "Hotels.txt"),
            Path.Combine(_folder, "Rooms.txt"),
            Path.Combine(_folder, "Users.txt")
        };

        public static void WriteInFile
            (FILE_TYPE fileType, T entity, bool append = true)
        {
            Directory.CreateDirectory(_folder);

            using (StreamWriter writer = new StreamWriter(
                _files[Convert.ToInt32(fileType)], append: append))
            {
                writer.WriteLine(entity);
            }
        }

        public static void WriteInFile
            (FILE_TYPE fileType, List<T> values, bool append = false)
        {
            Directory.CreateDirectory(_folder);

            using (StreamWriter writer = new StreamWriter(
                _files[Convert.ToInt32(fileType)], append: append))
            {
                foreach (T entity in values) 
                {
                    writer.WriteLine(entity);
                }
            }
        }

        public static void ReadFromFile(FILE_TYPE fileType)
        {
            using (StreamReader reader = new StreamReader(
                _files[Convert.ToInt32(fileType)]))
            {
                string? line;
                while ((line = reader.ReadLine()) != null)
                {
                    Console.WriteLine(line);
                }
            }
        }
    }
}
