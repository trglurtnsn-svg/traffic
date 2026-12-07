using System;

/// <summary>
/// Зам хөдөлгөөний статистик цуглуулна (заавал байх нэмэлт #9).
/// Хүлээлтийн хугацааг эрэмбэлэхэд BinarySearchTree,
/// сүүлийн түүхэд LinkedList ашиглана.
/// </summary>
public class Statistics
{
    public int[] PassedCount { get; private set; } = new int[4];
    public int[] WaitingCount { get; private set; } = new int[4];
    public long[] TotalWaitTime { get; private set; } = new long[4];

    private BinarySearchTree<Car> waitTree = new BinarySearchTree<Car>();
    private LinkedList<Car> history = new LinkedList<Car>();
    private const int MaxHistory = 40;

    public int TotalPassed
    {
        get
        {
            int sum = 0;
            for (int i = 0; i < 4; i++) sum += PassedCount[i];
            return sum;
        }
    }

    public void RecordPassed(Car car)
    {
        if (car.ExitTime < 0) return;

        int d = car.Direction;
        PassedCount[d]++;
        TotalWaitTime[d] += car.WaitTime;

        waitTree.Insert(car);

        history.AddLast(car);
        if (history.Count > MaxHistory)
            history.RemoveFirst();
    }

    public void UpdateWaiting(int[] current)
    {
        for (int i = 0; i < 4; i++)
            WaitingCount[i] = current[i];
    }

    public double AverageWait(int dir)
    {
        if (PassedCount[dir] == 0) return 0;
        return (double)TotalWaitTime[dir] / PassedCount[dir];
    }

    public double OverallAverageWait()
    {
        long totalW = 0;
        int totalP = 0;
        for (int i = 0; i < 4; i++)
        {
            totalW += TotalWaitTime[i];
            totalP += PassedCount[i];
        }
        return totalP == 0 ? 0 : (double)totalW / totalP;
    }

    public int BusiestDirection()
    {
        int best = 0;
        for (int i = 1; i < 4; i++)
            if (PassedCount[i] > PassedCount[best]) best = i;
        return best;
    }

    public string DirName(int d) => d switch
    {
        0 => "Хойд",
        1 => "Зүүн",
        2 => "Урд",
        3 => "Баруун",
        _ => "?"
    };

    public void PrintReport()
    {
        Console.WriteLine("\n------------- ЗАМ ХӨДӨЛГӨӨНИЙ СТАТИСТИКИЙН ТАЙЛАН -------------");
        Console.WriteLine($"Нийт нэвтэрсэн машин     : {TotalPassed}");
        Console.WriteLine($"Дундаж хүлээлт (нийт)    : {OverallAverageWait():F2} секунд");
        Console.WriteLine($"Хамгийн ачаалалтай зүг   : {DirName(BusiestDirection())} ({PassedCount[BusiestDirection()]} машин)");
        Console.WriteLine();
        Console.WriteLine("Зүг      | Нэвтэрсэн | Хүлээж буй | Дундаж хүлээлт");
        Console.WriteLine("---------|-----------|------------|---------------");
        for (int i = 0; i < 4; i++)
        {
            Console.WriteLine($"{DirName(i),-8} | {PassedCount[i],9} | {WaitingCount[i],10} | {AverageWait(i),14:F2}");
        }

        if (!waitTree.IsEmpty)
        {
            Console.WriteLine();
            Console.WriteLine($"Хамгийн удаан хүлээсэн (BST-ээс)  : {waitTree.Max()}");
            Console.WriteLine($"Хамгийн богино хүлээсэн (BST-ээс) : {waitTree.Min()}");
        }

        Console.WriteLine();
        Console.WriteLine($"Сүүлд нэвтэрсэн машинууд (LinkedList, сүүлийн {history.Count}):");
        int shown = 0;
        history.ForEach(c =>
        {
            if (shown < 10)
            {
                Console.WriteLine("  " + c);
                shown++;
            }
        });
        Console.WriteLine("--------------------------------------------------------------\n");
    }

    public void Reset()
    {
        for (int i = 0; i < 4; i++)
        {
            PassedCount[i] = 0;
            WaitingCount[i] = 0;
            TotalWaitTime[i] = 0;
        }
        waitTree.Clear();
        history.Clear();
    }
}
