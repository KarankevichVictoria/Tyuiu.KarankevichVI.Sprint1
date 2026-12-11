using Tyuiu.KarankevichVI.Sprint1.Task6.V4.Lib;

namespace Tyuiu.KarankevichVI.Sprint1.Task6.V4.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidString()
        {
            string strTest = "длинный осенний день";
            DataService ds = new DataService();
            string res = ds.CheckDoubleN(strTest);
            string wait = "длинный осенний";
            Assert.AreEqual(wait, res);
        }
    }
}