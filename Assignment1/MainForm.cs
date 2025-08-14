using RealEstateBLL.EstateFiles.BaseEstate;
using RealEstateBLL.EstateFiles.Enums;
using RealEstateBLL.EstateFiles.CommercialEstates;
using RealEstateBLL.EstateFiles.ResidentialEstates;
using RealEstateBLL.EstateFiles.InstitutuonalEstates;
using UtilitiesLib;

namespace Assignment1
{
    public partial class MainForm : Form
    {

        private EstateManager estateManager = new EstateManager();
        private Estate estate = null;
        public MainForm()
        {
            InitializeComponent();

            UpdateGUI();
            InitializeGUI();
        }

        /// <summary>
        /// Updates the GUI elements based on the current state.
        /// Clears text boxes, updates combo boxes, and refreshes the estate list.
        /// </summary>
        private void UpdateGUI()
        {
            txtId.Text = string.Empty;
            txtCity.Text = string.Empty;
            txtStreet.Text = string.Empty;
            txtZipCode.Text = string.Empty;
            txtPrice.Text = string.Empty;
            txtBalcony.Text = string.Empty;
            txtExtraOne.Text = string.Empty;
            txtExtraTwo.Text = string.Empty;
            txtCatagoryExtra.Text = string.Empty;

            cmbCatagoryType.SelectedIndexChanged += Cmb_SelectedIndexChanged;
            cmbEstateType.SelectedIndexChanged += cmbEstateType_SelectedIndexChanged;
            lstAddedEstateBox.Items.Clear();
            lstAddedEstateBox.Items.AddRange(estateManager.ToStringArray());
        }

        /// <summary>
        /// Initializes GUI components with values from enums.
        /// </summary>
        private void InitializeGUI()
        {
            cmbLegalForm.DataSource = Enum.GetValues(typeof(LegalForm));
            cmbCountry.DataSource = Enum.GetValues(typeof(Countries));
            cmbCatagoryType.DataSource = Enum.GetValues(typeof(CatagoryType));
        }

        /// <summary>
        /// Handles changes in the category type combo box.
        /// Updates the estate type combo box based on the selected category.
        /// </summary>
        private void Cmb_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmbCatagoryType.SelectedItem != null && (CatagoryType)cmbCatagoryType.SelectedItem == CatagoryType.Institutuonal)
            {
                cmbEstateType.DataSource = Enum.GetValues(typeof(InstitutuonalType));
                cmbEstateType.SelectedIndex = 0;
                cmbEstateType_SelectedIndexChanged(cmbEstateType, EventArgs.Empty);
            }
            else if (cmbCatagoryType.SelectedItem != null && (CatagoryType)cmbCatagoryType.SelectedItem == CatagoryType.Residental)
            {
                cmbEstateType.DataSource = Enum.GetValues(typeof(ResidentialType));
                cmbEstateType.SelectedIndex = 0;
                cmbEstateType_SelectedIndexChanged(cmbEstateType, EventArgs.Empty);
            }
            else if (cmbCatagoryType.SelectedItem != null && (CatagoryType)cmbCatagoryType.SelectedItem == CatagoryType.Commercial)
            {
                cmbEstateType.DataSource = Enum.GetValues(typeof(CommercialType));
                cmbEstateType.SelectedIndex = 0;
                cmbEstateType_SelectedIndexChanged(cmbEstateType, EventArgs.Empty);
            }
        }

        /// <summary>
        /// Handles changes in the estate type combo box.
        /// Updates visibility and labels of extra fields based on the selected estate type.
        /// </summary>
        private void cmbEstateType_SelectedIndexChanged(object? sender, EventArgs e)
        {
            // Configures the GUI based on the selected institutional type.
            if (cmbCatagoryType.SelectedItem != null && (CatagoryType)cmbCatagoryType.SelectedItem == CatagoryType.Institutuonal)
            {
                // Configures the GUI if the selected institutional type is a hospital.
                if (cmbEstateType.SelectedItem != null && (InstitutuonalType)cmbEstateType.SelectedItem == InstitutuonalType.Hospital)
                {
                    txtBalcony.Visible = false;
                    lblBalcony.Visible = false;

                    txtExtraOne.Visible = true;
                    lblExtraOne.Visible = true;
                    lblExtraOne.Text = "Patient Capacity";

                    txtExtraTwo.Visible = false;
                    lblExtraTwo.Visible = false;

                    lblCatagoryExtra.Text = "Number Of Employees";
                }

                // Configures the GUI if the selected institutional type is a school.
                else if (cmbEstateType.SelectedItem != null && (InstitutuonalType)cmbEstateType.SelectedItem == InstitutuonalType.School)
                {
                    txtBalcony.Visible = false;
                    lblBalcony.Visible = false;

                    txtExtraOne.Visible = true;
                    lblExtraOne.Visible = true;
                    lblExtraOne.Text = "Number Of Students";

                    txtExtraTwo.Visible = false;
                    lblExtraTwo.Visible = false;

                    lblCatagoryExtra.Text = "Number Of Employees";
                }
                else if (cmbEstateType.SelectedItem != null && (InstitutuonalType)cmbEstateType.SelectedItem == InstitutuonalType.School)
                {
                    txtBalcony.Visible = false;
                    lblBalcony.Visible = false;

                    txtExtraOne.Visible = true;
                    lblExtraOne.Visible = true;
                    lblExtraOne.Text = "Number Of Students";

                    txtExtraTwo.Visible = false;
                    lblExtraTwo.Visible = false;

                    lblCatagoryExtra.Text = "Number Of Employees";
                }

                // Configures the GUI if the selected institutional type is a university.
                else if (cmbEstateType.SelectedItem != null && (InstitutuonalType)cmbEstateType.SelectedItem == InstitutuonalType.University)
                {
                    txtBalcony.Visible = false;
                    lblBalcony.Visible = false;

                    txtExtraOne.Visible = true;
                    lblExtraOne.Visible = true;
                    lblExtraOne.Text = "Number Of Programs";

                    txtExtraTwo.Visible = false;
                    lblExtraTwo.Visible = false;

                    lblCatagoryExtra.Text = "Number Of Employees";
                }
            }
            // Configures the GUI based on the selected residential type.
            else if (cmbCatagoryType.SelectedItem != null && (CatagoryType)cmbCatagoryType.SelectedItem == CatagoryType.Residental)
            {
                // Configures the GUI if the selected residential type is a rowhouse.
                if (cmbEstateType.SelectedItem != null && (ResidentialType)cmbEstateType.SelectedItem == ResidentialType.Rowhouse)
                {
                    txtBalcony.Visible = false;
                    lblBalcony.Visible = false;

                    txtExtraOne.Visible = true;
                    lblExtraOne.Visible = true;
                    lblExtraOne.Text = "Number Of Rooms";

                    txtExtraTwo.Visible = true;
                    lblExtraTwo.Visible = true;
                    lblExtraTwo.Text = "Number Of Floors";

                    lblCatagoryExtra.Text = "Furnished";
                }

                // Configures the GUI if the selected residential type is an apartment.
                else if (cmbEstateType.SelectedItem != null && (ResidentialType)cmbEstateType.SelectedItem == ResidentialType.Apartment)
                {
                    txtBalcony.Visible = true;
                    lblBalcony.Visible = true;

                    txtExtraOne.Visible = false;
                    lblExtraOne.Visible = false;

                    txtExtraTwo.Visible = false;
                    lblExtraTwo.Visible = false;

                    lblCatagoryExtra.Text = "Furnished";
                }

                // Configures the GUI if the selected residential type is a villa.
                else if (cmbEstateType.SelectedItem != null && (ResidentialType)cmbEstateType.SelectedItem == ResidentialType.Villa)
                {
                    txtBalcony.Visible = false;
                    lblBalcony.Visible = false;

                    txtExtraOne.Visible = true;
                    lblExtraOne.Visible = true;
                    lblExtraOne.Text = "Number Of Rooms";

                    txtExtraTwo.Visible = false;
                    lblExtraTwo.Visible = false;

                    lblCatagoryExtra.Text = "Furnished";
                }
            }
            // Configures the GUI based on the selected commercial type.
            else if (cmbCatagoryType.SelectedItem != null && (CatagoryType)cmbCatagoryType.SelectedItem == CatagoryType.Commercial)
            {
                // Configures the GUI if the selected commercial type is a hotel.
                if (cmbEstateType.SelectedItem != null && (CommercialType)cmbEstateType.SelectedItem == CommercialType.Hotel)
                {
                    txtBalcony.Visible = false;
                    lblBalcony.Visible = false;

                    txtExtraOne.Visible = true;
                    lblExtraOne.Visible = true;
                    lblExtraOne.Text = "Guest Capacity";

                    txtExtraTwo.Visible = false;
                    lblExtraTwo.Visible = false;

                    lblCatagoryExtra.Text = "Property Name";
                }

                // Configures the GUI if the selected commercial type is a factory.
                else if (cmbEstateType.SelectedItem != null && (CommercialType)cmbEstateType.SelectedItem == CommercialType.Factory)
                {
                    txtBalcony.Visible = false;
                    lblBalcony.Visible = false;

                    txtExtraOne.Visible = true;
                    lblExtraOne.Visible = true;
                    lblExtraOne.Text = "Roof Higth";

                    txtExtraTwo.Visible = false;
                    lblExtraTwo.Visible = false;

                    lblCatagoryExtra.Text = "Property Name";
                }

                // Configures the GUI if the selected commercial type is a shop.
                else if (cmbEstateType.SelectedItem != null && (CommercialType)cmbEstateType.SelectedItem == CommercialType.Shop)
                {
                    txtBalcony.Visible = false;
                    lblBalcony.Visible = false;

                    txtExtraOne.Visible = true;
                    lblExtraOne.Visible = true;
                    lblExtraOne.Text = "Number Of Parking Spaces";

                    txtExtraTwo.Visible = false;
                    lblExtraTwo.Visible = false;

                    lblCatagoryExtra.Text = "Property Name";
                }

                // Configures the GUI if the selected commercial type is a warehouse.
                else if (cmbEstateType.SelectedItem != null && (CommercialType)cmbEstateType.SelectedItem == CommercialType.Warehouse)
                {
                    txtBalcony.Visible = false;
                    lblBalcony.Visible = false;

                    txtExtraOne.Visible = true;
                    lblExtraOne.Visible = true;
                    lblExtraOne.Text = "Square Meters";

                    txtExtraTwo.Visible = false;
                    lblExtraTwo.Visible = false;

                    lblCatagoryExtra.Text = "Property Name";
                }
            }
        }

        /// <summary>
        /// Creates a new estate based on the selected category and type.
        /// </summary>
        private void CreateEstate()
        {
            estate = null;
            CatagoryType catagoryType = (CatagoryType)cmbCatagoryType.SelectedItem;


            switch (catagoryType)
            {
                // Create a new  residential estate.
                case CatagoryType.Residental:

                    CreateResidentalEstate();
                    break;

                // Create a new commercial estate.
                case CatagoryType.Commercial:

                    CreateCommercialEstate();
                    break;

                // Create a new institutional estate.
                case CatagoryType.Institutuonal:

                    CreateInstitutuonalEstate();
                    break;
            }
           
        }

        /// <summary>
        /// Creates a new institutional estate based on the input values.
        /// </summary>
        private void CreateInstitutuonalEstate()
        {
            
            string id;
            string city;
            string street;
            int zipCode;
            decimal price;
            int numberOfStudents;
            int numberOfPrograms;
            int patientCapacity;
            int numberOfEmployees;

            try
            {
                id = txtId.Text;
                city = txtCity.Text;
                street = txtStreet.Text;
            }
            catch (Exception)
            {
                throw;
            }


            if (!StringConverter.ConvertStringToInteger(txtZipCode.Text, out zipCode))
            {
                MessageBox.Show("Invalid Zip Code format", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!StringConverter.ConvertStringToDecimal(txtPrice.Text, out price))
            {
                MessageBox.Show("Invalid Price format", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!StringConverter.ConvertStringToInteger(txtCatagoryExtra.Text, out numberOfEmployees))
            {
                MessageBox.Show("Invalid Patient Capacity format", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            InstitutuonalType institutuonalType = (InstitutuonalType)cmbEstateType.SelectedItem;
            LegalForm legalForm = (LegalForm)cmbLegalForm.SelectedItem;
            Countries country = (Countries)cmbCountry.SelectedItem;

            switch (institutuonalType)
            {
                // Create a new hospital estate.
                case InstitutuonalType.Hospital:
                    if (!StringConverter.ConvertStringToInteger(txtExtraOne.Text, out patientCapacity))
                    {
                        MessageBox.Show("Invalid Patient Capacity format", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    estate = new Hospital(institutuonalType, legalForm, id, new Address(street, city, zipCode, country), price, patientCapacity, numberOfEmployees);
                    break;

                // Create a new school estate.
                case InstitutuonalType.School:
                    if (!StringConverter.ConvertStringToInteger(txtExtraOne.Text, out numberOfStudents))
                    {
                        MessageBox.Show("Invalid Number Of Students format", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    estate = new School(institutuonalType, legalForm, id, new Address(street, city, zipCode, country), price, numberOfStudents, numberOfEmployees);
                    break;

                // Create a new university estate.
                case InstitutuonalType.University:
                    if (!StringConverter.ConvertStringToInteger(txtExtraOne.Text, out numberOfPrograms))
                    {
                        MessageBox.Show("Invalid Number Of Programs format", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    estate = new University(institutuonalType, legalForm, id, new Address(street, city, zipCode, country), price, numberOfPrograms, numberOfEmployees);
                    break;
            }
        }

        /// <summary>
        /// Creates a new commercial estate based on the input values.
        /// </summary>
        private void CreateCommercialEstate()
        {
            string id;
            string city;
            string street;
            int zipCode;
            decimal price;
            int squareMeters;
            int numberOfParkingSpaces;
            int guestCapacity;
            int roofHeight;
            string propertyName;

            try
            {
                id = txtId.Text;
                city = txtCity.Text;
                street = txtStreet.Text;
                propertyName = txtCatagoryExtra.Text;
            }
            catch (Exception)
            {
                throw;
            }


            if (!StringConverter.ConvertStringToInteger(txtZipCode.Text, out zipCode))
            {
                MessageBox.Show("Invalid Zip Code format", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!StringConverter.ConvertStringToDecimal(txtPrice.Text, out price))
            {
                MessageBox.Show("Invalid Price format", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            CommercialType commercialType = (CommercialType)cmbEstateType.SelectedItem;
            LegalForm legalForm = (LegalForm)cmbLegalForm.SelectedItem;
            Countries country = (Countries)cmbCountry.SelectedItem;

            switch (commercialType)
            {
                // Create a new hotel estate.
                case CommercialType.Hotel:
                    if (!StringConverter.ConvertStringToInteger(txtExtraOne.Text, out guestCapacity))
                    {
                        MessageBox.Show("Invalid Guest Capacity format", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    estate = new Hotel(commercialType, legalForm, id, new Address(street, city, zipCode, country), price, guestCapacity, propertyName);
                    break;

                // Create a new factory estate.
                case CommercialType.Factory:
                    if (!StringConverter.ConvertStringToInteger(txtExtraOne.Text, out roofHeight))
                    {
                        MessageBox.Show("Invalid Roof Higth format", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    estate = new Factory(commercialType, legalForm, id, new Address(street, city, zipCode, country), price, roofHeight, propertyName);
                    break;

                // Create a new shop estate.
                case CommercialType.Shop:
                    if (!StringConverter.ConvertStringToInteger(txtExtraOne.Text, out numberOfParkingSpaces))
                    {
                        MessageBox.Show("Invalid Number Of Parking Spaces format", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    estate = new Shop(commercialType, legalForm, id, new Address(street, city, zipCode, country), price, numberOfParkingSpaces, propertyName);
                    break;

                // Create a new warehouse estate.
                case CommercialType.Warehouse:
                    if (!StringConverter.ConvertStringToInteger(txtExtraOne.Text, out squareMeters))
                    {
                        MessageBox.Show("Invalid Square Meters format", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    estate = new Warehouse(commercialType, legalForm, id, new Address(street, city, zipCode, country), price, squareMeters, propertyName);
                    break;
            }
        }

        /// <summary>
        /// Creates a new residential estate based on the input values.
        /// </summary>
        private void CreateResidentalEstate()
        {
            string id;
            string city;
            string street;
            int zipCode;
            decimal price;
            string balcony;
            int numberOfRooms;
            int numberOfFloors;
            string furnished;

            try
            {
                id = txtId.Text;
                city = txtCity.Text;
                street = txtStreet.Text;
                balcony = txtBalcony.Text;
                furnished = txtCatagoryExtra.Text;
            }
            catch (Exception)
            {
                throw;
            }

            if (!StringConverter.ConvertStringToInteger(txtZipCode.Text, out zipCode))
            {
                MessageBox.Show("Invalid Zip Code format", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!StringConverter.ConvertStringToDecimal(txtPrice.Text, out price))
            {
                MessageBox.Show("Invalid Price format", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ResidentialType residentialType = (ResidentialType)cmbEstateType.SelectedItem;
            LegalForm legalForm = (LegalForm)cmbLegalForm.SelectedItem;
            Countries country = (Countries)cmbCountry.SelectedItem;

            switch (residentialType)
            {
                // Create a new rowhouse estate.
                case ResidentialType.Rowhouse:
                    if (!StringConverter.ConvertStringToInteger(txtExtraOne.Text, out numberOfRooms))
                    {
                        MessageBox.Show("Invalid Number Of Rooms format", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (!StringConverter.ConvertStringToInteger(txtExtraTwo.Text, out numberOfFloors))
                    {
                        MessageBox.Show("Invalid Number Of Floors format", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    estate = new Rowhouse(residentialType, legalForm, id, new Address(street, city, zipCode, country), price, numberOfRooms, numberOfFloors, furnished);
                    break;

                // Create a new apartment estate.
                case ResidentialType.Apartment:
                    if (balcony == "")
                    {
                        MessageBox.Show("Invalid Balcony format", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    estate = new Apartment(residentialType, legalForm, id, new Address(street, city, zipCode, country), price, balcony, furnished);
                    break;

                // Create a new villa estate.
                case ResidentialType.Villa:
                    if (!StringConverter.ConvertStringToInteger(txtExtraOne.Text, out numberOfRooms))
                    {
                        MessageBox.Show("Invalid Number Of Rooms format", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    estate = new Villa(residentialType, legalForm, id, new Address(street, city, zipCode, country), price, numberOfRooms, furnished);
                    break;
            }
        }

        /// <summary>
        /// Validates the input fields to ensure that all required fields are filled in.
        /// </summary>
        private bool ValidateInput()
        {
            bool bok = (!string.IsNullOrEmpty(txtCity.Text) & (!string.IsNullOrEmpty(txtStreet.Text)) & (!string.IsNullOrEmpty(txtZipCode.Text)) &
                (!string.IsNullOrEmpty(txtId.Text)) & (!string.IsNullOrEmpty(txtCity.Text)) & (!string.IsNullOrEmpty(txtCatagoryExtra.Text)));
            return bok;
        }

        /// <summary>
        /// Opens a file dialog to allow the user to select an image file and displays the selected image in a PictureBox.
        /// </summary>
        private void btnLoad_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();

            // Set the filter for file types to show only images (jpg, png, bmp, gif)
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
            openFileDialog.Title = "Select an Image";

            // Show the dialog and check if the user selected a file
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                Image selectedImage = Image.FromFile(openFileDialog.FileName);

                pictureBox1.Image = selectedImage;

                pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }

        /// <summary>
        /// Handles the click event for the Add button. Validates input, creates a new estate, and adds it to the estate manager.
        /// </summary>
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (ValidateInput())
            {
                CreateEstate();
                if (estate != null)
                {
                    estateManager.Add(estate);
                    UpdateGUI();
                }
            }
            
        }

        /// <summary>
        /// Handles the click event for the Delete button. Deletes the selected estate from the estate manager.
        /// </summary>
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (lstAddedEstateBox.SelectedIndex != -1)
            {
                estateManager.DeleteAt(lstAddedEstateBox.SelectedIndex);
                UpdateGUI();
            }
            else
            {
                MessageBox.Show("Please select an item to delete", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Handles the click event for the Change button. Validates input, creates a new estate, and updates the selected estate in the estate manager.
        /// </summary>
        private void btnChange_Click(object sender, EventArgs e)
        {
            if (lstAddedEstateBox.SelectedIndex != -1)
            {
                if (ValidateInput())
                {
                    CreateEstate();
                    if (estate != null)
                    {
                        estateManager.ChangeAt(estate, lstAddedEstateBox.SelectedIndex);
                        UpdateGUI();
                    }
                }
                else
                {
                    MessageBox.Show("Please fill in all fields", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please select an item to change", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

