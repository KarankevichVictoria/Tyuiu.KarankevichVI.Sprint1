using Tyuiu.KarankevichVI.Sprint1.Task5.V3.Lib;

namespace Tyuiu.KarankevichVI.Sprint1.Task5.V3.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            int k = 130985;
            int wait = 9;
            int res = ds.Calculate(k);
            Assert.AreEqual(wait, res);
        }
    }
}