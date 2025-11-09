namespace CRUDWinFormsMVP.Views
{
    partial class PetView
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
            label1 = new Label();
            panel1 = new Panel();
            btnClose = new Button();
            tabControl1 = new TabControl();
            tabSearch = new TabPage();
            btnDelete = new Button();
            btnEdit = new Button();
            btnAddNew = new Button();
            dataGridView1 = new DataGridView();
            panel2 = new Panel();
            btnSearch = new Button();
            txtSearch = new TextBox();
            label2 = new Label();
            tabDetails = new TabPage();
            txtPetColour = new TextBox();
            label6 = new Label();
            txtPetType = new TextBox();
            label5 = new Label();
            txtPetName = new TextBox();
            label4 = new Label();
            txtPetId = new TextBox();
            btnCancel = new Button();
            btnSave = new Button();
            label3 = new Label();
            panel1.SuspendLayout();
            tabControl1.SuspendLayout();
            tabSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel2.SuspendLayout();
            tabDetails.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F);
            label1.Location = new Point(49, 9);
            label1.Name = "label1";
            label1.Size = new Size(65, 32);
            label1.TabIndex = 0;
            label1.Text = "PETS";
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(btnClose);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 51);
            panel1.TabIndex = 1;
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Font = new Font("Segoe UI", 12F);
            btnClose.Location = new Point(754, 6);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(39, 39);
            btnClose.TabIndex = 3;
            btnClose.Text = "X";
            btnClose.UseVisualStyleBackColor = true;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabSearch);
            tabControl1.Controls.Add(tabDetails);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 51);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(800, 399);
            tabControl1.TabIndex = 2;
            // 
            // tabSearch
            // 
            tabSearch.Controls.Add(btnDelete);
            tabSearch.Controls.Add(btnEdit);
            tabSearch.Controls.Add(btnAddNew);
            tabSearch.Controls.Add(dataGridView1);
            tabSearch.Controls.Add(panel2);
            tabSearch.Location = new Point(4, 29);
            tabSearch.Name = "tabSearch";
            tabSearch.Padding = new Padding(3);
            tabSearch.Size = new Size(792, 366);
            tabSearch.TabIndex = 0;
            tabSearch.Text = "Pet List";
            tabSearch.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDelete.Location = new Point(690, 150);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 29);
            btnDelete.TabIndex = 8;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnEdit
            // 
            btnEdit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnEdit.Location = new Point(690, 115);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(94, 29);
            btnEdit.TabIndex = 7;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = true;
            // 
            // btnAddNew
            // 
            btnAddNew.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddNew.Location = new Point(690, 80);
            btnAddNew.Name = "btnAddNew";
            btnAddNew.Size = new Size(94, 29);
            btnAddNew.TabIndex = 6;
            btnAddNew.Text = "Add New";
            btnAddNew.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(33, 78);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(651, 280);
            dataGridView1.TabIndex = 5;
            // 
            // panel2
            // 
            panel2.Controls.Add(btnSearch);
            panel2.Controls.Add(txtSearch);
            panel2.Controls.Add(label2);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(3, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(786, 69);
            panel2.TabIndex = 1;
            // 
            // btnSearch
            // 
            btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSearch.Location = new Point(592, 32);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(94, 29);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // txtSearch
            // 
            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.Location = new Point(30, 32);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(556, 30);
            txtSearch.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(30, 9);
            label2.Name = "label2";
            label2.Size = new Size(77, 20);
            label2.TabIndex = 0;
            label2.Text = "Search Pet";
            // 
            // tabDetails
            // 
            tabDetails.Controls.Add(txtPetColour);
            tabDetails.Controls.Add(label6);
            tabDetails.Controls.Add(txtPetType);
            tabDetails.Controls.Add(label5);
            tabDetails.Controls.Add(txtPetName);
            tabDetails.Controls.Add(label4);
            tabDetails.Controls.Add(txtPetId);
            tabDetails.Controls.Add(btnCancel);
            tabDetails.Controls.Add(btnSave);
            tabDetails.Controls.Add(label3);
            tabDetails.Location = new Point(4, 29);
            tabDetails.Name = "tabDetails";
            tabDetails.Padding = new Padding(3);
            tabDetails.Size = new Size(792, 366);
            tabDetails.TabIndex = 1;
            tabDetails.Text = "Pet Details";
            tabDetails.UseVisualStyleBackColor = true;
            // 
            // txtPetColour
            // 
            txtPetColour.Font = new Font("Segoe UI", 10F);
            txtPetColour.Location = new Point(46, 201);
            txtPetColour.Name = "txtPetColour";
            txtPetColour.Size = new Size(281, 30);
            txtPetColour.TabIndex = 9;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10F);
            label6.Location = new Point(45, 178);
            label6.Name = "label6";
            label6.Size = new Size(80, 23);
            label6.TabIndex = 8;
            label6.Text = "Pet Color";
            // 
            // txtPetType
            // 
            txtPetType.Font = new Font("Segoe UI", 10F);
            txtPetType.Location = new Point(219, 123);
            txtPetType.Name = "txtPetType";
            txtPetType.Size = new Size(108, 30);
            txtPetType.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10F);
            label5.Location = new Point(218, 100);
            label5.Name = "label5";
            label5.Size = new Size(74, 23);
            label5.TabIndex = 6;
            label5.Text = "Pet Type";
            // 
            // txtPetName
            // 
            txtPetName.Font = new Font("Segoe UI", 10F);
            txtPetName.Location = new Point(46, 123);
            txtPetName.Name = "txtPetName";
            txtPetName.Size = new Size(108, 30);
            txtPetName.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F);
            label4.Location = new Point(45, 100);
            label4.Name = "label4";
            label4.Size = new Size(85, 23);
            label4.TabIndex = 4;
            label4.Text = "Pet Name";
            // 
            // txtPetId
            // 
            txtPetId.Font = new Font("Segoe UI", 10F);
            txtPetId.Location = new Point(46, 49);
            txtPetId.Name = "txtPetId";
            txtPetId.Size = new Size(108, 30);
            txtPetId.TabIndex = 3;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(154, 254);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(102, 42);
            btnCancel.TabIndex = 2;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(46, 254);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(102, 42);
            btnSave.TabIndex = 1;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F);
            label3.Location = new Point(45, 26);
            label3.Name = "label3";
            label3.Size = new Size(56, 23);
            label3.TabIndex = 0;
            label3.Text = "Pet ID";
            // 
            // PetView
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(tabControl1);
            Controls.Add(panel1);
            Name = "PetView";
            Text = "PetView";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            tabControl1.ResumeLayout(false);
            tabSearch.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            tabDetails.ResumeLayout(false);
            tabDetails.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Panel panel1;
        private TabControl tabControl1;
        private TabPage tabSearch;
        private TabPage tabDetails;
        private Panel panel2;
        private Button btnSearch;
        private TextBox txtSearch;
        private Label label2;
        private DataGridView dataGridView1;
        private TextBox txtPetColour;
        private Label label6;
        private TextBox txtPetType;
        private Label label5;
        private TextBox txtPetName;
        private Label label4;
        private TextBox txtPetId;
        private Button btnCancel;
        private Button btnSave;
        private Label label3;
        private Button btnDelete;
        private Button btnEdit;
        private Button btnAddNew;
        private Button btnClose;
    }
}