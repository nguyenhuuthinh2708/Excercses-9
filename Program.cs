using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThuMuc
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            string path = "test.txt";
            string copyPath = "copy.txt";
            string movePath = "moved.txt";
            string folder = @"C:\TestFile\Temp";

            Console.WriteLine("===== MENU =====");
            Console.WriteLine("1. Tạo file rỗng");
            Console.WriteLine("2. Xóa file");
            Console.WriteLine("3. Tạo file và ghi text");
            Console.WriteLine("4. Tạo file và đọc lại");
            Console.WriteLine("5. Ghi mảng chuỗi vào file");
            Console.WriteLine("6. Ghi thêm text vào file");
            Console.WriteLine("7. Copy file và đọc nội dung");
            Console.WriteLine("8. Đổi tên/move file");
            Console.WriteLine("9. Đọc dòng đầu tiên");
            Console.WriteLine("10. Đọc dòng cuối");
            Console.WriteLine("11. Đọc N dòng cuối");
            Console.WriteLine("12. Đọc dòng bất kỳ");
            Console.WriteLine("13. Đếm số dòng");
            Console.WriteLine("14. In cấu trúc thư mục");
            Console.WriteLine("15. Thống kê ký tự trong file");
            Console.Write("Chọn số (1-15): ");

            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1: CreateBlankFile(path); break;
                case 2: RemoveFile(path); break;
                case 3: CreateFileWithText(path, "Xin chào!\nDòng 2"); break;
                case 4: CreateAndRead(path, "Hello\nWorld"); break;
                case 5: WriteArrayToFile(path, new string[] { "A", "B", "C" }); break;
                case 6: AppendText(path, "Thêm dòng mới"); break;
                case 7: CopyFile(path, copyPath); break;
                case 8: MoveFile(path, movePath); break;
                case 9: ReadFirstLine(path); break;
                case 10: ReadLastLine(path); break;
                case 11: ReadLastNLines(path, 2); break;
                case 12: ReadSpecificLine(path, 2); break;
                case 13: CountLines(path); break;
                case 14: PrintFolderStructure(folder); break;
                case 15: CharNumberStatistics(path); break;
                default: Console.WriteLine("Sai lựa chọn."); break;
            }
        }
        // 1. Tạo file rỗng
        static void CreateBlankFile(string path)
        {
            File.Create(path).Close();
            Console.WriteLine($"Đã tạo file rỗng: {path}");
        }

        // 2. Xóa file
        static void RemoveFile(string path)
        {
            if (File.Exists(path))
            {
                File.Delete(path);
                Console.WriteLine($"Đã xóa file: {path}");
            }
            else Console.WriteLine("Không tìm thấy file.");
        }

        // 3. Tạo file và ghi text
        static void CreateFileWithText(string path, string text)
        {
            File.WriteAllText(path, text);
            Console.WriteLine($"Đã tạo file và ghi nội dung: {path}");
        }

        // 4. Tạo file rồi đọc lại
        static void CreateAndRead(string path, string text)
        {
            File.WriteAllText(path, text);
            string content = File.ReadAllText(path);
            Console.WriteLine("Nội dung file:");
            Console.WriteLine(content);
        }

        // 5. Ghi mảng chuỗi vào file
        static void WriteArrayToFile(string path, string[] lines)
        {
            File.WriteAllLines(path, lines);
            Console.WriteLine("Đã ghi mảng chuỗi vào file.");
        }

        // 6. Ghi thêm text vào file
        static void AppendText(string path, string text)
        {
            File.AppendAllText(path, text + Environment.NewLine);
            Console.WriteLine("Đã ghi thêm text.");
        }

        // 7. Copy file và hiển thị nội dung
        static void CopyFile(string src, string dest)
        {
            File.Copy(src, dest, true);
            Console.WriteLine($"Đã copy file sang {dest}");
            Console.WriteLine(File.ReadAllText(dest));
        }

        // 8. Đổi tên file (move trong cùng thư mục)
        static void MoveFile(string src, string dest)
        {
            if (File.Exists(dest)) File.Delete(dest);
            File.Move(src, dest);
            Console.WriteLine($"Đã đổi tên/move file sang {dest}");
        }

        // 9. Đọc dòng đầu tiên
        static void ReadFirstLine(string path)
        {
            string line = File.ReadLines(path).First();
            Console.WriteLine("Dòng đầu tiên: " + line);
        }

        // 10. Đọc dòng cuối cùng
        static void ReadLastLine(string path)
        {
            string line = File.ReadLines(path).Last();
            Console.WriteLine("Dòng cuối: " + line);
        }

        // 11. Đọc N dòng cuối
        static void ReadLastNLines(string path, int n)
        {
            var lines = File.ReadLines(path).Reverse().Take(n).Reverse();
            Console.WriteLine($"Đọc {n} dòng cuối:");
            foreach (var line in lines) Console.WriteLine(line);
        }

        // 12. Đọc dòng bất kỳ
        static void ReadSpecificLine(string path, int lineNumber)
        {
            string line = File.ReadLines(path).Skip(lineNumber - 1).First();
            Console.WriteLine($"Dòng {lineNumber}: {line}");
        }

        // 13. Đếm số dòng
        static void CountLines(string path)
        {
            int count = File.ReadLines(path).Count();
            Console.WriteLine($"Số dòng trong file: {count}");
        }

        // 14. In cấu trúc thư mục
        static void PrintFolderStructure(string folder)
        {
            Console.WriteLine($"Cấu trúc thư mục {folder}:");
            foreach (var file in Directory.GetFiles(folder))
                Console.WriteLine("File: " + file);
            foreach (var dir in Directory.GetDirectories(folder))
                Console.WriteLine("Thư mục: " + dir);
        }

        // 15. Thống kê ký tự và số trong file
        static void CharNumberStatistics(string path)
        {
            string text = File.ReadAllText(path);
            var groups = text.GroupBy(c => c)
                             .OrderByDescending(g => g.Count());
            Console.WriteLine("Thống kê ký tự:");
            foreach (var g in groups)
                Console.WriteLine($"'{g.Key}' : {g.Count()} lần");
        }
    }
}
