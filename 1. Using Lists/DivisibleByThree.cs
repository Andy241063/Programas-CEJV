using System;
using System.Collections.Generic;

Console.WriteLine("");
Console.WriteLine("");

// which numbers are divisible by 3

List<int> list = new List<int>() { 400, 101, 3, 23, 237, 210, 59, 83, 81, 111, 312, 116, 191, 15 };

List<int> divisibleByThree = new List<int>();

for (int i = 0; i < list.Count; i++)  
{
  if (list[i] % 3 == 0)
  {
    divisibleByThree.Add(list[i]);
  } 
} 
Console.WriteLine("Numbers divisible by 3:");

foreach (int num in divisibleByThree)
{
  Console.WriteLine(num); 
}