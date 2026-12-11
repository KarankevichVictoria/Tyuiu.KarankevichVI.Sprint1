using Tyuiu.KarankevichVI.Sprint1.Task2.V29.Lib;

DataService ds = new DataService();

Console.Title = "Спринт #1 | Выполнил: Каранкевич В. И. | ИСПб-26-1";
Console.WriteLine("***************");
Console.WriteLine("* Спринт #1                                                               *");
Console.WriteLine("* Тема: Арифметические операторы в C#                                     *");
Console.WriteLine("* Задание #2                                                              *");
Console.WriteLine("* Вариант #29                                                             *");
Console.WriteLine("* Выполнил: Каранкевич В. И. | ИСПб-26-1                                  *");
Console.WriteLine("***************");
Console.WriteLine("* УСЛОВИЕ:                                                                *");
Console.WriteLine("* Написать программу, которая запрашивает у пользователя исходные данные, *");
Console.WriteLine("* выполняет указанные расчёты и печатает результат на экране.             *");
Console.WriteLine("* Задано количество секунд. Перевести время в полные минуты.              *");
Console.WriteLine("*                                                                         *");
Console.WriteLine("***************");
Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
Console.WriteLine("***************");

int x;

Console.WriteLine("Введите количество секунд:");
x = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("***************");
Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
Console.WriteLine("***************");

Console.WriteLine("Количество полных минут = " + ds.ConvertSecondsToHours(x));

Console.ReadLine();