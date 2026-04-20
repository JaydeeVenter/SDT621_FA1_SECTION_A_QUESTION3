using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SDT621_FA1_SECTION_A_QUESTION3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        //this line of code is the placeholder for the textbox
        private string placeholderText = "Enter programming language";

        private void Form1_Load(object sender, EventArgs e)
        {
            button1.Text = "Add Language"; //set the text of button1 to "Add Language"
            button1.BackColor = Color.DarkBlue; //set the background color of button1 to light blue
            button1.ForeColor = Color.White; //set the text color of button1 to white
            button1.FlatStyle = FlatStyle.Flat;

            button2.Text = "Remove";//set the text of button2 to "Remove"
            button2.BackColor = Color.DarkRed;//set the background color of button2 to red
            button2.ForeColor = Color.White; //set the text color of button2 to white
            button2.FlatStyle = FlatStyle.Flat;

            label2.Text = "No language removed yet"; //set the initial text of label2 to indicate that no language has been removed

            //the code below is to position and center everything reletavce to the window

            listBox1.Anchor = AnchorStyles.Top | AnchorStyles.Right | AnchorStyles.Bottom | AnchorStyles.Left; //anchor the listbox to all sides of the form
            textBox1.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom; //anchor the textbox to the left, right and bottom of the form
            button1.Anchor = AnchorStyles.Left | AnchorStyles.Bottom; //anchor button1 to the left and bottom of the form
            button2.Anchor = AnchorStyles.Left | AnchorStyles.Bottom; //anchor button2 to the left and bottom of the form
            label2.Anchor = AnchorStyles.Bottom; //anchor label2 to the bottom of the form

            //this is code is to display the placeholder text in the textbox (other part under textBox1

            textBox1.Text = placeholderText; //set the initial text of the textbox to a placeholder
            textBox1.ForeColor = Color.Gray; //set the text color of the textbox to gray to indicate it's a placeholder
            textBox1.Enter += TextBox1_Enter;
            textBox1.Leave += textBox1_Leave;
        }

        private void TextBox1_Enter(object sender, EventArgs e)
        {
            //this block of code will run when you click in the textbox
            if (textBox1.Text == placeholderText)
            {
                textBox1.Text = ""; //this code takes the placeholder away once you click in the textbox
                textBox1.ForeColor = Color.Black; //this code changes the text color to black
            }
        }
        private void textBox1_Leave(object sender, EventArgs e)
        {
            //this block of code will run when you click out of the textbox
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                textBox1.Text = placeholderText; //this code restores the placeholder when you click out of the textbox if it's empty
                textBox1.ForeColor = Color.Black; //this code changes the text color back to gray
            }
        }
        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void flowLayoutPanel2_Paint(object sender, PaintEventArgs e)
        {

        }
        private void button1_Click(object sender, EventArgs e)
        {
            //the logic below is for the button to add languages to the listbox
            string addLanguage = textBox1.Text.Trim(); //get the text from the textbox, and trim any leading or trailing whitespace

            //this checks whether ther text box is empty, opmif it containst the placeholder test.
            if (string.IsNullOrWhiteSpace(addLanguage) || addLanguage == placeholderText)
            {
                MessageBox.Show("Enter programming language to add");
                return;
            }

            //the code below is to prevent the user from adding an empty string to the listbox
            if (string.IsNullOrWhiteSpace(addLanguage))
            {
                MessageBox.Show("Enter programminfg language to add");
                return;
            }
            //the code below is to ensure that no duplicate values are added.
            if (listBox1.Items.Contains(addLanguage))
            {
                MessageBox.Show("This language is already in the list");
            }
            else
            {
                listBox1.Items.Add(addLanguage); //add the text from the textbox to the listbox

                textBox1.Clear(); //clear the textbox after adding the language to the listbox
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            //this checks if an item is selected in the listbox before attempting to remove it
            if (listBox1.SelectedItem != null)
            {
                string removeLanguage = listBox1.SelectedItem.ToString(); //get the selected item from the listbox
                listBox1.Items.Remove(removeLanguage); //remove the selected item from the listbox

                label2.Text = $"Removed: '{removeLanguage}' at {DateTime.Now:dd MMM yyyy HH:mm:ss}"; //update the label to show the removed language
            } else
            {
                MessageBox.Show("Select a language to remove"); //show a message if no item is selected
            }
        }
        private void label2_Click(object sender, EventArgs e)
        {
          label2.Text = "No language removed yet"; //reset the label text when clicked
        }
    }
}
