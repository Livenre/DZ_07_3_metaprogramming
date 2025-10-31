using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;

class Program
{
    record Product(int Id, string Name, double Price);

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        string projectDir = Directory.GetParent(Directory.GetCurrentDirectory())!.Parent!.Parent!.FullName;
        string dataDir = Path.Combine(projectDir, "data");
        Directory.CreateDirectory(dataDir);

        string filePath = Path.Combine(dataDir, "products.bin");

        Console.WriteLine("Оберіть дію:");
        Console.WriteLine("1) Записати товари у файл");
        Console.WriteLine("2) Прочитати товари з файлу");
        Console.Write("Ваш вибір: ");
        string choice = Console.ReadLine() ?? "";

        if (choice == "1")
            WriteProducts(filePath);
        else if (choice == "2")
            ReadProducts(filePath);
        else
            Console.WriteLine("Невірний вибір.");
    }

    static void WriteProducts(string filePath)
    {
        var products = new List<Product>
        {
            new(1, "Мишка", 12),
            new(2, "Клавіатура", 18),
            new(3, "Монітор", 550),
            new(4, "Ноутбук", 999)
        };

        using (var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write))
        using (var bw = new BinaryWriter(fs, Encoding.UTF8, false))
        {
            foreach (var p in products)
            {
                bw.Write(p.Id);
                bw.Write(p.Price);
                bw.Write(p.Name);
            }
        }

        Console.WriteLine($"\nЗаписано {products.Count} товарів у файл: data\\{Path.GetFileName(filePath)}");
    }

    static void ReadProducts(string filePath)
    {
        if (!File.Exists(filePath))
        {
            Console.WriteLine("Файл не знайдено.");
            return;
        }

        using (var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read))
        using (var br = new BinaryReader(fs, Encoding.UTF8, false))
        {
            Console.WriteLine($"\nВміст файлу {Path.GetFileName(filePath)}:\n");

            int count = 0;
            while (fs.Position < fs.Length)
            {
                int id = br.ReadInt32();
                double price = br.ReadDouble();
                string name = br.ReadString();

                Console.WriteLine($"#{id} | {name,-15} | {price,8:F2} грн");
                count++;
            }

            Console.WriteLine($"\nУсього товарів: {count}");
        }
    }
}
