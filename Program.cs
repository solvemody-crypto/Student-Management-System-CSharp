// =============================================================================
// Student Management System | نظام إدارة الطلاب
// A simple console app to add, view, search, and delete student records
// برنامج بسيط لإضافة الطلاب وعرضهم والبحث عنهم وحذفهم
// =============================================================================

using System.Globalization;

namespace StudentManagementSystem;

/// <summary>
/// Represents one student in memory | يمثل طالباً واحداً في الذاكرة
/// </summary>
internal struct Student
{
    public string Name; // الاسم
    public int Id;      // الرقم التعريفي
    public double Gpa;  // المعدل التراكمي
}

internal static class Program
{
    /// <summary>
    /// Path to the text file where students are stored | مسار ملف حفظ البيانات
    /// </summary>
    private static readonly string DataFilePath = Path.Combine(
        AppContext.BaseDirectory,
        "students.txt");

    /// <summary>
    /// In-memory list of all students | قائمة الطلاب في الذاكرة
    /// </summary>
    private static readonly List<Student> Students = [];

    /// <summary>
    /// Program entry point | نقطة بداية البرنامج
    /// </summary>
    private static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        LoadStudentsFromFile();

        while (true)
        {
            ShowMainMenu();
            string? choice = Console.ReadLine();
            Console.WriteLine();

            switch (choice?.Trim())
            {
                case "1":
                    AddStudent();
                    break;
                case "2":
                    DisplayAllStudents();
                    break;
                case "3":
                    SearchStudentById();
                    break;
                case "4":
                    DeleteStudentById();
                    break;
                case "5":
                case "0":
                case "exit":
                case "Exit":
                    SaveStudentsToFile();
                    Console.WriteLine("Goodbye! | مع السلامة!");
                    return;
                default:
                    Console.WriteLine("Invalid choice. Try again. | اختيار غير صالح، حاول مرة أخرى.");
                    break;
            }

            Console.WriteLine();
            Console.WriteLine("Press Enter to continue... | اضغط Enter للمتابعة...");
            Console.ReadLine();
        }
    }

    /// <summary>
    /// Prints the main menu options | يعرض خيارات القائمة الرئيسية
    /// </summary>
    private static void ShowMainMenu()
    {
        //Console.Clear();
        Console.WriteLine("========== Student Management System | نظام إدارة الطلاب ==========");
        Console.WriteLine("1 - Add student              | إضافة طالب");
        Console.WriteLine("2 - Display all students     | عرض كل الطلاب");
        Console.WriteLine("3 - Search by ID             | البحث بالرقم التعريفي");
        Console.WriteLine("4 - Delete by ID             | حذف بالرقم التعريفي");
        Console.WriteLine("5 - Exit                     | خروج");
        Console.WriteLine("===================================================================");
        Console.Write("Enter your choice (1-5) | أدخل اختيارك: ");
    }

    /// <summary>
    /// Adds a new student after validating input | يضيف طالباً جديداً بعد التحقق من المدخلات
    /// </summary>
    private static void AddStudent()
    {
        Console.WriteLine("--- Add Student | إضافة طالب ---");

        Console.Write("Name | الاسم: ");
        string? name = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Name cannot be empty. | الاسم لا يمكن أن يكون فارغاً.");
            return;
        }

        Console.Write("ID (integer) | الرقم التعريفي: ");
        if (!int.TryParse(Console.ReadLine(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int id))
        {
            Console.WriteLine("Invalid ID. Use whole numbers only. | رقم تعريفي غير صالح.");
            return;
        }

        if (Students.Any(s => s.Id == id))
        {
            Console.WriteLine("This ID already exists. | هذا الرقم التعريفي مستخدم مسبقاً.");
            return;
        }

        Console.Write("GPA (e.g. 3.5) | المعدل: ");
        if (!double.TryParse(Console.ReadLine(), NumberStyles.Float, CultureInfo.InvariantCulture, out double gpa))
        {
            Console.WriteLine("Invalid GPA. | معدل غير صالح.");
            return;
        }

        if (gpa < 0 || gpa > 4.0)
        {
            Console.WriteLine("GPA must be between 0.0 and 4.0. | المعدل يجب أن يكون بين 0 و 4.");
            return;
        }

        var student = new Student { Name = name.Trim(), Id = id, Gpa = Math.Round(gpa, 2) };
        Students.Add(student);
        SaveStudentsToFile();

        Console.WriteLine("Student added successfully. | تمت إضافة الطالب بنجاح.");
    }

    /// <summary>
    /// Displays every student or a message if the list is empty | يعرض جميع الطلاب أو رسالة إن القائمة فارغة
    /// </summary>
    private static void DisplayAllStudents()
    {
        Console.WriteLine("--- All Students | كل الطلاب ---");

        if (Students.Count == 0)
        {
            Console.WriteLine("No students to display. | لا يوجد طلاب للعرض.");
            return;
        }

        Console.WriteLine($"{"ID",-10}{"Name",-25}{"GPA",8}");
        Console.WriteLine(new string('-', 45));

        foreach (Student s in Students.OrderBy(x => x.Id))
        {
            Console.WriteLine($"{s.Id,-10}{s.Name,-25}{s.Gpa,8:F2}");
        }

        Console.WriteLine();
        Console.WriteLine($"Total: {Students.Count} student(s) | الإجمالي: {Students.Count} طالب/طلاب");
    }

    /// <summary>
    /// Finds and prints one student by ID | يبحث عن طالب بالرقم التعريفي ويعرضه
    /// </summary>
    private static void SearchStudentById()
    {
        Console.WriteLine("--- Search by ID | بحث بالرقم التعريفي ---");
        Console.Write("Enter ID | أدخل الرقم التعريفي: ");

        if (!int.TryParse(Console.ReadLine(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int id))
        {
            Console.WriteLine("Invalid ID. | رقم غير صالح.");
            return;
        }

        int index = Students.FindIndex(s => s.Id == id);
        if (index < 0)
        {
            Console.WriteLine("No student with this ID. | لا يوجد طالب بهذا الرقم.");
            return;
        }

        Student s = Students[index];
        Console.WriteLine();
        Console.WriteLine($"ID   | الرقم   : {s.Id}");
        Console.WriteLine($"Name | الاسم   : {s.Name}");
        Console.WriteLine($"GPA  | المعدل  : {s.Gpa:F2}");
    }

    /// <summary>
    /// Removes a student by ID and updates the file | يحذف طالباً بالرقم التعريفي ويحدث الملف
    /// </summary>
    private static void DeleteStudentById()
    {
        Console.WriteLine("--- Delete by ID | حذف بالرقم التعريفي ---");
        Console.Write("Enter ID to delete | أدخل الرقم للحذف: ");

        if (!int.TryParse(Console.ReadLine(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int id))
        {
            Console.WriteLine("Invalid ID. | رقم غير صالح.");
            return;
        }

        int removed = Students.RemoveAll(s => s.Id == id);
        if (removed == 0)
        {
            Console.WriteLine("No student with this ID. | لا يوجد طالب بهذا الرقم.");
            return;
        }

        SaveStudentsToFile();
        Console.WriteLine("Student deleted. | تم حذف الطالب.");
    }

    /// <summary>
    /// Reads students from students.txt into memory | يقرأ الطلاب من الملف إلى الذاكرة
    /// </summary>
    private static void LoadStudentsFromFile()
    {
        Students.Clear();

        if (!File.Exists(DataFilePath))
        {
            return;
        }

        foreach (string line in File.ReadAllLines(DataFilePath))
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            // Format: Name|Id|Gpa — pipe avoids problems with commas in names
            // | الصيغة: الاسم|الرقم|المعدل
            string[] parts = line.Split('|', 3);
            if (parts.Length != 3)
            {
                continue;
            }

            if (!int.TryParse(parts[1].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int id))
            {
                continue;
            }

            if (!double.TryParse(parts[2].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double gpa))
            {
                continue;
            }

            Students.Add(new Student
            {
                Name = parts[0].Trim(),
                Id = id,
                Gpa = gpa
            });
        }
    }

    /// <summary>
    /// Writes all students from memory to students.txt | يكتب كل الطلاب من الذاكرة إلى الملف
    /// </summary>
    private static void SaveStudentsToFile()
    {
        // Ensure directory exists (normally BaseDirectory already exists)
        string? dir = Path.GetDirectoryName(DataFilePath);
        if (!string.IsNullOrEmpty(dir))
        {
            Directory.CreateDirectory(dir);
        }

        using var writer = new StreamWriter(DataFilePath, false);
        foreach (Student s in Students.OrderBy(x => x.Id))
        {
            // Invariant culture keeps numbers consistent when loading again
            string line = string.Format(CultureInfo.InvariantCulture,
                "{0}|{1}|{2}",
                s.Name.Replace("|", " ", StringComparison.Ordinal),
                s.Id,
                s.Gpa);
            writer.WriteLine(line);
        }
    }
}
