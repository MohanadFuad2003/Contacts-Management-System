using ContactsApp.Business;
using ContactsApp.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace WindowsFormsApp1_3tier
{
    public partial class Form1 : Form
    {
        private List<ContactGridItem> _allContacts = new List<ContactGridItem>();

        public Form1()
        {
            InitializeComponent();
            dataGridView1.AutoGenerateColumns = false;
            ApplyTheme();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            RefreshContacts();
        }

        private void ApplyTheme()
        {
            BackColor = UiTheme.Background;
            UiTheme.StyleSuccessButton(btnAddNewContact);
            UiTheme.StyleSecondaryButton(btnRefresh);
            UiTheme.StyleDangerMenuItem(deleteToolStripMenuItem);
        }

        private void RefreshContacts()
        {
            try
            {
                List<ContactDTO> contacts = ContactService.GetAll();
                Dictionary<int, string> countryNames = CountryService.GetAllCountries()
                    .ToDictionary(c => c.CountryID, c => c.CountryName);

                _allContacts = contacts.Select(contact => new ContactGridItem
                {
                    ContactID = contact.ContactID,
                    FirstName = contact.FirstName,
                    LastName = contact.LastName,
                    Email = contact.Email,
                    Phone = contact.Phone,
                    Address = contact.Address,
                    Country = countryNames.ContainsKey(contact.CountryID)
                        ? countryNames[contact.CountryID]
                        : string.Empty
                }).ToList();

                ApplySearchFilter();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load contacts.\n\n" + ex.Message,
                    "Contacts Manager",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void ApplySearchFilter()
        {
            string search = txtSearch.Text.Trim();
            IEnumerable<ContactGridItem> result = _allContacts;

            if (!string.IsNullOrWhiteSpace(search))
            {
                result = _allContacts.Where(contact =>
                    ContainsText(contact.ContactID.ToString(), search) ||
                    ContainsText(contact.FirstName, search) ||
                    ContainsText(contact.LastName, search) ||
                    ContainsText(contact.Email, search) ||
                    ContainsText(contact.Phone, search) ||
                    ContainsText(contact.Address, search) ||
                    ContainsText(contact.Country, search));
            }

            List<ContactGridItem> filtered = result.ToList();
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = filtered;
            lblRecordCount.Text = filtered.Count == 1
                ? "1 contact"
                : filtered.Count + " contacts";
        }

        private static bool ContainsText(string value, string search)
        {
            return !string.IsNullOrEmpty(value)
                && value.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private ContactGridItem GetSelectedContact()
        {
            if (dataGridView1.CurrentRow == null)
                return null;

            return (ContactGridItem)dataGridView1.CurrentRow.DataBoundItem;
        }

        private void OpenSelectedContactForEdit()
        {
            ContactGridItem contact = GetSelectedContact();
            if (contact == null)
            {
                MessageBox.Show(
                    "Select a contact first.",
                    "Edit Contact",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            using (frmAddEditContact frm = new frmAddEditContact(contact.ContactID))
            {
                frm.ShowDialog(this);
            }

            RefreshContacts();
        }

        private void btnAddNewContact_Click(object sender, EventArgs e)
        {
            using (frmAddEditContact frm = new frmAddEditContact())
            {
                frm.ShowDialog(this);
            }

            RefreshContacts();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshContacts();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            ApplySearchFilter();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenSelectedContactForEdit();
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                OpenSelectedContactForEdit();
        }

        private void dataGridView1_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0 && e.ColumnIndex >= 0)
                dataGridView1.CurrentCell = dataGridView1[e.ColumnIndex, e.RowIndex];
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ContactGridItem contact = GetSelectedContact();
            if (contact == null)
            {
                MessageBox.Show(
                    "Select a contact first.",
                    "Delete Contact",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this contact?\n\n" +
                "ID: " + contact.ContactID + "\n" +
                "Name: " + contact.FirstName + " " + contact.LastName,
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2
            );

            if (result != DialogResult.Yes)
                return;

            try
            {
                if (ContactService.DeleteContact(contact.ContactID))
                {
                    MessageBox.Show(
                        "Contact deleted successfully.",
                        "Delete Contact",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
                else
                {
                    MessageBox.Show(
                        "The contact could not be deleted.",
                        "Delete Contact",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }

                RefreshContacts();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to delete the contact.\n\n" + ex.Message,
                    "Delete Contact",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private sealed class ContactGridItem
        {
            public int ContactID { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string Email { get; set; }
            public string Phone { get; set; }
            public string Address { get; set; }
            public string Country { get; set; }
        }
    }
}
