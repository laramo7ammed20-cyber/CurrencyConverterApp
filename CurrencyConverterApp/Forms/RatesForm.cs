using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace CurrencyConverterApp.Forms
{
    public partial class RatesForm : Form
    {
        public RatesForm()
        {
            InitializeComponent();

            string folder = @"C:\Users\occ\Desktop\ملفات برمجة مرئية\Data";
            StringBuilder output = new StringBuilder();

            if (Directory.Exists(folder))
            {
                string[] files = Directory.GetFiles(folder, "*.json")
                                          .OrderBy(f => f)
                                          .ToArray();

                foreach (string file in files)
                {
                    output.AppendLine("=== " + Path.GetFileName(file) + " ===");
                    output.AppendLine(File.ReadAllText(file));
                    output.AppendLine();
                }

                if (files.Length == 0)
                    output.AppendLine("لا توجد ملفات JSON داخل المجلد.");
            }
            else
            {
                output.AppendLine("المجلد غير موجود: " + folder);
            }

            TextBox box = new TextBox
            {
                Multiline = true,
                Dock = DockStyle.Fill,
                ScrollBars = ScrollBars.Both,
                WordWrap = false,
                ReadOnly = true,
                Text = output.ToString()
            };

            Controls.Add(box);
        }
    }
}
