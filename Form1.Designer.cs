namespace VPproject_3
{
    partial class Form1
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
            this.LblTtl = new System.Windows.Forms.Label();
            this.LblISBN = new System.Windows.Forms.Label();
            this.LblAthr = new System.Windows.Forms.Label();
            this.LblGnr = new System.Windows.Forms.Label();
            this.lblSrch = new System.Windows.Forms.Label();
            this.TxtBoxTtl = new System.Windows.Forms.TextBox();
            this.TxtBoxISBN = new System.Windows.Forms.TextBox();
            this.TxtBoxAthr = new System.Windows.Forms.TextBox();
            this.TxtBoxGenre = new System.Windows.Forms.TextBox();
            this.txtBoxSrch = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdt = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClr = new System.Windows.Forms.Button();
            this.btnSrch = new System.Windows.Forms.Button();
            this.dataGrid = new System.Windows.Forms.DataGridView();
            this.libraryDBDataSetBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.libraryDBDataSet = new VPproject_3.LibraryDBDataSet();
            ((System.ComponentModel.ISupportInitialize)(this.dataGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.libraryDBDataSetBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.libraryDBDataSet)).BeginInit();
            this.SuspendLayout();
            // 
            // LblTtl
            // 
            this.LblTtl.AutoSize = true;
            this.LblTtl.Location = new System.Drawing.Point(92, 20);
            this.LblTtl.Name = "LblTtl";
            this.LblTtl.Size = new System.Drawing.Size(42, 20);
            this.LblTtl.TabIndex = 0;
            this.LblTtl.Text = "Title:";
            // 
            // LblISBN
            // 
            this.LblISBN.AutoSize = true;
            this.LblISBN.Location = new System.Drawing.Point(92, 72);
            this.LblISBN.Name = "LblISBN";
            this.LblISBN.Size = new System.Drawing.Size(51, 20);
            this.LblISBN.TabIndex = 1;
            this.LblISBN.Text = "ISBN:";
            // 
            // LblAthr
            // 
            this.LblAthr.AutoSize = true;
            this.LblAthr.Location = new System.Drawing.Point(379, 20);
            this.LblAthr.Name = "LblAthr";
            this.LblAthr.Size = new System.Drawing.Size(61, 20);
            this.LblAthr.TabIndex = 2;
            this.LblAthr.Text = "Author:";
            // 
            // LblGnr
            // 
            this.LblGnr.AutoSize = true;
            this.LblGnr.Location = new System.Drawing.Point(379, 72);
            this.LblGnr.Name = "LblGnr";
            this.LblGnr.Size = new System.Drawing.Size(58, 20);
            this.LblGnr.TabIndex = 3;
            this.LblGnr.Text = "Genre:";
            // 
            // lblSrch
            // 
            this.lblSrch.AutoSize = true;
            this.lblSrch.Location = new System.Drawing.Point(92, 214);
            this.lblSrch.Name = "lblSrch";
            this.lblSrch.Size = new System.Drawing.Size(64, 20);
            this.lblSrch.TabIndex = 4;
            this.lblSrch.Text = "Search:";
            // 
            // TxtBoxTtl
            // 
            this.TxtBoxTtl.Location = new System.Drawing.Point(169, 17);
            this.TxtBoxTtl.Name = "TxtBoxTtl";
            this.TxtBoxTtl.Size = new System.Drawing.Size(98, 26);
            this.TxtBoxTtl.TabIndex = 5;
            // 
            // TxtBoxISBN
            // 
            this.TxtBoxISBN.Location = new System.Drawing.Point(169, 72);
            this.TxtBoxISBN.Name = "TxtBoxISBN";
            this.TxtBoxISBN.Size = new System.Drawing.Size(98, 26);
            this.TxtBoxISBN.TabIndex = 6;
            // 
            // TxtBoxAthr
            // 
            this.TxtBoxAthr.Location = new System.Drawing.Point(459, 20);
            this.TxtBoxAthr.Name = "TxtBoxAthr";
            this.TxtBoxAthr.Size = new System.Drawing.Size(98, 26);
            this.TxtBoxAthr.TabIndex = 7;
            // 
            // TxtBoxGenre
            // 
            this.TxtBoxGenre.Location = new System.Drawing.Point(459, 69);
            this.TxtBoxGenre.Name = "TxtBoxGenre";
            this.TxtBoxGenre.Size = new System.Drawing.Size(98, 26);
            this.TxtBoxGenre.TabIndex = 8;
            // 
            // txtBoxSrch
            // 
            this.txtBoxSrch.Location = new System.Drawing.Point(169, 211);
            this.txtBoxSrch.Name = "txtBoxSrch";
            this.txtBoxSrch.Size = new System.Drawing.Size(187, 26);
            this.txtBoxSrch.TabIndex = 9;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(75, 139);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(104, 38);
            this.btnAdd.TabIndex = 10;
            this.btnAdd.Text = "[Add]";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnUpdt
            // 
            this.btnUpdt.Location = new System.Drawing.Point(214, 139);
            this.btnUpdt.Name = "btnUpdt";
            this.btnUpdt.Size = new System.Drawing.Size(105, 38);
            this.btnUpdt.TabIndex = 11;
            this.btnUpdt.Text = "[Update]";
            this.btnUpdt.UseVisualStyleBackColor = true;
            this.btnUpdt.Click += new System.EventHandler(this.btnUpdt_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(360, 139);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(102, 38);
            this.btnDelete.TabIndex = 12;
            this.btnDelete.Text = "[Delete]";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnClr
            // 
            this.btnClr.Location = new System.Drawing.Point(494, 139);
            this.btnClr.Name = "btnClr";
            this.btnClr.Size = new System.Drawing.Size(104, 38);
            this.btnClr.TabIndex = 13;
            this.btnClr.Text = "[Clear]";
            this.btnClr.UseVisualStyleBackColor = true;
            this.btnClr.Click += new System.EventHandler(this.btnClr_Click);
            // 
            // btnSrch
            // 
            this.btnSrch.Location = new System.Drawing.Point(396, 209);
            this.btnSrch.Name = "btnSrch";
            this.btnSrch.Size = new System.Drawing.Size(127, 33);
            this.btnSrch.TabIndex = 14;
            this.btnSrch.Text = "[Search]";
            this.btnSrch.UseVisualStyleBackColor = true;
            this.btnSrch.Click += new System.EventHandler(this.btnSrch_Click);
            // 
            // dataGrid
            // 
            this.dataGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGrid.Location = new System.Drawing.Point(23, 288);
            this.dataGrid.Name = "dataGrid";
            this.dataGrid.RowHeadersWidth = 62;
            this.dataGrid.RowTemplate.Height = 28;
            this.dataGrid.Size = new System.Drawing.Size(843, 294);
            this.dataGrid.TabIndex = 15;
            // 
            // libraryDBDataSetBindingSource
            // 
            this.libraryDBDataSetBindingSource.DataSource = this.libraryDBDataSet;
            this.libraryDBDataSetBindingSource.Position = 0;
            // 
            // libraryDBDataSet
            // 
            this.libraryDBDataSet.DataSetName = "LibraryDBDataSet";
            this.libraryDBDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(878, 594);
            this.Controls.Add(this.dataGrid);
            this.Controls.Add(this.btnSrch);
            this.Controls.Add(this.btnClr);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUpdt);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.txtBoxSrch);
            this.Controls.Add(this.TxtBoxGenre);
            this.Controls.Add(this.TxtBoxAthr);
            this.Controls.Add(this.TxtBoxISBN);
            this.Controls.Add(this.TxtBoxTtl);
            this.Controls.Add(this.lblSrch);
            this.Controls.Add(this.LblGnr);
            this.Controls.Add(this.LblAthr);
            this.Controls.Add(this.LblISBN);
            this.Controls.Add(this.LblTtl);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dataGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.libraryDBDataSetBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.libraryDBDataSet)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label LblTtl;
        private System.Windows.Forms.Label LblISBN;
        private System.Windows.Forms.Label LblAthr;
        private System.Windows.Forms.Label LblGnr;
        private System.Windows.Forms.Label lblSrch;
        private System.Windows.Forms.TextBox TxtBoxTtl;
        private System.Windows.Forms.TextBox TxtBoxISBN;
        private System.Windows.Forms.TextBox TxtBoxAthr;
        private System.Windows.Forms.TextBox TxtBoxGenre;
        private System.Windows.Forms.TextBox txtBoxSrch;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdt;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClr;
        private System.Windows.Forms.Button btnSrch;
        private System.Windows.Forms.DataGridView dataGrid;
        private System.Windows.Forms.BindingSource libraryDBDataSetBindingSource;
        private LibraryDBDataSet libraryDBDataSet;
    }
}

