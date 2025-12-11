using Microsoft.EntityFrameworkCore;

namespace ISYS_325_Assignment_6
{
    public partial class MainForm : Form
    {

        PersonContext dbContext;
        IPersonDataSource dataSource;

        
        public MainForm(PersonContext dbContext, IPersonDataSource dataSource)
        {
            InitializeComponent();
            this.dbContext = dbContext;
            this.dataSource = dataSource;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            dbContext.SaveChanges();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            if (dataSource is PersonContextDataSource)
            {
                dbContext.Database.EnsureCreated();
                dbContext.People.Load();
            }
            personBindingSource.DataSource = dataSource.GetPerson();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (personBindingSource.Current == null)
            {
                MessageBox.Show("No row selected");
                return;
            }
            Person selection = (Person)personBindingSource.Current;
            dbContext.People.Remove(selection);
            dbContext.SaveChanges();
            Filter();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddForm details = new AddForm();
            if (details.ShowDialog() == DialogResult.OK)
            {
                Person newPerson = new Person();
                newPerson.Name = details.Name;
                newPerson.Phone = details.Phone;
                dbContext.People.Add(newPerson);
                dbContext.SaveChanges();
                Filter();
            }
            else
            {
                details.Close();
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            Filter();
        }

        private void Filter()
        {
            personBindingSource.DataSource = dataSource.GetPerson(txtSearch.Text);
        }
    }
}
