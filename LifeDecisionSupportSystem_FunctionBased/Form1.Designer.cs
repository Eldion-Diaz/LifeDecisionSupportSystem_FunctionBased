namespace LifeDecisionSupportSystem_FunctionBased
{
    partial class frmDecisionSystem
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
            this.lblBudget = new System.Windows.Forms.Label();
            this.lblCost = new System.Windows.Forms.Label();
            this.lblImportance = new System.Windows.Forms.Label();
            this.lblUrgency = new System.Windows.Forms.Label();
            this.lblRiskInput = new System.Windows.Forms.Label();
            this.lblExplanation = new System.Windows.Forms.Label();
            this.txtBudget = new System.Windows.Forms.TextBox();
            this.txtCost = new System.Windows.Forms.TextBox();
            this.cmbUrgency = new System.Windows.Forms.ComboBox();
            this.txtImportance = new System.Windows.Forms.TextBox();
            this.cmbRisk = new System.Windows.Forms.ComboBox();
            this.btnEvaluate = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.lblDecision = new System.Windows.Forms.Label();
            this.lblRisk = new System.Windows.Forms.Label();
            this.lblPriority = new System.Windows.Forms.Label();
            this.lblAffordability = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblBudget
            // 
            this.lblBudget.AutoSize = true;
            this.lblBudget.Location = new System.Drawing.Point(40, 55);
            this.lblBudget.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBudget.Name = "lblBudget";
            this.lblBudget.Size = new System.Drawing.Size(57, 20);
            this.lblBudget.TabIndex = 0;
            this.lblBudget.Text = "Budget";
            // 
            // lblCost
            // 
            this.lblCost.AutoSize = true;
            this.lblCost.Location = new System.Drawing.Point(40, 89);
            this.lblCost.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCost.Name = "lblCost";
            this.lblCost.Size = new System.Drawing.Size(108, 20);
            this.lblCost.TabIndex = 1;
            this.lblCost.Text = "Estimated Cost";
            // 
            // lblImportance
            // 
            this.lblImportance.AutoSize = true;
            this.lblImportance.Location = new System.Drawing.Point(40, 186);
            this.lblImportance.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblImportance.Name = "lblImportance";
            this.lblImportance.Size = new System.Drawing.Size(131, 20);
            this.lblImportance.TabIndex = 3;
            this.lblImportance.Text = "Importance (1–10)";
            // 
            // lblUrgency
            // 
            this.lblUrgency.AutoSize = true;
            this.lblUrgency.Location = new System.Drawing.Point(40, 152);
            this.lblUrgency.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblUrgency.Name = "lblUrgency";
            this.lblUrgency.Size = new System.Drawing.Size(101, 20);
            this.lblUrgency.TabIndex = 2;
            this.lblUrgency.Text = "Urgency Level";
            // 
            // lblRiskInput
            // 
            this.lblRiskInput.AutoSize = true;
            this.lblRiskInput.Location = new System.Drawing.Point(40, 222);
            this.lblRiskInput.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRiskInput.Name = "lblRiskInput";
            this.lblRiskInput.Size = new System.Drawing.Size(73, 20);
            this.lblRiskInput.TabIndex = 4;
            this.lblRiskInput.Text = "Risk Level";
            // 
            // lblExplanation
            // 
            this.lblExplanation.AutoSize = true;
            this.lblExplanation.Location = new System.Drawing.Point(40, 535);
            this.lblExplanation.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblExplanation.Name = "lblExplanation";
            this.lblExplanation.Size = new System.Drawing.Size(87, 20);
            this.lblExplanation.TabIndex = 5;
            this.lblExplanation.Text = "Explanation";
            // 
            // txtBudget
            // 
            this.txtBudget.Location = new System.Drawing.Point(185, 51);
            this.txtBudget.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtBudget.Name = "txtBudget";
            this.txtBudget.Size = new System.Drawing.Size(132, 27);
            this.txtBudget.TabIndex = 6;
            // 
            // txtCost
            // 
            this.txtCost.Location = new System.Drawing.Point(185, 85);
            this.txtCost.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtCost.Name = "txtCost";
            this.txtCost.Size = new System.Drawing.Size(132, 27);
            this.txtCost.TabIndex = 7;
            // 
            // cmbUrgency
            // 
            this.cmbUrgency.FormattingEnabled = true;
            this.cmbUrgency.Items.AddRange(new object[] {
            "Low",
            "Medium ",
            "High"});
            this.cmbUrgency.Location = new System.Drawing.Point(185, 140);
            this.cmbUrgency.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmbUrgency.Name = "cmbUrgency";
            this.cmbUrgency.Size = new System.Drawing.Size(160, 28);
            this.cmbUrgency.TabIndex = 8;
            // 
            // txtImportance
            // 
            this.txtImportance.Location = new System.Drawing.Point(185, 175);
            this.txtImportance.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtImportance.Name = "txtImportance";
            this.txtImportance.Size = new System.Drawing.Size(132, 27);
            this.txtImportance.TabIndex = 9;
            // 
            // cmbRisk
            // 
            this.cmbRisk.FormattingEnabled = true;
            this.cmbRisk.Items.AddRange(new object[] {
            "Low",
            "Medium ",
            "High"});
            this.cmbRisk.Location = new System.Drawing.Point(185, 209);
            this.cmbRisk.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmbRisk.Name = "cmbRisk";
            this.cmbRisk.Size = new System.Drawing.Size(160, 28);
            this.cmbRisk.TabIndex = 10;
            // 
            // btnEvaluate
            // 
            this.btnEvaluate.Location = new System.Drawing.Point(48, 288);
            this.btnEvaluate.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnEvaluate.Name = "btnEvaluate";
            this.btnEvaluate.Size = new System.Drawing.Size(100, 35);
            this.btnEvaluate.TabIndex = 11;
            this.btnEvaluate.Text = "Evaluate";
            this.btnEvaluate.UseVisualStyleBackColor = true;
            this.btnEvaluate.Click += new System.EventHandler(this.btnEvaluate_Click);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(203, 288);
            this.btnReset.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(100, 35);
            this.btnReset.TabIndex = 12;
            this.btnReset.Text = "Reset";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // lblDecision
            // 
            this.lblDecision.AutoSize = true;
            this.lblDecision.Location = new System.Drawing.Point(40, 474);
            this.lblDecision.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDecision.Name = "lblDecision";
            this.lblDecision.Size = new System.Drawing.Size(69, 20);
            this.lblDecision.TabIndex = 16;
            this.lblDecision.Text = "Decision:";
            // 
            // lblRisk
            // 
            this.lblRisk.AutoSize = true;
            this.lblRisk.Location = new System.Drawing.Point(40, 440);
            this.lblRisk.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRisk.Name = "lblRisk";
            this.lblRisk.Size = new System.Drawing.Size(76, 20);
            this.lblRisk.TabIndex = 15;
            this.lblRisk.Text = "Risk Level:";
            // 
            // lblPriority
            // 
            this.lblPriority.AutoSize = true;
            this.lblPriority.Location = new System.Drawing.Point(40, 408);
            this.lblPriority.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPriority.Name = "lblPriority";
            this.lblPriority.Size = new System.Drawing.Size(100, 20);
            this.lblPriority.TabIndex = 14;
            this.lblPriority.Text = "Priority Score:";
            // 
            // lblAffordability
            // 
            this.lblAffordability.AutoSize = true;
            this.lblAffordability.Location = new System.Drawing.Point(40, 374);
            this.lblAffordability.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAffordability.Name = "lblAffordability";
            this.lblAffordability.Size = new System.Drawing.Size(96, 20);
            this.lblAffordability.TabIndex = 13;
            this.lblAffordability.Text = "Affordability:";
            // 
            // frmDecisionSystem
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1067, 911);
            this.Controls.Add(this.lblDecision);
            this.Controls.Add(this.lblRisk);
            this.Controls.Add(this.lblPriority);
            this.Controls.Add(this.lblAffordability);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnEvaluate);
            this.Controls.Add(this.cmbRisk);
            this.Controls.Add(this.txtImportance);
            this.Controls.Add(this.cmbUrgency);
            this.Controls.Add(this.txtCost);
            this.Controls.Add(this.txtBudget);
            this.Controls.Add(this.lblExplanation);
            this.Controls.Add(this.lblRiskInput);
            this.Controls.Add(this.lblImportance);
            this.Controls.Add(this.lblUrgency);
            this.Controls.Add(this.lblCost);
            this.Controls.Add(this.lblBudget);
            this.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "frmDecisionSystem";
            this.Text = "Life Decision Support System";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblBudget;
        private System.Windows.Forms.Label lblCost;
        private System.Windows.Forms.Label lblImportance;
        private System.Windows.Forms.Label lblUrgency;
        private System.Windows.Forms.Label lblRiskInput;
        private System.Windows.Forms.Label lblExplanation;
        private System.Windows.Forms.TextBox txtBudget;
        private System.Windows.Forms.TextBox txtCost;
        private System.Windows.Forms.ComboBox cmbUrgency;
        private System.Windows.Forms.TextBox txtImportance;
        private System.Windows.Forms.ComboBox cmbRisk;
        private System.Windows.Forms.Button btnEvaluate;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Label lblDecision;
        private System.Windows.Forms.Label lblRisk;
        private System.Windows.Forms.Label lblPriority;
        private System.Windows.Forms.Label lblAffordability;
    }
}

