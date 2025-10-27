namespace Lab3B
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
            this.Hairdresser = new System.Windows.Forms.GroupBox();
            this.HairDresserBox = new System.Windows.Forms.ComboBox();
            this.Service = new System.Windows.Forms.GroupBox();
            this.ServiceListBox = new System.Windows.Forms.ListBox();
            this.Items = new System.Windows.Forms.GroupBox();
            this.ChargedItems = new System.Windows.Forms.ListBox();
            this.PriceBoc = new System.Windows.Forms.GroupBox();
            this.Price = new System.Windows.Forms.ListBox();
            this.Exit = new System.Windows.Forms.Button();
            this.Reset = new System.Windows.Forms.Button();
            this.AddService = new System.Windows.Forms.Button();
            this.CalculateTotal = new System.Windows.Forms.Button();
            this.display = new System.Windows.Forms.TextBox();
            this.TotalPrice = new System.Windows.Forms.Label();
            this.Hairdresser.SuspendLayout();
            this.Service.SuspendLayout();
            this.Items.SuspendLayout();
            this.PriceBoc.SuspendLayout();
            this.SuspendLayout();
            // 
            // Hairdresser
            // 
            this.Hairdresser.Controls.Add(this.HairDresserBox);
            this.Hairdresser.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Hairdresser.Location = new System.Drawing.Point(23, 32);
            this.Hairdresser.Name = "Hairdresser";
            this.Hairdresser.Size = new System.Drawing.Size(179, 213);
            this.Hairdresser.TabIndex = 0;
            this.Hairdresser.TabStop = false;
            this.Hairdresser.Text = "Select a Hairdresser";
            // 
            // HairDresserBox
            // 
            this.HairDresserBox.DisplayMember = "0";
            this.HairDresserBox.FormattingEnabled = true;
            this.HairDresserBox.Items.AddRange(new object[] {
            "Jane Samley",
            "Pat Johnson ",
            "Ron Chambers ",
            "Sue Pallon ",
            "Laura Renkins"});
            this.HairDresserBox.Location = new System.Drawing.Point(15, 40);
            this.HairDresserBox.Name = "HairDresserBox";
            this.HairDresserBox.Size = new System.Drawing.Size(137, 24);
            this.HairDresserBox.TabIndex = 3;
            this.HairDresserBox.SelectedIndexChanged += new System.EventHandler(this.HairDresserBox_SelectedIndexChanged_1);
            // 
            // Service
            // 
            this.Service.Controls.Add(this.ServiceListBox);
            this.Service.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Service.Location = new System.Drawing.Point(227, 32);
            this.Service.Name = "Service";
            this.Service.Size = new System.Drawing.Size(200, 213);
            this.Service.TabIndex = 1;
            this.Service.TabStop = false;
            this.Service.Text = "Services";
            // 
            // ServiceListBox
            // 
            this.ServiceListBox.FormattingEnabled = true;
            this.ServiceListBox.ItemHeight = 16;
            this.ServiceListBox.Items.AddRange(new object[] {
            "Cut",
            "Wash, blow-dry and style ",
            "Colour ",
            "Highlights ",
            "Extensions ",
            "Up-do"});
            this.ServiceListBox.Location = new System.Drawing.Point(6, 40);
            this.ServiceListBox.Name = "ServiceListBox";
            this.ServiceListBox.Size = new System.Drawing.Size(188, 116);
            this.ServiceListBox.TabIndex = 0;
            this.ServiceListBox.SelectedIndexChanged += new System.EventHandler(this.ServiceListBox_SelectedIndexChanged);
            // 
            // Items
            // 
            this.Items.Controls.Add(this.ChargedItems);
            this.Items.Location = new System.Drawing.Point(447, 32);
            this.Items.Name = "Items";
            this.Items.Size = new System.Drawing.Size(200, 213);
            this.Items.TabIndex = 2;
            this.Items.TabStop = false;
            this.Items.Text = "Charged Items:";
            // 
            // ChargedItems
            // 
            this.ChargedItems.FormattingEnabled = true;
            this.ChargedItems.ItemHeight = 16;
            this.ChargedItems.Location = new System.Drawing.Point(6, 40);
            this.ChargedItems.Name = "ChargedItems";
            this.ChargedItems.Size = new System.Drawing.Size(187, 164);
            this.ChargedItems.TabIndex = 0;
            // 
            // PriceBoc
            // 
            this.PriceBoc.Controls.Add(this.Price);
            this.PriceBoc.Location = new System.Drawing.Point(683, 32);
            this.PriceBoc.Name = "PriceBoc";
            this.PriceBoc.Size = new System.Drawing.Size(200, 213);
            this.PriceBoc.TabIndex = 3;
            this.PriceBoc.TabStop = false;
            this.PriceBoc.Text = "Total Cost";
            // 
            // Price
            // 
            this.Price.FormattingEnabled = true;
            this.Price.ItemHeight = 16;
            this.Price.Location = new System.Drawing.Point(17, 40);
            this.Price.Name = "Price";
            this.Price.Size = new System.Drawing.Size(165, 164);
            this.Price.TabIndex = 0;
            // 
            // Exit
            // 
            this.Exit.Location = new System.Drawing.Point(683, 308);
            this.Exit.Name = "Exit";
            this.Exit.Size = new System.Drawing.Size(97, 23);
            this.Exit.TabIndex = 4;
            this.Exit.Text = "Exit";
            this.Exit.UseVisualStyleBackColor = true;
            this.Exit.Click += new System.EventHandler(this.Exit_Click);
            // 
            // Reset
            // 
            this.Reset.Location = new System.Drawing.Point(572, 308);
            this.Reset.Name = "Reset";
            this.Reset.Size = new System.Drawing.Size(98, 23);
            this.Reset.TabIndex = 5;
            this.Reset.Text = "Reset";
            this.Reset.UseVisualStyleBackColor = true;
            this.Reset.Click += new System.EventHandler(this.Reset_Click);
            // 
            // AddService
            // 
            this.AddService.Location = new System.Drawing.Point(247, 308);
            this.AddService.Name = "AddService";
            this.AddService.Size = new System.Drawing.Size(121, 23);
            this.AddService.TabIndex = 6;
            this.AddService.Text = "Add Service";
            this.AddService.UseVisualStyleBackColor = true;
            this.AddService.Click += new System.EventHandler(this.AddService_Click);
            // 
            // CalculateTotal
            // 
            this.CalculateTotal.Location = new System.Drawing.Point(388, 308);
            this.CalculateTotal.Name = "CalculateTotal";
            this.CalculateTotal.Size = new System.Drawing.Size(175, 23);
            this.CalculateTotal.TabIndex = 7;
            this.CalculateTotal.Text = "Calculate Total";
            this.CalculateTotal.UseVisualStyleBackColor = true;
            this.CalculateTotal.Click += new System.EventHandler(this.CalculateTotal_Click);
            // 
            // display
            // 
            this.display.Location = new System.Drawing.Point(732, 262);
            this.display.Name = "display";
            this.display.Size = new System.Drawing.Size(133, 22);
            this.display.TabIndex = 8;
            // 
            // TotalPrice
            // 
            this.TotalPrice.AutoSize = true;
            this.TotalPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TotalPrice.Location = new System.Drawing.Point(603, 262);
            this.TotalPrice.Name = "TotalPrice";
            this.TotalPrice.Size = new System.Drawing.Size(123, 25);
            this.TotalPrice.TabIndex = 9;
            this.TotalPrice.Text = "Total Price:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(915, 369);
            this.Controls.Add(this.TotalPrice);
            this.Controls.Add(this.display);
            this.Controls.Add(this.CalculateTotal);
            this.Controls.Add(this.AddService);
            this.Controls.Add(this.Reset);
            this.Controls.Add(this.Exit);
            this.Controls.Add(this.PriceBoc);
            this.Controls.Add(this.Items);
            this.Controls.Add(this.Service);
            this.Controls.Add(this.Hairdresser);
            this.Name = "Form1";
            this.Text = "Perfect Cut Hair Salon";
            this.Hairdresser.ResumeLayout(false);
            this.Service.ResumeLayout(false);
            this.Items.ResumeLayout(false);
            this.PriceBoc.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox Hairdresser;
        private System.Windows.Forms.GroupBox Service;
        private System.Windows.Forms.ListBox ServiceListBox;
        private System.Windows.Forms.GroupBox Items;
        private System.Windows.Forms.ComboBox HairDresserBox;
        private System.Windows.Forms.ListBox ChargedItems;
        private System.Windows.Forms.GroupBox PriceBoc;
        private System.Windows.Forms.ListBox Price;
        private System.Windows.Forms.Button Exit;
        private System.Windows.Forms.Button Reset;
        private System.Windows.Forms.Button AddService;
        private System.Windows.Forms.Button CalculateTotal;
        private System.Windows.Forms.TextBox display;
        private System.Windows.Forms.Label TotalPrice;
    }
}

