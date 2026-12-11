using Tyuiu.KarankevichVI.Sprint1.Task3.V10.Lib;

DataService ds = new DataService();

Console.Title = "Спринт #1 | Выполнил: Каранкевич В. И. | ИСПб-26-1";
Console.WriteLine("***************");
Console.WriteLine("* Спринт #1                                                               *");
Console.WriteLine("* Тема: Операторы составного присваивания                                 *");
Console.WriteLine("* Задание #3                                                              *");
Console.WriteLine("* Вариант #10                                                             *");
Console.WriteLine("* Выполнил: Каранкевич В. И. | ИСПб-26-1                                  *");
Console.WriteLine("***************");
Console.WriteLine("* УСЛОВИЕ:                                                                *");
Console.WriteLine("* Написать программу, которая преобразует введенное с клавиатуры дробное  *");
Console.WriteLine("* число в денежный формат. Ответ округлите до 3 знаков после запятой.     *");
Console.WriteLine("*                                                                         *");
Console.WriteLine("***************");
Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
Console.WriteLine("***************");

double x;

Console.WriteLine("Введите дробное число:");
x = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("***************");
Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
Console.WriteLine("***************");

Console.WriteLine(ds.NumberToMoney(x));

Console.ReadKey();