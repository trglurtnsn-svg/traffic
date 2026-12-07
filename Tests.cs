using System;

/// <summary>
/// Шаардлагатай гурван өгөгдлийн бүтцийн unit тестүүд.
/// Бүтэц бүр 5+ тесттэй, хилийн тохиолдлуудыг багтаасан.
/// </summary>
public static class Tests
{
    public static void RunAll()
    {
        Console.WriteLine("---------- ӨГӨГДЛИЙН БҮТЦИЙН ТЕСТҮҮД ----------\n");
        TestCircularQueue();
        TestLinkedList();
        TestBST();
        Console.WriteLine("---------- БҮХ ТЕСТ ДУУССАН ----------\n");
    }

    static void Check(bool condition, string msg)
    {
        Console.WriteLine(condition ? $"  [АМЖИЛТТАЙ] {msg}" : $"  [АЛДАА] {msg}");
    }

    // ---------- Circular Queue ----------
    static void TestCircularQueue()
    {
        Console.WriteLine("--- CircularQueue ---");
        var q = new CircularQueue<int>(5);

        // 1. Хоосон дарааллаас Dequeue
        bool threw = false;
        try { q.Dequeue(); } catch { threw = true; }
        Check(threw, "1. Хоосон дарааллаас Dequeue хийхэд алдаа заана");

        // 2. Enqueue + Peek
        q.Enqueue(10);
        Check(q.Peek() == 10 && q.Count == 1, "2. Enqueue ба Peek");

        // 3. FIFO дараалал
        q.Enqueue(20);
        q.Enqueue(30);
        Check(q.Dequeue() == 10, "3a. FIFO: эхний элемент");
        Check(q.Dequeue() == 20, "3b. FIFO: хоёр дахь элемент");

        // 4. Дүүрсэн дараалал
        q.Clear();
        for (int i = 0; i < 5; i++) q.Enqueue(i);
        Check(q.IsFull, "4a. Дараалал дүүрнэ");
        threw = false;
        try { q.Enqueue(99); } catch { threw = true; }
        Check(threw, "4b. Дүүрсэн дараалалд Enqueue хийхэд алдаа заана");

        // 5. Тойрог шилжилт
        q.Dequeue();
        q.Enqueue(50);
        Check(q.Count == 5, "5a. Тойрог шилжилтийн дараах тоо");
        Check(q.Dequeue() == 1, "5b. Тойрог шилжилтийн дараах зөв дараалал");

        // 6. Цэвэрлэх
        q.Clear();
        Check(q.IsEmpty && q.Count == 0, "6. Clear зөв ажиллана");
        Console.WriteLine();
    }

    // ---------- Linked List ----------
    static void TestLinkedList()
    {
        Console.WriteLine("--- LinkedList ---");
        var list = new LinkedList<string>();

        // 1. Хоосон жагсаалтаас устгах
        Check(!list.Remove("x"), "1. Хоосон жагсаалтаас устгахад false буцаана");

        // 2. Нэмэх дараалал
        list.AddLast("A");
        list.AddLast("B");
        list.AddFirst("Z");
        var arr = list.ToArray();
        Check(arr[0] == "Z" && arr[1] == "A" && arr[2] == "B", "2. Дараалал нь Z A B");

        // 3. Contains
        Check(list.Contains("A") && !list.Contains("X"), "3. Contains зөв ажиллана");

        // 4. Дундаас устгах
        Check(list.Remove("A"), "4a. Байгаа элементийг устгана");
        Check(!list.Contains("A") && list.Count == 2, "4b. Зөв устсан");

        // 5. RemoveFirst
        string first = list.RemoveFirst();
        Check(first == "Z" && list.Count == 1, "5. RemoveFirst нь Z буцаана");

        // 6. Цэвэрлэх
        list.Clear();
        Check(list.IsEmpty, "6. Clear зөв ажиллана");
        Console.WriteLine();
    }

    // ---------- BST ----------
    static void TestBST()
    {
        Console.WriteLine("--- BinarySearchTree ---");
        var tree = new BinarySearchTree<int>();

        // 1. Хоосон модны Min
        bool threw = false;
        try { tree.Min(); } catch { threw = true; }
        Check(threw, "1. Хоосон модны Min алдаа заана");

        // 2. Insert + Contains
        int[] values = { 50, 30, 70, 20, 40, 60, 80 };
        foreach (int v in values) tree.Insert(v);
        Check(tree.Count == 7, "2a. Нэмсний дараах тоо");
        Check(tree.Contains(40) && !tree.Contains(99), "2b. Contains");

        // 3. Min / Max
        Check(tree.Min() == 20, "3a. Min нь 20");
        Check(tree.Max() == 80, "3b. Max нь 80");

        // 4. Эрэмбэлсэн дараалал
        int[] sorted = tree.ToSortedArray();
        bool ok = true;
        for (int i = 1; i < sorted.Length; i++)
            if (sorted[i] < sorted[i - 1]) ok = false;
        Check(ok && sorted[0] == 20, "4. In-order нь эрэмбэлэгдсэн");

        // 5. Навч устгах
        Check(tree.Remove(20), "5a. Навч устгана");
        Check(!tree.Contains(20) && tree.Count == 6, "5b. Навч алга болсон");

        // 6. Хоёр хүүхэдтэй зангилаа устгах
        Check(tree.Remove(30), "6a. Хүүхэдтэй зангилаа устгана");
        Check(!tree.Contains(30) && tree.Contains(40), "6b. Бүтэц хэвээр зөв");

        // 7. Байхгүй элемент устгах
        Check(!tree.Remove(999), "7. Байхгүй элемент устгахад false буцаана");

        // 8. Цэвэрлэх
        tree.Clear();
        Check(tree.IsEmpty, "8. Clear зөв ажиллана");
        Console.WriteLine();
    }
}
