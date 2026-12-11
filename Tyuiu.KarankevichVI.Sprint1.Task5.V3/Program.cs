using Tyuiu.KarankevichVI.Sprint1.Task5.V3.Lib;

DataService ds = new DataService();

Console.Title = "Спринт #1 | Выполнил: Каранкевич В. И. | ИСПб-26-1";
Console.WriteLine("***************************************************************************");
Console.WriteLine("* Спринт #1                                                               *");
Console.WriteLine("* Тема: Преобразование типов и класс Convert                              *");
Console.WriteLine("* Задание #5                                                              *");
Console.WriteLine("* Вариант #3                                                              *");
Console.WriteLine("* Выполнил: Каранкевич В. И. | ИСПб-26-1                                  *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* УСЛОВИЕ:                                                                *");
Console.WriteLine("* Присвоить целой переменной h третью от конца цифру в записи             *");
Console.WriteLine("* положительного целого числа k (например, если k=130985, то h=9).       *");
Console.WriteLine("*                                                                         *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
Console.WriteLine("***************************************************************************");

Console.WriteLine("Введите положительное целое число K:");
int k = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("***************************************************************************");
Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
Console.WriteLine("***************************************************************************");

int h = Convert.ToInt32(ds.Calculate(k));
Console.WriteLine("Третья цифра от конца (h) = " + h);

Console.ReadKey();