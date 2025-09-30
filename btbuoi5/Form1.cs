using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Text;
using System.Windows.Forms;

namespace btbuoi5
{
    public partial class Form1 : Form
    {
        private string currentFilePath = null;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            foreach (FontFamily font in new InstalledFontCollection().Families)
            {
                toolStripComboBoxFont.Items.Add(font.Name);
            }
            toolStripComboBoxFont.Text = "Tahoma";

            List<int> listSize = new List<int> { 8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72 };
            foreach (var s in listSize)
            {
                toolStripComboBoxSize.Items.Add(s);
            }
            toolStripComboBoxSize.Text = "14";
        }

        private void taoMoiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
            toolStripComboBoxFont.Text = "Tahoma";
            toolStripComboBoxSize.Text = "14";
            richTextBox1.Font = new Font("Tahoma", 14F, FontStyle.Regular);
            currentFilePath = null;
        }

        private void toolStripButtonNew_Click(object sender, EventArgs e)
        {
            taoMoiToolStripMenuItem_Click(sender, e);
        }

        private void moTapTinToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog openDialog = new OpenFileDialog();
            openDialog.Filter = "Rich Text Files|*.rtf|Text Files|*.txt";
            if (openDialog.ShowDialog() == DialogResult.OK)
            {
                richTextBox1.LoadFile(openDialog.FileName);
                currentFilePath = openDialog.FileName;
                toolStripComboBoxFont.Text = richTextBox1.Font.FontFamily.Name;
                toolStripComboBoxSize.Text = richTextBox1.Font.Size.ToString();
            }
        }

        private void toolStripButtonOpen_Click(object sender, EventArgs e)
        {
            moTapTinToolStripMenuItem_Click(sender, e);
        }

        private void luuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath))
            {
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "Rich Text Files|*.rtf|Text Files|*.txt";
                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    richTextBox1.SaveFile(saveDialog.FileName);
                    currentFilePath = saveDialog.FileName;
                    MessageBox.Show("Lưu văn bản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                richTextBox1.SaveFile(currentFilePath);
                MessageBox.Show("Lưu văn bản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void toolStripButtonSave_Click(object sender, EventArgs e)
        {
            luuToolStripMenuItem_Click(sender, e);
        }

        private void fontToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FontDialog fontDlg = new FontDialog();
            fontDlg.ShowColor = true;
            fontDlg.ShowApply = true;
            fontDlg.ShowEffects = true;
            fontDlg.ShowHelp = true;
            if (fontDlg.ShowDialog() != DialogResult.Cancel)
            {
                richTextBox1.ForeColor = fontDlg.Color;
                richTextBox1.Font = fontDlg.Font;
                toolStripComboBoxFont.Text = fontDlg.Font.FontFamily.Name;
                toolStripComboBoxSize.Text = fontDlg.Font.Size.ToString();
            }
        }

        private void toolStripComboBoxFont_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (richTextBox1.SelectionFont != null)
            {
                float size = richTextBox1.SelectionFont.Size;
                Font newFont = new Font(toolStripComboBoxFont.Text, size);
                richTextBox1.SelectionFont = newFont;
            }
        }

        private void toolStripComboBoxSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (richTextBox1.SelectionFont != null)
            {
                float size = float.Parse(toolStripComboBoxSize.Text);
                Font newFont = new Font(richTextBox1.SelectionFont.FontFamily, size);
                richTextBox1.SelectionFont = newFont;
            }
        }

        private void toolStripButtonBold_Click(object sender, EventArgs e)
        {
            if (richTextBox1.SelectionFont != null)
            {
                Font currentFont = richTextBox1.SelectionFont;
                FontStyle newStyle = currentFont.Style ^ FontStyle.Bold;
                richTextBox1.SelectionFont = new Font(currentFont.FontFamily, currentFont.Size, newStyle);
            }
        }

        private void toolStripButtonItalic_Click(object sender, EventArgs e)
        {
            if (richTextBox1.SelectionFont != null)
            {
                Font currentFont = richTextBox1.SelectionFont;
                FontStyle newStyle = currentFont.Style ^ FontStyle.Italic;
                richTextBox1.SelectionFont = new Font(currentFont.FontFamily, currentFont.Size, newStyle);
            }
        }

        private void toolStripButtonUnderline_Click(object sender, EventArgs e)
        {
            if (richTextBox1.SelectionFont != null)
            {
                Font currentFont = richTextBox1.SelectionFont;
                FontStyle newStyle = currentFont.Style ^ FontStyle.Underline;
                richTextBox1.SelectionFont = new Font(currentFont.FontFamily, currentFont.Size, newStyle);
            }
        }
    }
}