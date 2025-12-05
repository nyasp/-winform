using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClosedXML.Excel;


namespace autorun
{
    public partial class Form1 : Form
    {

        private List<TestItem> loadedItems = new List<TestItem>();
        private List<TestResult> results = new List<TestResult>();
        private CancellationTokenSource cts;
        private TestEngine engine = new TestEngine();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "CSV Files (*.csv)|*.csv";


            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                loadedItems = File.ReadAllLines(openFileDialog.FileName)
                .Skip(1)
                .Select((line, index) =>
                {
                    var parts = line.Split(',');
                    return new TestItem
                    {
                        Id = index + 1,
                        Input = parts[0],
                        Expected = parts[1]
                    };
                }).ToList();


                dgvInput.DataSource = loadedItems;
                lblFile.Text = "已載入：" + Path.GetFileName(openFileDialog.FileName);
            }
        }

        private async void btnStart_Click(object sender, EventArgs e)
        {
            if (loadedItems.Count == 0)
            {
                MessageBox.Show("尚未載入測試資料");
                return;
            }


            cts = new CancellationTokenSource();
            results.Clear();
            dgvResult.Rows.Clear();
            progressBar1.Value = 0;
            progressBar1.Maximum = loadedItems.Count;


            foreach (var item in loadedItems)
            {
                if (cts.IsCancellationRequested) break;


                var result = await Task.Run(() => engine.Run(item));
                results.Add(result);
                AddResultRow(result);
                Log(result);


                progressBar1.Value++;
            }
        }


        private void btnStop_Click(object sender, EventArgs e)
        {
            cts?.Cancel();
        }


        private void AddResultRow(TestResult r)
        {
            dgvResult.Rows.Add(r.Id, r.Pass ? "PASS" : "FAIL", r.Actual, r.Error);
        }


        private void Log(TestResult r)
        {
            File.AppendAllText("log.txt", $"{DateTime.Now} | ID:{r.Id} | PASS:{r.Pass} | Actual:{r.Actual} | Error:{r.Error}\n");
            txtLog.AppendText($"[{DateTime.Now}] 測試 {r.Id}: {(r.Pass ? "PASS" : "FAIL")}\r\n");
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            var workbook = new XLWorkbook();
            var sheet = workbook.Worksheets.Add("Result");


            sheet.Cell("A1").Value = "ID";
            sheet.Cell("B1").Value = "Pass";
            sheet.Cell("C1").Value = "Actual";
            sheet.Cell("D1").Value = "Error";


            int row = 2;
            foreach (var r in results)
            {
                sheet.Cell(row, 1).Value = r.Id;
                sheet.Cell(row, 2).Value = r.Pass;
                sheet.Cell(row, 3).Value = r.Actual;
                sheet.Cell(row, 4).Value = r.Error;
                row++;
            }


            workbook.SaveAs("test_result.xlsx");
            MessageBox.Show("匯出完成：test_result.xlsx");
        }
    }
}
