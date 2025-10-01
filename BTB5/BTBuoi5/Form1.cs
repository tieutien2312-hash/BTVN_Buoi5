using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTBuoi5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private string currentFile = string.Empty;
        private bool isNewFile = true;

        private void Form1_Load(object sender, EventArgs e)
        {
            tSCmbFont.Text = "Tahoma";
            tSCmbSize.Text = "14";
            foreach (FontFamily font in new InstalledFontCollection().Families)
            {
                tSCmbFont.Items.Add(font.Name);
            }
            List<int> listSize = new List<int> { 8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72 };
            foreach (var s in listSize)
            {
                tSCmbSize.Items.Add(s);
            }
            richText.Font = new Font("Tahoma", 14);
        }

        private void MenuDinhDang_Click(object sender, EventArgs e)
        {
            FontDialog fontDlg = new FontDialog();
            fontDlg.ShowColor = true;
            fontDlg.ShowApply = true;
            fontDlg.ShowEffects = true;
            fontDlg.ShowHelp = true;
            if (fontDlg.ShowDialog() != DialogResult.Cancel)
            {
                richText.ForeColor = fontDlg.Color;
                richText.Font = fontDlg.Font;
            }
        }

        private void menuNew_Click(object sender, EventArgs e)
        {
            richText.Clear();
            tSCmbFont.SelectedItem = "Tahoma";
            tSCmbSize.SelectedItem = 14;
            richText.Font = new Font("Tahoma", 14);

            currentFile = string.Empty;
            isNewFile = true;
        }

        private void menuOpen_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Rich Text File (*.rtf)|*.rtf|Text File (*.txt)|*.txt";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                if (Path.GetExtension(ofd.FileName).ToLower() == ".rtf")
                    richText.LoadFile(ofd.FileName);
                else
                    richText.Text = File.ReadAllText(ofd.FileName);

                currentFile = ofd.FileName;
                isNewFile = false;
            }
        }

        private void menuSave_Click(object sender, EventArgs e)
        {
            if (isNewFile || string.IsNullOrEmpty(currentFile))
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "Rich Text File (*.rtf)|*.rtf";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    richText.SaveFile(sfd.FileName);
                    currentFile = sfd.FileName;
                    isNewFile = false;
                    MessageBox.Show("Lưu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                // Lưu đè vào file đang mở
                if (Path.GetExtension(currentFile).ToLower() == ".rtf")
                    richText.SaveFile(currentFile);
                else
                    File.WriteAllText(currentFile, richText.Text);

                MessageBox.Show("Lưu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void tSBtnBold_Click(object sender, EventArgs e)
        {
            if (richText.SelectionFont != null)
            {
                Font currentFont = richText.SelectionFont;
                FontStyle newStyle = currentFont.Style ^ FontStyle.Bold;
                richText.SelectionFont = new Font(currentFont, newStyle);
            }
        }

        private void tSBtnIta_Click(object sender, EventArgs e)
        {
            if (richText.SelectionFont != null)
            {
                Font currentFont = richText.SelectionFont;
                FontStyle newStyle = currentFont.Style ^ FontStyle.Italic;
                richText.SelectionFont = new Font(currentFont, newStyle);
            }
        }

        private void tSBtnU_Click(object sender, EventArgs e)
        {
            if (richText.SelectionFont != null)
            {
                Font currentFont = richText.SelectionFont;
                FontStyle newStyle = currentFont.Style ^ FontStyle.Underline;
                richText.SelectionFont = new Font(currentFont, newStyle);
            }
        }

        private void tSBtnNew_Click(object sender, EventArgs e)
        {
            richText.Clear();
            tSCmbFont.SelectedItem = "Tahoma";
            tSCmbSize.SelectedItem = 14;
            richText.Font = new Font("Tahoma", 14);

            currentFile = string.Empty;
            isNewFile = true;
        }

        private void tSBtnSave_Click(object sender, EventArgs e)
        {
            if (isNewFile || string.IsNullOrEmpty(currentFile))
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "Rich Text File (*.rtf)|*.rtf";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    richText.SaveFile(sfd.FileName);
                    currentFile = sfd.FileName;
                    isNewFile = false;
                    MessageBox.Show("Lưu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                // Lưu đè vào file đang mở
                if (Path.GetExtension(currentFile).ToLower() == ".rtf")
                    richText.SaveFile(currentFile);
                else
                    File.WriteAllText(currentFile, richText.Text);

                MessageBox.Show("Lưu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }

        private void tSCmbFont_SelectedIndexChanged(object sender, EventArgs e)
        {
            ChangeFont();
        }

        private void ChangeFont()
        {
            if (tSCmbFont.SelectedItem != null && tSCmbSize.SelectedItem != null)
            {
                string fontName = tSCmbFont.SelectedItem.ToString();
                float fontSize = float.Parse(tSCmbSize.SelectedItem.ToString());

                // Nếu có văn bản đang bôi đen thì áp dụng cho selection
                if (richText.SelectionLength > 0)
                {
                    richText.SelectionFont = new Font(fontName, fontSize, richText.SelectionFont?.Style ?? FontStyle.Regular);
                }
                else
                {
                    // Nếu chưa chọn gì, thì áp dụng cho text sắp nhập
                    richText.Font = new Font(fontName, fontSize);
                }
            }
        }

        private void tSCmbSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            ChangeFont();
        }

        private void MenuExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void richText_SelectionChanged(object sender, EventArgs e)
        {
            if (richText.SelectionFont != null)
            {
                // Đồng bộ ComboBox Font
                tSCmbFont.SelectedItem = richText.SelectionFont.FontFamily.Name;

                // Đồng bộ ComboBox Size
                tSCmbSize.SelectedItem = (int)richText.SelectionFont.Size;
            }
        }
    }
}
