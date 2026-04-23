using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnEvaluate_Click(object sender, EventArgs e)
        {
           
            if (IsEmpty(txtBudget.Text) || IsEmpty(txtCost.Text))
            {
                MessageBox.Show("Please enter both Budget and Estimated Cost.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!IsNumeric(txtBudget.Text) || !IsNumeric(txtCost.Text))
            {
                MessageBox.Show("Budget and Estimated Cost must be numeric.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbUrgency.SelectedIndex < 0 || cmbRisk.SelectedIndex < 0)
            {
                MessageBox.Show("Please select Urgency and Risk levels.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            double budget = 0;
            double cost = 0;
            double.TryParse(txtBudget.Text, out budget);
            double.TryParse(txtCost.Text, out cost);

      
            string affordability = CheckAffordability(budget, cost);
            double priorityScore = ComputePriority((int)nudImportance.Value, cmbUrgency.SelectedItem.ToString());
            string riskResult = EvaluateRisk(cmbRisk.SelectedItem.ToString());
            string decision = GenerateDecision(affordability, priorityScore, riskResult);
            string explanation = GenerateExplanation(decision, affordability, priorityScore, riskResult);
            DisplayResult(affordability, priorityScore, riskResult, decision, explanation);
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetAll();
        }
        private bool IsEmpty(string input)
        {
            return string.IsNullOrWhiteSpace(input);
        }

        private bool IsNumeric(string input)
        {
            double tmp;
            return double.TryParse(input, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.CurrentCulture, out tmp);
        }

        private string CheckAffordability(double budget, double cost)
        {
            if (cost <= budget)
                return "Affordable";
            if (cost <= budget * 1.2)
                return "Not Affordable";
            return "Critical";
        }

        private double ComputePriority(int importance, string urgency)
        {
            double weight = 1.0;
            switch ((urgency ?? "").ToLower())
            {
                case "low":
                    weight = 0.6;
                    break;
                case "medium":
                    weight = 1.0;
                    break;
                case "high":
                    weight = 1.5;
                    break;
                default:
                    weight = 1.0;
                    break;
            }
            return importance * weight; 
        }

        private string EvaluateRisk(string riskLevel)
        {
            switch ((riskLevel ?? "").ToLower())
            {
                case "low":
                    return "Safe";
                case "medium":
                    return "Moderate";
                case "high":
                    return "High Risk";
                default:
                    return "Unknown";
            }
        }

        private string GenerateDecision(string affordability, double priorityScore, string riskResult)
        {
           
            if (affordability == "Affordable" && riskResult == "Safe" && priorityScore >= 7)
                return "Proceed Immediately";

            if (affordability == "Affordable" && priorityScore >= 5)
                return "Proceed with Caution";

            if (affordability == "Not Affordable" && priorityScore >= 8 && riskResult != "High Risk")
                return "Proceed with Caution";

            if (affordability == "Critical")
                return "Not Recommended";

            if (riskResult == "High Risk" && priorityScore < 6)
                return "Not Recommended";

            // default
            return "Delay Decision";
        }

        private string GenerateExplanation(string decision, string affordability, double priorityScore, string riskResult)
        {
            switch (decision)
            {
                case "Proceed Immediately":
                    return $"The item is {affordability.ToLower()} and priority score is {priorityScore:F1}. Risk assessed as {riskResult.ToLower()}. It's recommended to proceed now.";
                case "Proceed with Caution":
                    return $"Affordability: {affordability}. Priority score: {priorityScore:F1}. Consider proceeding but review budget and risk ({riskResult}).";
                case "Delay Decision":
                    return $"Current evaluation suggests delaying. Affordability: {affordability}, priority: {priorityScore:F1}, risk: {riskResult}. Re-evaluate later.";
                case "Not Recommended":
                    return $"Not recommended due to {affordability.ToLower()} status or high risk ({riskResult}). Consider alternatives.";
                default:
                    return "No explanation available.";
            }
        }

        private void DisplayResult(string affordability, double priorityScore, string riskResult, string decision, string explanation)
        {
            lblAffordability.Text = $"Affordability: {affordability}";
            lblPriorityScore.Text = $"Priority Score: {priorityScore:F1}";
            lblRiskResult.Text = $"Risk Level: {riskResult}";
            lblDecision.Text = $"Decision: {decision}";
            lblExplanation.Text = $"Explanation: {explanation}";
        }

        private void ResetAll()
        {
            txtBudget.Text = string.Empty;
            txtCost.Text = string.Empty;
            cmbUrgency.SelectedIndex = -1;
            cmbRisk.SelectedIndex = -1;
            nudImportance.Value = 5;
            lblAffordability.Text = "Affordability: -";
            lblPriorityScore.Text = "Priority Score: -";
            lblRiskResult.Text = "Risk Level: -";
            lblDecision.Text = "Decision: -";
            lblExplanation.Text = "Explanation: -";
        }
    }
}
