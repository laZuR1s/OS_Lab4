namespace OS_Lab4
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            listBoxReady = new ListBox();
            listBoxBlocked = new ListBox();
            labelRunning = new Label();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // listBoxReady
            // 
            listBoxReady.FormattingEnabled = true;
            listBoxReady.Location = new Point(12, 149);
            listBoxReady.Name = "listBoxReady";
            listBoxReady.Size = new Size(336, 289);
            listBoxReady.TabIndex = 0;
            // 
            // listBoxBlocked
            // 
            listBoxBlocked.FormattingEnabled = true;
            listBoxBlocked.Location = new Point(452, 149);
            listBoxBlocked.Name = "listBoxBlocked";
            listBoxBlocked.Size = new Size(336, 289);
            listBoxBlocked.TabIndex = 0;
            // 
            // labelRunning
            // 
            labelRunning.AutoSize = true;
            labelRunning.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelRunning.Location = new Point(276, 32);
            labelRunning.Name = "labelRunning";
            labelRunning.Size = new Size(72, 30);
            labelRunning.TabIndex = 1;
            labelRunning.Text = "NONE";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(452, 121);
            label1.Name = "label1";
            label1.Size = new Size(109, 15);
            label1.TabIndex = 2;
            label1.Text = "Заблокированные";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 121);
            label2.Name = "label2";
            label2.Size = new Size(53, 15);
            label2.TabIndex = 2;
            label2.Text = "Готовые";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(labelRunning);
            Controls.Add(listBoxBlocked);
            Controls.Add(listBoxReady);
            Name = "MainForm";
            Text = "Form";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox listBoxReady;
        private ListBox listBoxBlocked;
        private Label labelRunning;
        private Label label1;
        private Label label2;
    }
}
