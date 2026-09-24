using System;
using System.Collections.Generic;

// Структар пациента для хранения данных
struct Patient
{
    public string FullName;
    public string TicketNumber;

    public Patient(string fullName, string ticketNumber)
    {
        FullName = fullName;
        TicketNumber = ticketNumber;
    }

    public override string ToString() => $"[{TicketNumber}] {FullName}";
}

class Program
{
    static void Main()
    {
        Console.WriteLine("Очередь в поликлинику (структурный стиль)");
        Console.WriteLine();

        var queue = new List<Patient>();

        Console.WriteLine("[1] Запись пациентов:");
        Enqueue(queue, new Patient("Иванов Иван Иванович", "A-001"));
        Enqueue(queue, new Patient("Петрова Мария Сергеевна", "A-002"));
        Enqueue(queue, new Patient("Сидоров Алексей Петрович", "A-003"));
        Enqueue(queue, new Patient("Козлова Анна Дмитриевна", "A-004"));

        Console.WriteLine();
        PrintQueue(queue);

        Console.WriteLine();
        Console.WriteLine("[2] Вызов следующего:");
        Dequeue(queue);

        Console.WriteLine();
        Console.WriteLine("[3] Кто следующий:");
        Peek(queue);

        Console.WriteLine();
        Console.WriteLine("[4] Размер очереди:");
        Size(queue);

        Console.WriteLine();
        Console.WriteLine("[5] Поиск пациента A-003:");
        FindPosition(queue, "A-003");

        Console.WriteLine();
        Console.WriteLine("[6] Финальная очередь:");
        PrintQueue(queue);
    }

    // Операции над очередью

    /// <summary>Добавить пациента в конец очереди.</summary>
    static void Enqueue(List<Patient> queue, Patient patient)
    {
        queue.Add(patient);
        Console.WriteLine($"  + {patient} записан в очередь");
    }

    /// <summary>
    /// Вызвать следующего пациента из очереди.
    /// </summary>
    /// <returns>Пациент или null, если очередь пуста.</returns>
    static Patient? Dequeue(List<Patient> queue)
    {
        if (queue.Count == 0)
        {
            Console.WriteLine("  ! Очередь пуста");
            return null;
        }

        var next = queue[0];
        queue.RemoveAt(0);
        Console.WriteLine($"  > Вызывается: {next}");
        return next;
    }

    /// <summary>
    /// Посмотреть следующего пациента без удаления из очереди.
    /// </summary>
    /// <returns>Пациент или null, если очередь пуста.</returns>
    static Patient? Peek(List<Patient> queue)
    {
        if (queue.Count == 0)
        {
            Console.WriteLine("  ! Очередь пуста");
            return null;
        }

        Console.WriteLine($"  * Следующий: {queue[0]}");
        return queue[0];
    }

    /// <summary>Получить текущее количество пациентов в очереди.</summary>
    static int Size(List<Patient> queue)
    {
        Console.WriteLine($"  # Размер очереди: {queue.Count}");
        return queue.Count;
    }

    /// <summary>
    /// Найти позицию пациента по номеру талона.
    /// </summary>
    /// <returns>0-based индекс в списке или -1, если пациент не найден.</returns>
    static int FindPosition(List<Patient> queue, string ticketNumber)
    {
        for (int i = 0; i < queue.Count; i++)
        {
            if (queue[i].TicketNumber == ticketNumber)
            {
                Console.WriteLine($"  ? Пациент {ticketNumber} на позиции {i + 1}");
                return i;
            }
        }

        Console.WriteLine($"  x Пациент {ticketNumber} не найден");
        return -1;
    }

    /// <summary>Вывести очередь в консоль. Первый элемент помечается стрелкой.</summary>
    static void PrintQueue(List<Patient> queue)
    {
        Console.WriteLine("  Очередь:");

        if (queue.Count == 0)
        {
            Console.WriteLine("    (пуста)");
            return;
        }

        for (int i = 0; i < queue.Count; i++)
        {
            var prefix = i == 0 ? "  -> " : "     ";
            Console.WriteLine($"{prefix}{i + 1}. {queue[i]}");
        }
    }
}
