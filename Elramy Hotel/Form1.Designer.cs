namespace Elramy_Hotel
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.lvClients = new System.Windows.Forms.ListView();
            this.ImageListLargeIcons = new System.Windows.Forms.ImageList(this.components);
            this.ImageListSmallIcons = new System.Windows.Forms.ImageList(this.components);
            this.lblHotelTitle = new System.Windows.Forms.Label();
            this.txtEnterName = new System.Windows.Forms.TextBox();
            this.txtEnterEmail = new System.Windows.Forms.TextBox();
            this.lblName = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblGender = new System.Windows.Forms.Label();
            this.lblRangedDate = new System.Windows.Forms.Label();
            this.rbMale = new System.Windows.Forms.RadioButton();
            this.rbFemale = new System.Windows.Forms.RadioButton();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.lblDInfo = new System.Windows.Forms.Label();
            this.lblNameInfo = new System.Windows.Forms.Label();
            this.lblEndDateInfo = new System.Windows.Forms.Label();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnRemove = new System.Windows.Forms.Button();
            this.lblShowID = new System.Windows.Forms.Label();
            this.lblShowName = new System.Windows.Forms.Label();
            this.lblShowEndDate = new System.Windows.Forms.Label();
            this.cbView = new System.Windows.Forms.ComboBox();
            this.txtEnterID = new System.Windows.Forms.TextBox();
            this.lblID = new System.Windows.Forms.Label();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtEnterPhone = new System.Windows.Forms.TextBox();
            this.lblEmailInfo = new System.Windows.Forms.Label();
            this.lblShowEmail = new System.Windows.Forms.Label();
            this.lblShowPhone = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.notifyIcon1 = new System.Windows.Forms.NotifyIcon(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lvClients
            // 
            this.lvClients.HideSelection = false;
            this.lvClients.LargeImageList = this.ImageListLargeIcons;
            this.lvClients.Location = new System.Drawing.Point(22, 254);
            this.lvClients.Name = "lvClients";
            this.lvClients.Size = new System.Drawing.Size(1091, 313);
            this.lvClients.SmallImageList = this.ImageListSmallIcons;
            this.lvClients.TabIndex = 0;
            this.lvClients.UseCompatibleStateImageBehavior = false;
            // 
            // ImageListLargeIcons
            // 
            this.ImageListLargeIcons.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("ImageListLargeIcons.ImageStream")));
            this.ImageListLargeIcons.TransparentColor = System.Drawing.Color.Transparent;
            this.ImageListLargeIcons.Images.SetKeyName(0, "girl.png");
            this.ImageListLargeIcons.Images.SetKeyName(1, "boy.png");
            // 
            // ImageListSmallIcons
            // 
            this.ImageListSmallIcons.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("ImageListSmallIcons.ImageStream")));
            this.ImageListSmallIcons.TransparentColor = System.Drawing.Color.Transparent;
            this.ImageListSmallIcons.Images.SetKeyName(0, "girl.png");
            this.ImageListSmallIcons.Images.SetKeyName(1, "boy.png");
            // 
            // lblHotelTitle
            // 
            this.lblHotelTitle.AutoSize = true;
            this.lblHotelTitle.Font = new System.Drawing.Font("Century Schoolbook", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHotelTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblHotelTitle.Location = new System.Drawing.Point(312, -7);
            this.lblHotelTitle.Name = "lblHotelTitle";
            this.lblHotelTitle.Size = new System.Drawing.Size(477, 76);
            this.lblHotelTitle.TabIndex = 1;
            this.lblHotelTitle.Text = "Elramy Hotel";
            // 
            // txtEnterName
            // 
            this.txtEnterName.Location = new System.Drawing.Point(22, 122);
            this.txtEnterName.Name = "txtEnterName";
            this.txtEnterName.Size = new System.Drawing.Size(161, 20);
            this.txtEnterName.TabIndex = 1;
            this.txtEnterName.TextChanged += new System.EventHandler(this.txtEnterName_TextChanged);
            this.txtEnterName.Leave += new System.EventHandler(this.txtEnterName_Leave);
            // 
            // txtEnterEmail
            // 
            this.txtEnterEmail.Location = new System.Drawing.Point(22, 164);
            this.txtEnterEmail.Name = "txtEnterEmail";
            this.txtEnterEmail.Size = new System.Drawing.Size(161, 20);
            this.txtEnterEmail.TabIndex = 2;
            this.txtEnterEmail.TextChanged += new System.EventHandler(this.txtEnterEmail_TextChanged);
            this.txtEnterEmail.Leave += new System.EventHandler(this.txtEnterEmail_Leave);
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.Location = new System.Drawing.Point(18, 103);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(57, 18);
            this.lblName.TabIndex = 6;
            this.lblName.Text = "Name:";
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmail.Location = new System.Drawing.Point(18, 144);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(55, 18);
            this.lblEmail.TabIndex = 7;
            this.lblEmail.Text = "Email:";
            // 
            // lblGender
            // 
            this.lblGender.AutoSize = true;
            this.lblGender.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGender.Location = new System.Drawing.Point(199, 81);
            this.lblGender.Name = "lblGender";
            this.lblGender.Size = new System.Drawing.Size(68, 18);
            this.lblGender.TabIndex = 8;
            this.lblGender.Text = "Gender:";
            // 
            // lblRangedDate
            // 
            this.lblRangedDate.AutoSize = true;
            this.lblRangedDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRangedDate.Location = new System.Drawing.Point(201, 118);
            this.lblRangedDate.Name = "lblRangedDate";
            this.lblRangedDate.Size = new System.Drawing.Size(101, 18);
            this.lblRangedDate.TabIndex = 9;
            this.lblRangedDate.Text = "Date Range:";
            // 
            // rbMale
            // 
            this.rbMale.AutoSize = true;
            this.rbMale.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbMale.Location = new System.Drawing.Point(278, 81);
            this.rbMale.Name = "rbMale";
            this.rbMale.Size = new System.Drawing.Size(58, 22);
            this.rbMale.TabIndex = 4;
            this.rbMale.TabStop = true;
            this.rbMale.Text = "Male";
            this.rbMale.UseVisualStyleBackColor = true;
            this.rbMale.CheckedChanged += new System.EventHandler(this.rbMale_CheckedChanged);
            // 
            // rbFemale
            // 
            this.rbFemale.AutoSize = true;
            this.rbFemale.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbFemale.Location = new System.Drawing.Point(350, 82);
            this.rbFemale.Name = "rbFemale";
            this.rbFemale.Size = new System.Drawing.Size(75, 22);
            this.rbFemale.TabIndex = 5;
            this.rbFemale.TabStop = true;
            this.rbFemale.Text = "Female";
            this.rbFemale.UseVisualStyleBackColor = true;
            this.rbFemale.CheckedChanged += new System.EventHandler(this.rbFemale_CheckedChanged);
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(22, 235);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(1091, 13);
            this.progressBar1.TabIndex = 13;
            // 
            // lblDInfo
            // 
            this.lblDInfo.AutoSize = true;
            this.lblDInfo.Font = new System.Drawing.Font("Microsoft YaHei", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDInfo.Location = new System.Drawing.Point(822, 88);
            this.lblDInfo.Name = "lblDInfo";
            this.lblDInfo.Size = new System.Drawing.Size(30, 19);
            this.lblDInfo.TabIndex = 15;
            this.lblDInfo.Text = "ID:";
            // 
            // lblNameInfo
            // 
            this.lblNameInfo.AutoSize = true;
            this.lblNameInfo.Font = new System.Drawing.Font("Microsoft YaHei", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNameInfo.Location = new System.Drawing.Point(822, 113);
            this.lblNameInfo.Name = "lblNameInfo";
            this.lblNameInfo.Size = new System.Drawing.Size(59, 19);
            this.lblNameInfo.TabIndex = 16;
            this.lblNameInfo.Text = "Name:";
            // 
            // lblEndDateInfo
            // 
            this.lblEndDateInfo.AutoSize = true;
            this.lblEndDateInfo.Font = new System.Drawing.Font("Microsoft YaHei", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEndDateInfo.Location = new System.Drawing.Point(822, 188);
            this.lblEndDateInfo.Name = "lblEndDateInfo";
            this.lblEndDateInfo.Size = new System.Drawing.Size(82, 19);
            this.lblEndDateInfo.TabIndex = 18;
            this.lblEndDateInfo.Text = "End Date:";
            // 
            // btnAdd
            // 
            this.btnAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.Location = new System.Drawing.Point(1030, 80);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(83, 42);
            this.btnAdd.TabIndex = 8;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnRemove
            // 
            this.btnRemove.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRemove.Location = new System.Drawing.Point(1030, 166);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(83, 42);
            this.btnRemove.TabIndex = 9;
            this.btnRemove.Text = "Remove";
            this.btnRemove.UseVisualStyleBackColor = true;
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
            // 
            // lblShowID
            // 
            this.lblShowID.AutoSize = true;
            this.lblShowID.ForeColor = System.Drawing.Color.Black;
            this.lblShowID.Location = new System.Drawing.Point(854, 92);
            this.lblShowID.Name = "lblShowID";
            this.lblShowID.Size = new System.Drawing.Size(55, 13);
            this.lblShowID.TabIndex = 22;
            this.lblShowID.Text = "11111111";
            // 
            // lblShowName
            // 
            this.lblShowName.AutoSize = true;
            this.lblShowName.ForeColor = System.Drawing.Color.Black;
            this.lblShowName.Location = new System.Drawing.Point(882, 117);
            this.lblShowName.Name = "lblShowName";
            this.lblShowName.Size = new System.Drawing.Size(55, 13);
            this.lblShowName.TabIndex = 23;
            this.lblShowName.Text = "11111111";
            // 
            // lblShowEndDate
            // 
            this.lblShowEndDate.AutoSize = true;
            this.lblShowEndDate.ForeColor = System.Drawing.Color.Black;
            this.lblShowEndDate.Location = new System.Drawing.Point(904, 192);
            this.lblShowEndDate.Name = "lblShowEndDate";
            this.lblShowEndDate.Size = new System.Drawing.Size(55, 13);
            this.lblShowEndDate.TabIndex = 25;
            this.lblShowEndDate.Text = "11111111";
            // 
            // cbView
            // 
            this.cbView.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbView.FormattingEnabled = true;
            this.cbView.Items.AddRange(new object[] {
            "Details",
            "Large Icons",
            "Small Icons",
            "Tile",
            "List"});
            this.cbView.Location = new System.Drawing.Point(497, 84);
            this.cbView.Name = "cbView";
            this.cbView.Size = new System.Drawing.Size(118, 21);
            this.cbView.TabIndex = 7;
            this.cbView.SelectedIndexChanged += new System.EventHandler(this.cbView_SelectedIndexChanged);
            // 
            // txtEnterID
            // 
            this.txtEnterID.Location = new System.Drawing.Point(21, 80);
            this.txtEnterID.Name = "txtEnterID";
            this.txtEnterID.Size = new System.Drawing.Size(161, 20);
            this.txtEnterID.TabIndex = 0;
            this.txtEnterID.TextChanged += new System.EventHandler(this.txtEnterID_TextChanged);
            this.txtEnterID.Leave += new System.EventHandler(this.txtEnterID_Leave);
            // 
            // lblID
            // 
            this.lblID.AutoSize = true;
            this.lblID.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblID.Location = new System.Drawing.Point(19, 61);
            this.lblID.Name = "lblID";
            this.lblID.Size = new System.Drawing.Size(29, 18);
            this.lblID.TabIndex = 5;
            this.lblID.Text = "ID:";
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPhone.Location = new System.Drawing.Point(19, 187);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(61, 18);
            this.lblPhone.TabIndex = 28;
            this.lblPhone.Text = "Phone:";
            // 
            // txtEnterPhone
            // 
            this.txtEnterPhone.Location = new System.Drawing.Point(22, 208);
            this.txtEnterPhone.Name = "txtEnterPhone";
            this.txtEnterPhone.Size = new System.Drawing.Size(161, 20);
            this.txtEnterPhone.TabIndex = 3;
            this.txtEnterPhone.TextChanged += new System.EventHandler(this.txtEnterPhone_TextChanged);
            this.txtEnterPhone.Leave += new System.EventHandler(this.txtEnterPhone_Leave);
            // 
            // lblEmailInfo
            // 
            this.lblEmailInfo.AutoSize = true;
            this.lblEmailInfo.Font = new System.Drawing.Font("Microsoft YaHei", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmailInfo.Location = new System.Drawing.Point(822, 138);
            this.lblEmailInfo.Name = "lblEmailInfo";
            this.lblEmailInfo.Size = new System.Drawing.Size(54, 19);
            this.lblEmailInfo.TabIndex = 17;
            this.lblEmailInfo.Text = "Email:";
            // 
            // lblShowEmail
            // 
            this.lblShowEmail.AutoSize = true;
            this.lblShowEmail.ForeColor = System.Drawing.Color.Black;
            this.lblShowEmail.Location = new System.Drawing.Point(876, 142);
            this.lblShowEmail.Name = "lblShowEmail";
            this.lblShowEmail.Size = new System.Drawing.Size(55, 13);
            this.lblShowEmail.TabIndex = 24;
            this.lblShowEmail.Text = "11111111";
            // 
            // lblShowPhone
            // 
            this.lblShowPhone.AutoSize = true;
            this.lblShowPhone.ForeColor = System.Drawing.Color.Black;
            this.lblShowPhone.Location = new System.Drawing.Point(880, 166);
            this.lblShowPhone.Name = "lblShowPhone";
            this.lblShowPhone.Size = new System.Drawing.Size(55, 13);
            this.lblShowPhone.TabIndex = 30;
            this.lblShowPhone.Text = "11111111";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft YaHei", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(822, 163);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(62, 19);
            this.label2.TabIndex = 29;
            this.label2.Text = "Phone:";
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(228, 147);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(197, 20);
            this.dateTimePicker1.TabIndex = 6;
            this.dateTimePicker1.UseWaitCursor = true;
            this.dateTimePicker1.ValueChanged += new System.EventHandler(this.dateTimePicker1_ValueChanged);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Elramy_Hotel.Properties.Resources.QuestionMark;
            this.pictureBox1.Location = new System.Drawing.Point(669, 88);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(147, 119);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 14;
            this.pictureBox1.TabStop = false;
            // 
            // notifyIcon1
            // 
            this.notifyIcon1.Text = "notifyIcon1";
            this.notifyIcon1.Visible = true;
            this.notifyIcon1.BalloonTipClicked += new System.EventHandler(this.notifyIcon1_BalloonTipClicked);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AntiqueWhite;
            this.ClientSize = new System.Drawing.Size(1138, 581);
            this.Controls.Add(this.lblShowPhone);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblPhone);
            this.Controls.Add(this.txtEnterPhone);
            this.Controls.Add(this.cbView);
            this.Controls.Add(this.lblShowEndDate);
            this.Controls.Add(this.lblShowEmail);
            this.Controls.Add(this.lblShowName);
            this.Controls.Add(this.lblShowID);
            this.Controls.Add(this.btnRemove);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.lblEndDateInfo);
            this.Controls.Add(this.lblEmailInfo);
            this.Controls.Add(this.lblNameInfo);
            this.Controls.Add(this.lblDInfo);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.progressBar1);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.rbFemale);
            this.Controls.Add(this.rbMale);
            this.Controls.Add(this.lblRangedDate);
            this.Controls.Add(this.lblGender);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.lblID);
            this.Controls.Add(this.txtEnterEmail);
            this.Controls.Add(this.txtEnterName);
            this.Controls.Add(this.txtEnterID);
            this.Controls.Add(this.lblHotelTitle);
            this.Controls.Add(this.lvClients);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView lvClients;
        private System.Windows.Forms.Label lblHotelTitle;
        private System.Windows.Forms.TextBox txtEnterName;
        private System.Windows.Forms.TextBox txtEnterEmail;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblGender;
        private System.Windows.Forms.Label lblRangedDate;
        private System.Windows.Forms.RadioButton rbMale;
        private System.Windows.Forms.RadioButton rbFemale;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblDInfo;
        private System.Windows.Forms.Label lblNameInfo;
        private System.Windows.Forms.Label lblEndDateInfo;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Label lblShowID;
        private System.Windows.Forms.Label lblShowName;
        private System.Windows.Forms.Label lblShowEndDate;
        private System.Windows.Forms.ComboBox cbView;
        private System.Windows.Forms.TextBox txtEnterID;
        private System.Windows.Forms.Label lblID;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtEnterPhone;
        private System.Windows.Forms.Label lblEmailInfo;
        private System.Windows.Forms.Label lblShowEmail;
        private System.Windows.Forms.Label lblShowPhone;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ImageList ImageListSmallIcons;
        private System.Windows.Forms.ImageList ImageListLargeIcons;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.NotifyIcon notifyIcon1;
    }
}

