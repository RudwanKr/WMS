<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class userspage
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(userspage))
        homeButton = New Button()
        PictureBox1 = New PictureBox()
        Label1 = New Label()
        Label2 = New Label()
        username = New Label()
        DateTime = New Label()
        Timer1 = New Timer(components)
        allUsers = New DataGridView()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        Label8 = New Label()
        fullName = New TextBox()
        Password = New TextBox()
        phoneNumber = New TextBox()
        searchBox = New TextBox()
        usernameLabel = New TextBox()
        lastButton = New Button()
        forwardButton = New Button()
        backButton = New Button()
        firstButton = New Button()
        deleteButton = New Button()
        updateButton = New Button()
        addButton = New Button()
        refreshButton = New Button()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(allUsers, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' homeButton
        ' 
        homeButton.BackColor = Color.WhiteSmoke
        homeButton.Font = New Font("Microsoft Sans Serif", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        homeButton.Location = New Point(488, 7)
        homeButton.Name = "homeButton"
        homeButton.Size = New Size(190, 106)
        homeButton.TabIndex = 38
        homeButton.Text = "Home"
        homeButton.UseVisualStyleBackColor = False
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackColor = Color.LightSteelBlue
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(319, 0)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Padding = New Padding(10)
        PictureBox1.Size = New Size(135, 120)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 37
        PictureBox1.TabStop = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.LightSteelBlue
        Label1.Font = New Font("Rockwell Nova", 28.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.White
        Label1.Location = New Point(48, 28)
        Label1.Name = "Label1"
        Label1.Size = New Size(163, 62)
        Label1.TabIndex = 36
        Label1.Text = "Users"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.LightSteelBlue
        Label2.ForeColor = Color.LightSteelBlue
        Label2.Location = New Point(0, 0)
        Label2.Name = "Label2"
        Label2.Padding = New Padding(1920, 100, 0, 0)
        Label2.Size = New Size(1932, 120)
        Label2.TabIndex = 35
        Label2.Text = "."
        ' 
        ' username
        ' 
        username.AutoSize = True
        username.BackColor = Color.LightSteelBlue
        username.Font = New Font("Microsoft Sans Serif", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        username.ForeColor = Color.White
        username.Location = New Point(1597, 28)
        username.Name = "username"
        username.Size = New Size(148, 32)
        username.TabIndex = 39
        username.Text = "username"
        ' 
        ' DateTime
        ' 
        DateTime.AutoSize = True
        DateTime.BackColor = Color.LightSteelBlue
        DateTime.Font = New Font("Microsoft Sans Serif", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        DateTime.ForeColor = Color.White
        DateTime.Location = New Point(1597, 67)
        DateTime.Name = "DateTime"
        DateTime.Size = New Size(144, 32)
        DateTime.TabIndex = 40
        DateTime.Text = "Date time"
        ' 
        ' Timer1
        ' 
        ' 
        ' allUsers
        ' 
        allUsers.AllowUserToAddRows = False
        allUsers.AllowUserToDeleteRows = False
        allUsers.BackgroundColor = Color.LightSteelBlue
        allUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        allUsers.Location = New Point(26, 202)
        allUsers.Name = "allUsers"
        allUsers.ReadOnly = True
        allUsers.RowHeadersWidth = 51
        allUsers.Size = New Size(946, 806)
        allUsers.TabIndex = 41
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Rockwell Nova", 19.8000011F, FontStyle.Bold)
        Label3.Location = New Point(26, 152)
        Label3.Name = "Label3"
        Label3.Size = New Size(176, 47)
        Label3.TabIndex = 42
        Label3.Text = "All users"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Microsoft Sans Serif", 16.2F, FontStyle.Bold)
        Label4.Location = New Point(1049, 295)
        Label4.Name = "Label4"
        Label4.Size = New Size(169, 32)
        Label4.TabIndex = 43
        Label4.Text = "Username :"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Microsoft Sans Serif", 16.2F, FontStyle.Bold)
        Label5.Location = New Point(1049, 202)
        Label5.Name = "Label5"
        Label5.Size = New Size(204, 32)
        Label5.TabIndex = 44
        Label5.Text = "Search by ID :"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Microsoft Sans Serif", 16.2F, FontStyle.Bold)
        Label6.Location = New Point(1049, 376)
        Label6.Name = "Label6"
        Label6.Size = New Size(165, 32)
        Label6.TabIndex = 45
        Label6.Text = "Full name :"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Microsoft Sans Serif", 16.2F, FontStyle.Bold)
        Label7.Location = New Point(1049, 464)
        Label7.Name = "Label7"
        Label7.Size = New Size(163, 32)
        Label7.TabIndex = 46
        Label7.Text = "Password :"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Microsoft Sans Serif", 16.2F, FontStyle.Bold)
        Label8.Location = New Point(1049, 541)
        Label8.Name = "Label8"
        Label8.Size = New Size(229, 32)
        Label8.TabIndex = 47
        Label8.Text = "Phone number :"
        ' 
        ' fullName
        ' 
        fullName.Font = New Font("Rockwell Nova", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        fullName.Location = New Point(1293, 376)
        fullName.MinimumSize = New Size(491, 43)
        fullName.Name = "fullName"
        fullName.Size = New Size(494, 43)
        fullName.TabIndex = 52
        ' 
        ' Password
        ' 
        Password.Font = New Font("Rockwell Nova", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Password.Location = New Point(1293, 464)
        Password.MinimumSize = New Size(491, 43)
        Password.Name = "Password"
        Password.PasswordChar = "*"c
        Password.Size = New Size(491, 43)
        Password.TabIndex = 51
        ' 
        ' phoneNumber
        ' 
        phoneNumber.Font = New Font("Rockwell Nova", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        phoneNumber.Location = New Point(1293, 541)
        phoneNumber.MinimumSize = New Size(491, 43)
        phoneNumber.Name = "phoneNumber"
        phoneNumber.Size = New Size(491, 43)
        phoneNumber.TabIndex = 50
        ' 
        ' searchBox
        ' 
        searchBox.Font = New Font("Rockwell Nova", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        searchBox.Location = New Point(1293, 202)
        searchBox.MinimumSize = New Size(491, 43)
        searchBox.Name = "searchBox"
        searchBox.Size = New Size(494, 43)
        searchBox.TabIndex = 49
        ' 
        ' usernameLabel
        ' 
        usernameLabel.Font = New Font("Rockwell Nova", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        usernameLabel.Location = New Point(1293, 288)
        usernameLabel.MinimumSize = New Size(491, 43)
        usernameLabel.Name = "usernameLabel"
        usernameLabel.Size = New Size(494, 43)
        usernameLabel.TabIndex = 48
        ' 
        ' lastButton
        ' 
        lastButton.BackColor = Color.White
        lastButton.Font = New Font("Rockwell Nova Extra Bold", 13.8F, FontStyle.Bold)
        lastButton.Location = New Point(1646, 822)
        lastButton.Name = "lastButton"
        lastButton.Size = New Size(197, 89)
        lastButton.TabIndex = 60
        lastButton.Text = ">>||"
        lastButton.UseVisualStyleBackColor = False
        ' 
        ' forwardButton
        ' 
        forwardButton.BackColor = Color.White
        forwardButton.Font = New Font("Rockwell Nova Extra Bold", 13.8F, FontStyle.Bold)
        forwardButton.Location = New Point(1443, 822)
        forwardButton.Name = "forwardButton"
        forwardButton.Size = New Size(197, 89)
        forwardButton.TabIndex = 59
        forwardButton.Text = ">"
        forwardButton.UseVisualStyleBackColor = False
        ' 
        ' backButton
        ' 
        backButton.BackColor = Color.White
        backButton.Font = New Font("Rockwell Nova Extra Bold", 13.8F, FontStyle.Bold)
        backButton.Location = New Point(1240, 822)
        backButton.Name = "backButton"
        backButton.Size = New Size(197, 89)
        backButton.TabIndex = 58
        backButton.Text = "<"
        backButton.UseVisualStyleBackColor = False
        ' 
        ' firstButton
        ' 
        firstButton.BackColor = Color.White
        firstButton.Font = New Font("Rockwell Nova Extra Bold", 13.8F, FontStyle.Bold)
        firstButton.Location = New Point(1037, 822)
        firstButton.Name = "firstButton"
        firstButton.Size = New Size(197, 89)
        firstButton.TabIndex = 57
        firstButton.Text = "||<<"
        firstButton.UseVisualStyleBackColor = False
        ' 
        ' deleteButton
        ' 
        deleteButton.BackColor = Color.Tomato
        deleteButton.Font = New Font("Rockwell Nova", 13.8F, FontStyle.Bold)
        deleteButton.ForeColor = Color.White
        deleteButton.Location = New Point(1646, 695)
        deleteButton.Name = "deleteButton"
        deleteButton.Size = New Size(197, 89)
        deleteButton.TabIndex = 56
        deleteButton.Text = "Delete"
        deleteButton.UseVisualStyleBackColor = False
        ' 
        ' updateButton
        ' 
        updateButton.BackColor = Color.CornflowerBlue
        updateButton.Font = New Font("Rockwell Nova", 13.8F, FontStyle.Bold)
        updateButton.ForeColor = Color.White
        updateButton.Location = New Point(1443, 695)
        updateButton.Name = "updateButton"
        updateButton.Size = New Size(197, 89)
        updateButton.TabIndex = 55
        updateButton.Text = "Update"
        updateButton.UseVisualStyleBackColor = False
        ' 
        ' addButton
        ' 
        addButton.BackColor = Color.LimeGreen
        addButton.Font = New Font("Rockwell Nova", 13.8F, FontStyle.Bold)
        addButton.ForeColor = Color.White
        addButton.Location = New Point(1240, 695)
        addButton.Name = "addButton"
        addButton.Size = New Size(197, 89)
        addButton.TabIndex = 54
        addButton.Text = "Add"
        addButton.UseVisualStyleBackColor = False
        ' 
        ' refreshButton
        ' 
        refreshButton.BackColor = Color.Gold
        refreshButton.Font = New Font("Rockwell Nova", 13.8F, FontStyle.Bold)
        refreshButton.ForeColor = Color.White
        refreshButton.Location = New Point(1037, 695)
        refreshButton.Name = "refreshButton"
        refreshButton.Size = New Size(197, 89)
        refreshButton.TabIndex = 53
        refreshButton.Text = "Refresh"
        refreshButton.UseVisualStyleBackColor = False
        ' 
        ' userspage
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1924, 1033)
        Controls.Add(lastButton)
        Controls.Add(forwardButton)
        Controls.Add(backButton)
        Controls.Add(firstButton)
        Controls.Add(deleteButton)
        Controls.Add(updateButton)
        Controls.Add(addButton)
        Controls.Add(refreshButton)
        Controls.Add(fullName)
        Controls.Add(Password)
        Controls.Add(phoneNumber)
        Controls.Add(searchBox)
        Controls.Add(usernameLabel)
        Controls.Add(Label8)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(allUsers)
        Controls.Add(DateTime)
        Controls.Add(username)
        Controls.Add(homeButton)
        Controls.Add(PictureBox1)
        Controls.Add(Label1)
        Controls.Add(Label2)
        Name = "userspage"
        Text = "users"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(allUsers, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents homeButton As Button
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents username As Label
    Friend WithEvents DateTime As Label
    Friend WithEvents Timer1 As Timer
    Friend WithEvents allUsers As DataGridView
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents fullName As TextBox
    Friend WithEvents Password As TextBox
    Friend WithEvents phoneNumber As TextBox
    Friend WithEvents searchBox As TextBox
    Friend WithEvents usernameLabel As TextBox
    Friend WithEvents lastButton As Button
    Friend WithEvents forwardButton As Button
    Friend WithEvents backButton As Button
    Friend WithEvents firstButton As Button
    Friend WithEvents deleteButton As Button
    Friend WithEvents updateButton As Button
    Friend WithEvents addButton As Button
    Friend WithEvents refreshButton As Button
End Class
