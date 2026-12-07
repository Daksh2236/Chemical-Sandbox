using System;
using System.Drawing;
using System.Windows.Forms;

namespace ChemicalSandbox
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            chemical1GroupBox = new GroupBox();
            Chemical1Box = new ComboBox();
            amount1Label = new Label();
            Amount1Box = new TextBox();
            Unit1Label = new Label();
            Info1Text = new Label();
            chemical2GroupBox = new GroupBox();
            Chemical2Box = new ComboBox();
            amount2Label = new Label();
            Amount2Box = new TextBox();
            Unit2Label = new Label();
            Info2Text = new Label();
            MixButton = new Button();
            ClearButton = new Button();
            historyGroupBox = new GroupBox();
            HistoryList = new ListBox();
            resultGroupBox = new GroupBox();
            ResultBox = new TextBox();
            SaveButton = new Button();
            chemical1GroupBox.SuspendLayout();
            chemical2GroupBox.SuspendLayout();
            historyGroupBox.SuspendLayout();
            resultGroupBox.SuspendLayout();
            SuspendLayout();
            //
            // chemical1GroupBox
            //
            chemical1GroupBox.Controls.Add(Chemical1Box);
            chemical1GroupBox.Controls.Add(amount1Label);
            chemical1GroupBox.Controls.Add(Amount1Box);
            chemical1GroupBox.Controls.Add(Unit1Label);
            chemical1GroupBox.Controls.Add(Info1Text);
            chemical1GroupBox.Location = new Point(12, 12);
            chemical1GroupBox.Name = "chemical1GroupBox";
            chemical1GroupBox.Size = new Size(320, 190);
            chemical1GroupBox.TabIndex = 0;
            chemical1GroupBox.TabStop = false;
            chemical1GroupBox.Text = "Chemical 1";
            //
            // Chemical1Box
            //
            Chemical1Box.DropDownStyle = ComboBoxStyle.DropDownList;
            Chemical1Box.FormattingEnabled = true;
            Chemical1Box.Location = new Point(10, 22);
            Chemical1Box.Name = "Chemical1Box";
            Chemical1Box.Size = new Size(300, 23);
            Chemical1Box.TabIndex = 0;
            Chemical1Box.SelectedIndexChanged += Chemical1Box_SelectedIndexChanged;
            //
            // amount1Label
            //
            amount1Label.AutoSize = true;
            amount1Label.Location = new Point(10, 57);
            amount1Label.Name = "amount1Label";
            amount1Label.Size = new Size(54, 15);
            amount1Label.TabIndex = 1;
            amount1Label.Text = "Amount:";
            //
            // Amount1Box
            //
            Amount1Box.Location = new Point(70, 53);
            Amount1Box.Name = "Amount1Box";
            Amount1Box.Size = new Size(70, 23);
            Amount1Box.TabIndex = 2;
            //
            // Unit1Label
            //
            Unit1Label.AutoSize = true;
            Unit1Label.Location = new Point(146, 57);
            Unit1Label.Name = "Unit1Label";
            Unit1Label.Size = new Size(0, 15);
            Unit1Label.TabIndex = 3;
            //
            // Info1Text
            //
            Info1Text.Location = new Point(10, 85);
            Info1Text.Name = "Info1Text";
            Info1Text.Size = new Size(300, 98);
            Info1Text.TabIndex = 4;
            //
            // chemical2GroupBox
            //
            chemical2GroupBox.Controls.Add(Chemical2Box);
            chemical2GroupBox.Controls.Add(amount2Label);
            chemical2GroupBox.Controls.Add(Amount2Box);
            chemical2GroupBox.Controls.Add(Unit2Label);
            chemical2GroupBox.Controls.Add(Info2Text);
            chemical2GroupBox.Location = new Point(12, 208);
            chemical2GroupBox.Name = "chemical2GroupBox";
            chemical2GroupBox.Size = new Size(320, 190);
            chemical2GroupBox.TabIndex = 1;
            chemical2GroupBox.TabStop = false;
            chemical2GroupBox.Text = "Chemical 2";
            //
            // Chemical2Box
            //
            Chemical2Box.DropDownStyle = ComboBoxStyle.DropDownList;
            Chemical2Box.FormattingEnabled = true;
            Chemical2Box.Location = new Point(10, 22);
            Chemical2Box.Name = "Chemical2Box";
            Chemical2Box.Size = new Size(300, 23);
            Chemical2Box.TabIndex = 0;
            Chemical2Box.SelectedIndexChanged += Chemical2Box_SelectedIndexChanged;
            //
            // amount2Label
            //
            amount2Label.AutoSize = true;
            amount2Label.Location = new Point(10, 57);
            amount2Label.Name = "amount2Label";
            amount2Label.Size = new Size(54, 15);
            amount2Label.TabIndex = 1;
            amount2Label.Text = "Amount:";
            //
            // Amount2Box
            //
            Amount2Box.Location = new Point(70, 53);
            Amount2Box.Name = "Amount2Box";
            Amount2Box.Size = new Size(70, 23);
            Amount2Box.TabIndex = 2;
            //
            // Unit2Label
            //
            Unit2Label.AutoSize = true;
            Unit2Label.Location = new Point(146, 57);
            Unit2Label.Name = "Unit2Label";
            Unit2Label.Size = new Size(0, 15);
            Unit2Label.TabIndex = 3;
            //
            // Info2Text
            //
            Info2Text.Location = new Point(10, 85);
            Info2Text.Name = "Info2Text";
            Info2Text.Size = new Size(300, 98);
            Info2Text.TabIndex = 4;
            //
            // MixButton
            //
            MixButton.Location = new Point(12, 404);
            MixButton.Name = "MixButton";
            MixButton.Size = new Size(90, 28);
            MixButton.TabIndex = 2;
            MixButton.Text = "&Mix";
            MixButton.UseVisualStyleBackColor = true;
            MixButton.Click += MixButton_Click;
            //
            // ClearButton
            //
            ClearButton.Location = new Point(108, 404);
            ClearButton.Name = "ClearButton";
            ClearButton.Size = new Size(90, 28);
            ClearButton.TabIndex = 3;
            ClearButton.Text = "&Clear";
            ClearButton.UseVisualStyleBackColor = true;
            ClearButton.Click += ClearButton_Click;
            //
            // historyGroupBox
            //
            historyGroupBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            historyGroupBox.Controls.Add(HistoryList);
            historyGroupBox.Location = new Point(12, 438);
            historyGroupBox.Name = "historyGroupBox";
            historyGroupBox.Size = new Size(320, 150);
            historyGroupBox.TabIndex = 4;
            historyGroupBox.TabStop = false;
            historyGroupBox.Text = "History";
            //
            // HistoryList
            //
            HistoryList.Dock = DockStyle.Fill;
            HistoryList.FormattingEnabled = true;
            HistoryList.Location = new Point(3, 19);
            HistoryList.Name = "HistoryList";
            HistoryList.Size = new Size(314, 128);
            HistoryList.TabIndex = 0;
            HistoryList.SelectedIndexChanged += HistoryList_SelectedIndexChanged;
            //
            // resultGroupBox
            //
            resultGroupBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            resultGroupBox.Controls.Add(ResultBox);
            resultGroupBox.Controls.Add(SaveButton);
            resultGroupBox.Location = new Point(344, 12);
            resultGroupBox.Name = "resultGroupBox";
            resultGroupBox.Size = new Size(624, 576);
            resultGroupBox.TabIndex = 5;
            resultGroupBox.TabStop = false;
            resultGroupBox.Text = "Result";
            //
            // ResultBox
            //
            ResultBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ResultBox.Font = new Font("Consolas", 10F);
            ResultBox.Location = new Point(10, 22);
            ResultBox.Multiline = true;
            ResultBox.Name = "ResultBox";
            ResultBox.ReadOnly = true;
            ResultBox.ScrollBars = ScrollBars.Vertical;
            ResultBox.Size = new Size(604, 505);
            ResultBox.TabIndex = 0;
            //
            // SaveButton
            //
            SaveButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            SaveButton.Location = new Point(484, 537);
            SaveButton.Name = "SaveButton";
            SaveButton.Size = new Size(130, 28);
            SaveButton.TabIndex = 1;
            SaveButton.Text = "&Save result...";
            SaveButton.UseVisualStyleBackColor = true;
            SaveButton.Click += SaveButton_Click;
            //
            // Form1
            //
            AcceptButton = MixButton;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(980, 600);
            Controls.Add(chemical1GroupBox);
            Controls.Add(chemical2GroupBox);
            Controls.Add(MixButton);
            Controls.Add(ClearButton);
            Controls.Add(historyGroupBox);
            Controls.Add(resultGroupBox);
            MinimumSize = new Size(800, 540);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Chemical Sandbox";
            Load += Form1_Load;
            chemical1GroupBox.ResumeLayout(false);
            chemical1GroupBox.PerformLayout();
            chemical2GroupBox.ResumeLayout(false);
            chemical2GroupBox.PerformLayout();
            historyGroupBox.ResumeLayout(false);
            resultGroupBox.ResumeLayout(false);
            resultGroupBox.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox chemical1GroupBox;
        private ComboBox Chemical1Box;
        private Label amount1Label;
        private TextBox Amount1Box;
        private Label Unit1Label;
        private Label Info1Text;
        private GroupBox chemical2GroupBox;
        private ComboBox Chemical2Box;
        private Label amount2Label;
        private TextBox Amount2Box;
        private Label Unit2Label;
        private Label Info2Text;
        private Button MixButton;
        private Button ClearButton;
        private GroupBox historyGroupBox;
        private ListBox HistoryList;
        private GroupBox resultGroupBox;
        private TextBox ResultBox;
        private Button SaveButton;
    }
}
