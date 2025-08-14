
namespace Assignment1
{
    partial class MainForm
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
            cmbEstateType = new ComboBox();
            btnAdd = new Button();
            btnChange = new Button();
            btnDelete = new Button();
            btnLoad = new Button();
            pictureBox1 = new PictureBox();
            txtId = new TextBox();
            lstAddedEstateBox = new ListBox();
            grpboxEstate = new GroupBox();
            lblCatagoryExtra = new Label();
            txtCatagoryExtra = new TextBox();
            lblCatagoryType = new Label();
            cmbCatagoryType = new ComboBox();
            lblLegalForm = new Label();
            cmbLegalForm = new ComboBox();
            txtPrice = new TextBox();
            lblPrice = new Label();
            lblEstateType = new Label();
            lblID = new Label();
            lblExtraTwo = new Label();
            txtExtraTwo = new TextBox();
            lblExtraOne = new Label();
            txtExtraOne = new TextBox();
            txtBalcony = new TextBox();
            lblBalcony = new Label();
            cmbCountry = new ComboBox();
            lblStreet = new Label();
            lblCountry = new Label();
            lblZipCode = new Label();
            lblCity = new Label();
            txtCity = new TextBox();
            txtStreet = new TextBox();
            txtZipCode = new TextBox();
            grpboxList = new GroupBox();
            grpboxImage = new GroupBox();
            gpbAddress = new GroupBox();
            grbExtra = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            grpboxEstate.SuspendLayout();
            grpboxList.SuspendLayout();
            grpboxImage.SuspendLayout();
            gpbAddress.SuspendLayout();
            grbExtra.SuspendLayout();
            SuspendLayout();
            // 
            // cmbEstateType
            // 
            cmbEstateType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEstateType.FormattingEnabled = true;
            cmbEstateType.Location = new Point(20, 144);
            cmbEstateType.Name = "cmbEstateType";
            cmbEstateType.Size = new Size(121, 23);
            cmbEstateType.TabIndex = 40;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(8, 171);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(121, 33);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnChange
            // 
            btnChange.Location = new Point(186, 171);
            btnChange.Name = "btnChange";
            btnChange.Size = new Size(120, 33);
            btnChange.TabIndex = 3;
            btnChange.Text = "Change";
            btnChange.UseVisualStyleBackColor = true;
            btnChange.Click += btnChange_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(372, 171);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(120, 33);
            btnDelete.TabIndex = 4;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(155, 255);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(93, 23);
            btnLoad.TabIndex = 5;
            btnLoad.Text = "Load Image";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.Location = new Point(32, 16);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(331, 227);
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            // 
            // txtId
            // 
            txtId.Location = new Point(158, 43);
            txtId.Name = "txtId";
            txtId.Size = new Size(121, 23);
            txtId.TabIndex = 8;
            // 
            // lstAddedEstateBox
            // 
            lstAddedEstateBox.FormattingEnabled = true;
            lstAddedEstateBox.ItemHeight = 15;
            lstAddedEstateBox.Location = new Point(8, 22);
            lstAddedEstateBox.Name = "lstAddedEstateBox";
            lstAddedEstateBox.Size = new Size(1139, 124);
            lstAddedEstateBox.TabIndex = 9;
            // 
            // grpboxEstate
            // 
            grpboxEstate.Controls.Add(lblCatagoryExtra);
            grpboxEstate.Controls.Add(txtCatagoryExtra);
            grpboxEstate.Controls.Add(lblCatagoryType);
            grpboxEstate.Controls.Add(cmbCatagoryType);
            grpboxEstate.Controls.Add(lblLegalForm);
            grpboxEstate.Controls.Add(cmbLegalForm);
            grpboxEstate.Controls.Add(txtPrice);
            grpboxEstate.Controls.Add(lblPrice);
            grpboxEstate.Controls.Add(lblEstateType);
            grpboxEstate.Controls.Add(lblID);
            grpboxEstate.Controls.Add(txtId);
            grpboxEstate.Controls.Add(cmbEstateType);
            grpboxEstate.Location = new Point(12, 12);
            grpboxEstate.Name = "grpboxEstate";
            grpboxEstate.Size = new Size(294, 295);
            grpboxEstate.TabIndex = 10;
            grpboxEstate.TabStop = false;
            grpboxEstate.Text = "Estste registaration";
            // 
            // lblCatagoryExtra
            // 
            lblCatagoryExtra.AutoSize = true;
            lblCatagoryExtra.Location = new Point(158, 225);
            lblCatagoryExtra.Name = "lblCatagoryExtra";
            lblCatagoryExtra.Size = new Size(81, 15);
            lblCatagoryExtra.TabIndex = 79;
            lblCatagoryExtra.Text = "CatagoryExtra";
            // 
            // txtCatagoryExtra
            // 
            txtCatagoryExtra.Location = new Point(158, 243);
            txtCatagoryExtra.Name = "txtCatagoryExtra";
            txtCatagoryExtra.Size = new Size(121, 23);
            txtCatagoryExtra.TabIndex = 78;
            // 
            // lblCatagoryType
            // 
            lblCatagoryType.AutoSize = true;
            lblCatagoryType.Location = new Point(43, 25);
            lblCatagoryType.Name = "lblCatagoryType";
            lblCatagoryType.Size = new Size(81, 15);
            lblCatagoryType.TabIndex = 77;
            lblCatagoryType.Text = "Catagory type";
            // 
            // cmbCatagoryType
            // 
            cmbCatagoryType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCatagoryType.FormattingEnabled = true;
            cmbCatagoryType.Location = new Point(20, 43);
            cmbCatagoryType.Name = "cmbCatagoryType";
            cmbCatagoryType.Size = new Size(121, 23);
            cmbCatagoryType.TabIndex = 76;
            // 
            // lblLegalForm
            // 
            lblLegalForm.AutoSize = true;
            lblLegalForm.Location = new Point(43, 225);
            lblLegalForm.Name = "lblLegalForm";
            lblLegalForm.Size = new Size(66, 15);
            lblLegalForm.TabIndex = 53;
            lblLegalForm.Text = "Legal Form";
            // 
            // cmbLegalForm
            // 
            cmbLegalForm.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLegalForm.FormattingEnabled = true;
            cmbLegalForm.Location = new Point(20, 243);
            cmbLegalForm.Name = "cmbLegalForm";
            cmbLegalForm.Size = new Size(121, 23);
            cmbLegalForm.TabIndex = 52;
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(158, 144);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(121, 23);
            txtPrice.TabIndex = 51;
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(194, 126);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(33, 15);
            lblPrice.TabIndex = 50;
            lblPrice.Text = "Price";
            // 
            // lblEstateType
            // 
            lblEstateType.AutoSize = true;
            lblEstateType.Location = new Point(43, 126);
            lblEstateType.Name = "lblEstateType";
            lblEstateType.Size = new Size(79, 15);
            lblEstateType.TabIndex = 49;
            lblEstateType.Text = "Type of estate";
            // 
            // lblID
            // 
            lblID.AutoSize = true;
            lblID.Location = new Point(209, 25);
            lblID.Name = "lblID";
            lblID.Size = new Size(18, 15);
            lblID.TabIndex = 43;
            lblID.Text = "ID";
            // 
            // lblExtraTwo
            // 
            lblExtraTwo.AutoSize = true;
            lblExtraTwo.Location = new Point(161, 27);
            lblExtraTwo.Name = "lblExtraTwo";
            lblExtraTwo.Size = new Size(54, 15);
            lblExtraTwo.TabIndex = 61;
            lblExtraTwo.Text = "ExtraTwo";
            // 
            // txtExtraTwo
            // 
            txtExtraTwo.Location = new Point(156, 45);
            txtExtraTwo.Name = "txtExtraTwo";
            txtExtraTwo.Size = new Size(121, 23);
            txtExtraTwo.TabIndex = 60;
            // 
            // lblExtraOne
            // 
            lblExtraOne.AutoSize = true;
            lblExtraOne.Location = new Point(22, 27);
            lblExtraOne.Name = "lblExtraOne";
            lblExtraOne.Size = new Size(55, 15);
            lblExtraOne.TabIndex = 59;
            lblExtraOne.Text = "ExtraOne";
            // 
            // txtExtraOne
            // 
            txtExtraOne.Location = new Point(13, 45);
            txtExtraOne.Name = "txtExtraOne";
            txtExtraOne.Size = new Size(121, 23);
            txtExtraOne.TabIndex = 58;
            // 
            // txtBalcony
            // 
            txtBalcony.Location = new Point(298, 45);
            txtBalcony.Name = "txtBalcony";
            txtBalcony.Size = new Size(121, 23);
            txtBalcony.TabIndex = 57;
            // 
            // lblBalcony
            // 
            lblBalcony.AutoSize = true;
            lblBalcony.Location = new Point(329, 27);
            lblBalcony.Name = "lblBalcony";
            lblBalcony.Size = new Size(49, 15);
            lblBalcony.TabIndex = 56;
            lblBalcony.Text = "Balcony";
            // 
            // cmbCountry
            // 
            cmbCountry.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCountry.FormattingEnabled = true;
            cmbCountry.Location = new Point(13, 144);
            cmbCountry.Name = "cmbCountry";
            cmbCountry.Size = new Size(202, 23);
            cmbCountry.TabIndex = 54;
            // 
            // lblStreet
            // 
            lblStreet.AutoSize = true;
            lblStreet.Location = new Point(178, 25);
            lblStreet.Name = "lblStreet";
            lblStreet.Size = new Size(37, 15);
            lblStreet.TabIndex = 48;
            lblStreet.Text = "Street";
            // 
            // lblCountry
            // 
            lblCountry.AutoSize = true;
            lblCountry.Location = new Point(94, 126);
            lblCountry.Name = "lblCountry";
            lblCountry.Size = new Size(50, 15);
            lblCountry.TabIndex = 47;
            lblCountry.Text = "Country";
            // 
            // lblZipCode
            // 
            lblZipCode.AutoSize = true;
            lblZipCode.Location = new Point(323, 77);
            lblZipCode.Name = "lblZipCode";
            lblZipCode.Size = new Size(55, 15);
            lblZipCode.TabIndex = 46;
            lblZipCode.Text = "Zip Code";
            // 
            // lblCity
            // 
            lblCity.AutoSize = true;
            lblCity.Location = new Point(128, 77);
            lblCity.Name = "lblCity";
            lblCity.Size = new Size(28, 15);
            lblCity.TabIndex = 45;
            lblCity.Text = "City";
            // 
            // txtCity
            // 
            txtCity.Location = new Point(13, 96);
            txtCity.Name = "txtCity";
            txtCity.Size = new Size(235, 23);
            txtCity.TabIndex = 10;
            // 
            // txtStreet
            // 
            txtStreet.Location = new Point(13, 43);
            txtStreet.Name = "txtStreet";
            txtStreet.Size = new Size(406, 23);
            txtStreet.TabIndex = 13;
            // 
            // txtZipCode
            // 
            txtZipCode.Location = new Point(267, 95);
            txtZipCode.Name = "txtZipCode";
            txtZipCode.Size = new Size(152, 23);
            txtZipCode.TabIndex = 42;
            // 
            // grpboxList
            // 
            grpboxList.Controls.Add(lstAddedEstateBox);
            grpboxList.Controls.Add(btnDelete);
            grpboxList.Controls.Add(btnChange);
            grpboxList.Controls.Add(btnAdd);
            grpboxList.Location = new Point(12, 313);
            grpboxList.Name = "grpboxList";
            grpboxList.Size = new Size(1153, 221);
            grpboxList.TabIndex = 11;
            grpboxList.TabStop = false;
            grpboxList.Text = "List of registrated estates";
            // 
            // grpboxImage
            // 
            grpboxImage.Controls.Add(pictureBox1);
            grpboxImage.Controls.Add(btnLoad);
            grpboxImage.Location = new Point(765, 12);
            grpboxImage.Name = "grpboxImage";
            grpboxImage.Size = new Size(394, 295);
            grpboxImage.TabIndex = 12;
            grpboxImage.TabStop = false;
            grpboxImage.Text = "Image";
            // 
            // gpbAddress
            // 
            gpbAddress.Controls.Add(txtStreet);
            gpbAddress.Controls.Add(lblStreet);
            gpbAddress.Controls.Add(txtCity);
            gpbAddress.Controls.Add(lblCity);
            gpbAddress.Controls.Add(txtZipCode);
            gpbAddress.Controls.Add(lblZipCode);
            gpbAddress.Controls.Add(cmbCountry);
            gpbAddress.Controls.Add(lblCountry);
            gpbAddress.Location = new Point(312, 12);
            gpbAddress.Name = "gpbAddress";
            gpbAddress.Size = new Size(447, 192);
            gpbAddress.TabIndex = 13;
            gpbAddress.TabStop = false;
            gpbAddress.Text = "Address";
            // 
            // grbExtra
            // 
            grbExtra.Controls.Add(txtExtraTwo);
            grbExtra.Controls.Add(lblExtraTwo);
            grbExtra.Controls.Add(lblBalcony);
            grbExtra.Controls.Add(txtBalcony);
            grbExtra.Controls.Add(lblExtraOne);
            grbExtra.Controls.Add(txtExtraOne);
            grbExtra.Location = new Point(312, 210);
            grbExtra.Name = "grbExtra";
            grbExtra.Size = new Size(447, 94);
            grbExtra.TabIndex = 14;
            grbExtra.TabStop = false;
            grbExtra.Text = "Extra";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1177, 548);
            Controls.Add(grbExtra);
            Controls.Add(gpbAddress);
            Controls.Add(grpboxImage);
            Controls.Add(grpboxList);
            Controls.Add(grpboxEstate);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "MainForm";
            Text = "Real Estate";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            grpboxEstate.ResumeLayout(false);
            grpboxEstate.PerformLayout();
            grpboxList.ResumeLayout(false);
            grpboxImage.ResumeLayout(false);
            gpbAddress.ResumeLayout(false);
            gpbAddress.PerformLayout();
            grbExtra.ResumeLayout(false);
            grbExtra.PerformLayout();
            ResumeLayout(false);
        }


        #endregion

        private ComboBox cmbEstateType;
        private Button btnAdd;
        private Button btnChange;
        private Button btnDelete;
        private Button btnLoad;
        private PictureBox pictureBox1;
        private TextBox txtId;
        private ListBox lstAddedEstateBox;
        private GroupBox grpboxEstate;
        private GroupBox grpboxList;
        private GroupBox grpboxImage;
        private Label lblCity;
        private Label lblID;
        private TextBox txtCity;
        private TextBox txtStreet;
        private TextBox txtZipCode;
        private Label lblStreet;
        private Label lblCountry;
        private Label lblZipCode;
        private Label lblEstateType;
        private TextBox txtPrice;
        private Label lblPrice;
        private Label lblLegalForm;
        private ComboBox cmbLegalForm;
        private ComboBox cmbCountry;
        private Label lblBalcony;
        private TextBox txtBalcony;
        private Label lblExtraOne;
        private TextBox txtExtraOne;
        private Label lblExtraTwo;
        private TextBox txtExtraTwo;
        private Label lblCatagoryType;
        private ComboBox cmbCatagoryType;
        private GroupBox gpbAddress;
        private GroupBox grbExtra;
        private Label lblCatagoryExtra;
        private TextBox txtCatagoryExtra;
    }
}
