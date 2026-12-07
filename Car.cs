using System;

/// <summary>
/// Симуляци дахь нэг машиныг төлөөлнө.
/// </summary>
public class Car : IComparable<Car>
{
    public int Id { get; }
    public int ArrivalTime { get; }
    public int Direction { get; }   // 0=Хойд, 1=Зүүн, 2=Урд, 3=Баруун
    public int ExitTime { get; set; } = -1;

    public int WaitTime => ExitTime >= 0 ? ExitTime - ArrivalTime : -1;

    public Car(int id, int arrivalTime, int direction)
    {
        Id = id;
        ArrivalTime = arrivalTime;
        Direction = direction;
    }

    // BST-д хэрэглэнэ: хүлээсэн хугацаагаар, дараа нь Id-аар эрэмбэлнэ
    public int CompareTo(Car other)
    {
        if (other == null) return 1;
        int cmp = WaitTime.CompareTo(other.WaitTime);
        if (cmp != 0) return cmp;
        return Id.CompareTo(other.Id);
    }

    public override string ToString()
    {
        string dir = Direction switch
        {
            0 => "Хойд",
            1 => "Зүүн",
            2 => "Урд",
            3 => "Баруун",
            _ => "?"
        };
        return $"Машин#{Id}[{dir}, ирсэн: {ArrivalTime}, хүлээсэн: {WaitTime}]";
    }
}
