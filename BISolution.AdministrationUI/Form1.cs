using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BISolution.AdministrationUI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void backupAllButton_Click(object sender, EventArgs e)
        {
            using (var dialog = new FolderBrowserDialog())
            {
                var result = dialog.ShowDialog();

                if (result == DialogResult.OK && !string.IsNullOrWhiteSpace(dialog.SelectedPath))
                {
                    UseCases.Features.Backuper.BackupClickhouse(dialog.SelectedPath);
                    MessageBox.Show("Файлы сохранены");
                }
                else
                {
                    MessageBox.Show("Требуется выбрать каталог для сохранения");
                    return;
                }
            }
        }

        private void synchronizeAllButton_Click(object sender, EventArgs e)
        {
            UseCases.Features.Synchronizer.Synchronize();
            MessageBox.Show("Синхронизация выполнена успешно");
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            var types = UseCases.ApplicationContext.StoragesTypes;

            foreach (var type in types)
            {
                typesComboBox.Items.Add(type.FullName);
            }

        }

        private void backupButton_Click(object sender, EventArgs e)
        {
            if (typesComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Требуется выбрать тип");
                return;
            }

            var type = typesComboBox.SelectedItem.ToString();

            using (var dialog = new SaveFileDialog())
            {
                dialog.Filter = "JSON file | *.json";
                dialog.FileName = $"{type}.json";
                var result = dialog.ShowDialog();

                if (result == DialogResult.OK && !string.IsNullOrWhiteSpace(dialog.FileName))
                {
                    MessageBox.Show(Path.GetFullPath(dialog.FileName));
                    UseCases.Features.Backuper.BackupClickhouse(type, Path.GetFullPath(dialog.FileName));
                }
                else
                {
                    MessageBox.Show("Требуется выбрать каталог для сохранения");
                    return;
                }
                MessageBox.Show("Сохранено");
            }

        }

        private void synchronizationButton_Click(object sender, EventArgs e)
        {
            if (typesComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Требуется выбрать тип");
                return;
            }

            var type = typesComboBox.SelectedItem.ToString();

            UseCases.Features.Synchronizer.Synchronize(type);
        }

        private void excelBackupButton_Click(object sender, EventArgs e)
        {
            if (typesComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Требуется выбрать тип");
                return;
            }

            var type = typesComboBox.SelectedItem.ToString();

            using (var dialog = new SaveFileDialog())
            {
                dialog.Filter = "JSON file | *.json";
                dialog.FileName = $"{type}.json";
                var result = dialog.ShowDialog();

                if (result == DialogResult.OK && !string.IsNullOrWhiteSpace(dialog.FileName))
                {
                    MessageBox.Show(Path.GetFullPath(dialog.FileName));
                    UseCases.Features.Backuper.BackupExcel(type, Path.GetFullPath(dialog.FileName));
                }
                else
                {
                    MessageBox.Show("Требуется выбрать каталог для сохранения");
                    return;
                }
                MessageBox.Show("Сохранено");
            }
        }
    }
}
