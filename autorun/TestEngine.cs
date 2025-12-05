
namespace autorun
{
    public class TestEngine
    {
        public TestResult Run(TestItem item)
        {
            try
            {
                // 模擬測試邏輯：把輸入轉大寫
                string output = item.Input.ToUpper();
                bool pass = output == item.Expected;


                return new TestResult(item.Id, pass, output, "");
            }
            catch (System.Exception ex)
            {
                return new TestResult(item.Id, false, "", ex.Message);
            }
        }
    }
}