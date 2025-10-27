using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.WebSockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
// I, Balihang Rai, 000925041 certify that this material is my original work.  No other person's work has been used without due acknowledgement.

namespace Lab3B
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            HairDresserBox.SelectedIndex = 0; // initial index of the combo box
        }


        private bool checkHairdreser = false; // default status of the combo box

        

        private void ServiceListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
          
        }

        private void HairDresserBox_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void Exit_Click(object sender, EventArgs e)
        {
            Close(); // closes the program
        }
     
        private void Reset_Click(object sender, EventArgs e)
        {
            HairDresserBox.SelectedIndex = 0;
            HairDresserBox.Enabled = true;
            checkHairdreser = false;
            display.Text = "";
            ChargedItems.Items.Clear();
            Price.Items.Clear();


        }

        private void CalculateTotal_Click(object sender, EventArgs e)
        {
            int Total = 0; 
            foreach(var item in Price.Items)
            {
                if (int.TryParse(item.ToString(), out int result))
                {
                
                    Total += result;

                }
            }
            display.Text = Total.ToString();
            
        }

        private void AddService_Click(object sender, EventArgs e)
        {
            if (HairDresserBox.SelectedIndex == 0 && !checkHairdreser)
            {
                string hairdresserName = HairDresserBox.GetItemText(HairDresserBox.SelectedItem);
                ChargedItems.Items.Add(hairdresserName);
                int price = 30; // Rate for the selected hairdresser
                Price.Items.Add(price);

                checkHairdreser = true; // true when hairdresser is added 

            }
            if (HairDresserBox.SelectedIndex == 1 && !checkHairdreser)
            {
                string hairdresserName = HairDresserBox.GetItemText(HairDresserBox.SelectedItem);
                ChargedItems.Items.Add(hairdresserName);
                int price = 45; // Rate for the selected hairdresser
                Price.Items.Add(price);

                checkHairdreser = true;

            }
            if (HairDresserBox.SelectedIndex == 2 && !checkHairdreser)
            {
                string hairdresserName = HairDresserBox.GetItemText(HairDresserBox.SelectedItem);
                ChargedItems.Items.Add(hairdresserName);
                int price = 40; // Rate for the selected hairdresser
                Price.Items.Add(price);

                checkHairdreser = true;

            }
            if (HairDresserBox.SelectedIndex == 3 && !checkHairdreser)
            {
                string hairdresserName = HairDresserBox.GetItemText(HairDresserBox.SelectedItem);
                ChargedItems.Items.Add(hairdresserName);
                int price = 55; // Rate for the selected hairdresser
                Price.Items.Add(price);

                checkHairdreser = true;

            }
            if (HairDresserBox.SelectedIndex == 4 && !checkHairdreser)
            {
                string hairdresserName = HairDresserBox.GetItemText(HairDresserBox.SelectedItem);
                ChargedItems.Items.Add(hairdresserName);
                int price = 50; // Rate for the selected hairdresser
                Price.Items.Add(price);

                checkHairdreser = true;

            }
            // if a hairdresser is already selected the user will be unable to make changes to the combo box

            if (HairDresserBox.SelectedItem != null)
            {
                HairDresserBox.Enabled = false; ; 
            }
            //adds charges to services
            if (ServiceListBox.SelectedIndex != -1) {
                string serviceType = ServiceListBox.SelectedItem.ToString();
                ChargedItems.Items.Add(serviceType);
                
            }
            if (ServiceListBox.SelectedIndex == 0)
            {
                int servicePrice = 30; 
                Price.Items.Add(servicePrice);
            }
            if (ServiceListBox.SelectedIndex == 1)
            {
                int servicePrice = 20;
                Price.Items.Add(servicePrice);
            }
            if (ServiceListBox.SelectedIndex == 2)
            {
                int servicePrice = 40;
                Price.Items.Add(servicePrice);
            }
            if (ServiceListBox.SelectedIndex == 3)
            {
                int servicePrice = 50;
                Price.Items.Add(servicePrice);
            }
            if (ServiceListBox.SelectedIndex == 4)
            {
                int servicePrice = 200;
                Price.Items.Add(servicePrice);
            }
            if (ServiceListBox.SelectedIndex == 5)
            {
                int servicePrice = 60;
                Price.Items.Add(servicePrice);
            }

        }



    }
}
