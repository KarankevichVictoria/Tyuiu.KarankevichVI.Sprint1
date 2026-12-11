using Tyuiu.KarankevichVI.Sprint1.Task3.V10.Lib;

namespace Tyuiu.KarankevichVI.Sprint1.Task3.V10.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            double x = 23.6;
            string wait = "23,6 руб. — это 23 руб. 60 коп.";
            var res = ds.NumberToMoney(x);
            Assert.AreEqual(wait, res);
        }
    }
}