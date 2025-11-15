namespace AmigosGymProject
{
    partial class Payments
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Payments));
            this.btnClose = new Guna.UI2.WinForms.Guna2Button();
            this.label_Title = new System.Windows.Forms.Label();
            this.DGV_OverDuePayments = new Guna.UI2.WinForms.Guna2DataGridView();
            this.cms_ = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.makeAPaymentToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.paymentsHistoryToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_OverDuePayments)).BeginInit();
            this.cms_.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.BorderRadius = 30;
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnClose.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnClose.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnClose.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnClose.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Image = global::AmigosGymProject.Properties.Resources.Log;
            this.btnClose.ImageSize = new System.Drawing.Size(50, 50);
            this.btnClose.Location = new System.Drawing.Point(1447, 9);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(62, 58);
            this.btnClose.TabIndex = 28;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // label_Title
            // 
            this.label_Title.BackColor = System.Drawing.Color.Transparent;
            this.label_Title.Font = new System.Drawing.Font("Bookman Old Style", 26F, System.Drawing.FontStyle.Bold);
            this.label_Title.ForeColor = System.Drawing.Color.White;
            this.label_Title.Location = new System.Drawing.Point(40, 9);
            this.label_Title.Name = "label_Title";
            this.label_Title.Size = new System.Drawing.Size(1399, 79);
            this.label_Title.TabIndex = 27;
            this.label_Title.Text = "Amigos Gym";
            this.label_Title.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // DGV_OverDuePayments
            // 
            this.DGV_OverDuePayments.AllowUserToAddRows = false;
            this.DGV_OverDuePayments.AllowUserToDeleteRows = false;
            this.DGV_OverDuePayments.AllowUserToResizeColumns = false;
            this.DGV_OverDuePayments.AllowUserToResizeRows = false;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.White;
            this.DGV_OverDuePayments.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle5;
            this.DGV_OverDuePayments.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DGV_OverDuePayments.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.DGV_OverDuePayments.ColumnHeadersHeight = 30;
            this.DGV_OverDuePayments.ContextMenuStrip = this.cms_;
            this.DGV_OverDuePayments.Cursor = System.Windows.Forms.Cursors.Hand;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.DGV_OverDuePayments.DefaultCellStyle = dataGridViewCellStyle7;
            this.DGV_OverDuePayments.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.DGV_OverDuePayments.Location = new System.Drawing.Point(33, 204);
            this.DGV_OverDuePayments.MultiSelect = false;
            this.DGV_OverDuePayments.Name = "DGV_OverDuePayments";
            this.DGV_OverDuePayments.ReadOnly = true;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DGV_OverDuePayments.RowHeadersDefaultCellStyle = dataGridViewCellStyle8;
            this.DGV_OverDuePayments.RowHeadersVisible = false;
            this.DGV_OverDuePayments.RowHeadersWidth = 62;
            this.DGV_OverDuePayments.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.DGV_OverDuePayments.RowTemplate.Height = 28;
            this.DGV_OverDuePayments.Size = new System.Drawing.Size(1454, 461);
            this.DGV_OverDuePayments.TabIndex = 29;
            this.DGV_OverDuePayments.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.DGV_OverDuePayments.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.DGV_OverDuePayments.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.DGV_OverDuePayments.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.DGV_OverDuePayments.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.DGV_OverDuePayments.ThemeStyle.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.DGV_OverDuePayments.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.DGV_OverDuePayments.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.DGV_OverDuePayments.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.DGV_OverDuePayments.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DGV_OverDuePayments.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.DGV_OverDuePayments.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.DGV_OverDuePayments.ThemeStyle.HeaderStyle.Height = 30;
            this.DGV_OverDuePayments.ThemeStyle.ReadOnly = true;
            this.DGV_OverDuePayments.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.DGV_OverDuePayments.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.DGV_OverDuePayments.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DGV_OverDuePayments.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.DGV_OverDuePayments.ThemeStyle.RowsStyle.Height = 28;
            this.DGV_OverDuePayments.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.DGV_OverDuePayments.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.DGV_OverDuePayments.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.DGV_OverDuePayments_CellFormatting);
            // 
            // cms_
            // 
            this.cms_.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.cms_.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.makeAPaymentToolStripMenuItem,
            this.paymentsHistoryToolStripMenuItem});
            this.cms_.Name = "cms_";
            this.cms_.Size = new System.Drawing.Size(232, 68);
            this.cms_.MouseClick += new System.Windows.Forms.MouseEventHandler(this.cms__MouseClick);
            // 
            // makeAPaymentToolStripMenuItem
            // 
            this.makeAPaymentToolStripMenuItem.Name = "makeAPaymentToolStripMenuItem";
            this.makeAPaymentToolStripMenuItem.Size = new System.Drawing.Size(231, 32);
            this.makeAPaymentToolStripMenuItem.Text = "دفع الواجب الشهري";
            this.makeAPaymentToolStripMenuItem.Click += new System.EventHandler(this.makeAPaymentToolStripMenuItem_Click);
            // 
            // paymentsHistoryToolStripMenuItem
            // 
            this.paymentsHistoryToolStripMenuItem.Name = "paymentsHistoryToolStripMenuItem";
            this.paymentsHistoryToolStripMenuItem.Size = new System.Drawing.Size(231, 32);
            this.paymentsHistoryToolStripMenuItem.Text = "سجلات الدفع";
            this.paymentsHistoryToolStripMenuItem.Click += new System.EventHandler(this.paymentsHistoryToolStripMenuItem_Click);
            // 
            // Payments
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1521, 716);
            this.Controls.Add(this.DGV_OverDuePayments);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.label_Title);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Payments";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Amigos Gym";
            this.Load += new System.EventHandler(this.Payments_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DGV_OverDuePayments)).EndInit();
            this.cms_.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Button btnClose;
        private System.Windows.Forms.Label label_Title;
        private Guna.UI2.WinForms.Guna2DataGridView DGV_OverDuePayments;
        private System.Windows.Forms.ContextMenuStrip cms_;
        private System.Windows.Forms.ToolStripMenuItem makeAPaymentToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem paymentsHistoryToolStripMenuItem;
    }
}