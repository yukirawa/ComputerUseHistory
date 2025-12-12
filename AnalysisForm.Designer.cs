namespace ComputerUseHistory
{
    partial class AnalysisForm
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
            gridStats = new DataGridView();
            btnLoad = new Button();
            lblTotal = new Label();
            ((System.ComponentModel.ISupportInitialize)gridStats).BeginInit();
            SuspendLayout();
            // 
            // gridStats
            // 
            gridStats.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridStats.Location = new Point(12, 12);
            gridStats.Name = "gridStats";
            gridStats.Size = new Size(240, 397);
            gridStats.TabIndex = 0;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(12, 415);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(126, 23);
            btnLoad.TabIndex = 1;
            btnLoad.Text = "データ読み込み";
            btnLoad.UseVisualStyleBackColor = true;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(154, 415);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(67, 15);
            lblTotal.TabIndex = 2;
            lblTotal.Text = "利用時間：";
            // 
            // AnalysisForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(276, 450);
            Controls.Add(lblTotal);
            Controls.Add(btnLoad);
            Controls.Add(gridStats);
            Name = "AnalysisForm";
            Text = "AnalysisForm";
            ((System.ComponentModel.ISupportInitialize)gridStats).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView gridStats;
        private Button btnLoad;
        private Label lblTotal;
    }
}