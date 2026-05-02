namespace OSSimulator
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnl_Step1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.lbl_TotalMem = new System.Windows.Forms.Label();
            this.txt_Memory = new System.Windows.Forms.TextBox();
            this.lbl_NumPro = new System.Windows.Forms.Label();
            this.txt_ProcessCount = new System.Windows.Forms.TextBox();
            this.btn_Generate = new System.Windows.Forms.Button();
            this.btn_Simulate = new System.Windows.Forms.Button();
            this.pnl_Step2 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.dgv_Input = new System.Windows.Forms.DataGridView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.lbl_Status = new System.Windows.Forms.Label();
            this.lbl_MemoryStatus = new System.Windows.Forms.Label();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.pnl_Step4 = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.pnl_Step5 = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.dgv_Resu = new System.Windows.Forms.DataGridView();
            this.lbl_AvgTAT = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.pnl_Step1.SuspendLayout();
            this.pnl_Step2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Input)).BeginInit();
            this.panel1.SuspendLayout();
            this.pnl_Step4.SuspendLayout();
            this.panel2.SuspendLayout();
            this.pnl_Step5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Resu)).BeginInit();
            this.SuspendLayout();
            // 
            // pnl_Step1
            // 
            this.pnl_Step1.BackColor = System.Drawing.Color.White;
            this.pnl_Step1.Controls.Add(this.btn_Simulate);
            this.pnl_Step1.Controls.Add(this.btn_Generate);
            this.pnl_Step1.Controls.Add(this.txt_ProcessCount);
            this.pnl_Step1.Controls.Add(this.lbl_NumPro);
            this.pnl_Step1.Controls.Add(this.txt_Memory);
            this.pnl_Step1.Controls.Add(this.lbl_TotalMem);
            this.pnl_Step1.Location = new System.Drawing.Point(10, 10);
            this.pnl_Step1.Name = "pnl_Step1";
            this.pnl_Step1.Size = new System.Drawing.Size(1030, 80);
            this.pnl_Step1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(15, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(300, 25);
            this.label1.TabIndex = 1;
            this.label1.Text = "\"Step 1: Initialize Memory\"";
            // 
            // lbl_TotalMem
            // 
            this.lbl_TotalMem.AutoSize = true;
            this.lbl_TotalMem.Location = new System.Drawing.Point(20, 40);
            this.lbl_TotalMem.Name = "lbl_TotalMem";
            this.lbl_TotalMem.Size = new System.Drawing.Size(89, 17);
            this.lbl_TotalMem.TabIndex = 0;
            this.lbl_TotalMem.Text = "Total Memory";
            // 
            // txt_Memory
            // 
            this.txt_Memory.Location = new System.Drawing.Point(120, 37);
            this.txt_Memory.Name = "txt_Memory";
            this.txt_Memory.Size = new System.Drawing.Size(120, 25);
            this.txt_Memory.TabIndex = 1;
            // 
            // lbl_NumPro
            // 
            this.lbl_NumPro.AutoSize = true;
            this.lbl_NumPro.Location = new System.Drawing.Point(280, 40);
            this.lbl_NumPro.Name = "lbl_NumPro";
            this.lbl_NumPro.Size = new System.Drawing.Size(134, 17);
            this.lbl_NumPro.TabIndex = 2;
            this.lbl_NumPro.Text = "Number of Processes";
            // 
            // txt_ProcessCount
            // 
            this.txt_ProcessCount.Location = new System.Drawing.Point(440, 37);
            this.txt_ProcessCount.Name = "txt_ProcessCount";
            this.txt_ProcessCount.Size = new System.Drawing.Size(120, 25);
            this.txt_ProcessCount.TabIndex = 3;
            // 
            // btn_Generate
            // 
            this.btn_Generate.Location = new System.Drawing.Point(600, 35);
            this.btn_Generate.Name = "btn_Generate";
            this.btn_Generate.Size = new System.Drawing.Size(120, 35);
            this.btn_Generate.TabIndex = 4;
            this.btn_Generate.Text = "Generate";
            this.btn_Generate.UseVisualStyleBackColor = true;
            // 
            // btn_Simulate
            // 
            this.btn_Simulate.Location = new System.Drawing.Point(740, 35);
            this.btn_Simulate.Name = "btn_Simulate";
            this.btn_Simulate.Size = new System.Drawing.Size(140, 35);
            this.btn_Simulate.TabIndex = 5;
            this.btn_Simulate.Text = "Start Simulation";
            this.btn_Simulate.UseVisualStyleBackColor = true;
            // 
            // pnl_Step2
            // 
            this.pnl_Step2.BackColor = System.Drawing.Color.White;
            this.pnl_Step2.Controls.Add(this.dgv_Input);
            this.pnl_Step2.Controls.Add(this.label2);
            this.pnl_Step2.Location = new System.Drawing.Point(10, 100);
            this.pnl_Step2.Name = "pnl_Step2";
            this.pnl_Step2.Size = new System.Drawing.Size(510, 250);
            this.pnl_Step2.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(10, 10);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(300, 25);
            this.label2.TabIndex = 0;
            this.label2.Text = "\"Step 2: Input Process Data\"";
            // 
            // dgv_Input
            // 
            this.dgv_Input.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Input.Location = new System.Drawing.Point(10, 40);
            this.dgv_Input.Name = "dgv_Input";
            this.dgv_Input.Size = new System.Drawing.Size(490, 200);
            this.dgv_Input.TabIndex = 1;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.lbl_MemoryStatus);
            this.panel1.Controls.Add(this.lbl_Status);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Location = new System.Drawing.Point(530, 100);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(510, 250);
            this.panel1.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(10, 10);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(168, 17);
            this.label3.TabIndex = 0;
            this.label3.Text = "\"Step 3: Execution Status\"";
            // 
            // lbl_Status
            // 
            this.lbl_Status.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Status.ForeColor = System.Drawing.Color.DarkBlue;
            this.lbl_Status.Location = new System.Drawing.Point(20, 50);
            this.lbl_Status.Name = "lbl_Status";
            this.lbl_Status.Size = new System.Drawing.Size(460, 40);
            this.lbl_Status.TabIndex = 1;
            this.lbl_Status.Text = "Waiting to start...";
            // 
            // lbl_MemoryStatus
            // 
            this.lbl_MemoryStatus.Location = new System.Drawing.Point(20, 100);
            this.lbl_MemoryStatus.Name = "lbl_MemoryStatus";
            this.lbl_MemoryStatus.Size = new System.Drawing.Size(300, 30);
            this.lbl_MemoryStatus.TabIndex = 2;
            this.lbl_MemoryStatus.Text = "Available Memory: 0";
            // 
            // listBox1
            // 
            this.listBox1.FormattingEnabled = true;
            this.listBox1.ItemHeight = 17;
            this.listBox1.Items.AddRange(new object[] {
            "P1 allocated",
            "P2 waiting (not enough memory)",
            "P3 executed"});
            this.listBox1.Location = new System.Drawing.Point(20, 140);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(460, 89);
            this.listBox1.TabIndex = 4;
            // 
            // pnl_Step4
            // 
            this.pnl_Step4.BackColor = System.Drawing.Color.White;
            this.pnl_Step4.Controls.Add(this.panel2);
            this.pnl_Step4.Controls.Add(this.label4);
            this.pnl_Step4.Location = new System.Drawing.Point(10, 360);
            this.pnl_Step4.Name = "pnl_Step4";
            this.pnl_Step4.Size = new System.Drawing.Size(1030, 160);
            this.pnl_Step4.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(10, 10);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(269, 17);
            this.label4.TabIndex = 2;
            this.label4.Text = "\"Step 4: Gantt Chart (Execution Timeline)\"";
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.dgv_Resu);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Location = new System.Drawing.Point(10, 40);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1000, 100);
            this.panel2.TabIndex = 3;
            // 
            // pnl_Step5
            // 
            this.pnl_Step5.BackColor = System.Drawing.Color.White;
            this.pnl_Step5.Controls.Add(this.label6);
            this.pnl_Step5.Controls.Add(this.lbl_AvgTAT);
            this.pnl_Step5.Location = new System.Drawing.Point(10, 530);
            this.pnl_Step5.Name = "pnl_Step5";
            this.pnl_Step5.Size = new System.Drawing.Size(1030, 140);
            this.pnl_Step5.TabIndex = 6;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(10, 10);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(144, 17);
            this.label5.TabIndex = 0;
            this.label5.Text = "\"Step 5: Final Results\"\n";
            // 
            // dgv_Resu
            // 
            this.dgv_Resu.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Resu.Location = new System.Drawing.Point(10, 40);
            this.dgv_Resu.Name = "dgv_Resu";
            this.dgv_Resu.Size = new System.Drawing.Size(1010, 90);
            this.dgv_Resu.TabIndex = 1;
            // 
            // lbl_AvgTAT
            // 
            this.lbl_AvgTAT.AutoSize = true;
            this.lbl_AvgTAT.Location = new System.Drawing.Point(20, 680);
            this.lbl_AvgTAT.Name = "lbl_AvgTAT";
            this.lbl_AvgTAT.Size = new System.Drawing.Size(43, 17);
            this.lbl_AvgTAT.TabIndex = 0;
            this.lbl_AvgTAT.Text = "label6";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(324, 32);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(43, 17);
            this.label6.TabIndex = 1;
            this.label6.Text = "label6";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1133, 661);
            this.Controls.Add(this.pnl_Step5);
            this.Controls.Add(this.pnl_Step4);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pnl_Step2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pnl_Step1);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.pnl_Step1.ResumeLayout(false);
            this.pnl_Step1.PerformLayout();
            this.pnl_Step2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Input)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.pnl_Step4.ResumeLayout(false);
            this.pnl_Step4.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.pnl_Step5.ResumeLayout(false);
            this.pnl_Step5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Resu)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_Step1;
        private System.Windows.Forms.TextBox txt_ProcessCount;
        private System.Windows.Forms.Label lbl_NumPro;
        private System.Windows.Forms.TextBox txt_Memory;
        private System.Windows.Forms.Label lbl_TotalMem;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_Simulate;
        private System.Windows.Forms.Button btn_Generate;
        private System.Windows.Forms.Panel pnl_Step2;
        private System.Windows.Forms.DataGridView dgv_Input;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lbl_MemoryStatus;
        private System.Windows.Forms.Label lbl_Status;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.Panel pnl_Step4;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridView dgv_Resu;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel pnl_Step5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lbl_AvgTAT;
    }
}

