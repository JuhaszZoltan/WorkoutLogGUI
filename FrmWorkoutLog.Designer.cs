namespace WorkoutLogGUI
{
    partial class FrmWorkoutLog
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
            lblActivityCaption = new Label();
            txtActivity = new TextBox();
            lblMinutesCaption = new Label();
            nudMinutes = new NumericUpDown();
            btnAdd = new Button();
            lstWorkouts = new ListBox();
            lblCount = new Label();
            lblTotal = new Label();
            lblGoalCaption = new Label();
            txtGoal = new TextBox();
            btnCheck = new Button();
            lblResult = new Label();
            btnExit = new Button();
            ((System.ComponentModel.ISupportInitialize)nudMinutes).BeginInit();
            SuspendLayout();
            // 
            // lblActivityCaption
            // 
            lblActivityCaption.AutoSize = true;
            lblActivityCaption.Location = new Point(12, 15);
            lblActivityCaption.Name = "lblActivityCaption";
            lblActivityCaption.TabIndex = 0;
            lblActivityCaption.Text = "Mozgásforma:";
            // 
            // txtActivity
            // 
            txtActivity.Location = new Point(130, 12);
            txtActivity.Name = "txtActivity";
            txtActivity.PlaceholderText = "pl. futás";
            txtActivity.Size = new Size(190, 23);
            txtActivity.TabIndex = 1;
            // 
            // lblMinutesCaption
            // 
            lblMinutesCaption.AutoSize = true;
            lblMinutesCaption.Location = new Point(12, 50);
            lblMinutesCaption.Name = "lblMinutesCaption";
            lblMinutesCaption.TabIndex = 2;
            lblMinutesCaption.Text = "Időtartam (perc):";
            // 
            // nudMinutes
            // 
            nudMinutes.Increment = new decimal(new int[] { 5, 0, 0, 0 });
            nudMinutes.Location = new Point(130, 47);
            nudMinutes.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
            nudMinutes.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            nudMinutes.Name = "nudMinutes";
            nudMinutes.Size = new Size(80, 23);
            nudMinutes.TabIndex = 3;
            nudMinutes.Value = new decimal(new int[] { 30, 0, 0, 0 });
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(220, 46);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(100, 27);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "Hozzáadás";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // lstWorkouts
            // 
            lstWorkouts.FormattingEnabled = true;
            lstWorkouts.Location = new Point(12, 85);
            lstWorkouts.Name = "lstWorkouts";
            lstWorkouts.Size = new Size(308, 154);
            lstWorkouts.TabIndex = 5;
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Location = new Point(12, 250);
            lblCount.Name = "lblCount";
            lblCount.TabIndex = 6;
            lblCount.Text = "Edzések száma: 0";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTotal.Location = new Point(170, 250);
            lblTotal.Name = "lblTotal";
            lblTotal.TabIndex = 7;
            lblTotal.Text = "Összesen: 0 perc";
            // 
            // lblGoalCaption
            // 
            lblGoalCaption.AutoSize = true;
            lblGoalCaption.Location = new Point(12, 288);
            lblGoalCaption.Name = "lblGoalCaption";
            lblGoalCaption.TabIndex = 8;
            lblGoalCaption.Text = "Heti cél (perc):";
            // 
            // txtGoal
            // 
            txtGoal.Location = new Point(130, 285);
            txtGoal.Name = "txtGoal";
            txtGoal.Size = new Size(80, 23);
            txtGoal.TabIndex = 9;
            // 
            // btnCheck
            // 
            btnCheck.Location = new Point(220, 284);
            btnCheck.Name = "btnCheck";
            btnCheck.Size = new Size(100, 27);
            btnCheck.TabIndex = 10;
            btnCheck.Text = "Ellenőrzés";
            btnCheck.UseVisualStyleBackColor = true;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(12, 322);
            lblResult.Name = "lblResult";
            lblResult.TabIndex = 11;
            lblResult.Text = "Még nincs ellenőrizve.";
            // 
            // btnExit
            // 
            btnExit.Location = new Point(220, 350);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(100, 27);
            btnExit.TabIndex = 12;
            btnExit.Text = "Kilépés";
            btnExit.UseVisualStyleBackColor = true;
            // 
            // FrmWorkoutLog
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(334, 391);
            Controls.Add(lblActivityCaption);
            Controls.Add(txtActivity);
            Controls.Add(lblMinutesCaption);
            Controls.Add(nudMinutes);
            Controls.Add(btnAdd);
            Controls.Add(lstWorkouts);
            Controls.Add(lblCount);
            Controls.Add(lblTotal);
            Controls.Add(lblGoalCaption);
            Controls.Add(txtGoal);
            Controls.Add(btnCheck);
            Controls.Add(lblResult);
            Controls.Add(btnExit);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmWorkoutLog";
            Text = "Edzésnapló";
            ((System.ComponentModel.ISupportInitialize)nudMinutes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblActivityCaption;
        private TextBox txtActivity;
        private Label lblMinutesCaption;
        private NumericUpDown nudMinutes;
        private Button btnAdd;
        private ListBox lstWorkouts;
        private Label lblCount;
        private Label lblTotal;
        private Label lblGoalCaption;
        private TextBox txtGoal;
        private Button btnCheck;
        private Label lblResult;
        private Button btnExit;
    }
}
