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
            searchLabel = new Label();
            SearchBox = new TextBox();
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
            SwapButton = new Button();
            HeatCheckBox = new CheckBox();
            historyGroupBox = new GroupBox();
            HistoryList = new ListBox();
            ClearHistoryButton = new Button();
            resultGroupBox = new GroupBox();
            colorLabel = new Label();
            ColorBox = new TextBox();
            languageLabel = new Label();
            LanguageBox = new ComboBox();
            ResultBox = new TextBox();
            AboutButton = new Button();
            OpenButton = new Button();
            SaveButton = new Button();
            chemical1GroupBox.SuspendLayout();
            chemical2GroupBox.SuspendLayout();
            historyGroupBox.SuspendLayout();
            resultGroupBox.SuspendLayout();
            SuspendLayout();
            //
            // searchLabel
            //
            searchLabel.AutoSize = true;
            searchLabel.Location = new Point(12, 15);
            searchLabel.Name = "searchLabel";
            searchLabel.Size = new Size(45, 15);
            searchLabel.TabIndex = 0;
            searchLabel.Text = "Search:";
            //
            // SearchBox
            //
            SearchBox.Location = new Point(70, 12);
            SearchBox.Name = "SearchBox";
            SearchBox.Size = new Size(262, 23);
            SearchBox.TabIndex = 1;
            SearchBox.TextChanged += SearchBox_TextChanged;
            //
            // chemical1GroupBox
            //
            chemical1GroupBox.Controls.Add(Chemical1Box);
            chemical1GroupBox.Controls.Add(amount1Label);
            chemical1GroupBox.Controls.Add(Amount1Box);
            chemical1GroupBox.Controls.Add(Unit1Label);
            chemical1GroupBox.Controls.Add(Info1Text);
            chemical1GroupBox.Location = new Point(12, 42);
            chemical1GroupBox.Name = "chemical1GroupBox";
            chemical1GroupBox.Size = new Size(320, 190);
            chemical1GroupBox.TabIndex = 2;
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
            chemical2GroupBox.Location = new Point(12, 238);
            chemical2GroupBox.Name = "chemical2GroupBox";
            chemical2GroupBox.Size = new Size(320, 190);
            chemical2GroupBox.TabIndex = 3;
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
            MixButton.Location = new Point(12, 434);
            MixButton.Name = "MixButton";
            MixButton.Size = new Size(90, 28);
            MixButton.TabIndex = 4;
            MixButton.Text = "&Mix";
            MixButton.UseVisualStyleBackColor = true;
            MixButton.Click += MixButton_Click;
            //
            // ClearButton
            //
            ClearButton.Location = new Point(204, 434);
            ClearButton.Name = "ClearButton";
            ClearButton.Size = new Size(90, 28);
            ClearButton.TabIndex = 6;
            ClearButton.Text = "&Clear";
            ClearButton.UseVisualStyleBackColor = true;
            ClearButton.Click += ClearButton_Click;
            //
            // SwapButton
            //
            SwapButton.Location = new Point(108, 434);
            SwapButton.Name = "SwapButton";
            SwapButton.Size = new Size(90, 28);
            SwapButton.TabIndex = 5;
            SwapButton.Text = "S&wap";
            SwapButton.UseVisualStyleBackColor = true;
            SwapButton.Click += SwapButton_Click;
            //
            // HeatCheckBox
            //
            HeatCheckBox.AutoSize = true;
            HeatCheckBox.Location = new Point(14, 470);
            HeatCheckBox.Name = "HeatCheckBox";
            HeatCheckBox.Size = new Size(120, 19);
            HeatCheckBox.TabIndex = 7;
            HeatCheckBox.Text = "&Heat the mixture";
            HeatCheckBox.UseVisualStyleBackColor = true;
            //
            // historyGroupBox
            //
            historyGroupBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            historyGroupBox.Controls.Add(HistoryList);
            historyGroupBox.Controls.Add(ClearHistoryButton);
            historyGroupBox.Location = new Point(12, 496);
            historyGroupBox.Name = "historyGroupBox";
            historyGroupBox.Size = new Size(320, 172);
            historyGroupBox.TabIndex = 8;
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
            // ClearHistoryButton
            //
            ClearHistoryButton.Dock = DockStyle.Bottom;
            ClearHistoryButton.Name = "ClearHistoryButton";
            ClearHistoryButton.Size = new Size(314, 28);
            ClearHistoryButton.TabIndex = 1;
            ClearHistoryButton.Text = "Clear histor&y";
            ClearHistoryButton.UseVisualStyleBackColor = true;
            ClearHistoryButton.Click += ClearHistoryButton_Click;
            //
            // resultGroupBox
            //
            resultGroupBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            resultGroupBox.Controls.Add(colorLabel);
            resultGroupBox.Controls.Add(ColorBox);
            resultGroupBox.Controls.Add(languageLabel);
            resultGroupBox.Controls.Add(LanguageBox);
            resultGroupBox.Controls.Add(ResultBox);
            resultGroupBox.Controls.Add(AboutButton);
            resultGroupBox.Controls.Add(OpenButton);
            resultGroupBox.Controls.Add(SaveButton);
            resultGroupBox.Location = new Point(344, 12);
            resultGroupBox.Name = "resultGroupBox";
            resultGroupBox.Size = new Size(624, 656);
            resultGroupBox.TabIndex = 9;
            resultGroupBox.TabStop = false;
            resultGroupBox.Text = "Result";
            //
            // colorLabel
            //
            colorLabel.AutoSize = true;
            colorLabel.Location = new Point(10, 25);
            colorLabel.Name = "colorLabel";
            colorLabel.Size = new Size(95, 15);
            colorLabel.TabIndex = 0;
            colorLabel.Text = "Solution colour:";
            //
            // ColorBox
            //
            ColorBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            ColorBox.Location = new Point(110, 22);
            ColorBox.Name = "ColorBox";
            ColorBox.ReadOnly = true;
            ColorBox.Size = new Size(294, 23);
            ColorBox.TabIndex = 1;
            ColorBox.TabStop = false;
            //
            // languageLabel
            //
            languageLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            languageLabel.Location = new Point(410, 25);
            languageLabel.Name = "languageLabel";
            languageLabel.Size = new Size(84, 15);
            languageLabel.TabIndex = 6;
            languageLabel.Text = "Language:";
            languageLabel.TextAlign = ContentAlignment.MiddleRight;
            //
            // LanguageBox
            //
            LanguageBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            LanguageBox.DropDownStyle = ComboBoxStyle.DropDownList;
            LanguageBox.FormattingEnabled = true;
            LanguageBox.Location = new Point(500, 22);
            LanguageBox.Name = "LanguageBox";
            LanguageBox.Size = new Size(114, 23);
            LanguageBox.TabIndex = 7;
            LanguageBox.SelectedIndexChanged += LanguageBox_SelectedIndexChanged;
            //
            // ResultBox
            //
            ResultBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            ResultBox.Font = new Font("Consolas", 10F);
            ResultBox.Location = new Point(10, 52);
            ResultBox.Multiline = true;
            ResultBox.Name = "ResultBox";
            ResultBox.ReadOnly = true;
            ResultBox.ScrollBars = ScrollBars.Vertical;
            ResultBox.Size = new Size(604, 555);
            ResultBox.TabIndex = 2;
            //
            // AboutButton
            //
            AboutButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            AboutButton.Location = new Point(10, 617);
            AboutButton.Name = "AboutButton";
            AboutButton.Size = new Size(90, 28);
            AboutButton.TabIndex = 5;
            AboutButton.Text = "&About";
            AboutButton.UseVisualStyleBackColor = true;
            AboutButton.Click += AboutButton_Click;
            //
            // OpenButton
            //
            OpenButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            OpenButton.Location = new Point(348, 617);
            OpenButton.Name = "OpenButton";
            OpenButton.Size = new Size(130, 28);
            OpenButton.TabIndex = 3;
            OpenButton.Text = "&Open result...";
            OpenButton.UseVisualStyleBackColor = true;
            OpenButton.Click += OpenButton_Click;
            //
            // SaveButton
            //
            SaveButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            SaveButton.Location = new Point(484, 617);
            SaveButton.Name = "SaveButton";
            SaveButton.Size = new Size(130, 28);
            SaveButton.TabIndex = 4;
            SaveButton.Text = "&Save result...";
            SaveButton.UseVisualStyleBackColor = true;
            SaveButton.Click += SaveButton_Click;
            //
            // Form1
            //
            AcceptButton = MixButton;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(980, 680);
            Controls.Add(searchLabel);
            Controls.Add(SearchBox);
            Controls.Add(chemical1GroupBox);
            Controls.Add(chemical2GroupBox);
            Controls.Add(MixButton);
            Controls.Add(ClearButton);
            Controls.Add(SwapButton);
            Controls.Add(HeatCheckBox);
            Controls.Add(historyGroupBox);
            Controls.Add(resultGroupBox);
            MinimumSize = new Size(800, 720);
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
            PerformLayout();
        }

        #endregion

        private Label searchLabel;
        private TextBox SearchBox;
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
        private Button SwapButton;
        private CheckBox HeatCheckBox;
        private GroupBox historyGroupBox;
        private ListBox HistoryList;
        private Button ClearHistoryButton;
        private GroupBox resultGroupBox;
        private Label colorLabel;
        private TextBox ColorBox;
        private Label languageLabel;
        private ComboBox LanguageBox;
        private TextBox ResultBox;
        private Button AboutButton;
        private Button OpenButton;
        private Button SaveButton;
    }
}
