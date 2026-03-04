using System;
using System.Collections.Generic;
using System.Linq;

#region Classes
public class Employee : ICloneable
{
    public string Name { get; set; }
    public double Salary { get; set; }

    public Employee(string name, double salary)
    {
        Name = name;
        Salary = salary;
    }

    public object Clone()
    {
        return new Employee(Name, Salary);
    }

    public override string ToString()
    {
        return $"{Name} - {Salary}";
    }
}

public class Manager : Employee, IComparable<Manager>
{
    public Manager(string name, double salary) : base(name, salary) { }

    public int CompareTo(Manager other)
    {
        return Salary.CompareTo(other.Salary);
    }
}

public class SortingAlgorithm<T> where T : ICloneable
{
    public static void Swap<U>(ref U a, ref U b)
    {
        U temp = a;
        a = b;
        b = temp;
    }

    public static T GetDefault()
    {
        return default(T);
    }

    public static void Sort(T[] array, Comparison<T> comparison)
    {
        for (int i = 0; i < array.Length - 1; i++)
            for (int j = 0; j < array.Length - i - 1; j++)
                if (comparison(array[j], array[j + 1]) > 0)
                    Swap(ref array[j], ref array[j + 1]);
    }
}
#endregion


namespace CsharpDay10
{
    class Program
    {
        static void Main()
        {
             
            Employee[] employees =
            {
            new Employee("Ali",5000),
            new Employee("Omar",3000),
            new Employee("Zeyad",7000)
        };

            SortingAlgorithm<Employee>.Sort(employees,
                (e1, e2) => e1.Salary.CompareTo(e2.Salary));

            foreach (var e in employees)
                Console.WriteLine(e);


            Console.WriteLine("\n--------------------------\n");

            int[] nums = { 5, 2, 9, 1 };
            Array.Sort(nums, (x, y) => y.CompareTo(x));

            foreach (var n in nums)
                Console.WriteLine(n);

            Console.WriteLine("\n--------------------------\n");

            string[] words = { "apple", "kiwi", "banana" };
            Array.Sort(words, (a, b) => a.Length.CompareTo(b.Length));

            foreach (var w in words)
                Console.WriteLine(w);


            Console.WriteLine("\n--------------------------\n");

            Manager[] managers =
            {
            new Manager("Ali",8000),
            new Manager("Omar",6000)
        };
            Array.Sort(managers);

            foreach (var m in managers)
                Console.WriteLine(m);





            Console.WriteLine("\n--------------------------\n");

            Array.Sort(employees, (e1, e2) =>
            {
                int result = e1.Salary.CompareTo(e2.Salary);
                return result != 0 ? result : e1.Name.CompareTo(e2.Name);
            });

            foreach (var e in employees)
                Console.WriteLine(e);


            Console.WriteLine("\n--------------------------\n");

            var defaultEmployee = SortingAlgorithm<Employee>.GetDefault();
            Console.WriteLine(defaultEmployee == null ? "null" : defaultEmployee.ToString());


            Console.WriteLine("\n--------------------------\n"); 

            Employee[] cloned = employees.Select(e => (Employee)e.Clone()).ToArray();
            foreach (var e in cloned)
                Console.WriteLine(e);


            Console.WriteLine("\n--------------------------\n");

            Func<int, int> square = x => x * x;
            var squares = nums.Select(square).ToList();
            foreach (var s in squares)
                Console.WriteLine(s);


            Console.WriteLine("\n--------------------------\n");

            Predicate<int> isEven = n => n % 2 == 0;
            var evens = nums.ToList().FindAll(isEven);
            foreach (var n in evens)
                Console.WriteLine(n);


            Console.WriteLine("\n--------------------------\n");

            List<string> list = new List<string> { "ali", "omar" };
            Func<string, string> toUpper = s => s.ToUpper();
            var upperList = list.Select(toUpper).ToList();
            foreach (var s in upperList)
                Console.WriteLine(s);


            

            Console.WriteLine("\n--------------------------\n");

            Func<string, string> reverse = s =>
            {
                char[] arr = s.ToCharArray();
                Array.Reverse(arr);
                return new string(arr);
            };

            var reversed = list.Select(reverse).ToList();
            foreach (var s in reversed)
                Console.WriteLine(s);


             
            Console.WriteLine("\n--------------------------\n");

            Func<int, int, int> add = (x, y) => x + y;
            Func<int, int, int> sub = (x, y) => x - y;
            Func<int, int, int> mul = (x, y) => x * y;
            Func<int, int, int> div = (x, y) => x / y;

            Console.WriteLine("Add: " + add(10, 5));
            Console.WriteLine("Sub: " + sub(10, 5));
            Console.WriteLine("Mul: " + mul(10, 5));
            Console.WriteLine("Div: " + div(10, 5));


            
            Console.WriteLine("\n--------------------------\n");

            List<int> numbers = new List<int> { 1, 2, 3, 4 };
            List<string> stringNumbers = numbers.Select(n => n.ToString()).ToList();

            foreach (var s in stringNumbers)
                Console.WriteLine(s);


            
            Console.WriteLine("\n------------------------------\n");

            Action<string> print = s => Console.WriteLine("Printed: " + s);
            list.ForEach(print);


            Console.WriteLine("\n--------------------------\n");

            var anonymousFilter = list.FindAll(delegate (string s)
            {
                return s.StartsWith("a");
            });

            foreach (var s in anonymousFilter)
                Console.WriteLine(s);


            Console.WriteLine("\n--------------------------\n");

            var lambdaFilter = list.Where(s => s.Length > 3).ToList();
            foreach (var s in lambdaFilter)
                Console.WriteLine(s);


           
            Console.WriteLine("\n-------------------\n");

            Func<double, double, double> divideDouble = (x, y) => x / y;
            Func<double, double, double> power = (x, y) => Math.Pow(x, y);

            Console.WriteLine("Divide: " + divideDouble(10, 2));
            Console.WriteLine("Power: " + power(2, 3));

             


        }
    }
}

/*
Question:
What are the benefits of using a generic sorting algorithm over a non-generic one?

1) Code Reusability:
   A generic sorting algorithm can work with any data type
   (int, double, string, Employee, etc.) without rewriting the code.

2) Type Safety:
   Generics provide compile-time type checking,
   which reduces runtime errors and casting problems.

3) Better Performance:
   Generics avoid boxing and unboxing when working with value types,
   improving performance.

4) Cleaner and Maintainable Code:
   Reduces code duplication and makes the program easier to maintain.

5) Flexibility:
   Allows custom sorting logic using Comparison<T> or IComparer<T>
   without modifying the sorting algorithm itself.


 --------------------------------------------------
How do lambda expressions improve the readability and flexibility of sorting methods?


1) Make the code shorter and clearer.
2) Remove the need for separate comparison methods.
3) Allow changing sorting behavior (ascending/descending) easily.
4) Increase flexibility by passing comparison logic at runtime.

 --------------------------------------------------
 
Why is it important to use a dynamic comparer function when sorting objects
of various data types?

 
1) Allows sorting different data types using the same method.
2) Makes sorting logic flexible and changeable at runtime.
3) Avoids rewriting multiple sorting methods.

 --------------------------------------------------
How does implementing IComparable<T> in derived classes enable custom sorting?

 
1) Defines a default comparison rule inside the class.
2) Allows objects to be sorted automatically.
3) Makes sorting consistent and reusable.
--------------------------------------------------
What is the advantage of using built-in delegates like Func<T, T, TResult> 
in generic programming?

 
1) Reduces need to create custom delegate types.
2) Makes code cleaner and reusable.
3) Increases flexibility in generic methods.


 --------------------------------------------------
How does the usage of anonymous functions differ from lambda expressions 
in terms of readability and efficiency?

 
1) Lambda expressions are shorter and more readable.
2) Anonymous functions use delegate keyword and are longer.
3) Both have similar performance, but lambdas are cleaner.

--------------------------------------------------

Why is the use of generic methods beneficial when creating utility functions like Swap?
Generic methods allow reuse with any data type, reduce code duplication, and ensure compile-time type safety.

--------------------------------------------------
What are the challenges and benefits of implementing multi-criteria sorting logic in generic methods?
Benefits include flexible and accurate sorting logic.
Challenges include increased complexity and harder maintenance of comparison rules.
 
--------------------------------------------------
Why is the default(T) keyword crucial in generic programming, and how does it handle value and reference types differently?
default(T) ensures safe initialization for unknown types.
For value types it returns zero-equivalent values, and for reference types it returns null.
 --------------------------------------------------

How do constraints in generic programming ensure type safety and improve the reliability of generic methods?
Constraints restrict generic types to specific behaviors (like implementing an interface), preventing invalid usage at compile time and improving reliability.

 --------------------------------------------------
What are the benefits of using delegates for string transformations in a functional programming style?
Delegates allow reusable, flexible, and dynamically changeable transformation logic without modifying the main function.
 
--------------------------------------------------
How does the use of delegates promote code reusability and flexibility in implementing mathematical operations?
Delegates allow passing operations as parameters, enabling reusable and dynamic mathematical behavior.
 --------------------------------------------------

What are the advantages of using generic delegates in transforming data structures?
They provide strong type safety, flexibility across data types, and reusable transformation logic.

 --------------------------------------------------
How does Func simplify the creation and usage of delegates in C#?
Func eliminates the need for custom delegate definitions and provides concise syntax for returning values.
 --------------------------------------------------

Why is Action preferred for operations that do not return values?
Action is designed for void methods, making execution-only operations cleaner and simpler.

-------------------------------------------------- 

What role do predicates play in functional programming, and how do they enhance code clarity?
Predicates represent boolean conditions, making filtering logic clearer and more readable.

 --------------------------------------------------

How do anonymous functions improve code modularity and customization?
They allow inline, temporary logic, increasing flexibility without creating separate named methods.

 --------------------------------------------------

When should you prefer anonymous functions over named methods in implementing mathematical operations?
When the logic is short, simple, and not reused elsewhere.

 --------------------------------------------------

What makes lambda expressions an essential feature in modern C# programming?
They provide concise syntax, enable LINQ, and improve readability and functional-style programming.
--------------------------------------------------
 

How do lambda expressions enhance the expressiveness of mathematical computations in C#?
They allow compact and dynamic mathematical expressions, improving clarity and flexibility.


*/

