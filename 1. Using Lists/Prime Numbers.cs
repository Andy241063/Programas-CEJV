using System;
using System.Collections.Generic;

Console.WriteLine("");
Console.WriteLine("");

// Which numbers are prime?

// Input list
List<int> originalList = new List<int>() { 400, 101, 35, 77, 121, 3, 23, 237, 59, 83, 81, 111, 116, 191, 15, 1, 2 };

// Output list
List<int> primeNumbers = new List<int>();

// For each element of the list
for (int i = 0; i < originalList.Count; i++)
{
  bool isPrime = true;
  // Verify it is not divisible by any number between 2 and itself
  for (int j = 2; j < originalList[i]; j++)
  {
    if (originalList[i] % j == 0)
    {
      isPrime = false;
      break;
    }
  }

  // Verify if the number is 1
  if (originalList[i] == 1)
  {
    isPrime = false;
  }


  // if it is prime, add to the output list
  if (isPrime)
  {
    primeNumbers.Add(originalList[i]);
  }
}

foreach (int num in primeNumbers)
{
  Console.WriteLine(num);
}
