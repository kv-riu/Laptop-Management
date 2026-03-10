namespace LaptopManagement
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.dgwLaptopList = new System.Windows.Forms.DataGridView();
            this.colLabtopID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLaptopName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLaptopType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colProductDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colProcessor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHDD = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRAM = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colImageName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnCloseApplication = new System.Windows.Forms.Button();
            this.btnLoadFromSql = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.picLaptopImage = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgwLaptopList)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLaptopImage)).BeginInit();
            this.SuspendLayout();
            // 
            // dgwLaptopList
            // 
            this.dgwLaptopList.AllowUserToAddRows = false;
            this.dgwLaptopList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgwLaptopList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colLabtopID,
            this.colLaptopName,
            this.colLaptopType,
            this.colProductDate,
            this.colProcessor,
            this.colHDD,
            this.colRAM,
            this.colPrice,
            this.colImageName});
            this.dgwLaptopList.Location = new System.Drawing.Point(12, 70);
            this.dgwLaptopList.MultiSelect = false;
            this.dgwLaptopList.Name = "dgwLaptopList";
            this.dgwLaptopList.RowHeadersWidth = 51;
            this.dgwLaptopList.RowTemplate.Height = 24;
            this.dgwLaptopList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgwLaptopList.Size = new System.Drawing.Size(524, 317);
            this.dgwLaptopList.TabIndex = 0;
            this.dgwLaptopList.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.dgwLaptopList_EditingControlShowing);
            this.dgwLaptopList.SelectionChanged += new System.EventHandler(this.dgwLaptopList_SelectionChanged);
            // 
            // colLabtopID
            // 
            this.colLabtopID.DataPropertyName = "LaptopID";
            this.colLabtopID.HeaderText = "Laptop ID";
            this.colLabtopID.MinimumWidth = 6;
            this.colLabtopID.Name = "colLabtopID";
            this.colLabtopID.Width = 125;
            // 
            // colLaptopName
            // 
            this.colLaptopName.DataPropertyName = "LaptopName";
            this.colLaptopName.HeaderText = "Laptop Name";
            this.colLaptopName.MinimumWidth = 6;
            this.colLaptopName.Name = "colLaptopName";
            this.colLaptopName.Width = 125;
            // 
            // colLaptopType
            // 
            this.colLaptopType.DataPropertyName = "LaptopType";
            this.colLaptopType.HeaderText = "Laptop Type";
            this.colLaptopType.MinimumWidth = 6;
            this.colLaptopType.Name = "colLaptopType";
            this.colLaptopType.Width = 125;
            // 
            // colProductDate
            // 
            this.colProductDate.DataPropertyName = "ProductDate";
            this.colProductDate.HeaderText = "Product Date";
            this.colProductDate.MinimumWidth = 6;
            this.colProductDate.Name = "colProductDate";
            this.colProductDate.Width = 125;
            // 
            // colProcessor
            // 
            this.colProcessor.DataPropertyName = "Processor";
            this.colProcessor.HeaderText = "Processor";
            this.colProcessor.MinimumWidth = 6;
            this.colProcessor.Name = "colProcessor";
            this.colProcessor.Width = 125;
            // 
            // colHDD
            // 
            this.colHDD.DataPropertyName = "HDD";
            this.colHDD.HeaderText = "HDD";
            this.colHDD.MinimumWidth = 6;
            this.colHDD.Name = "colHDD";
            this.colHDD.Width = 125;
            // 
            // colRAM
            // 
            this.colRAM.DataPropertyName = "RAM";
            this.colRAM.HeaderText = "RAM";
            this.colRAM.MinimumWidth = 6;
            this.colRAM.Name = "colRAM";
            this.colRAM.Width = 125;
            // 
            // colPrice
            // 
            this.colPrice.DataPropertyName = "Price";
            this.colPrice.HeaderText = "Price";
            this.colPrice.MinimumWidth = 6;
            this.colPrice.Name = "colPrice";
            this.colPrice.Width = 125;
            // 
            // colImageName
            // 
            this.colImageName.DataPropertyName = "ImageName";
            this.colImageName.HeaderText = "Image Name";
            this.colImageName.MinimumWidth = 6;
            this.colImageName.Name = "colImageName";
            this.colImageName.Width = 125;
            // 
            // btnCloseApplication
            // 
            this.btnCloseApplication.Location = new System.Drawing.Point(360, 12);
            this.btnCloseApplication.Name = "btnCloseApplication";
            this.btnCloseApplication.Size = new System.Drawing.Size(176, 29);
            this.btnCloseApplication.TabIndex = 1;
            this.btnCloseApplication.Text = "Close Application";
            this.btnCloseApplication.UseVisualStyleBackColor = true;
            this.btnCloseApplication.Click += new System.EventHandler(this.btnCloseApplication_Click);
            // 
            // btnLoadFromSql
            // 
            this.btnLoadFromSql.Location = new System.Drawing.Point(12, 13);
            this.btnLoadFromSql.Name = "btnLoadFromSql";
            this.btnLoadFromSql.Size = new System.Drawing.Size(285, 29);
            this.btnLoadFromSql.TabIndex = 2;
            this.btnLoadFromSql.Text = "Load data from SQL";
            this.btnLoadFromSql.UseVisualStyleBackColor = true;
            this.btnLoadFromSql.Click += new System.EventHandler(this.btnLoadFromSql_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.Enabled = false;
            this.btnAdd.Location = new System.Drawing.Point(12, 409);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(157, 29);
            this.btnAdd.TabIndex = 3;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Enabled = false;
            this.btnUpdate.Location = new System.Drawing.Point(192, 409);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(157, 29);
            this.btnUpdate.TabIndex = 4;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Enabled = false;
            this.btnDelete.Location = new System.Drawing.Point(379, 409);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(157, 29);
            this.btnDelete.TabIndex = 5;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // picLaptopImage
            // 
            this.picLaptopImage.Image = ((System.Drawing.Image)(resources.GetObject("picLaptopImage.Image")));
            this.picLaptopImage.Location = new System.Drawing.Point(543, 70);
            this.picLaptopImage.Name = "picLaptopImage";
            this.picLaptopImage.Size = new System.Drawing.Size(245, 247);
            this.picLaptopImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLaptopImage.TabIndex = 7;
            this.picLaptopImage.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.picLaptopImage);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnLoadFromSql);
            this.Controls.Add(this.btnCloseApplication);
            this.Controls.Add(this.dgwLaptopList);
            this.Name = "Form1";
            this.Text = "Laptop Management";
            ((System.ComponentModel.ISupportInitialize)(this.dgwLaptopList)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLaptopImage)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgwLaptopList;
        private System.Windows.Forms.Button btnCloseApplication;
        private System.Windows.Forms.Button btnLoadFromSql;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.PictureBox picLaptopImage;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLabtopID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLaptopName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLaptopType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProductDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProcessor;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHDD;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRAM;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colImageName;
    }
}

