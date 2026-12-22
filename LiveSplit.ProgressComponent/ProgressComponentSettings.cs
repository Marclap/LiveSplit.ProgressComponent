using System;
using System.Drawing;
using System.Windows.Forms;
using System.Xml;

namespace LiveSplit.UI.Components
{
    public class ProgressComponentSettings : UserControl
    {
        private ProgressSettings _settings;
        private LiveSplit.Model.LiveSplitState _state;
        private ColorDialog _colorDialog;

        private GroupBox _grpSplits;
        private TableLayoutPanel _splitsPanel;

        private GroupBox _grpText;
        private CheckBox _chkOverrideText;
        private Button _btnTextColor;

        public ProgressComponentSettings(LiveSplit.Model.LiveSplitState state, ProgressSettings settings)
        {
            _state = state;
            _settings = settings;
            _colorDialog = new ColorDialog();

            this.BackColor = SystemColors.Control;
            this.ForeColor = SystemColors.ControlText;
            this.Font = new Font("Segoe UI", 9);
            this.AutoScroll = false;
            this.MinimumSize = new Size(450, 400);
            this.Padding = new Padding(10);

            BuildUI();
            LoadData();
        }

        private void BuildUI()
        {
            this.SuspendLayout();
            this.AutoScroll = false;
            this.MinimumSize = new Size(450, 500);
            this.Padding = new Padding(10);

            _grpSplits = new GroupBox();
            _grpSplits.Text = "Split Weights:";
            _grpSplits.Dock = DockStyle.Fill;
            this.Controls.Add(_grpSplits);

            _splitsPanel = new TableLayoutPanel();
            _splitsPanel.Dock = DockStyle.Fill;
            _splitsPanel.ColumnCount = 2;
            _splitsPanel.RowCount = 0;
            _splitsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70));
            _splitsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
            _splitsPanel.AutoScroll = true;
            _grpSplits.Controls.Add(_splitsPanel);

            _grpText = new GroupBox();
            _grpText.Text = "Text Color";
            _grpText.Dock = DockStyle.Top;
            _grpText.Height = 80;
            this.Controls.Add(_grpText);

            var textTable = new TableLayoutPanel();
            textTable.Dock = DockStyle.Fill;
            textTable.ColumnCount = 3;
            textTable.RowCount = 2;
            textTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
            textTable.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 35));
            textTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            textTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
            textTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));

            _chkOverrideText = new CheckBox();
            _chkOverrideText.Text = "Override Layout Settings";
            _chkOverrideText.Dock = DockStyle.Fill;
            _chkOverrideText.TextAlign = ContentAlignment.MiddleLeft;
            _chkOverrideText.CheckedChanged += (s, e) => {
                _settings.OverrideTextColor = _chkOverrideText.Checked;
                _btnTextColor.Enabled = _chkOverrideText.Checked;
            };
            textTable.Controls.Add(_chkOverrideText, 0, 0);
            textTable.SetColumnSpan(_chkOverrideText, 3);

            var lblText = new Label();
            lblText.Text = "Color:";
            lblText.Dock = DockStyle.Fill;
            lblText.TextAlign = ContentAlignment.MiddleLeft;
            textTable.Controls.Add(lblText, 0, 1);

            _btnTextColor = new Button();
            _btnTextColor.Size = new Size(30, 22);
            _btnTextColor.FlatStyle = FlatStyle.Flat;
            _btnTextColor.FlatAppearance.BorderSize = 1;
            _btnTextColor.Click += (s, e) => PickColor(_settings.TextColor, c => {
                _settings.TextColor = c;
                _btnTextColor.BackColor = c;
            });
            textTable.Controls.Add(_btnTextColor, 1, 1);

            _grpText.Controls.Add(textTable);

            this.ResumeLayout();
        }

        private void LoadData()
        {
            _chkOverrideText.Checked = _settings.OverrideTextColor;
            _btnTextColor.Enabled = _settings.OverrideTextColor;
            _btnTextColor.BackColor = _settings.TextColor;

            _splitsPanel.Controls.Clear();
            _splitsPanel.RowCount = 0;
            _splitsPanel.RowStyles.Clear();

            if (_state?.Run != null)
            {
                foreach (var segment in _state.Run)
                    AddSplitRow(segment.Name);
            }
            else
            {
                var lbl = new Label();
                lbl.Text = "No run loaded. Load a split file in LiveSplit first.";
                lbl.ForeColor = Color.Gray;
                lbl.AutoSize = true;
                _splitsPanel.Controls.Add(lbl, 0, 0);
                _splitsPanel.SetColumnSpan(lbl, 2);
                _splitsPanel.RowCount = 1;
            }
        }

        private void AddSplitRow(string splitName)
        {
            int row = _splitsPanel.RowCount;

            var lbl = new Label();
            lbl.Text = splitName;
            lbl.Dock = DockStyle.Fill;
            lbl.TextAlign = ContentAlignment.MiddleLeft;
            lbl.AutoEllipsis = true;
            lbl.Margin = new Padding(5, 3, 5, 3);
            _splitsPanel.Controls.Add(lbl, 0, row);

            var txt = new TextBox();
            txt.Dock = DockStyle.Fill;
            txt.Tag = splitName;
            txt.Text = "0";
            txt.Margin = new Padding(5, 3, 5, 3);
            if (_settings.SplitWeights.ContainsKey(splitName))
                txt.Text = _settings.SplitWeights[splitName].ToString();

            txt.Leave += (s, e) => {
                if (double.TryParse(txt.Text, out double val))
                    _settings.SplitWeights[txt.Tag.ToString()] = val;
            };

            _splitsPanel.Controls.Add(txt, 1, row);
            _splitsPanel.RowCount++;
            _splitsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
        }

        private void PickColor(Color current, Action<Color> setter)
        {
            _colorDialog.Color = current;
            if (_colorDialog.ShowDialog() == DialogResult.OK)
                setter(_colorDialog.Color);
        }

        public void SetSettings(XmlNode settings)
        {
            _settings.SetSettings(settings);
            LoadData();
        }

        public XmlNode GetSettings(XmlDocument document)
        {
            _settings.OverrideTextColor = _chkOverrideText.Checked;
            return _settings.GetSettings(document);
        }
    }
}
