// Console.Write("Сколько студентов в группе?");
// int studentsCount = int.Parse(Console.ReadLine());
// int[] grades = new int[studentsCount];
// int sum = 0;

// for (int i = 0; i < grades.Length; i++)
// {
//     Console.Write($"Оценка студента {i + 1}:");
//     grades[i] = int.Parse(Console.ReadLine());
// }

// foreach(int grade in grades)
// {
//     Console.WriteLine(grade);
//     sum += grade;

// }
// Console.WriteLine($"Средняя оценка группы: {(double)sum / studentsCount}");



// int[] points = { 4, 7, 2, 11, 5 };

// for (int i = 0; i < points.Length; i++)
// {
//     if (points[i] < 10)
//     {
//         points[i] = points[i] + 1;
//     }
// }

// foreach (int point in points)
// {
//     Console.WriteLine(point);
// }


// int[] grades = { 4, 5, 3, 5, 4, 2 };

// for (int i = 0; i < grades.Length - 1; i++)
// {
//     for (int j = 0; j < grades.Length - 1 - i; j++)
//     {
//         if (grades[j] < grades[j + 1])
//         {
//             int temp = grades[j];
//             grades[j] = grades[j + 1];
//             grades[j + 1] = temp;
//         }
//     }
// }

// foreach(int grade in grades)
// {
//     Console.WriteLine(grade);
// }



// int[] GenerateScheduleSlots(int lessonsCount) {
//     int[] slots = new int[lessonsCount];

//     for (int i = 0; i < lessonsCount; i++) {
//         slots[i] = i + 1;
//     }

//     return slots;
// }

// int[] GenerateEvenSlots(int lessonsCount) {
//     int[] slots = new int[lessonsCount];

//     for (int i = 0; i < lessonsCount; i++) {
//         slots[i] = (i + 1) * 2;
//     }

//     return slots;
// }

// // int[] slots = GenerateScheduleSlots(6);

// // foreach (int slot in slots) {
// //     Console.WriteLine(slot);
// // }

// int[] evenSlots = GenerateEvenSlots(6);

// foreach (int slot in evenSlots) {
//     Console.WriteLine(slot);
// }


// Задача  B

// int[] sortList = {5, 6, 1, 8, 3, 9, 1, 5, 7, 9 };

// for (int i = 0; i < sortList.Length - 1; i++)
// {
//     for (int j = 0; j < sortList.Length - 1 - i; j++)
//     {
//         if (sortList[j] < sortList[j + 1])
//         {
//             int temp = sortList[j];
//             sortList[j] = sortList[j + 1];
//             sortList[j + 1] = temp;
//         }
//     }
// }

// foreach (int list in sortList)
// {
//     Console.WriteLine(list);
// }


// Задача  Г
// int[] GenerateEvenNumbers(int n)
// {
//     int count = n / 2;
//     int[] result = new int[count];

//     for (int i = 0; i < count; i++)
//     {
//         result[i] = (i + 1) * 2;
//     }

//     return result;
// }

// int[] evens = GenerateEvenNumbers(9);
// foreach(int num in evens)
// {
//     Console.WriteLine(num);
// }

// Вариант 1

// using System.Runtime.Serialization.Formatters;

// Console.Write("Сколько чисел? ");
// int count = int.Parse(Console.ReadLine());
// int[] numbers = new int[count];
// int sum = 0;

// for (int i = 0; i < numbers.Length; i++)
// {
//     Console.Write($"Число {i + 1}: ");
//     numbers[i] = int.Parse(Console.ReadLine());
//     sum += numbers[i];
// }

// Console.WriteLine($"Сумма чисел: {sum}");
// Console.WriteLine();

// Вариант 8

double[] temp = { 22.1, -19, 18.5, -1, 0, 30.4 };

for (int i = 0; i < temp.Length; i++)
{
    if (temp[i] < 0)
    {
        temp[i] = 0;
    }
}

foreach (double temps in temp)
{
    Console.WriteLine(temps);
}