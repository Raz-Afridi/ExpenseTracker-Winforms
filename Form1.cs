using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace ExpenseTracker_WinformsUI
{
    public partial class ExpenseTracker_MainUI : DevExpress.XtraBars.Ribbon.RibbonForm
    {
        private TextBox txtDescription;
        private NumericUpDown nudAmount;
        private DateTimePicker dtpDate;
        private TextBox txtCategory;
        private Button btnAdd;
        private Button btnView;

        public ExpenseTracker_MainUI()
        {
            InitializeComponent();
            InitializeSampleUi();
        }

        private void InitializeSampleUi()
        {
            // Simple programmatic UI for adding a sample transaction
            var lblDate = new Label { Text = "Date:", Left = 20, Top = 40, Width = 60 };
            dtpDate = new DateTimePicker { Left = 90, Top = 36, Width = 200, Value = DateTime.Now };

            var lblDescription = new Label { Text = "Description:", Left = 20, Top = 75, Width = 80 };
            txtDescription = new TextBox { Left = 110, Top = 72, Width = 300 };

            var lblAmount = new Label { Text = "Amount:", Left = 20, Top = 110, Width = 60 };
            nudAmount = new NumericUpDown { Left = 90, Top = 106, Width = 120, DecimalPlaces = 2, Maximum = 1000000, Minimum = 0 };

            var lblCategory = new Label { Text = "Category:", Left = 230, Top = 110, Width = 70 };
            txtCategory = new TextBox { Left = 305, Top = 106, Width = 150 };

            btnAdd = new Button { Text = "Add Transaction", Left = 20, Top = 150, Width = 140 };
            btnView = new Button { Text = "View Transactions", Left = 180, Top = 150, Width = 140 };

            btnAdd.Click += BtnAdd_Click;
            btnView.Click += BtnView_Click;

            // Add controls to the form
            Controls.Add(lblDate);
            Controls.Add(dtpDate);
            Controls.Add(lblDescription);
            Controls.Add(txtDescription);
            Controls.Add(lblAmount);
            Controls.Add(nudAmount);
            Controls.Add(lblCategory);
            Controls.Add(txtCategory);
            Controls.Add(btnAdd);
            Controls.Add(btnView);
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            var txn = new Transaction
            {
                Id = Guid.NewGuid(),
                Date = dtpDate.Value,
                Description = txtDescription.Text ?? string.Empty,
                Amount = nudAmount.Value,
                Category = txtCategory.Text ?? string.Empty
            };

            TransactionStore.Add(txn);

            MessageBox.Show("Transaction added.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Clear inputs
            txtDescription.Text = string.Empty;
            nudAmount.Value = 0;
            txtCategory.Text = string.Empty;
            dtpDate.Value = DateTime.Now;
        }

        private void BtnView_Click(object? sender, EventArgs e)
        {
            using var viewer = new TransactionsForm();
            viewer.ShowDialog(this);
        }

    }
}
