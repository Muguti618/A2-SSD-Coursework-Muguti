namespace A2SSDCourswork_Muguti
{
    partial class ViewStaff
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.ViewStafflbl = new System.Windows.Forms.Label();
            this.staffGridView = new System.Windows.Forms.DataGridView();
            this.roleFilterCB = new System.Windows.Forms.ComboBox();
            this.statusFilterCB = new System.Windows.Forms.ComboBox();
            this.filterBtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.staffGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // ViewStafflbl
            // 
            this.ViewStafflbl.AutoSize = true;
            this.ViewStafflbl.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ViewStafflbl.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ViewStafflbl.Location = new System.Drawing.Point(235, 15);
            this.ViewStafflbl.Name = "ViewStafflbl";
            this.ViewStafflbl.Size = new System.Drawing.Size(111, 26);
            this.ViewStafflbl.TabIndex = 0;
            this.ViewStafflbl.Text = "View Staff";
            // 
            // staffGridView
            // 
            this.staffGridView.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.staffGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.InactiveBorder;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft YaHei", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.GreenYellow;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.staffGridView.DefaultCellStyle = dataGridViewCellStyle2;
            this.staffGridView.GridColor = System.Drawing.Color.Crimson;
            this.staffGridView.Location = new System.Drawing.Point(16, 90);
            this.staffGridView.Name = "staffGridView";
            this.staffGridView.RowTemplate.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.staffGridView.Size = new System.Drawing.Size(597, 344);
            this.staffGridView.TabIndex = 1;
            this.staffGridView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.staffGridView_CellContentClick);
            // 
            // roleFilterCB
            // 
            this.roleFilterCB.FormattingEnabled = true;
            this.roleFilterCB.Location = new System.Drawing.Point(96, 54);
            this.roleFilterCB.Name = "roleFilterCB";
            this.roleFilterCB.Size = new System.Drawing.Size(121, 21);
            this.roleFilterCB.TabIndex = 2;
            this.roleFilterCB.Text = "Filter Roles";
            // 
            // statusFilterCB
            // 
            this.statusFilterCB.FormattingEnabled = true;
            this.statusFilterCB.Location = new System.Drawing.Point(240, 54);
            this.statusFilterCB.Name = "statusFilterCB";
            this.statusFilterCB.Size = new System.Drawing.Size(121, 21);
            this.statusFilterCB.TabIndex = 3;
            this.statusFilterCB.Text = "Filter Status";
            this.statusFilterCB.SelectedIndexChanged += new System.EventHandler(this.statusFilterCB_SelectedIndexChanged);
            // 
            // filterBtn
            // 
            this.filterBtn.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.filterBtn.Location = new System.Drawing.Point(379, 47);
            this.filterBtn.Name = "filterBtn";
            this.filterBtn.Size = new System.Drawing.Size(76, 31);
            this.filterBtn.TabIndex = 4;
            this.filterBtn.Text = "Filter";
            this.filterBtn.UseVisualStyleBackColor = true;
            this.filterBtn.Click += new System.EventHandler(this.filterBtn_Click_1);
            // 
            // ViewStaff
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(119)))), ((int)(((byte)(242)))));
            this.Controls.Add(this.filterBtn);
            this.Controls.Add(this.statusFilterCB);
            this.Controls.Add(this.roleFilterCB);
            this.Controls.Add(this.staffGridView);
            this.Controls.Add(this.ViewStafflbl);
            this.Name = "ViewStaff";
            this.Size = new System.Drawing.Size(626, 451);
            this.Load += new System.EventHandler(this.ViewStaff_Load);
            ((System.ComponentModel.ISupportInitialize)(this.staffGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label ViewStafflbl;
        private System.Windows.Forms.DataGridView staffGridView;
        private System.Windows.Forms.ComboBox roleFilterCB;
        private System.Windows.Forms.ComboBox statusFilterCB;
        private System.Windows.Forms.Button filterBtn;
    }
}
