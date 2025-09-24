
/*
 * Web Mining
 * Group Project 2 
 
  Bijita Bhattarai
  Hannet Mensah
  Kennedy, Chukwudile


About the application

User can perform basic kind of web scrapping; we have implemented two different types of scrapping. 
User can only perform one type of scrapping at a time.
The first one takes the url as the input and provide us with the content of the website that
is enclosed by <p>tag and the result is display on the outputListBox, User can clear the oytputListBox when done.
The second one takes the keyword as the input and performs a google search for the given keyword, then it
grabs the title and links of each item in the result which is in total of 50. Further, user can search for
the specific keyword in the result list to filter out only the related website that contains the keyword and
highlight the row. Also it gives the total word count of the keyword searched. User can clear the listbox when done.




*/

using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Security.Policy;
using System.Windows.Forms;
using System.Xml.Linq;
using HtmlAgilityPack;
using static System.Windows.Forms.LinkLabel;
using static GP2_Group3.Form1;
using HtmlDocument = HtmlAgilityPack.HtmlDocument;

namespace GP2_Group3
{
   
    public partial class Form1 : Form
    {

       
        public Form1()
        {
            InitializeComponent();
           
        }
        // Event handler for the closeButton's Click event
        private void closeButton_Click(object sender, EventArgs e)
        {
            // Close the current form
            this.Close();

        }

        // Event handler for the searchSiteButton's Click event
        private void searchSiteButtoon_Click(object sender, EventArgs e)
        {
            // Clear the DataSource and Items of the outputListBox
            outputListBox.DataSource = null;
            outputListBox.Items.Clear();

            // Clear the Text properties of wordCountlbl, searchKeywordTextBox, and userKeywordTextBox
            wordCountlbl.Text = "";
            searchKeywordTextBox.Text = "";
            userKeywordTextBox.Text = "";

            // Trim and retrieve the URL from visitSiteTextBox
            string url = visitSiteTextBox.Text.Trim();

            // Check if the URL is not empty or null
            if (!string.IsNullOrEmpty(url))
            {

                // Make the outputListBox visible
                outputListBox.Visible = true;
               
                // Load the HTML document from the URL
                HtmlWeb web = new HtmlWeb();
                HtmlDocument doc = web.Load(url);

                // Select all paragraphs from the HTML document and trim their inner text, storing them in a list
                List<string> allParagraphs = doc.DocumentNode.Descendants("p").Select(p => p.InnerText.Trim()).ToList();

                // Clear the outputListBox 
                outputListBox.Items.Clear();
                //set DataSource to the list of paragraphs
                outputListBox.DataSource = allParagraphs;
               
            }
            else
            {
                // Display a message box indicating that a valid URL needs to be entered
                MessageBox.Show("Please enter a valid URL.");
                // Hide the outputListBox
                outputListBox.Visible = false;
                // Set focus to the visitSiteTextBox
                visitSiteTextBox.Focus();
            }
            
        }

        // Event handler for the findSitesButton's Click event
        private void findSitesButton_Click(object sender, EventArgs e)
        {
            // Clear the DataSource and Items of the outputListBox

            outputListBox.DataSource = null;
            outputListBox.Items.Clear();

            // Clear the Text properties of wordCountlbl, searchKeywordTextBox, and visitSiteTextBox
            wordCountlbl.Text = "";
            searchKeywordTextBox.Text = "";
            visitSiteTextBox.Text = "";

            // Trim and retrieve the keyword from userKeywordTextBox
            string keyWord = userKeywordTextBox.Text.Trim();

            // Check if the keyword is not empty or null
            if (!string.IsNullOrEmpty(keyWord))
            {
                // Make the outputListBox visible
                outputListBox.Visible = true;

                // Encode the keyword for use in a URL
                var query = Uri.EscapeDataString(keyWord);
                // Construct the Google search URL with the encoded keyword and a maximum of 50 search results
                var url = "http://www.google.com/search?q=" + query + "&num=50";

                    try
                    {
                          // Load the HTML document from the Google search URL
                          HtmlWeb web = new HtmlWeb();
                          web.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/74.0.3729.169 Safari/537.36";
                          var htmlDoc = web.Load(url);

                              // Check if the HTML document is not null
                             if (htmlDoc != null)
                             {
                                     // Select all search result nodes from the HTML document
                                   HtmlNodeCollection nodes = htmlDoc.DocumentNode.SelectNodes("//div[@class='yuRUbf']");

                                  // Check if there are search result nodes
                                  if (nodes != null)
                                  {
                                         // Iterate over each search result node
                                         foreach (var node in nodes)
                                         {
                                            // Extract the link and site name from the search result node
                                            string link = node.Descendants("a").FirstOrDefault()?.Attributes["href"]?.Value;
                                            string siteName = node.Descendants("h3").FirstOrDefault()?.InnerText;

                                            // Construct strings for the resource title and link
                                            string resourceTitle = "Title: " + siteName;
                                            string resourceLink = "Link:  " + link;

                                            // Add the resource title, link, and an empty line to the outputListBox
                                            outputListBox.Items.Add(resourceTitle);
                                            outputListBox.Items.Add(resourceLink);
                                             outputListBox.Items.Add("");
                                         }


                                  }
                             }
                    }
                     catch (Exception ex)
                    {
                      // Display a message box with the error message if an exception occurs
                       MessageBox.Show("An error occurred: " + ex.Message);
                    }
            }
            else
            {
                // Display a message box indicating that a keyword needs to be entered
                MessageBox.Show("Please Enter keyword to search");
                // Set focus to the userKeywordTextBox
                userKeywordTextBox.Focus();
                // Hide the outputListBox
                outputListBox.Visible = false;
            }

        }

        // Variable to store the count of selected items
        int selectionCount = 0;

        // Event handler for the searchKeywordButton's Click event
        private void searchKeywordButton_Click(object sender, EventArgs e)
        {
            // Reset the selected index of the outputListBox
            outputListBox.SelectedIndex = -1;
            // Clear the Text property of wordCountlbl
            wordCountlbl.Text = "";
            // Convert the search keyword to lowercase
            string search = searchKeywordTextBox.Text.ToLower();

            // Check if the search keyword is null, empty, or whitespace
            if (string.IsNullOrWhiteSpace(search))
            {
                // Display a message box indicating that a word needs to be entered for search
                MessageBox.Show("Enter a word to search.");
                return;
            }
            // Reset the selection count
            selectionCount = 0;
            // Iterate through each item in the outputListBox
            for (int i =0; i< outputListBox.Items.Count; i++)
            {
                // Convert the current item to lowercase
                string line = outputListBox.Items[i].ToString().ToLower();

                // Check if the current item contains the search keyword
                if (line.Contains(search))
                {
                    // Select the current item in the outputListBox
                    outputListBox.SetSelected(i, true);
                    // Increment the selection count and update the wordCountlbl
                    selectionCount++;
                    wordCountlbl.Text = selectionCount.ToString();
                }
            }

          
        }
        // Event handler for the clearButton's Click event
        private void clearButton_Click(object sender, EventArgs e)
        {
            // Clear the DataSource and Items of the outputListBox
            outputListBox.DataSource = null;
            outputListBox.Items.Clear();
            // Clear the Text properties of visitSiteTextBox, userKeywordTextBox, searchKeywordTextBox, and wordCountlbl
            visitSiteTextBox.Text = "";
            userKeywordTextBox.Text = "";
            searchKeywordTextBox.Text = "";
            wordCountlbl.Text = "";
            // Hide the outputListBox
            outputListBox.Visible = false;
        }
    }
}
