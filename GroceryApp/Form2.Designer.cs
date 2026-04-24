namespace GroceryApp
{
    partial class Form2
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ListBox listBoxGroceries;
        private System.Windows.Forms.ComboBox cmbProduct;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Button btnSignOut;
        private System.Windows.Forms.Label lblTitle;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.listBoxGroceries = new System.Windows.Forms.ListBox();
            this.cmbProduct = new System.Windows.Forms.ComboBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnRemove = new System.Windows.Forms.Button();
            this.btnSignOut = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.groupBoxList = new System.Windows.Forms.GroupBox();
            this.panelActions = new System.Windows.Forms.Panel();
            this.lblCount = new System.Windows.Forms.Label();
            this.tableLayoutPanel1.SuspendLayout();
            this.groupBoxList.SuspendLayout();
            this.panelActions.SuspendLayout();
            this.SuspendLayout();
             
            // tableLayoutPanel1
             
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(10);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(620, 420);
            this.tableLayoutPanel1.TabIndex = 99;
             
            // groupBoxList
             
            this.groupBoxList.Controls.Add(this.listBoxGroceries);
            this.groupBoxList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBoxList.Location = new System.Drawing.Point(12, 12);
            this.groupBoxList.Margin = new System.Windows.Forms.Padding(12);
            this.groupBoxList.Name = "groupBoxList";
            this.groupBoxList.Padding = new System.Windows.Forms.Padding(10);
            this.groupBoxList.Size = new System.Drawing.Size(348, 396);
            this.groupBoxList.TabIndex = 0;
            this.groupBoxList.TabStop = false;
            this.groupBoxList.Text = "Items";
             
            // listBoxGroceries
             
            this.listBoxGroceries.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listBoxGroceries.FormattingEnabled = true;
            this.listBoxGroceries.ItemHeight = 15;
            this.listBoxGroceries.Location = new System.Drawing.Point(10, 26);
            this.listBoxGroceries.Name = "listBoxGroceries";
            this.listBoxGroceries.Size = new System.Drawing.Size(328, 360);
            this.listBoxGroceries.TabIndex = 1;
             
            // panelActions
             
            this.panelActions.Controls.Add(this.lblTitle);
            this.panelActions.Controls.Add(this.lblCategory);
            this.panelActions.Controls.Add(this.cmbCategory);
            this.panelActions.Controls.Add(this.lblProductName);
            this.panelActions.Controls.Add(this.txtProductName);
            this.panelActions.Controls.Add(this.cmbProduct);
            this.panelActions.Controls.Add(this.lblQuantity);
            this.panelActions.Controls.Add(this.nudQuantity);
            this.panelActions.Controls.Add(this.txtPrice);
            this.panelActions.Controls.Add(this.btnAdd);
            this.panelActions.Controls.Add(this.btnEdit);
            this.panelActions.Controls.Add(this.btnUpdate);
            this.panelActions.Controls.Add(this.btnRemove);
            this.panelActions.Controls.Add(this.btnSignOut);
            this.panelActions.Controls.Add(this.lblCount);
            this.panelActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelActions.Location = new System.Drawing.Point(372, 12);
            this.panelActions.Margin = new System.Windows.Forms.Padding(12);
            this.panelActions.Name = "panelActions";
            this.panelActions.Size = new System.Drawing.Size(236, 396);
            this.panelActions.TabIndex = 1;
             
            // lblTitle
             
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTitle.Location = new System.Drawing.Point(6, 6);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(138, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Grocery List";
             
            // lblCategory
            this.lblCategory = new System.Windows.Forms.Label();
            this.lblCategory.AutoSize = true;
            this.lblCategory.Location = new System.Drawing.Point(6, 40);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(55, 15);
            this.lblCategory.Text = "Category";

            // cmbCategory
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.cmbCategory.Location = new System.Drawing.Point(6, 58);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(220, 23);
            this.cmbCategory.TabIndex = 2;
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;

            // lblProductName
            this.lblProductName = new System.Windows.Forms.Label();
            this.lblProductName.AutoSize = true;
            this.lblProductName.Location = new System.Drawing.Point(6, 84);
            this.lblProductName.Name = "lblProductName";
            this.lblProductName.Size = new System.Drawing.Size(80, 15);
            this.lblProductName.Text = "Product name";

            // txtProductName
            this.txtProductName = new System.Windows.Forms.TextBox();
            this.txtProductName.Location = new System.Drawing.Point(6, 102);
            this.txtProductName.Name = "txtProductName";
            this.txtProductName.Size = new System.Drawing.Size(220, 23);
            this.txtProductName.TabIndex = 3;

            // txtNewItem
             
            this.cmbProduct.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbProduct.Location = new System.Drawing.Point(6, 50);
            this.cmbProduct.Name = "cmbProduct";
            this.cmbProduct.Size = new System.Drawing.Size(220, 23);
            this.cmbProduct.TabIndex = 2;
            this.cmbProduct.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;

            // lblQuantity
            this.lblQuantity = new System.Windows.Forms.Label();
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Location = new System.Drawing.Point(6, 132);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(52, 15);
            this.lblQuantity.Text = "Quantity";

            // nudQuantity
            this.nudQuantity = new System.Windows.Forms.NumericUpDown();
            this.nudQuantity.Location = new System.Drawing.Point(6, 150);
            this.nudQuantity.Minimum = new decimal(new int[] {1,0,0,0});
            this.nudQuantity.Maximum = new decimal(new int[] {1000,0,0,0});
            this.nudQuantity.Value = new decimal(new int[] {1,0,0,0});
            this.nudQuantity.Size = new System.Drawing.Size(60, 23);
            this.nudQuantity.TabIndex = 4;
            // btnAdd

            this.btnAdd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAdd.Location = new System.Drawing.Point(6, 190);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(100, 30);
            this.btnAdd.TabIndex = 3;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            // btnEdit
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnEdit.Location = new System.Drawing.Point(112, 190);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(60, 30);
            this.btnEdit.TabIndex = 5;
            this.btnEdit.Text = "Edit";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);

            // btnUpdate
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnUpdate.Location = new System.Drawing.Point(176, 190);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(60, 30);
            this.btnUpdate.TabIndex = 6;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
             
            // btnRemove
             
            this.btnRemove.Location = new System.Drawing.Point(6, 230);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(140, 30);
            this.btnRemove.TabIndex = 4;
            this.btnRemove.Text = "Remove Selected";
            this.btnRemove.UseVisualStyleBackColor = true;
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
             
            // btnSignOut
            
            this.btnSignOut.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSignOut.Location = new System.Drawing.Point(120, 352);
            this.btnSignOut.Name = "btnSignOut";
            this.btnSignOut.Size = new System.Drawing.Size(100, 30);
            this.btnSignOut.TabIndex = 5;
            this.btnSignOut.Text = "Sign Out";
            this.btnSignOut.UseVisualStyleBackColor = true;
            this.btnSignOut.Click += new System.EventHandler(this.btnSignOut_Click);
             
            // lblCount
             
            this.lblCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCount.AutoSize = true;
            this.lblCount.Location = new System.Drawing.Point(6, 170);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(84, 15);
            this.lblCount.TabIndex = 6;
            this.lblCount.Text = "Items: 0";
             
            // Form2
             
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(620, 420);
            this.Controls.Add(this.tableLayoutPanel1);
            this.MinimumSize = new System.Drawing.Size(540, 340);
            this.Name = "Form2";
            this.Text = "Grocery List";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.AcceptButton = this.btnAdd;
            // assemble layout
            this.tableLayoutPanel1.Controls.Add(this.groupBoxList, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.panelActions, 1, 0);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.groupBoxList.ResumeLayout(false);
            this.panelActions.ResumeLayout(false);
            this.panelActions.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.GroupBox groupBoxList;
        private System.Windows.Forms.Panel panelActions;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Label lblProductName;
        private System.Windows.Forms.TextBox txtProductName;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.NumericUpDown nudQuantity;
    }
}
