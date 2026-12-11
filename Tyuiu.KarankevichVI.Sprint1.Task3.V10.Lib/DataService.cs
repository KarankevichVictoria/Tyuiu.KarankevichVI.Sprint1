using tyuiu.cources.programming.interfaces.Sprint1;

namespace Tyuiu.KarankevichVI.Sprint1.Task3.V10.Lib
{
    public class DataService : ISprint1Task3V10
    {
        public string NumberToMoney(double number)
        {
            number = Math.Round(number, 3);
            int rub = (int)number;
            double kop = Math.Round((number - rub) * 100);

            string numStr = Convert.ToString(number).Replace(',', '.');
            return numStr + " руб. - это " + rub + " руб. " + kop + " коп.";
        }
    }
}