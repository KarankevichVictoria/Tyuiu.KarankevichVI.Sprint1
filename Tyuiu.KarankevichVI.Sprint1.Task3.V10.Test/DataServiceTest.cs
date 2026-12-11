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
            double x = 30.5;
            string wait = "30.5 руб. - это 30 руб. 50 коп.";
            var res = ds.NumberToMoney(x);
            Assert.AreEqual(wait, res);
        }
    }
}