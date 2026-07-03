// task 1

Console.WriteLine("Task 1: ");

MyProgram program = new MyProgram();

List<int> numbers1 = new List<int>(){-1568, -2645, -3, 0, 5, 18, 50, 101, 10, 220};

Console.WriteLine("Четные:");
program.Show1(program.FilterNums(numbers1, program.IsEven));

Console.WriteLine("Нечетные:");
program.Show1(program.FilterNums(numbers1, program.IsOdd));

Console.WriteLine("Положительные:");
program.Show1(program.FilterNums(numbers1, program.IsPositive));

Console.WriteLine("Отрицательные:");
program.Show1(program.FilterNums(numbers1, program.IsNegative));

Console.WriteLine("Больше 100:");
program.Show1(program.FilterNums(numbers1, program.More100));

Console.WriteLine();

// task 2

Console.WriteLine("Task 2: ");

List<string> words = new List<string>() { "Ken an", "Gullu228", "Murad777", "Revan", "Niha t", "Simran", "Cabir", "Teymur", "Ali", "Aslan"};

Console.WriteLine("Строки длиннее 5 символов:");
program.Show2(program.Search(words, program.Longer5));

Console.WriteLine("Начинаются с буквы A:");
program.Show2(program.Search(words, program.Start_A));

Console.WriteLine("Содержат цифры:");
program.Show2(program.Search(words, program.HasDigit));

Console.WriteLine("Содержат пробел:");
program.Show2(program.Search(words, program.HasSpace));

Console.WriteLine();


// task 3

Console.WriteLine("Task 3: ");

List<int> numbers2 = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

Console.WriteLine("Квадраты:");
program.Show3(program.Operation(numbers2, program.Square));

Console.WriteLine("Кубы:");
program.Show3(program.Operation(numbers2, program.Cube));

Console.WriteLine("Увеличить на 10:");
program.Show3(program.Operation(numbers2, program.Add_10));

Console.WriteLine("Уменьшить на 5:");
program.Show3(program.Operation(numbers2, program.Sub_5));

Console.WriteLine();


// task 4

Console.WriteLine("Task 4: ");

List<Student> students = new List<Student>()
{
    new Student("Ali", 17, 85),
    new Student("Aysel", 19, 100),
    new Student("Murad", 21, 88),
    new Student("Leyla", 18, 95),
    new Student("Nihad", 20, 90),
    new Student("Zaur", 22, 100)
};

Console.WriteLine("Старше 18:");
program.Show4(program.Filter(students, program.Older_18));

Console.WriteLine("Младше 20:");
program.Show4(program.Filter(students, program.Younger_20));

Console.WriteLine("Балл выше 90:");
program.Show4(program.Filter(students, program.More_90));

Console.WriteLine("Отличники:");
program.Show4(program.Filter(students, program.high_achiever));


// task 5

Console.WriteLine("Task 5");

MyProgram2 program2 = new MyProgram2();

List<int> numbers = new List<int>()
{
    -1568, -2645, -3, 0, 5, 18, 50, 101, 10, 220
};

Console.WriteLine("Четные:");
program2.Show1(program2.Filter(numbers, program2.IsEven));

Console.WriteLine("Нечетные:");
program2.Show1(program2.Filter(numbers, program2.IsOdd));

Console.WriteLine("Положительные:");
program2.Show1(program2.Filter(numbers, program2.IsPositive));

Console.WriteLine("Отрицательные:");
program2.Show1(program2.Filter(numbers, program2.IsNegative));

Console.WriteLine("Больше 100:");
program2.Show1(program2.Filter(numbers, program2.More_100));
Console.WriteLine();

// task 6
Console.WriteLine("Task 6");

List<int> numbers3 = new List<int>(){1, 2, 3, 4, 5, 10, 15};

Console.WriteLine("Квадраты:");
program2.Show2(program2.Process(numbers3, program2.Square));

Console.WriteLine("Кубы:");
program2.Show2(program2.Process(numbers3, program2.Cube));

Console.WriteLine("Плюс 10:");
program2.Show2(program2.Process(numbers3, program2.Add_10));

Console.WriteLine("Минус 5:");
program2.Show2(program2.Process(numbers3, program2.Sub_5));


delegate bool NumCheck(int number);

delegate bool StringCheck(string text);

delegate int NumOperation(int num);

delegate bool StudentCheck(Student student);
class MyProgram 
{ 
    public List<int> FilterNums(List<int> numbers, NumCheck check)
    {
        List<int> result = new List<int>();

        foreach (var item in numbers)
        {
            if (check(item))
            {
                result.Add(item);
            }
        }
        return result;
    }

    public bool IsEven(int number)
    {
        return number % 2 == 0;
    }

    public bool IsOdd(int number)
    {
        return number % 2 != 0;
    }

    public bool IsPositive(int number)
    {
        return number > 0;
    }
    public bool IsNegative(int number)
    {
        return number < 0;
    }

    public bool More100(int number)
    {
        return number > 100;
    }

    public void Show1(List<int> numbers)
    {
        foreach (var item in numbers)
        {
            Console.Write(item + " ");
        }
        Console.WriteLine();
    }



    public List<string> Search(List<string> words, StringCheck str_check)
    {
        List<string> result = new List<string>();
        foreach (var word in words)
        {
            if (str_check(word))
            {
                result.Add(word);
            }
        }
        return result;
    }

    public bool Longer5(string txt)
    {
        return txt.Length > 5;
    }

    public bool Start_A(string txt)
    {
        return txt.StartsWith("A");
    }

    public bool HasDigit(string txt)
    {
        foreach (var chr in txt)
        {
            if (char.IsDigit(chr))
            {
                return true;
            }
        }
        return false;
    }

    public bool HasSpace(string txt)
    {
        return txt.Contains(" ");
    }

    public void Show2(List<string> words)
    {
        foreach (var item in words)
        {
            Console.Write(item + " ");
        }
        Console.WriteLine();
    }



    public List<int> Operation(List <int> numbers, NumOperation operation)
    {
        List<int> result = new List<int>();

        foreach (var item in numbers)
        {
            result.Add(operation(item));
        }

        return result;
    }

    public int Square(int num)
    {
        return num * num;
    }

    public int Cube(int num)
    {
        return num * num * num;
    }

    public int Add_10(int num)
    {
        return num + 10;
    }

    public int Sub_5(int num)
    {
        return num - 5;
    }

    public void Show3(List<int> result)
    {
        foreach (var item in result)
        {
            Console.Write(item + " ");
        }
        Console.WriteLine();
    }


    public List<Student> Filter(List<Student> students, StudentCheck check)
    {
        List<Student> result = new List<Student>();

        foreach (var student in students)
        {
            if (check(student))
            {
                result.Add(student);
            }
        }

        return result;
    }

    public bool Older_18(Student student)
    {
        return student.Age > 18;
    }

    public bool Younger_20(Student student)
    {
        return student.Age < 20;
    }

    public bool More_90(Student student)
    {
        return student.Avarage_ball > 90;
    }

    public bool high_achiever(Student student)
    {
        return student.Avarage_ball == 100;
    }

    public void Show4(List<Student> students)
    {
        foreach (var student in students)
        {
            Console.WriteLine($"   Name :{student.Name} \n   Age: {student.Age} \n   Ball: {student.Avarage_ball}");
            Console.WriteLine();
        }
        
    }
}



class Student
{
    public string Name;
    public int Age;
    public double Avarage_ball;

    public Student(string name, int age, double avarage_ball)
    {
        Name = name;
        Age = age;
        Avarage_ball = avarage_ball;
    }
}


class MyProgram2
{

    public List<int> Filter(List<int> numbers, Predicate<int> condition)
    {
        List<int> result = new List<int>();

        foreach (int n in numbers)
        {
            if (condition(n))
            {
                result.Add(n);
            }
        }

        return result;
    }

  
    public bool IsEven(int n)
    {
        return n % 2 == 0;
    }

    public bool IsOdd(int n)
    {
        return n % 2 != 0;
    }

    public bool IsPositive(int n)
    {
        return n > 0;
    }

    public bool IsNegative(int n)
    {
        return n < 0;
    }

    public bool More_100(int n)
    {
        return n > 100;
    }

    public void Show1(List<int> numbers)
    {
        foreach (int n in numbers)
        {
            Console.Write(n + " ");
        }
        Console.WriteLine();
    }

    public List<int> Process(List<int> numbers, Func<int, int> operation)
    {
        List<int> result = new List<int>();

        foreach (int n in numbers)
        {
            result.Add(operation(n));
        }

        return result;
    }

    public int Square(int n)
    {
        return n * n;
    }

    public int Cube(int n)
    {
        return n * n * n;
    }

    public int Add_10(int n)
    {
        return n + 10;
    }

    public int Sub_5(int n)
    {
        return n - 5;
    }

    public void Show2(List<int> numbers)
    {
        foreach (int n in numbers)
        {
            Console.Write(n + " ");
        }
        Console.WriteLine();
    }
}