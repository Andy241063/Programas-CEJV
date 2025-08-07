using System; 
Console.WriteLine("");
Console.WriteLine("");

Console.WriteLine("hello world");

  // Ordenar em ordem crescente

  List<int> ascArray = [];

  // enquanto meu numbers ainda tiver elemento

  Console.WriteLine("Ascending order:");

  while (numbers.Count > 0)
  {
      // defina indice do menor elemento guardado como indice 0
      int smalNumIdx = 0;

      // para cada elemento do array
      for (int i = 1; i < numbers.Count; i++)
      {
          // se elemento atual for menor do que o menor elemento guardado
          if (numbers[i] < numbers[smalNumIdx])
          {
          //substitui o indice do menor elemento guardado como o index do                       elemento atual
            smalNumIdx = i;
          }
      }
   // adicionar no array de output 
      ascArray.Add(numbers[smalNumIdx]);
      // remover do array de numbers
      numbers.RemoveAt(smalNumIdx);
  }

  foreach (int num in ascArray)
  {
      Console.WriteLine(num);
  }

  // Ordenar em ordem decrescente
  List<int> randomNum = [1, 101, 3, 10, 23, 237, 210, 59, 83, 81, 111, 312, 116, 191, 15];

  List<int> descOrder = [];

  while (randomNum.Count > 0)
  {
    int bigger = 0;
    for (int idxElement = 1; idxElement < randomNum.Count; idxElement++) 
    {
      if (randomNum[idxElement] > randomNum[bigger])
      {
        bigger = idxElement;
      }
    }
    descOrder.Add(randomNum[bigger]);
    randomNum.RemoveAt(bigger);
  }

  Console.WriteLine("Descending order:");	

  foreach (int element in descOrder)
  {
    Console.WriteLine(element);
  }



