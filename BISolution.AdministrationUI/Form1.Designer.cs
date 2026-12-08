
namespace BISolution.AdministrationUI
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.backupAllButton = new System.Windows.Forms.Button();
            this.synchronizeAllButton = new System.Windows.Forms.Button();
            this.backupButton = new System.Windows.Forms.Button();
            this.synchronizationButton = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.typesComboBox = new System.Windows.Forms.ComboBox();
            this.excelBackupButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // backupAllButton
            // 
            this.backupAllButton.Location = new System.Drawing.Point(12, 85);
            this.backupAllButton.Name = "backupAllButton";
            this.backupAllButton.Size = new System.Drawing.Size(217, 23);
            this.backupAllButton.TabIndex = 0;
            this.backupAllButton.Text = "Сохранить все данные из Clickhouse";
            this.backupAllButton.UseVisualStyleBackColor = true;
            this.backupAllButton.Click += new System.EventHandler(this.backupAllButton_Click);
            // 
            // synchronizeAllButton
            // 
            this.synchronizeAllButton.Location = new System.Drawing.Point(235, 85);
            this.synchronizeAllButton.Name = "synchronizeAllButton";
            this.synchronizeAllButton.Size = new System.Drawing.Size(252, 23);
            this.synchronizeAllButton.TabIndex = 1;
            this.synchronizeAllButton.Text = "Синхронизировать все сущности";
            this.synchronizeAllButton.UseVisualStyleBackColor = true;
            this.synchronizeAllButton.Click += new System.EventHandler(this.synchronizeAllButton_Click);
            // 
            // backupButton
            // 
            this.backupButton.Location = new System.Drawing.Point(12, 56);
            this.backupButton.Name = "backupButton";
            this.backupButton.Size = new System.Drawing.Size(156, 23);
            this.backupButton.TabIndex = 3;
            this.backupButton.Text = "Сохранить из Clickhouse";
            this.backupButton.UseVisualStyleBackColor = true;
            this.backupButton.Click += new System.EventHandler(this.backupButton_Click);
            // 
            // synchronizationButton
            // 
            this.synchronizationButton.Location = new System.Drawing.Point(336, 56);
            this.synchronizationButton.Name = "synchronizationButton";
            this.synchronizationButton.Size = new System.Drawing.Size(151, 23);
            this.synchronizationButton.TabIndex = 4;
            this.synchronizationButton.Text = "Синхронизировать";
            this.synchronizationButton.UseVisualStyleBackColor = true;
            this.synchronizationButton.Click += new System.EventHandler(this.synchronizationButton_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(63, 15);
            this.label1.TabIndex = 5;
            this.label1.Text = "Сущность";
            // 
            // typesComboBox
            // 
            this.typesComboBox.FormattingEnabled = true;
            this.typesComboBox.Location = new System.Drawing.Point(12, 27);
            this.typesComboBox.Name = "typesComboBox";
            this.typesComboBox.Size = new System.Drawing.Size(475, 23);
            this.typesComboBox.TabIndex = 6;
            // 
            // excelBackupButton
            // 
            this.excelBackupButton.Location = new System.Drawing.Point(174, 56);
            this.excelBackupButton.Name = "excelBackupButton";
            this.excelBackupButton.Size = new System.Drawing.Size(156, 23);
            this.excelBackupButton.TabIndex = 7;
            this.excelBackupButton.Text = "Сохранить из Excel";
            this.excelBackupButton.UseVisualStyleBackColor = true;
            this.excelBackupButton.Click += new System.EventHandler(this.excelBackupButton_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(499, 119);
            this.Controls.Add(this.excelBackupButton);
            this.Controls.Add(this.typesComboBox);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.synchronizationButton);
            this.Controls.Add(this.backupButton);
            this.Controls.Add(this.synchronizeAllButton);
            this.Controls.Add(this.backupAllButton);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "Form1";
            this.Text = "Панель администрирования";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button backupAllButton;
        private System.Windows.Forms.Button synchronizeAllButton;
        private System.Windows.Forms.Button backupButton;
        private System.Windows.Forms.Button synchronizationButton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox typesComboBox;
        private System.Windows.Forms.Button excelBackupButton;
    }
}

