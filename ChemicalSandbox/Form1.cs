using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace ChemicalSandbox
{
    public partial class Form1 : Form
    {
        // The last mix, so its report can be rewritten when the language changes
        Chemical lastChemical1, lastChemical2;
        double lastAmount1, lastAmount2;
        bool lastHeated;
        bool showingLastMix;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Apply the look of the app (colours, fonts, rounded corners).
            MixButton.Tag = "primary";   // black main-action button
            Theme.Apply(this);

            Chemical1Box.Items.AddRange(ChemicalData.Chemicals.ToArray());
            Chemical2Box.Items.AddRange(ChemicalData.Chemicals.ToArray());
            Chemical1Box.SelectedItem = ChemicalData.HydrochloricAcid;
            Chemical2Box.SelectedItem = ChemicalData.SodiumHydroxide;

            // Choosing the language runs LanguageBox_SelectedIndexChanged, which translates the window.
            LanguageBox.Items.AddRange(Lang.Names);
            LanguageBox.SelectedIndex = Lang.DefaultIndex();

            // Show the saved history, newest at the top.
            foreach (MixResult result in HistoryFile.Load())
                HistoryList.Items.Insert(0, result);
        }

        // ---------- Language ----------

        private void LanguageBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            Lang.SetLanguage(LanguageBox.SelectedIndex);
            ApplyLanguage();

            // Refresh the chemical lists and details so they use the new language.
            FilterList(Chemical1Box);
            FilterList(Chemical2Box);
            ShowChemical(Chemical1Box.SelectedItem as Chemical, Amount1Box, Unit1Label, Info1Text);
            ShowChemical(Chemical2Box.SelectedItem as Chemical, Amount2Box, Unit2Label, Info2Text);

            // Rewrite the current report in the new language.
            if (showingLastMix)
                ShowResult(Mixer.Mix(lastChemical1, lastAmount1, lastChemical2, lastAmount2, lastHeated));
        }

        // Puts the text of the current language on every control.
        private void ApplyLanguage()
        {
            Text = Lang.Get("App_Title");
            searchLabel.Text = Lang.Get("UI_Search");
            chemical1GroupBox.Text = Lang.Get("UI_Chemical1");
            chemical2GroupBox.Text = Lang.Get("UI_Chemical2");
            amount1Label.Text = Lang.Get("UI_Amount");
            amount2Label.Text = Lang.Get("UI_Amount");
            MixButton.Text = Lang.Get("UI_Mix");
            SwapButton.Text = Lang.Get("UI_Swap");
            ClearButton.Text = Lang.Get("UI_Clear");
            HeatCheckBox.Text = Lang.Get("UI_Heat");
            historyGroupBox.Text = Lang.Get("UI_History");
            ClearHistoryButton.Text = Lang.Get("UI_ClearHistory");
            resultGroupBox.Text = Lang.Get("UI_Result");
            colorLabel.Text = Lang.Get("UI_Color");
            languageLabel.Text = Lang.Get("UI_Language");
            AboutButton.Text = Lang.Get("UI_About");
            OpenButton.Text = Lang.Get("UI_Open");
            SaveButton.Text = Lang.Get("UI_Save");
        }

        // ---------- Choosing chemicals ----------

        private void Chemical1Box_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowChemical(Chemical1Box.SelectedItem as Chemical, Amount1Box, Unit1Label, Info1Text);
        }

        private void Chemical2Box_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowChemical(Chemical2Box.SelectedItem as Chemical, Amount2Box, Unit2Label, Info2Text);
        }

        private void ShowChemical(Chemical chemical, TextBox amountBox, Label unitLabel, Label infoText)
        {
            if (chemical == null)
            {
                unitLabel.Text = "";
                infoText.Text = "";
                return;
            }
            unitLabel.Text = chemical.Unit;
            infoText.Text = chemical.GetInfo();

            // Only put in a default amount when a different chemical is picked,
            // so searching doesn't wipe out an amount the user typed.
            if (amountBox.Tag != chemical)
            {
                amountBox.Text = chemical.IsSolid ? "2" : "50";
                amountBox.Tag = chemical;
            }
        }

        // Search: show only the chemicals that match in both lists.
        private void SearchBox_TextChanged(object sender, EventArgs e)
        {
            FilterList(Chemical1Box);
            FilterList(Chemical2Box);
        }

        private void FilterList(ComboBox box)
        {
            Chemical selected = box.SelectedItem as Chemical;
            box.Items.Clear();
            box.Items.AddRange(ChemicalData.Search(SearchBox.Text).ToArray());

            if (selected != null && box.Items.Contains(selected))
                box.SelectedItem = selected;
            else if (box.Items.Count > 0)
                box.SelectedIndex = 0;
        }

        private void SwapButton_Click(object sender, EventArgs e)
        {
            Chemical chemical1 = Chemical1Box.SelectedItem as Chemical;
            Chemical chemical2 = Chemical2Box.SelectedItem as Chemical;
            string amount1 = Amount1Box.Text;
            string amount2 = Amount2Box.Text;

            Chemical1Box.SelectedItem = chemical2;
            Chemical2Box.SelectedItem = chemical1;
            Amount1Box.Text = amount2;
            Amount2Box.Text = amount1;
        }

        // ---------- Mixing ----------

        private void MixButton_Click(object sender, EventArgs e)
        {
            Chemical chemical1 = Chemical1Box.SelectedItem as Chemical;
            Chemical chemical2 = Chemical2Box.SelectedItem as Chemical;
            if (chemical1 == null || chemical2 == null)
            {
                MessageBox.Show(Lang.Get("Msg_MissingChemical"), Lang.Get("Msg_MissingChemical_Title"),
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // Amounts are read in the current language's number format (2.5 in English, 2,5 in French and Spanish).
            if (!double.TryParse(Amount1Box.Text, out double amount1) || amount1 <= 0 ||
                !double.TryParse(Amount2Box.Text, out double amount2) || amount2 <= 0)
            {
                MessageBox.Show(Lang.Get("Msg_InvalidAmount"), Lang.Get("Msg_InvalidAmount_Title"),
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MixResult result = Mixer.Mix(chemical1, amount1, chemical2, amount2, HeatCheckBox.Checked);
            ShowResult(result);
            HistoryList.Items.Insert(0, result);

            lastChemical1 = chemical1;
            lastChemical2 = chemical2;
            lastAmount1 = amount1;
            lastAmount2 = amount2;
            lastHeated = HeatCheckBox.Checked;
            showingLastMix = true;

            try
            {
                HistoryFile.Add(result);
            }
            catch (IOException)
            {
                MessageBox.Show(Lang.Get("Msg_HistoryNotSaved"), Lang.Get("Msg_HistoryNotSaved_Title"),
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowResult(MixResult result)
        {
            ResultBox.Text = result.Report;
            ColorBox.Text = result.ColorName;
            ColorBox.BackColor = result.Color;
            // Use white text on dark colours so it can still be read.
            ColorBox.ForeColor = result.Color.GetBrightness() < 0.4f ? Color.White : Color.Black;
        }

        private void ClearResult()
        {
            ResultBox.Text = "";
            ColorBox.Text = "";
            ColorBox.BackColor = Theme.Surface;
            ColorBox.ForeColor = Theme.Text;
            showingLastMix = false;
        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            ClearResult();
            HistoryList.ClearSelected();
        }

        // ---------- History ----------

        // Past mixes stay in the language they were made in.
        private void HistoryList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (HistoryList.SelectedItem is MixResult result)
            {
                ShowResult(result);
                showingLastMix = false;
            }
        }

        private void ClearHistoryButton_Click(object sender, EventArgs e)
        {
            if (HistoryList.Items.Count == 0)
                return;
            if (MessageBox.Show(Lang.Get("Msg_ClearHistory"), Lang.Get("Msg_ClearHistory_Title"),
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                HistoryList.Items.Clear();
                HistoryFile.Clear();
                ClearResult();
            }
        }

        // ---------- Files ----------

        private void SaveButton_Click(object sender, EventArgs e)
        {
            if (ResultBox.Text == "")
            {
                MessageBox.Show(Lang.Get("Msg_NothingToSave"), Lang.Get("Msg_NothingToSave_Title"),
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = Lang.Get("UI_TextFiles");
            dialog.FileName = Lang.Get("UI_DefaultFileName");
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(dialog.FileName, ResultBox.Text);
                MessageBox.Show(string.Format(Lang.Get("Msg_Saved"), dialog.FileName), Lang.Get("Msg_Saved_Title"),
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void OpenButton_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = Lang.Get("UI_TextFiles");
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                ClearResult();
                HistoryList.ClearSelected();
                ResultBox.Text = File.ReadAllText(dialog.FileName);
            }
        }

        private void AboutButton_Click(object sender, EventArgs e)
        {
            MessageBox.Show(Lang.Get("Msg_About"), Lang.Get("Msg_About_Title"),
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}