using tyuiu.cources.programming.interfaces.Sprint1;

namespace Tyuiu.KarankevichVI.Sprint1.Task6.V4.Lib
{
    public class DataService : ISprint1Task6V4
    {
        public string CheckDoubleN(string value)
        {
            string[] words = value.Split(' ', ',', '.', '!', '?');
            string res = "";

            foreach (string word in words)
            {
                if (word.Contains("нн"))
                {
                    if (res != "")
                    {
                        res = res + " ";
                    }
                    res = res + word;
                }
            }

            return res;
        }
    }
}