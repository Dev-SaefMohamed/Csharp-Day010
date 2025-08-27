using System;
using System.Collections.Generic;
using System.Linq;

// Assume this class exists for the purpose of the problems
public class Employee : IComparable<Employee>, ICloneable
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Salary { get; set; }

    public int CompareTo(Employee other)
    {
        return this.Salary.CompareTo(other.Salary);
    }

    public object Clone()
    {
        return this.MemberwiseClone();
    }
}

// Assume this class exists for the purpose of the problems
public class Manager : Employee, IComparable<Manager>
{
    public int CompareTo(Manager other)
    {
        return this.Salary.CompareTo(other.Salary);
    }
}

// Assume this class exists for the purpose of the problems
public static class SortingTwo<T>
{
    public static void Sort(T[] array, Func<T, T, int> comparer)
    {
        Array.Sort(array, (x, y) => comparer(x, y));
    }
}

// Assume this class exists for the purpose of the problems
public class SortingAlgorithm<T> where T : IComparable<T>
{
    public static T[] SortAscending(T[] array)
    {
        // Simple bubble sort for demonstration
        var sortedArray = (T[])array.Clone();
        for (int i = 0; i < sortedArray.Length - 1; i++)
        {
            for (int j = 0; j < sortedArray.Length - i - 1; j++)
            {
                if (sortedArray[j].CompareTo(sortedArray[j + 1]) > 0)
                {
                    Swap(sortedArray, j, j + 1);
                }
            }
        }
        return sortedArray;
    }
    
    public static void Swap(T[] array, int index1, int index2)
    {
        T temp = array[index1];
        array[index1] = array[index2];
        array[index2] = temp;
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        #region Problem 1: Sort Employee objects by salary in ascending order
        Console.WriteLine("--- Problem 1: Sort Employees by Salary ---");
        var employees = new Employee[]
        {
            new Employee { Name = "Jane Doe", Salary = 60000 },
            new Employee { Name = "John Smith", Salary = 50000 },
            new Employee { Name = "Peter Jones", Salary = 75000 }
        };

        var sortedEmployees = SortingAlgorithm<Employee>.SortAscending(employees);
        foreach (var emp in sortedEmployees)
        {
            Console.WriteLine($"Name: {emp.Name}, Salary: {emp.Salary:C}");
        }
        Console.WriteLine();
        #endregion

        #region Problem 2: Sort integers in descending order using a lambda expression
        Console.WriteLine("--- Problem 2: Sort Integers Dynamically ---");
        var numbers = new int[] { 5, 2, 8, 1, 9 };
        SortingTwo<int>.Sort(numbers, (a, b) => b.CompareTo(a));
        Console.WriteLine("Sorted in descending order: " + string.Join(", ", numbers));
        Console.WriteLine();
        #endregion

        #region Problem 3: Sort strings by length using a comparer function
        Console.WriteLine("--- Problem 3: Sort Strings by Length ---");
        var words = new string[] { "apple", "banana", "kiwi", "grape" };
        Func<string, string, int> lengthComparer = (s1, s2) => s1.Length.CompareTo(s2.Length);
        SortingTwo<string>.Sort(words, (s1, s2) => lengthComparer(s1, s2));
        Console.WriteLine("Sorted by length: " + string.Join(", ", words));
        Console.WriteLine();
        #endregion

        #region Problem 4: Sort Manager objects by Salary
        Console.WriteLine("--- Problem 4: Sort Manager Objects ---");
        var managers = new Manager[]
        {
            new Manager { Name = "Michael Scott", Salary = 90000 },
            new Manager { Name = "Dwight Schrute", Salary = 85000 }
        };
        var sortedManagers = SortingAlgorithm<Manager>.SortAscending(managers);
        foreach (var mgr in sortedManagers)
        {
            Console.WriteLine($"Name: {mgr.Name}, Salary: {mgr.Salary:C}");
        }
        Console.WriteLine();
        #endregion

        #region Problem 5: Sort employees by Name length using Func<T, T, bool>
        Console.WriteLine("--- Problem 5: Sort Employees by Name Length with Func ---");
        var employeesFunc = new Employee[]
        {
            new Employee { Name = "Alice", Salary = 60000 },
            new Employee { Name = "Christopher", Salary = 50000 },
            new Employee { Name = "Bob", Salary = 75000 }
        };
        Func<Employee, Employee, int> nameLengthComparer = (e1, e2) => e1.Name.Length.CompareTo(e2.Name.Length);
        SortingTwo<Employee>.Sort(employeesFunc, nameLengthComparer);
        Console.WriteLine("Sorted by name length:");
        foreach (var emp in employeesFunc)
        {
            Console.WriteLine(emp.Name);
        }
        Console.WriteLine();
        #endregion

        #region Problem 6: Anonymous function vs. lambda expression for sorting integers
        Console.WriteLine("--- Problem 6: Anonymous vs. Lambda for Sorting ---");
        var unsortedNumbers = new int[] { 3, 1, 4, 1, 5, 9 };

        // Using anonymous function
        Array.Sort(unsortedNumbers, delegate (int x, int y) { return x.CompareTo(y); });
        Console.WriteLine("Sorted with anonymous function: " + string.Join(", ", unsortedNumbers));

        // Using lambda expression
        var unsortedNumbers2 = new int[] { 3, 1, 4, 1, 5, 9 };
        Array.Sort(unsortedNumbers2, (x, y) => x.CompareTo(y));
        Console.WriteLine("Sorted with lambda expression: " + string.Join(", ", unsortedNumbers2));
        Console.WriteLine();
        #endregion

        #region Problem 7: Generic Swap method
        Console.WriteLine("--- Problem 7: Generic Swap Method ---");
        var intArray = new int[] { 10, 20 };
        Console.WriteLine($"Before swap: {intArray[0]}, {intArray[1]}");
        SortingAlgorithm<int>.Swap(intArray, 0, 1);
        Console.WriteLine($"After swap: {intArray[0]}, {intArray[1]}");
        Console.WriteLine();
        #endregion

        #region Problem 8: Multi-criteria sorting for Employees
        Console.WriteLine("--- Problem 8: Multi-criteria Sorting ---");
        var employeesToSort = new Employee[]
        {
            new Employee { Name = "Zack", Salary = 60000 },
            new Employee { Name = "David", Salary = 50000 },
            new Employee { Name = "Mark", Salary = 60000 }
        };
        var multiCriteriaComparer = new Func<Employee, Employee, int>((e1, e2) =>
        {
            int salaryComparison = e1.Salary.CompareTo(e2.Salary);
            if (salaryComparison != 0)
            {
                return salaryComparison;
            }
            return e1.Name.CompareTo(e2.Name);
        });
        SortingTwo<Employee>.Sort(employeesToSort, multiCriteriaComparer);
        Console.WriteLine("Sorted by salary then name:");
        foreach (var emp in employeesToSort)
        {
            Console.WriteLine($"Name: {emp.Name}, Salary: {emp.Salary:C}");
        }
        Console.WriteLine();
        #endregion

        #region Problem 9: GetDefault<T> method
        Console.WriteLine("--- Problem 9: GetDefault<T> ---");
        Console.WriteLine($"Default for int: {GetDefault<int>()}");
        Console.WriteLine($"Default for string: {GetDefault<string>() ?? "null"}");
        Console.WriteLine();
        #endregion

        #region Problem 10: Cloning an array with ICloneable constraint
        Console.WriteLine("--- Problem 10: ICloneable Constraint ---");
        var originalEmployees = new Employee[]
        {
            new Employee { Name = "Original 1", Salary = 100000 },
            new Employee { Name = "Original 2", Salary = 90000 }
        };
        var clonedEmployees = CloneArray(originalEmployees);
        Console.WriteLine("Original and cloned arrays created. Modifying cloned array...");
        clonedEmployees[0].Salary = 50000;
        Console.WriteLine($"Original employee salary after clone modification: {originalEmployees[0].Salary:C}");
        Console.WriteLine();
        #endregion

        #region Problem 11: Delegate for string transformations
        Console.WriteLine("--- Problem 11: String Transformation Delegates ---");
        var strings = new List<string> { "hello", "world", "csharp" };

        DelegateStringTransformer upperCase = s => s.ToUpper();
        var upperCaseList = TransformStrings(strings, upperCase);
        Console.WriteLine("Uppercase: " + string.Join(", ", upperCaseList));

        DelegateStringTransformer reverse = s => new string(s.Reverse().ToArray());
        var reverseList = TransformStrings(strings, reverse);
        Console.WriteLine("Reversed: " + string.Join(", ", reverseList));
        Console.WriteLine();
        #endregion

        #region Problem 12: Delegate for mathematical operations
        Console.WriteLine("--- Problem 12: Mathematical Operations with Delegate ---");
        MathOperation addition = (a, b) => a + b;
        MathOperation subtraction = (a, b) => a - b;

        Console.WriteLine($"10 + 5 = {PerformOperation(10, 5, addition)}");
        Console.WriteLine($"10 - 5 = {PerformOperation(10, 5, subtraction)}");
        Console.WriteLine();
        #endregion

        #region Problem 13: Generic delegate for data structure transformation
        Console.WriteLine("--- Problem 13: Generic Data Transformation ---");
        var integerList = new List<int> { 1, 2, 3, 4, 5 };
        GenericTransformer<int, string> toStringTransformer = i => i.ToString();
        var stringList = TransformList(integerList, toStringTransformer);
        Console.WriteLine("Transformed to strings: " + string.Join(", ", stringList));
        Console.WriteLine();
        #endregion

        #region Problem 14: Func<T, TResult> for squaring integers
        Console.WriteLine("--- Problem 14: Func for Squaring ---");
        var numbersToSquare = new List<int> { 1, 2, 3, 4, 5 };
        Func<int, int> squareFunc = x => x * x;
        var squaredNumbers = ApplyFunc(numbersToSquare, squareFunc);
        Console.WriteLine("Squared numbers: " + string.Join(", ", squaredNumbers));
        Console.WriteLine();
        #endregion

        #region Problem 15: Action<T> for printing to console
        Console.WriteLine("--- Problem 15: Action for Printing ---");
        var greetings = new List<string> { "Hello", "World", "!" };
        Action<string> printAction = s => Console.WriteLine(s);
        ApplyAction(greetings, printAction);
        Console.WriteLine();
        #endregion

        #region Problem 16: Predicate<T> for filtering even numbers
        Console.WriteLine("--- Problem 16: Predicate for Filtering ---");
        var numbersToFilter = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 };
        Predicate<int> isEven = x => x % 2 == 0;
        var evenNumbers = FilterList(numbersToFilter, isEven);
        Console.WriteLine("Even numbers: " + string.Join(", ", evenNumbers));
        Console.WriteLine();
        #endregion

        #region Problem 17: Anonymous function for string filtering
        Console.WriteLine("--- Problem 17: Anonymous Function for Filtering ---");
        var wordsToFilter = new List<string> { "apple", "banana", "kiwi", "grape", "orange" };
        var longWords = wordsToFilter.Where(delegate (string s) { return s.Length > 5; }).ToList();
        Console.WriteLine("Words with length > 5: " + string.Join(", ", longWords));
        Console.WriteLine();
        #endregion

        #region Problem 18: Anonymous function for mathematical operation
        Console.WriteLine("--- Problem 18: Anonymous Function for Math ---");
        Func<int, int, int> add = delegate (int a, int b) { return a + b; };
        Func<int, int, int> multiply = delegate (int a, int b) { return a * b; };
        Console.WriteLine($"20 + 15 = {add(20, 15)}");
        Console.WriteLine($"5 * 8 = {multiply(5, 8)}");
        Console.WriteLine();
        #endregion

        #region Problem 19: Lambda expression for string filtering
        Console.WriteLine("--- Problem 19: Lambda for Filtering Strings ---");
        var fruits = new List<string> { "apple", "banana", "kiwi", "grape" };
        var fruitsWithE = fruits.Where(s => s.Contains('e')).ToList();
        Console.WriteLine("Fruits containing 'e': " + string.Join(", ", fruitsWithE));
        Console.WriteLine();
        #endregion

        #region Problem 20: Lambda expression for mathematical operation on doubles
        Console.WriteLine("--- Problem 20: Lambda for Math on Doubles ---");
        Func<double, double, double> divide = (a, b) => a / b;
        Console.WriteLine($"10.0 / 2.5 = {divide(10.0, 2.5)}");
        Console.WriteLine();
        #endregion
    }

    #region Helper Methods
    // Problem 9 Helper
    public static T GetDefault<T>()
    {
        return default(T);
    }
    
    // Problem 10 Helper
    public static T[] CloneArray<T>(T[] array) where T : ICloneable
    {
        return array.Select(item => (T)item.Clone()).ToArray();
    }

    // Problem 11 Helper
    delegate string DelegateStringTransformer(string s);
    public static List<string> TransformStrings(List<string> list, DelegateStringTransformer transformer)
    {
        return list.Select(transformer.Invoke).ToList();
    }

    // Problem 12 Helper
    delegate int MathOperation(int a, int b);
    public static int PerformOperation(int x, int y, MathOperation op)
    {
        return op(x, y);
    }

    // Problem 13 Helper
    delegate R GenericTransformer<T, R>(T input);
    public static List<R> TransformList<T, R>(List<T> list, GenericTransformer<T, R> transformer)
    {
        return list.Select(item => transformer(item)).ToList();
    }

    // Problem 14 Helper
    public static List<int> ApplyFunc(List<int> list, Func<int, int> func)
    {
        return list.Select(func.Invoke).ToList();
    }

    // Problem 15 Helper
    public static void ApplyAction(List<string> list, Action<string> action)
    {
        foreach (var item in list)
        {
            action(item);
        }
    }

    // Problem 16 Helper
    public static List<int> FilterList(List<int> list, Predicate<int> predicate)
    {
        return list.Where(x => predicate(x)).ToList();
    }
    #endregion
}