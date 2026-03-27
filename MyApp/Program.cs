///Task-1;
/// 
// var numbers = new List<int>(){1,2,3,2,5,2};
// int lastIndex = numbers.Count -1;
// System.Console.WriteLine(lastIndex);

///Task-2;
///
// var numbersA = new List<int>(){1,2,3,4,5};
// var numbersB = new List<int>(){2,3,5};
// bool result = numbersB.All(x => numbersA.Contains(x));
// System.Console.WriteLine(result);

/// Task-3;
/// 
// var letters = new List<string>() { "A", "B", "C", "D" };
// letters.Reverse();
// foreach (var item in letters)
// {
//     System.Console.Write(item + " ");
// }

/// Task-4;
/// 
// var clearList = new List<int>() { 1, 2, 3 };
// bool isClear = clearList.Count == 0;
// System.Console.WriteLine(isClear);
// clearList.Clear();
// bool isNotClear = clearList.Count == 0;
// System.Console.WriteLine(isNotClear);

// /Task-5;

// var values = new List<int>() { 10, 20, 30, 40, 50 };
// var values1 = values.GetRange(1,3);
// foreach (var item in values1)
// {
//     System.Console.Write(item+" ");
// }

///Task-6;
///
// var mixedNumbers = new List<int>() { 5, 1, 4, 2, 3 };
// mixedNumbers.Sort();
// System.Console.WriteLine();
// foreach (var item in mixedNumbers)
// {
//     System.Console.Write(item+" ");
// }
// System.Console.WriteLine();
// System.Console.Write("По убыванию:  ");
// var reverse = mixedNumbers.OrderByDescending(x => x).ToList();
// foreach (var item in reverse)
// {
//     System.Console.Write(item+" ");
// }

///Task-7;
/// 
// var clearList = new List<int>() { 1, 2, 3 };
// var before = clearList.Count;
// System.Console.WriteLine("Before Clear: "+before);

// clearList.Clear();
// var after = clearList.Count;
// System.Console.WriteLine("After clear: "+after);

///Task-8;
/// 
// var minMaxList = new List<int>() { 12, 3, 45, 7, 19 };
// var max = minMaxList.Max();
// var min = minMaxList.Min();
// System.Console.WriteLine("Мin: "+min);
// System.Console.WriteLine("Мax: "+max);

// Task-9;
// var conditionList = new List<int>() { 1, 2, 3, 4, 5, 6 };
// conditionList.RemoveAll(x => x % 2 ==0);
// foreach (var item in conditionList)
// {
//     System.Console.Write(item+" ");
// }


