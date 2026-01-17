/*
 * List<string> names = new List<string> { "Charlie", "Alice", "Bob" };
var orderedNames = names.OrderBy(n => n).ToList();
foreach(var name in orderedNames)
{
    Console.WriteLine(name);
}
*/


/*int[] nums = [1, 2 , 3, 4, 5, 6, 7, 8, 9, 10];
var over5 = nums.Where(x => x>= 5);
foreach (var x in over5)
{
    Console.WriteLine(x);
} ;*/

/*int[] numbers = { 1, 2, 3, 4, 5 };
string[] strings = numbers.Select(n => n.ToString()).ToArray();

List<string> words = new List<string>
{
    "banana",
    "apple",
    "cherry",
    "date"
};
List<string> sortwords = words.OrderBy(word => word).ToList();
*/

/*
 * int[] numbers = {10, 20, 30, 40};

int firstNumber = numbers.First();*/

/*
 * List<int> numbers = new List<int>{1, 3, 4, 6, 7, 9, 10, 12};

List<int> divisibleByThree = numbers
    .Where(n => n % 3 == 0)
    .ToList();

foreach (var n in divisibleByThree)
{
    Console.WriteLine(n);
}
*/

/*
 * int[] first = {1, 2, 3 };
int[] second = {4, 5, 6 };

int[] combined = first
    .Concat(second)
    .ToArray();
*/

/*
int[] numbers = {5, 10, 15, 20, 3 };
int count = numbers.Count(n=> n > 10);
*/

/*
 * int[] numbers = {1, 2, 2, 3, 3, 3, 4};

int[] uniqueNumbers = numbers
    .Distinct()
    .ToArray();
*/


/*List<int> numbers = new List<int> {3, 1, 5, 2, 4};

List<int> sortedDesc = numbers
    .OrderByDescending(n => n)
    .ToList();*/

/*List<string> words = new List<string>{"apple", "banana", "cherry"};

List<int> lengths = words
    .Select(word => word.Length)
    .ToList();*/