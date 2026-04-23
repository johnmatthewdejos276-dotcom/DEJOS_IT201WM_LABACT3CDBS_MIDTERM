namespace WindowsFormsApp1
{
    partial class Form1
    {
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtBudget;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtCost;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cmbUrgency;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown nudImportance;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbRisk;
        private System.Windows.Forms.Button btnEvaluate;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.GroupBox groupBoxInputs;
        private System.Windows.Forms.GroupBox groupBoxResults;
        private System.Windows.Forms.Label lblAffordability;
        private System.Windows.Forms.Label lblPriorityScore;
        private System.Windows.Forms.Label lblRiskResult;
        private System.Windows.Forms.Label lblDecision;
        private System.Windows.Forms.Label lblExplanation;
       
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
            this.components = new System.ComponentModel.Container();
            this.groupBoxInputs = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtBudget = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtCost = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cmbUrgency = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.nudImportance = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.cmbRisk = new System.Windows.Forms.ComboBox();
            this.btnEvaluate = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.groupBoxResults = new System.Windows.Forms.GroupBox();
            this.lblAffordability = new System.Windows.Forms.Label();
            this.lblPriorityScore = new System.Windows.Forms.Label();
            this.lblRiskResult = new System.Windows.Forms.Label();
            this.lblDecision = new System.Windows.Forms.Label();
            this.lblExplanation = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.nudImportance)).BeginInit();
            this.groupBoxInputs.SuspendLayout();
            this.groupBoxResults.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBoxInputs
            // 
            this.groupBoxInputs.Controls.Add(this.label1);
            this.groupBoxInputs.Controls.Add(this.txtBudget);
            this.groupBoxInputs.Controls.Add(this.label2);
            this.groupBoxInputs.Controls.Add(this.txtCost);
            this.groupBoxInputs.Controls.Add(this.label3);
            this.groupBoxInputs.Controls.Add(this.cmbUrgency);
            this.groupBoxInputs.Controls.Add(this.label4);
            this.groupBoxInputs.Controls.Add(this.nudImportance);
            this.groupBoxInputs.Controls.Add(this.label5);
            this.groupBoxInputs.Controls.Add(this.cmbRisk);
            this.groupBoxInputs.Location = new System.Drawing.Point(12, 12);
            this.groupBoxInputs.Name = "groupBoxInputs";
            this.groupBoxInputs.Size = new System.Drawing.Size(360, 220);
            this.groupBoxInputs.TabIndex = 0;
            this.groupBoxInputs.TabStop = false;
            this.groupBoxInputs.Text = "Inputs";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(16, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Budget:";
            // 
            // txtBudget
            // 
            this.txtBudget.Location = new System.Drawing.Point(120, 25);
            this.txtBudget.Name = "txtBudget";
            this.txtBudget.Size = new System.Drawing.Size(200, 20);
            this.txtBudget.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(16, 58);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(72, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Estimated Cost:";
            // 
            // txtCost
            // 
            this.txtCost.Location = new System.Drawing.Point(120, 55);
            this.txtCost.Name = "txtCost";
            this.txtCost.Size = new System.Drawing.Size(200, 20);
            this.txtCost.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(16, 88);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(46, 13);
            this.label3.TabIndex = 4;
            this.label3.Text = "Urgency:";
            // 
            // cmbUrgency
            // 
            this.cmbUrgency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUrgency.FormattingEnabled = true;
            this.cmbUrgency.Items.AddRange(new object[] {
            "Low",
            "Medium",
            "High"});
            this.cmbUrgency.Location = new System.Drawing.Point(120, 85);
            this.cmbUrgency.Name = "cmbUrgency";
            this.cmbUrgency.Size = new System.Drawing.Size(200, 21);
            this.cmbUrgency.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(16, 118);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(60, 13);
            this.label4.TabIndex = 6;
            this.label4.Text = "Importance:";
            // 
            // nudImportance
            // 
            this.nudImportance.Location = new System.Drawing.Point(120, 116);
            this.nudImportance.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudImportance.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nudImportance.Name = "nudImportance";
            this.nudImportance.Size = new System.Drawing.Size(200, 20);
            this.nudImportance.TabIndex = 7;
            this.nudImportance.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(16, 148);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(34, 13);
            this.label5.TabIndex = 8;
            this.label5.Text = "Risk:";
            // 
            // cmbRisk
            // 
            this.cmbRisk.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRisk.FormattingEnabled = true;
            this.cmbRisk.Items.AddRange(new object[] {
            "Low",
            "Medium",
            "High"});
            this.cmbRisk.Location = new System.Drawing.Point(120, 145);
            this.cmbRisk.Name = "cmbRisk";
            this.cmbRisk.Size = new System.Drawing.Size(200, 21);
            this.cmbRisk.TabIndex = 9;
            // 
            // btnEvaluate
            // 
            this.btnEvaluate.Location = new System.Drawing.Point(12, 245);
            this.btnEvaluate.Name = "btnEvaluate";
            this.btnEvaluate.Size = new System.Drawing.Size(120, 30);
            this.btnEvaluate.TabIndex = 10;
            this.btnEvaluate.Text = "Evaluate";
            this.btnEvaluate.UseVisualStyleBackColor = true;
            this.btnEvaluate.Click += new System.EventHandler(this.btnEvaluate_Click);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(252, 245);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(120, 30);
            this.btnReset.TabIndex = 11;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // groupBoxResults
            // 
            this.groupBoxResults.Controls.Add(this.lblAffordability);
            this.groupBoxResults.Controls.Add(this.lblPriorityScore);
            this.groupBoxResults.Controls.Add(this.lblRiskResult);
            this.groupBoxResults.Controls.Add(this.lblDecision);
            this.groupBoxResults.Controls.Add(this.lblExplanation);
            this.groupBoxResults.Location = new System.Drawing.Point(390, 12);
            this.groupBoxResults.Name = "groupBoxResults";
            this.groupBoxResults.Size = new System.Drawing.Size(380, 320);
            this.groupBoxResults.TabIndex = 12;
            this.groupBoxResults.TabStop = false;
            this.groupBoxResults.Text = "Results";
            // 
            // lblAffordability
            // 
            this.lblAffordability.AutoSize = true;
            this.lblAffordability.Location = new System.Drawing.Point(16, 28);
            this.lblAffordability.Name = "lblAffordability";
            this.lblAffordability.Size = new System.Drawing.Size(78, 13);
            this.lblAffordability.TabIndex = 0;
            this.lblAffordability.Text = "Affordability: -";
            // 
            // lblPriorityScore
            // 
            this.lblPriorityScore.AutoSize = true;
            this.lblPriorityScore.Location = new System.Drawing.Point(16, 58);
            this.lblPriorityScore.Name = "lblPriorityScore";
            this.lblPriorityScore.Size = new System.Drawing.Size(86, 13);
            this.lblPriorityScore.TabIndex = 1;
            this.lblPriorityScore.Text = "Priority Score: -";
            // 
            // lblRiskResult
            // 
            this.lblRiskResult.AutoSize = true;
            this.lblRiskResult.Location = new System.Drawing.Point(16, 88);
            this.lblRiskResult.Name = "lblRiskResult";
            this.lblRiskResult.Size = new System.Drawing.Size(70, 13);
            this.lblRiskResult.TabIndex = 2;
            this.lblRiskResult.Text = "Risk Level: -";
            // 
            // lblDecision
            // 
            this.lblDecision.AutoSize = true;
            this.lblDecision.Location = new System.Drawing.Point(16, 118);
            this.lblDecision.Name = "lblDecision";
            this.lblDecision.Size = new System.Drawing.Size(55, 13);
            this.lblDecision.TabIndex = 3;
            this.lblDecision.Text = "Decision: -";
            // 
            // lblExplanation
            // 
            this.lblExplanation.AutoSize = true;
            this.lblExplanation.Location = new System.Drawing.Point(16, 148);
            this.lblExplanation.Name = "lblExplanation";
            this.lblExplanation.Size = new System.Drawing.Size(78, 13);
            this.lblExplanation.TabIndex = 4;
            this.lblExplanation.Text = "Explanation: -";
            this.lblExplanation.MaximumSize = new System.Drawing.Size(340, 0);
            // 
            // Form1
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 361);
            this.Controls.Add(this.groupBoxResults);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnEvaluate);
            this.Controls.Add(this.groupBoxInputs);
            this.Name = "Form1";
            this.Text = "Life Decision Support System";
            ((System.ComponentModel.ISupportInitialize)(this.nudImportance)).EndInit();
            this.groupBoxInputs.ResumeLayout(false);
            this.groupBoxInputs.PerformLayout();
            this.groupBoxResults.ResumeLayout(false);
            this.groupBoxResults.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion
    }
}

