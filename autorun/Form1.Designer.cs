using System;
using System.Windows.Forms;

namespace autorun
{
    partial class Form1
    {
        /// <summary>
        /// 設計工具所需的變數。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清除任何使用中的資源。
        /// </summary>
        /// <param name="disposing">如果應該處置受控資源則為 true，否則為 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 設計工具產生的程式碼

        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.DataGridView dgvInput;
        private System.Windows.Forms.DataGridView dgvResult;
        private System.Windows.Forms.TextBox txtLog;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Label lblFile;

        /// <summary>
        /// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器修改
        /// 這個方法的內容。
        /// </summary>
        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(499, 403);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

            this.btnLoad = new System.Windows.Forms.Button();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.dgvInput = new System.Windows.Forms.DataGridView();
            this.dgvResult = new System.Windows.Forms.DataGridView();
            this.txtLog = new System.Windows.Forms.TextBox();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.lblFile = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)(this.dgvInput)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResult)).BeginInit();


            this.SuspendLayout();


            // btnLoad
            this.btnLoad.Text = "載入測試資料";
            this.btnLoad.Location = new System.Drawing.Point(20, 20);
            this.btnLoad.Size = new System.Drawing.Size(120, 30);
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);


            // btnStart
            this.btnStart.Text = "開始測試";
            this.btnStart.Location = new System.Drawing.Point(160, 20);
            this.btnStart.Size = new System.Drawing.Size(100, 30);
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);


            // btnStop

            this.btnStop.Text = "停止測試";
            this.btnStop.Location = new System.Drawing.Point(280, 20);
            this.btnStop.Size = new System.Drawing.Size(100, 30);
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);


            // btnExport
            this.btnExport.Text = "匯出結果";
            this.btnExport.Location = new System.Drawing.Point(400, 20);
            this.btnExport.Size = new System.Drawing.Size(100, 30);
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);


            // dgvInput
            this.dgvInput.Location = new System.Drawing.Point(20, 70);
            this.dgvInput.Size = new System.Drawing.Size(480, 150);


            // dgvResult
            this.dgvResult.Location = new System.Drawing.Point(20, 240);
            this.dgvResult.Size = new System.Drawing.Size(480, 150);
            this.dgvResult.Columns.Add("ID", "ID");
            this.dgvResult.Columns.Add("Pass", "Pass");
            this.dgvResult.Columns.Add("Actual", "Actual");
            this.dgvResult.Columns.Add("Error", "Error");


            // txtLog
            this.txtLog.Location = new System.Drawing.Point(520, 70);
            this.txtLog.Size = new System.Drawing.Size(260, 320);
            this.txtLog.Multiline = true;
            this.txtLog.ScrollBars = ScrollBars.Vertical;


            // progressBar1
            this.progressBar1.Location = new System.Drawing.Point(20, 410);
            this.progressBar1.Size = new System.Drawing.Size(760, 25);


            // lblFile
            this.lblFile.Location = new System.Drawing.Point(520, 20);
            this.lblFile.Size = new System.Drawing.Size(260, 30);
            this.lblFile.Text = "尚未載入資料";


            // MainForm
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.btnStop);
            this.Controls.Add(this.btnExport);
            this.Controls.Add(this.dgvInput);
            this.Controls.Add(this.dgvResult);
            this.Controls.Add(this.txtLog);
            this.Controls.Add(this.progressBar1);
            this.Controls.Add(this.lblFile);


            this.Text = "自動化測試工具";


            ((System.ComponentModel.ISupportInitialize)(this.dgvInput)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResult)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        
        #endregion
    }
}

