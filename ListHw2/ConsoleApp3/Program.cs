using System.ComponentModel.Design;

string text = "10 20 30 20 40";
List<int> nums = text.Split(" ").Select(int.Parse).ToList();
Console.WriteLine(string.Join("; ", nums));
nums.Add(60);
Console.WriteLine(string.Join("; ", nums));
nums.Insert(0, 60);
Console.WriteLine(string.Join("; ", nums));
if (nums.Contains(20))
    nums.Remove(20);
else 
    Console.WriteLine("The number you're trying to remove doesnt exist");
Console.WriteLine(string.Join("; ", nums));
Console.WriteLine("Enter index to remove:");
int index = int.Parse(Console.ReadLine());
if (index <= nums.Count)
     nums.RemoveAt(index);
else Console.WriteLine("Invalid index");
Console.WriteLine($"end count of elements {nums.Count()}");
for(int i = 0; i<nums.Count; i++)
    Console.WriteLine($"{i}. {nums[i]}");
