using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using HouseAgentSystem.DBL;
using HouseAgentSystem.Model;

namespace HouseAgentSystem.UI
{
    /// <summary>
    /// 通用录入 / 修改对话框：按字段元数据自动生成控件。
    /// 外键字段自动变成下拉框，选的是客户名 / 小区名 / 姓名，不是编号。
    /// </summary>
    public class EditDialog : Form
    {
        private readonly EntityDef def;
        private readonly DataRow row;
        private readonly Dictionary<string, Control> inputs = new Dictionary<string, Control>();
        private readonly Dictionary<string, DateTimePicker> pickers = new Dictionary<string, DateTimePicker>();
        private readonly Dictionary<string, CheckBox> dateEnablers = new Dictionary<string, CheckBox>();

        public EditDialog(EntityDef def, DataRow row)
        {
            this.def = def;
            this.row = row;

            Text = (row == null ? "新增 - " : "修改 - ") + def.Title;
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Font = UiTheme.BaseFont;
            BackColor = Color.White;
            ClientSize = new Size(560, 40 + def.Fields.Count * 44 + 58);

            TableLayoutPanel tp = new TableLayoutPanel();
            tp.Dock = DockStyle.Top;
            tp.ColumnCount = 2;
            tp.Padding = new Padding(18, 14, 18, 6);
            tp.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140));
            tp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            tp.Height = def.Fields.Count * 44 + 24;
            tp.RowCount = def.Fields.Count;

            int i = 0;
            foreach (FieldDef f in def.Fields)
            {
                tp.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));

                Label lb = new Label();
                lb.Text = f.Caption + (f.Required ? " *" : "");
                lb.TextAlign = ContentAlignment.MiddleLeft;
                lb.Dock = DockStyle.Fill;
                tp.Controls.Add(lb, 0, i);

                Control c = CreateInput(f);
                c.Dock = DockStyle.Fill;
                c.Margin = new Padding(4, 8, 4, 8);
                tp.Controls.Add(c, 1, i);

                inputs[f.Column] = c;
                i++;
            }
            Controls.Add(tp);

            Panel bottom = new Panel();
            bottom.Dock = DockStyle.Bottom;
            bottom.Height = 60;
            bottom.BackColor = Color.White;
            Button ok = UiTheme.PrimaryButton("确定", null, 100, 38);
            ok.Location = new Point(ClientSize.Width - 240, 12);
            ok.Click += new EventHandler(OnOk);
            Button cancel = UiTheme.PlainButton("取消", null, 100, 38, null);
            cancel.DialogResult = DialogResult.Cancel;
            cancel.Location = new Point(ClientSize.Width - 128, 12);
            bottom.Controls.Add(ok);
            bottom.Controls.Add(cancel);
            Controls.Add(bottom);
            AcceptButton = ok;
            CancelButton = cancel;

            // 打开对话框时焦点直接落在第一个可填字段上（编号是只读的，跳过）
            Shown += delegate
            {
                foreach (FieldDef f in def.Fields)
                {
                    if (f.ReadOnly) continue;
                    Control first = inputs[f.Column];
                    if (first.CanFocus)
                    {
                        first.Focus();
                        break;
                    }
                }
            };
        }

        private Control CreateInput(FieldDef f)
        {
            object val = (row == null) ? null : row[f.Column];

            if (f.Kind == FieldKind.DateTime)
            {
                DateTimePicker dp = new DateTimePicker();
                dp.Format = DateTimePickerFormat.Custom;
                dp.CustomFormat = "yyyy-MM-dd HH:mm";
                dp.Value = (val != null && val != DBNull.Value) ? Convert.ToDateTime(val) : DateTime.Now;
                pickers[f.Column] = dp;

                if (!f.Required)
                {
                    Panel p = new Panel();
                    CheckBox cb = new CheckBox();
                    cb.Text = "填写";
                    cb.AutoSize = true;
                    cb.Location = new Point(2, 10);
                    cb.Checked = val != null && val != DBNull.Value;
                    dp.Location = new Point(72, 5);
                    dp.Width = 260;
                    dp.Enabled = cb.Checked;
                    cb.CheckedChanged += delegate { dp.Enabled = cb.Checked; };
                    p.Controls.Add(cb);
                    p.Controls.Add(dp);
                    dateEnablers[f.Column] = cb;
                    return p;
                }
                return dp;
            }

            if (f.Kind == FieldKind.Combo)
            {
                ComboBox cb = new ComboBox();
                cb.DropDownStyle = ComboBoxStyle.DropDownList;
                if (f.LookupSql != null)
                {
                    DataTable dt = DBHelper.ExecuteDataTable(f.LookupSql);
                    cb.DataSource = dt;
                    cb.DisplayMember = "d";
                    cb.ValueMember = "v";
                    if (val != null && val != DBNull.Value) cb.SelectedValue = Convert.ToInt32(val);
                    if (cb.SelectedIndex < 0 && dt.Rows.Count > 0) cb.SelectedIndex = 0;
                }
                else
                {
                    cb.Items.AddRange(f.ComboItems);
                    if (val != null && val != DBNull.Value) cb.SelectedItem = Convert.ToString(val);
                    if (cb.SelectedIndex < 0 && cb.Items.Count > 0) cb.SelectedIndex = 0;
                }
                return cb;
            }

            TextBox tb = new TextBox();
            if (val != null && val != DBNull.Value)
            {
                if (f.Kind == FieldKind.Decimal)
                {
                    tb.Text = Convert.ToDecimal(val).ToString(f.Scale > 0 ? "0." + new string('0', f.Scale) : "0");
                }
                else
                {
                    tb.Text = Convert.ToString(val);
                }
            }
            if (f.MaxLength > 0) tb.MaxLength = f.MaxLength;
            if (f.ReadOnly) tb.ReadOnly = true;
            return tb;
        }

        private void OnOk(object sender, EventArgs e)
        {
            foreach (FieldDef f in def.Fields)
            {
                if (f.ReadOnly) continue;
                if (f.Kind == FieldKind.Combo || f.Kind == FieldKind.DateTime) continue;

                Control c = inputs[f.Column];
                string s = ((TextBox)c).Text.Trim();

                if (s.Length == 0)
                {
                    if (f.Required)
                    {
                        ShowWarn(c, "「" + f.Caption + "」不能为空。");
                        return;
                    }
                    continue;
                }
                if (f.Kind == FieldKind.Decimal)
                {
                    decimal d;
                    if (!decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out d))
                    {
                        ShowWarn(c, "「" + f.Caption + "」要填数字，例如 88 或 88.5。");
                        return;
                    }
                }
                else if (f.Kind == FieldKind.Int)
                {
                    int n;
                    if (!int.TryParse(s, out n))
                    {
                        ShowWarn(c, "「" + f.Caption + "」要填整数。");
                        return;
                    }
                }
                if (f.ExactLength > 0)
                {
                    bool digitsOk = true;
                    if (f.DigitsOnly)
                    {
                        foreach (char ch in s)
                        {
                            if (ch < '0' || ch > '9') { digitsOk = false; break; }
                        }
                    }
                    if (s.Length != f.ExactLength || !digitsOk)
                    {
                        ShowWarn(c, "「" + f.Caption + "」必须是 " + f.ExactLength + " 位" + (f.DigitsOnly ? "数字" : "字符") + "。");
                        return;
                    }
                }
            }
            DialogResult = DialogResult.OK;
            Close();
        }

        private static void ShowWarn(Control c, string message)
        {
            MessageBox.Show(message, "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            c.Focus();
            TextBox tb = c as TextBox;
            if (tb != null) tb.SelectAll();
        }

        /// <summary>取界面上填的值，键是列名；主键等只读字段不返回。</summary>
        public Dictionary<string, object> GetValues()
        {
            Dictionary<string, object> dict = new Dictionary<string, object>();
            foreach (FieldDef f in def.Fields)
            {
                if (f.ReadOnly) continue;
                Control c = inputs[f.Column];
                object v;

                if (f.Kind == FieldKind.DateTime)
                {
                    CheckBox en;
                    if (dateEnablers.TryGetValue(f.Column, out en) && !en.Checked) v = null;
                    else v = pickers[f.Column].Value;
                }
                else if (f.Kind == FieldKind.Combo)
                {
                    ComboBox cb = (ComboBox)c;
                    v = (f.LookupSql != null)
                        ? (cb.SelectedValue == null ? null : (object)Convert.ToInt32(cb.SelectedValue))
                        : (cb.SelectedItem == null ? null : (object)Convert.ToString(cb.SelectedItem));
                }
                else
                {
                    string s = ((TextBox)c).Text.Trim();
                    if (s.Length == 0) v = null;
                    else if (f.Kind == FieldKind.Int) v = int.Parse(s);
                    else if (f.Kind == FieldKind.Decimal) v = decimal.Parse(s, NumberStyles.Number, CultureInfo.InvariantCulture);
                    else v = s;
                }
                dict[f.Column] = v;
            }
            return dict;
        }
    }
}
