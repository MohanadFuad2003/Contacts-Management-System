using ContactsApp.Business;
using ContactsApp.Domain;
using System;
using System.Net.Mail;
using System.Windows.Forms;

namespace WindowsFormsApp1_3tier
{
    public partial class frmAddEditContact : Form
    {
        private const int AddModeContactId = -1;
        private int _contactId;

        private bool IsAddMode
        {
            get { return _contactId == AddModeContactId; }
        }

        public frmAddEditContact(int contactId)
        {
            InitializeComponent();
            _contactId = contactId;
            ApplyTheme();
        }

        public frmAddEditContact()
        {
            InitializeComponent();
            _contactId = AddModeContactId;
            ApplyTheme();
        }

        private void frmAddEditContact_Load(object sender, EventArgs e)
        {
            try
            {
                LoadCountries();

                if (IsAddMode)
                    PrepareAddMode();
                else
                    LoadContactForEdit();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to open the contact form.\n\n" + ex.Message,
                    "Contact",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                Close();
            }
        }

        private void ApplyTheme()
        {
            BackColor = UiTheme.Background;
            UiTheme.StylePrimaryButton(btnSave);
            UiTheme.StyleSecondaryButton(btnCancel);
        }

        private void LoadCountries()
        {
            comboCountries.DisplayMember = "CountryName";
            comboCountries.ValueMember = "CountryID";
            comboCountries.DataSource = CountryService.GetAllCountries();
        }

        private void PrepareAddMode()
        {
            Text = "Add New Contact";
            lblTitle.Text = "Add New Contact";
            lblSubtitle.Text = "Create a new contact and save it to the database.";
            lblModeBadge.Text = "ADD MODE";
            lblModeBadge.BackColor = UiTheme.Success;
            btnSave.Text = "Create Contact";

            txtContactID.Text = "Auto-generated";
            txtFirstName.Clear();
            txtLastName.Clear();
            txtEmail.Clear();
            txtPhone.Clear();
            txtAddress.Clear();
            comboCountries.SelectedIndex = -1;

            txtFirstName.Focus();
        }

        private void LoadContactForEdit()
        {
            ContactDTO contact = ContactService.GetById(_contactId);

            if (contact == null)
            {
                MessageBox.Show(
                    "Contact not found.",
                    "Edit Contact",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                Close();
                return;
            }

            Text = "Edit Contact";
            lblTitle.Text = "Edit Contact";
            lblSubtitle.Text = "Update the contact details below.";
            lblModeBadge.Text = "EDIT MODE";
            lblModeBadge.BackColor = UiTheme.Primary;
            btnSave.Text = "Save Changes";

            txtContactID.Text = contact.ContactID.ToString();
            txtFirstName.Text = contact.FirstName;
            txtLastName.Text = contact.LastName;
            txtEmail.Text = contact.Email;
            txtPhone.Text = contact.Phone;
            txtAddress.Text = contact.Address;
            comboCountries.SelectedValue = contact.CountryID;
        }

        private bool ValidateForm()
        {
            errorProvider1.Clear();
            Control firstInvalidControl = null;

            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                errorProvider1.SetError(txtFirstName, "First name is required.");
                firstInvalidControl = txtFirstName;
            }

            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                errorProvider1.SetError(txtLastName, "Last name is required.");
                if (firstInvalidControl == null)
                    firstInvalidControl = txtLastName;
            }

            string email = txtEmail.Text.Trim();
            if (!string.IsNullOrEmpty(email) && !IsValidEmail(email))
            {
                errorProvider1.SetError(txtEmail, "Enter a valid email address.");
                if (firstInvalidControl == null)
                    firstInvalidControl = txtEmail;
            }

            if (comboCountries.SelectedIndex < 0 || comboCountries.SelectedValue == null)
            {
                errorProvider1.SetError(comboCountries, "Select a country.");
                if (firstInvalidControl == null)
                    firstInvalidControl = comboCountries;
            }

            if (firstInvalidControl != null)
            {
                firstInvalidControl.Focus();
                return false;
            }

            return true;
        }

        private static bool IsValidEmail(string email)
        {
            try
            {
                MailAddress address = new MailAddress(email);
                return address.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private int GetSelectedCountryId()
        {
            return Convert.ToInt32(comboCountries.SelectedValue);
        }

        private ContactDTO BuildNewContact()
        {
            return new ContactDTO(
                txtFirstName.Text.Trim(),
                txtLastName.Text.Trim(),
                txtEmail.Text.Trim(),
                txtPhone.Text.Trim(),
                txtAddress.Text.Trim(),
                GetSelectedCountryId()
            );
        }

        private ContactDTO BuildExistingContact()
        {
            return new ContactDTO(
                _contactId,
                txtFirstName.Text.Trim(),
                txtLastName.Text.Trim(),
                txtEmail.Text.Trim(),
                txtPhone.Text.Trim(),
                txtAddress.Text.Trim(),
                GetSelectedCountryId()
            );
        }

        private void SaveNewContact()
        {
            ContactDTO contact = BuildNewContact();
            int newID = ContactService.CreateContact(contact);

            if (newID <= 0)
            {
                MessageBox.Show(
                    "The contact could not be created.",
                    "Add Contact",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            MessageBox.Show(
                "Contact added successfully. The form is now in Edit Mode.",
                "Add Contact",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            // The SQL Server generated ID becomes the form state.
            // From this point forward, the same form behaves as Edit Mode.
            _contactId = newID;
            LoadContactForEdit();
        }

        private void SaveExistingContact()
        {
            ContactDTO contact = BuildExistingContact();
            bool updated = ContactService.UpdateContact(contact);

            if (!updated)
            {
                MessageBox.Show(
                    "The contact could not be updated.",
                    "Edit Contact",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            MessageBox.Show(
                "Contact updated successfully.",
                "Edit Contact",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateForm())
                return;

            try
            {
                if (IsAddMode)
                    SaveNewContact();
                else
                    SaveExistingContact();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to save the contact.\n\n" + ex.Message,
                    "Save Contact",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
