using System;
using System.Collections.Generic;

/// <summary>
/// Пациент поликлиники.
/// Хранит ФИО и номер талона для идентификации в очереди.
/// </summary>
public class Patient
{
    public string FullName { get; }
    public string TicketNumber { get; }

    public Patient(string fullName, string ticketNumber)
    {
        FullName = fullName ?? throw new ArgumentNullException(nameof(fullName));
        TicketNumber = ticketNumber ?? throw new ArgumentNullException(nameof(ticketNumber));
    }

    public override string ToString() => $"[{TicketNumber}] {FullName}";

    /// <summary>Проверяет, соответствует ли пациент указанному номеру талона.</summary>
    public bool MatchesTicket(string ticketNumber)
        => TicketNumber == ticketNumber;
}

/// <summary>
/// Очередь пациентов в поликлинику.
/// Управляет порядком записи и вызова пациентов.
/// </summary>
public class PatientQueue
{
    // Список пациентов в порядке записи. Первый элемент — следующий на приём.
    private readonly List<Patient> _queue = new List<Patient>();

    /// <summary>Количество пациентов в очереди.</summary>
    public int Size => _queue.Count;

    /// <summary>Пуста ли очередь.</summary>
    public bool IsEmpty => _queue.Count == 0;

    /// <summary>Записать пациента в конец очереди.</summary>
    /// <exception cref="ArgumentNullException">Если patient == null.</exception>
    public void Enqueue(Patient patient)
    {
        if (patient == null)
            throw new ArgumentNullException(nameof(patient));

        _queue.Add(patient);
        Console.WriteLine($"  + {patient} записан в очередь");
    }

    /// <summary>
    /// Вызвать следующего пациента из очереди.
    /// </summary>
    /// <returns>Пациент или null, если очередь пуста.</returns>
    public Patient Dequeue()
    {
        if (IsEmpty)
        {
            Console.WriteLine("  ! Очередь пуста");
            return null;
        }

        var next = _queue[0];
        _queue.RemoveAt(0);
        Console.WriteLine($"  > Вызывается: {next}");
        return next;
    }

    /// <summary>
    /// Посмотреть следующего пациента без удаления из очереди.
    /// </summary>
    /// <returns>Пациент или null, если очередь пуста.</returns>
    public Patient Peek()
    {
        if (IsEmpty)
        {
            Console.WriteLine("  ! Очередь пуста");
            return null;
        }

        Console.WriteLine($"  * Следующий: {_queue[0]}");
        return _queue[0];
    }

    /// <summary>
    /// Найти позицию пациента по номеру талона.
    /// </summary>
    /// <returns>Порядковый номер в очереди (1-based) или -1, если не найден.</returns>
    public int FindPosition(string ticketNumber)
    {
        for (int i = 0; i < _queue.Count; i++)
        {
            if (_queue[i].MatchesTicket(ticketNumber))
            {
                Console.WriteLine($"  ? Пациент {ticketNumber} на позиции {i + 1}");
                return i + 1;
            }
        }

        Console.WriteLine($"  x Пациент {ticketNumber} не найден");
        return -1;
    }

    /// <summary>Вывести текущее состояние очереди в консоль.</summary>
    public void Print()
    {
        Console.WriteLine("  Очередь:");

        if (IsEmpty)
        {
            Console.WriteLine("    (пуста)");
            return;
        }

        for (int i = 0; i < _queue.Count; i++)
        {
            var prefix = i == 0 ? "  -> " : "     ";
            Console.WriteLine($"{prefix}{i + 1}. {_queue[i]}");
        }
    }
}

// --- Демонстрационный сценарий ---

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Очередь в поликлинику (ООП-стиль)");
        Console.WriteLine();

        var queue = new PatientQueue();

        Console.WriteLine("[1] Запись пациентов:");
        queue.Enqueue(new Patient("Иванов Иван Иванович", "A-001"));
        queue.Enqueue(new Patient("Петрова Мария Сергеевна", "A-002"));
        queue.Enqueue(new Patient("Сидоров Алексей Петрович", "A-003"));
        queue.Enqueue(new Patient("Козлова Анна Дмитриевна", "A-004"));

        Console.WriteLine();
        queue.Print();

        Console.WriteLine();
        Console.WriteLine("[2] Вызов следующего:");
        queue.Dequeue();

        Console.WriteLine();
        Console.WriteLine("[3] Кто следующий:");
        queue.Peek();

        Console.WriteLine();
        Console.WriteLine($"[4] Размер очереди: {queue.Size}");

        Console.WriteLine();
        Console.WriteLine("[5] Поиск пациента A-003:");
        queue.FindPosition("A-003");

        Console.WriteLine();
        Console.WriteLine("[6] Финальная очередь:");
        queue.Print();
    }
}
