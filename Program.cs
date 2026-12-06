
using System;

class Patient
{
    public string ID;
    public string Name;
    public string Condition;
    public int Priority;

    public Patient(string id, string name, string condition, int priority)
    {
        ID = id;
        Name = name;
        Condition = condition;
        Priority = priority;
    }

    public override string ToString()
    {
        return ID + " - " + Name + " - " + Condition;
    }
}

class MinPriorityQueue
{
    private Patient[] items = new Patient[50];
    private int count = 0;

    public void Enqueue(Patient patient)
    {
        if (count == items.Length)
        {
            Console.WriteLine("Triage queue is full.");
            return;
        }

        int i = count - 1;

        while (i >= 0 && items[i].Priority > patient.Priority)
        {
            items[i + 1] = items[i];
            i--;
        }

        items[i + 1] = patient;
        count++;

        Console.WriteLine("Patient added to emergency triage.");
    }

    public Patient? Dequeue()
    {
        if (count == 0)
            return null;

        Patient patient = items[0];

        for (int i = 0; i < count - 1; i++)
            items[i] = items[i + 1];

        count--;

        return patient;
    }

    public void Display()
    {
        if (count == 0)
        {
            Console.WriteLine("No patients in emergency triage.");
            return;
        }

        for (int i = 0; i < count; i++)
            Console.WriteLine(items[i] + " - Priority: " + items[i].Priority);
    }
}

class MyQueue<T>
{
    private T[] elements = new T[50];
    private int count = 0;

    public void Enqueue(T item)
    {
        if (count == elements.Length)
        {
            Console.WriteLine("Queue is full.");
            return;
        }

        elements[count] = item;
        count++;
    }

    public T Dequeue()
    {
        if (count == 0)
            return default!;

        T item = elements[0];

        for (int i = 0; i < count - 1; i++)
            elements[i] = elements[i + 1];

        count--;

        return item;
    }

    public void Display()
    {
        if (count == 0)
        {
            Console.WriteLine("No patients waiting.");
            return;
        }

        for (int i = 0; i < count; i++)
            Console.WriteLine(elements[i]);
    }
}

class MyStack<T>
{
    private T[] items = new T[50];
    private int top = -1;

    public void Push(T item)
    {
        if (top == items.Length - 1)
        {
            Console.WriteLine("Procedure log is full.");
            return;
        }

        top++;
        items[top] = item;
    }

    public T Pop()
    {
        if (top == -1)
            return default!;

        T item = items[top];
        top--;

        return item;
    }

    public T Peek()
    {
        if (top == -1)
            return default!;

        return items[top];
    }

    public void Display()
    {
        if (top == -1)
        {
            Console.WriteLine("No procedure records.");
            return;
        }

        for (int i = top; i >= 0; i--)
            Console.WriteLine(items[i]);
    }
}

class CustomSet<T>
{
    private T[] elements = new T[50];
    private int count = 0;

    public bool Contains(T item)
    {
        for (int i = 0; i < count; i++)
        {
            if (elements.Equals(item))
                return true;
        }

        return false;
    }

    public void Add(T item)
    {
        if (!Contains(item) && count < elements.Length)
        {
            elements[count] = item;
            count++;
            Console.WriteLine("Record added successfully.");
        }
        else
        {
            Console.WriteLine("Record already exists or set is full.");
        }
    }

    public void Remove(T item)
    {
        for (int i = 0; i < count; i++)
        {
            if (elements.Equals(item))
            {
                for (int j = i; j < count - 1; j++)
                    elements[j] = elements[j + 1];

                count--;
                Console.WriteLine("Record removed.");
                return;
            }
        }

        Console.WriteLine("Record not found.");
    }

    public CustomSet<T> Union(CustomSet<T> other)
    {
        CustomSet<T> result = new CustomSet<T>();

        for (int i = 0; i < count; i++)
            result.Add(elements[i]);

        for (int i = 0; i < other.count; i++)
        {
            if (!result.Contains(other.elements[i]))
            {
                result.elements[result.count] = other.elements[i];
                result.count++;
            }
        }

        return result;
    }

    public CustomSet<T> Intersection(CustomSet<T> other)
    {
        CustomSet<T> result = new CustomSet<T>();

        for (int i = 0; i < count; i++)
        {
            if (other.Contains(elements[i]))
                result.Add(elements[i]);
        }

        return result;
    }

    public CustomSet<T> Difference(CustomSet<T> other)
    {
        CustomSet<T> result = new CustomSet<T>();

        for (int i = 0; i < count; i++)
        {
            if (!other.Contains(elements[i]))
                result.Add(elements[i]);
        }

        return result;
    }

    public void Display()
    {
        if (count == 0)
        {
            Console.WriteLine("No registered records.");
            return;
        }

        Console.WriteLine("{ " + string.Join(", ", elements, 0, count) + " }");
    }
}

class CustomMap
{
    private string[] keys = new string[50];
    private string[] values = new string[50];
    private bool[] occupied = new bool[50];

    public void Add(string key, string value)
    {
        int index = (key.GetHashCode() & 0x7fffffff) % keys.Length;

        for (int i = 0; i < keys.Length; i++)
        {
            int position = (index + i) % keys.Length;

            if (!occupied[position] || keys[position] == key)
            {
                keys[position] = key;
                values[position] = value;
                occupied[position] = true;

                Console.WriteLine("Medical history saved successfully.");
                return;
            }
        }

        Console.WriteLine("Medical history record is full.");
    }

    public void Search(string key)
    {
        int index = (key.GetHashCode() & 0x7fffffff) % keys.Length;

        for (int i = 0; i < keys.Length; i++)
        {
            int position = (index + i) % keys.Length;

            if (!occupied[position])
                break;

            if (keys[position] == key)
            {
                Console.WriteLine("Patient ID: " + keys[position]);
                Console.WriteLine("Medical History: " + values[position]);
                return;
            }
        }

        Console.WriteLine("Patient record not found.");
    }
}

class Program
{
    static MinPriorityQueue emergency = new MinPriorityQueue();
    static MyQueue<string> outpatient = new MyQueue<string>();
    static MyStack<string> procedures = new MyStack<string>();
    static CustomSet<string> contagions = new CustomSet<string>();
    static CustomMap medicalHistory = new CustomMap();

    static void Main(string[] args)
    {
        int choice;

        do
        {
            Console.WriteLine("\n==================================");
            Console.WriteLine(" HOSPITAL EMERGENCY MANAGEMENT");
            Console.WriteLine("==================================");
            Console.WriteLine("1. Add Emergency Patient");
            Console.WriteLine("2. View Emergency Patients");
            Console.WriteLine("3. Attend Next Emergency Patient");
            Console.WriteLine("4. Add Outpatient Patient");
            Console.WriteLine("5. Attend Outpatient Patient");
            Console.WriteLine("6. View Outpatient Queue");
            Console.WriteLine("7. Add Medical Procedure Log");
            Console.WriteLine("8. Undo Last Procedure");
            Console.WriteLine("9. View Procedure Logs");
            Console.WriteLine("10. Register Contagion");
            Console.WriteLine("11. View Registered Contagions");
            Console.WriteLine("12. Save Patient Medical History");
            Console.WriteLine("13. Search Patient Medical History");
            Console.WriteLine("0. Exit");
            Console.WriteLine("==================================");

            Console.Write("Enter your choice: ");

            if (!int.TryParse(Console.ReadLine(), out choice))
                choice = -1;

            switch (choice)
            {
                case 1:
                    AddEmergencyPatient();
                    break;

                case 2:
                    emergency.Display();
                    break;

                case 3:
                    Patient? next = emergency.Dequeue();

                    if (next == null)
                        Console.WriteLine("No emergency patients waiting.");
                    else
                        Console.WriteLine("Now attending: " + next);
                    break;

                case 4:
                    Console.Write("Enter Patient Name: ");
                    string name = Console.ReadLine() ?? "";

                    Console.Write("Enter Patient ID: ");
                    string id = Console.ReadLine() ?? "";

                    outpatient.Enqueue(id + " - " + name);

                    Console.WriteLine("Patient added to outpatient queue.");
                    break;

                case 5:
                    string patient = outpatient.Dequeue();

                    if (patient == null)
                        Console.WriteLine("No outpatient patients waiting.");
                    else
                        Console.WriteLine("Now attending: " + patient);
                    break;

                case 6:
                    outpatient.Display();
                    break;

                case 7:
                    Console.Write("Enter medical procedure: ");
                    string procedure = Console.ReadLine() ?? "";

                    procedures.Push(procedure);

                    Console.WriteLine("Procedure added to log.");
                    break;

                case 8:
                    string removed = procedures.Pop();

                    if (removed == null)
                        Console.WriteLine("No procedure to undo.");
                    else
                        Console.WriteLine("Last procedure removed: " + removed);
                    break;

                case 9:
                    procedures.Display();
                    break;

                case 10:
                    Console.Write("Enter contagion name: ");
                    string contagion = Console.ReadLine() ?? "";

                    contagions.Add(contagion);
                    break;

                case 11:
                    contagions.Display();
                    break;

                case 12:
                    Console.Write("Enter Patient ID: ");
                    string patientID = Console.ReadLine() ?? "";

                    Console.Write("Enter Medical History: ");
                    string history = Console.ReadLine() ?? "";

                    medicalHistory.Add(patientID, history);
                    break;

                case 13:
                    Console.Write("Enter Patient ID to search: ");
                    string searchID = Console.ReadLine() ?? "";

                    medicalHistory.Search(searchID);
                    break;

                case 0:
                    Console.WriteLine("Exiting Hospital Management System...");
                    break;

                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }

        } while (choice != 0);
    }

    static void AddEmergencyPatient()
    {
        Console.Write("Enter Patient ID: ");
        string id = Console.ReadLine() ?? "";

        Console.Write("Enter Patient Name: ");
        string name = Console.ReadLine() ?? "";

        Console.WriteLine("\nPatient Condition:");
        Console.WriteLine("1. Critical");
        Console.WriteLine("2. Urgent");
        Console.WriteLine("3. Non-Critical");

        Console.Write("Select Priority: ");

        if (!int.TryParse(Console.ReadLine(), out int priority))
        {
            Console.WriteLine("Invalid priority.");
            return;
        }

        if (priority < 1 || priority > 3)
        {
            Console.WriteLine("Invalid priority. Choose 1 to 3.");
            return;
        }

        string condition = "";

        switch (priority)
        {
            case 1:
                condition = "Critical Patient";
                break;

            case 2:
                condition = "Urgent";
                break;

            case 3:
                condition = "Non-Critical";
                break;
        }

        Patient newPatient = new Patient(id, name, condition, priority);

        emergency.Enqueue(newPatient);
    }
}

