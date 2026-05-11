using NetOopExtensionsProject;

string str = "Hello world";
Console.WriteLine(str.CharCount('a'));

Employee employee = new Employee()
{
    Name = "Bobby",
    Age = 28,
    Company = "Yandex"
};
employee.Print();

var user = new
{
    Name = "Kenny",
    Age = 28,
};

string company = "Yandex";
string city = "Moscow";
var yandex = new { company, city };

Console.WriteLine($"Name: {user.Name}, Age: {user.Age}");
Console.WriteLine($"Company: {yandex.company}, City: {yandex.city}");

var tuple = (name: "Jimmy", age: 25);
Console.WriteLine(tuple.name);

int a = 20;
int b = 30;
Console.WriteLine($"a = {a}, b = {b}");
(a, b) = (b, a);
Console.WriteLine($"a = {a}, b = {b}");

Random rand = new Random();
int[] array = new int[10];
for(int i = 0; i < array.Length; i++)
{
    array[i] = rand.Next(0, 99);
    Console.Write($"{array[i]} ");
}
Console.WriteLine();
    

var result = ArrayMin(array);
Console.WriteLine($"Min index = {result.index}, value = {result.value}");

CValue cValue1 = new CValue() { Value = 100 };
CValue cValue2 = cValue1;
//cValue2.Value = 200;
Console.WriteLine(cValue1.Value);

CValue cValue3 = new CValue() { Value = 100 };
Console.WriteLine(cValue1.Equals(cValue3));


SValue sValue1 = new SValue() { Value = 100 };
SValue sValue2 = sValue1;
//sValue2.Value = 200;
Console.WriteLine(sValue1.Value);
SValue sValue3 = new SValue() { Value = 100 };
Console.WriteLine(sValue1.Equals(sValue3));


RValue rValue1 = new RValue() { Value = 100 };
RValue rValue2 = rValue1;
//rValue2.Value = 200;
Console.WriteLine(rValue1.Value);
RValue rValue3 = new RValue() { Value = 100 };
Console.WriteLine(rValue1.Equals(rValue3));

User user2 = new User("Poppy", 25);
//user2.Age = 22;

(int index, int value) ArrayMin(int[] array)
{
    int indexMin = 0;
    for(int i = 1; i < array.Length; i++)
        if (array[i] < array[indexMin])
            indexMin = i;
    return (indexMin, array[indexMin]);
}

namespace NetOopExtensionsProject
{
    /*
    static class
    static method
        first argument - this typeExtension name

    */
    public static class StringExtension
    {
        public static int CharCount(this String str, char symbol)
        {
            int count = 0;
            for (int i = 0; i < str.Length; i++)
                if (str[i] == symbol)
                    count++;
            return count;
        }
    }

    public partial class Employee
    {
        public string? Company { get; set; }

        public partial void Print()
        {
            Console.WriteLine($"Name: {Name}, Age: {Age}, Company:{Company}");
        }
    }
}

class CValue
{
    public int Value { get; set; }
}

struct SValue
{
    public int Value { get; set; }
}

record class RValue
{
    public int Value { init; get; }
}

public record class User(string Name, int Age);