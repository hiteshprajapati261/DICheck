using TestSmallProgram;
using System.Linq;
using System.Collections.Generic;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Diagnostics.Metrics;

//int counter = 0;
//List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };
//numbers = numbers.Select(x => counter++).ToList();

//var p1 = new Person("John", "Doe");
//var p2 = new Person("John", "Doe");

//Console.WriteLine(p1 == p2);


//TestA objA = new TestA();
//TestA objB = new TestA();

//if (objA == objB)
//{
//    Console.WriteLine("objA == objB = True");
//}
//else
//{
//    Console.WriteLine("objA == objB = False");
//}


//string location;

//Console.WriteLine(location == null ? "location is null" : location);
//Console.WriteLine(location);


//1. Reverse
try
{
    string input = "Hitesh";

    string reversed22 = new string(input.Reverse().ToArray());
    Console.WriteLine("1. Reverse Option 1 Result  =>" + reversed22);

    try
    {
        char[] chars = input.ToCharArray();
        string reversed1 = "";

        for (int i = chars.Length - 1; i >= 0; i--)
        {
            reversed1 += chars[i];
        }
        Console.WriteLine("1. Reverse Option 2 Result  =>" + reversed1);
    }
    catch (Exception ex1)
    {
        Console.WriteLine("1. Reverse Option 2 Error  =>" + ex1.Message);
    }
}
catch (Exception ex)
{
    Console.WriteLine("1. Reverse Error  =>" + ex.Message);
}


//////////////////////2. String is Palindrome
Console.WriteLine();
Console.WriteLine();
string input1 = "Hites";
string reversed = new string(input1.Reverse().ToArray());
var result = input1.Equals(reversed, StringComparison.OrdinalIgnoreCase);

Console.WriteLine("2. String is Palindrome  =>" + result);


//////////////////////3. Fibonacci Series (Iterative)
int inputvalue = 10;
int a = 0, b = 1, c;
Console.Write($"{a} {b} ");
for (int i = 2; i < inputvalue; i++)
{
    c = a + b;
    Console.Write($"{c} ");
    a = b;
    b = c;
}
Console.WriteLine("3. Fibonacci Series (Iterative) =>"); //0, 1, 1, 2, 3, 5, 8, 13, ...

//////////////////////4. Factorial

int factoNum = 5;
long factorial = 1;

for (int i = 1; i <= factoNum; i++)
{
    factorial = factorial * i;
}

Console.WriteLine($"Factorial of {factoNum} is: {factorial}");//Factorial of 5 is 120

//////////////////////5. Swap Two Numbers Without Temp Variable

int a1 = 10;
int b1 = 20;

a1 = a1 + b1; // a = 30
b1 = a1 - b1; // b = 10
a1 = a1 - b1; // a = 20


Console.WriteLine("5. Swap Two Numbers Without Temp Variable =>");

//////////////////////6. Find Prime Numbers


bool primeResult = true;
int inputCheckNumber = 15;
if (inputCheckNumber < 2)
    primeResult = false;
for (int i = 2; i <= inputCheckNumber; i++)
{
    if (inputCheckNumber % i == 0)
    {
        primeResult = false;
        break; // no need to check further
    }
}

Console.WriteLine("6. Find Prime Numbers =>" + primeResult);

//////////////////////8. Remove Duplicate Characters from String
///

string inputiStrinmg = "HIIte";

List<char> uniqueChars = new List<char>();

foreach (char c2 in inputiStrinmg)
{
    if (!uniqueChars.Contains(c2))
    {
        uniqueChars.Add(c2);
    }
}

inputiStrinmg = new string(uniqueChars.ToArray());

//string RemoveDuplicates(string input) => new string(input.Distinct().ToArray());


//////////////////////9.Get Even Numbers from List

//var evenNumbers = list.Where(x => x % 2 == 0).ToList();


//////////////////////10. String balanced or not

//string balString = "{[()]}";
string balString = "{[(])}";
//string balString = "{{([])}}";

List<char> list = new List<char>();

bool balResult = false;

foreach (char ch in balString)
{
    if (ch == '(' || ch == '{' || ch == '[')
    {
        list.Add(ch); // push
    }
    else if (ch == ')' || ch == '}' || ch == ']')
    {
        if (list.Count == 0)
        {
            balResult = false;
            break;
        }
        char last = list[list.Count - 1];

        if ((ch == ')' && last == '(') ||
            (ch == '}' && last == '{') ||
            (ch == ']' && last == '['))
        {
            list.RemoveAt(list.Count - 1); // pop
        }
        else
        {
            //return false; // mismatched
            balResult = false;
            break;
        }
    }
}

if (list.Count == 0)
    balResult = true;
else
    balResult = false;
Console.WriteLine("10. String balanced or not =>" + primeResult);


//////////////////////11. Coin changer

int amountRupees = 57;
List<int> coinList = new List<int> { 20, 10, 5, 2, 1 };
List<int> resultCoint = new List<int>();


foreach (var coin in coinList)
{
    while (amountRupees >= coin)
    {
        amountRupees = amountRupees - coin;
        resultCoint.Add(coin);
    }
}

Console.WriteLine("Coins used:");
foreach (int coin in resultCoint)
{
    Console.Write(coin + " ");
}

/*
    var coinCounts = coinList
    .GroupBy(coin => coin)
    .Select(group => new { Coin = group.Key, Count = group.Count() })
    .OrderByDescending(c => c.Coin);

        foreach (var item in coinCounts)
        {
        Console.WriteLine($"Coin: {item.Coin}, Count: {item.Count}");
        }
 */

Console.WriteLine($"\nTotal coins used: {resultCoint.Count}");

