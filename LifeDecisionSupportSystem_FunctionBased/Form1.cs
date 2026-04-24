using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LifeDecisionSupportSystem_FunctionBased
{
    public partial class frmDecisionSystem : Form
    {
        public frmDecisionSystem()
        {
            InitializeComponent();
        }
        private bool IsEmpty(string input)
        {
            return string.IsNullOrWhiteSpace(input);
        }

        private bool IsNumeric(string input)
        {
            double num;
            return double.TryParse(input, out num);
        }
        private string CheckAffordability(double budget, double cost)
        {
            if (budget >= cost)
                return "Affordable";
            else if (budget >= cost * 0.7)
                return "Critical";
            else
                return "Not Affordable";
        }
        private int ComputePriority(int importance, string urgency)
        {
            int urgencyWeight = 0;

            if (urgency == "Low") urgencyWeight = 1;
            else if (urgency == "Medium") urgencyWeight = 2;
            else if (urgency == "High") urgencyWeight = 3;

            return importance * urgencyWeight;
        }
        private string EvaluateRisk(string riskLevel)
        {
            if (riskLevel == "Low") return "Safe";
            else if (riskLevel == "Medium") return "Moderate";
            else return "High Risk";
        }
        private string GenerateDecision(string affordability, int priority, string risk)
        {
            if (affordability == "Affordable" && priority >= 20 && risk == "Safe")
                return "Proceed Immediately";

            if (affordability != "Not Affordable" && risk != "High Risk")
                return "Proceed with Caution";

            if (priority < 10)
                return "Delay Decision";

            return "Not Recommended";
        }
        private string GenerateExplanation(string affordability, int priority, string risk, string decision)
        {
            return $"Affordability: {affordability}, Priority Score: {priority}, Risk: {risk}. Decision: {decision}.";
        }
        private void DisplayResult(string aff, int pri, string risk, string dec, string exp)
        {
            lblAffordability.Text = "Affordability: " + aff;
            lblPriority.Text = "Priority Score: " + pri.ToString();
            lblRisk.Text = "Risk Level: " + risk;
            lblDecision.Text = "Decision: " + dec;
            lblExplanation.Text = exp;
        }
        private void ResetFields()
        {
            txtBudget.Clear();
            txtCost.Clear();
            txtImportance.Clear();

            cmbUrgency.SelectedIndex = -1;
            cmbRisk.SelectedIndex = -1;

            lblAffordability.Text = "";
            lblPriority.Text = "";
            lblRisk.Text = "";
            lblDecision.Text = "";
            lblExplanation.Text = "";
        }
        private void EvaluateSystem()
        {
            // temporary test
            MessageBox.Show("Evaluate button working");
        }

        private void ResetFields()
        {
            // temporary test
            MessageBox.Show("Reset button working");
        }
        private void btnEvaluate_Click(object sender, EventArgs e)
        {
            EvaluateSystem();
            // Validation
            if (IsEmpty(txtBudget.Text) || IsEmpty(txtCost.Text) || IsEmpty(txtImportance.Text))
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            if (!IsNumeric(txtBudget.Text) || !IsNumeric(txtCost.Text) || !IsNumeric(txtImportance.Text))
            {
                MessageBox.Show("Invalid numeric input.");
                return;
            }

            // Convert inputs
            double budget = Convert.ToDouble(txtBudget.Text);
            double cost = Convert.ToDouble(txtCost.Text);
            int importance = Convert.ToInt32(txtImportance.Text);
            string urgency = cmbUrgency.Text;
            string risk = cmbRisk.Text;

            // Process
            string affordability = CheckAffordability(budget, cost);
            int priority = ComputePriority(importance, urgency);
            string riskResult = EvaluateRisk(risk);
            string decision = GenerateDecision(affordability, priority, riskResult);
            string explanation = GenerateExplanation(affordability, priority, riskResult, decision);

            // Display
            DisplayResult(affordability, priority, riskResult, decision, explanation);
        }


        private void btnReset_Click(object sender, EventArgs e)
        {
            
        }
    }
}
