using System;
using System.Linq;
using System.Windows.Forms;

namespace ExpenseTracker_WinformsUI
{
    public class TransactionsForm : Form
    {
        private DataGridView dgv;
        private Button btnClose;
        private Button btnClear;

        public TransactionsForm()
        {
            Text = "Transactions";
            Width = 700;
            Height = 400;

            dgv = new DataGridView
            {
                Left = 10,
                Top = 10,
                Width = 660,
                Height = 300,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoGenerateColumns = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };

            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Date", DataPropertyName = "Date", Width = 120 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Description", DataPropertyName = "Description", Width = 250 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Category", DataPropertyName = "Category", Width = 120 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Amount", DataPropertyName = "Amount", Width = 120 });

            btnClose = new Button { Text = "Close", Left = 580, Top = 320, Width = 90 };
            btnClose.Click += (s, e) => Close();

            btnClear = new Button { Text = "Clear All", Left = 470, Top = 320, Width = 90 };
            btnClear.Click += BtnClear_Click;

            Controls.Add(dgv);
            Controls.Add(btnClose);
            Controls.Add(btnClear);

            Load += TransactionsForm_Load;
        }

        private void TransactionsForm_Load(object? sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            var list = TransactionStore.Transactions
                .OrderByDescending(t => t.Date)
                .Select(t => new
                {
                    Date = t.Date.ToString("yyyy-MM-dd HH:mm"),
                    t.Description,
                    t.Category,
                    Amount = t.Amount.ToString("C2")
                })
                .ToList();

            dgv.DataSource = list;
        }

        private void BtnClear_Click(object? sender, EventArgs e)
        {
            var res = MessageBox.Show("Clear all transactions from in-memory store?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                TransactionStore.Clear();
                RefreshGrid();
            }
        }
    }
}
