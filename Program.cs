using System;

/// <summary>
/// DSA221 Зам хөдөлгөөний урсгал ба гэрлэн дохионы симуляци
/// Хувилбар C  |  Оюутан: B25FA1201 Tergel.U
/// Шаардлагатай бүтцүүд: CircularQueue, BinarySearchTree, LinkedList
/// Заавал байх нэмэлт: #9 Статистик ба тайлан
/// Нэмэлт: #1 Ухаалгаг гэрлэн дохио
/// </summary>
class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("------------------------------------------------");
        Console.WriteLine("  DSA221 - Гэрлэн дохионы симуляци");
        Console.WriteLine("  Хувилбар C  |  B25FA1201 Tergel.U");
        Console.WriteLine("------------------------------------------------\n");

        // Эхлээд үргэлж тест ажиллуулна
        Tests.RunAll();

        bool exit = false;
        while (!exit)
        {
            Console.WriteLine("----- ЦЭС -----");
            Console.WriteLine("1. Үндсэн симуляци ажиллуулах (seed 42, 100 алхам)");
            Console.WriteLine("2. Өөрийн тохиргоотой симуляци");
            Console.WriteLine("3. Ухаалгаг гэрлээр ажиллуулах");
            Console.WriteLine("4. Зөвхөн тест ажиллуулах");
            Console.WriteLine("5. Гарах");
            Console.Write("Сонголт: ");
            string choice = Console.ReadLine()?.Trim() ?? "";

            switch (choice)
            {
                case "1":
                    RunDefault();
                    break;
                case "2":
                    RunCustom();
                    break;
                case "3":
                    RunSmart();
                    break;
                case "4":
                    Tests.RunAll();
                    break;
                case "5":
                    exit = true;
                    break;
                default:
                    Console.WriteLine("Буруу сонголт.\n");
                    break;
            }
        }
        Console.WriteLine("Баяртай!");
    }

    static void RunDefault()
    {
        Console.WriteLine("\n--- Үндсэн симуляци (seed 42, 100 алхам, магадлал 0.3) ---\n");
        var sim = new Simulation(42);
        sim.SetProbabilities(0.3, 0.3, 0.3, 0.3);
        sim.SetTimings(10, 3);
        sim.EnableSmart(false);
        sim.Run(100, verbose: true);
    }

    static void RunSmart()
    {
        Console.WriteLine("\n--- Ухаалгаг гэрэл (seed 42, 150 алхам, жигд бус ачаалал) ---\n");
        var sim = new Simulation(42);
        sim.SetProbabilities(0.40, 0.20, 0.35, 0.25);
        sim.SetTimings(8, 2);
        sim.EnableSmart(true);
        Console.WriteLine("Ухаалгаг горим АСААЛТТАЙ: ногоон гэрлийн хугацаа дарааллын уртаас хамаарч өөрчлөгдөнө.\n");
        sim.Run(150, verbose: true);
    }

    static void RunCustom()
    {
        Console.Write("Seed (анхдагч 42): ");
        string s = Console.ReadLine();
        int seed = string.IsNullOrWhiteSpace(s) ? 42 : int.Parse(s);

        Console.Write("Алхмын тоо (анхдагч 100): ");
        s = Console.ReadLine();
        int steps = string.IsNullOrWhiteSpace(s) ? 100 : int.Parse(s);

        Console.Write("Машин ирэх магадлал 0.0-1.0 (анхдагч 0.3): ");
        s = Console.ReadLine();
        double p = string.IsNullOrWhiteSpace(s) ? 0.3 : double.Parse(s);
        p = Math.Clamp(p, 0.0, 1.0);

        Console.Write("Ногоон гэрлийн хугацаа (анхдагч 10): ");
        s = Console.ReadLine();
        int green = string.IsNullOrWhiteSpace(s) ? 10 : int.Parse(s);

        Console.Write("Ухаалгаг гэрлийг идэвхжүүлэх үү? (y/n): ");
        bool smart = (Console.ReadLine() ?? "").Trim().ToLower().StartsWith("y");

        Console.WriteLine($"\nАжиллаж байна: seed {seed}, алхам {steps}, магадлал {p}, ногоон {green}, ухаалгаг {(smart ? "тийм" : "үгүй")}\n");

        var sim = new Simulation(seed);
        sim.SetProbabilities(p, p, p, p);
        sim.SetTimings(green, 3);
        sim.EnableSmart(smart);
        sim.Run(steps, verbose: true);
    }
}
