
namespace autorun
{
    public class TestResult
    {
        public int Id { get; set; }
        public bool Pass { get; set; }
        public string Actual { get; set; }
        public string Error { get; set; }


        public TestResult(int id, bool pass, string actual, string error)
        {
            Id = id;
            Pass = pass;
            Actual = actual;
            Error = error;
        }
    }
}