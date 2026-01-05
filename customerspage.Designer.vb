<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class customerspage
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(customerspage))
        Label2 = New Label()
        Label1 = New Label()
        PictureBox1 = New PictureBox()
        homeButton = New Button()
        username = New Label()
        DateTime = New Label()
        allcustomers = New DataGridView()
        Label3 = New Label()
        lastButton = New Button()
        forwardButton = New Button()
        backButton = New Button()
        firstButton = New Button()
        deleteButton = New Button()
        updateButton = New Button()
        addButton = New Button()
        refreshButton = New Button()
        customerAdress = New TextBox()
        Label8 = New Label()
        phoneNumber = New TextBox()
        customerName = New TextBox()
        Label5 = New Label()
        Label4 = New Label()
        Timer1 = New Timer(components)
        searchBox = New TextBox()
        Label11 = New Label()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(allcustomers, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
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
        Label2.TabIndex = 2
        Label2.Text = "."
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.LightSteelBlue
        Label1.Font = New Font("Rockwell Nova", 28.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.White
        Label1.Location = New Point(48, 28)
        Label1.Name = "Label1"
        Label1.Size = New Size(287, 62)
        Label1.TabIndex = 4
        Label1.Text = "customers"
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
        PictureBox1.TabIndex = 7
        PictureBox1.TabStop = False
        ' 
        ' homeButton
        ' 
        homeButton.BackColor = Color.WhiteSmoke
        homeButton.Font = New Font("Microsoft Sans Serif", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        homeButton.Location = New Point(488, 7)
        homeButton.Name = "homeButton"
        homeButton.Size = New Size(190, 106)
        homeButton.TabIndex = 35
        homeButton.Text = "Home"
        homeButton.UseVisualStyleBackColor = False
        ' 
        ' username
        ' 
        username.AutoSize = True
        username.BackColor = Color.LightSteelBlue
        username.Font = New Font("Microsoft Sans Serif", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        username.ForeColor = Color.White
        username.Location = New Point(1597, 28)
        username.Name = "username"
        username.Size = New Size(0, 32)
        username.TabIndex = 36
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
        DateTime.TabIndex = 37
        DateTime.Text = "Date time"
        ' 
        ' allcustomers
        ' 
        allcustomers.AllowUserToAddRows = False
        allcustomers.AllowUserToDeleteRows = False
        allcustomers.BackgroundColor = Color.LightSteelBlue
        allcustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        allcustomers.Location = New Point(26, 202)
        allcustomers.Name = "allcustomers"
        allcustomers.ReadOnly = True
        allcustomers.RowHeadersWidth = 51
        allcustomers.Size = New Size(986, 806)
        allcustomers.TabIndex = 38
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Rockwell Nova", 19.8000011F, FontStyle.Bold)
        Label3.Location = New Point(26, 152)
        Label3.Name = "Label3"
        Label3.Size = New Size(268, 47)
        Label3.TabIndex = 39
        Label3.Text = "All customers"
        ' 
        ' lastButton
        ' 
        lastButton.BackColor = Color.White
        lastButton.Font = New Font("Rockwell Nova Extra Bold", 13.8F, FontStyle.Bold)
        lastButton.Location = New Point(1677, 750)
        lastButton.Name = "lastButton"
        lastButton.Size = New Size(197, 89)
        lastButton.TabIndex = 47
        lastButton.Text = ">>||"
        lastButton.UseVisualStyleBackColor = False
        ' 
        ' forwardButton
        ' 
        forwardButton.BackColor = Color.White
        forwardButton.Font = New Font("Rockwell Nova Extra Bold", 13.8F, FontStyle.Bold)
        forwardButton.Location = New Point(1474, 750)
        forwardButton.Name = "forwardButton"
        forwardButton.Size = New Size(197, 89)
        forwardButton.TabIndex = 46
        forwardButton.Text = ">"
        forwardButton.UseVisualStyleBackColor = False
        ' 
        ' backButton
        ' 
        backButton.BackColor = Color.White
        backButton.Font = New Font("Rockwell Nova Extra Bold", 13.8F, FontStyle.Bold)
        backButton.Location = New Point(1271, 750)
        backButton.Name = "backButton"
        backButton.Size = New Size(197, 89)
        backButton.TabIndex = 45
        backButton.Text = "<"
        backButton.UseVisualStyleBackColor = False
        ' 
        ' firstButton
        ' 
        firstButton.BackColor = Color.White
        firstButton.Font = New Font("Rockwell Nova Extra Bold", 13.8F, FontStyle.Bold)
        firstButton.Location = New Point(1068, 750)
        firstButton.Name = "firstButton"
        firstButton.Size = New Size(197, 89)
        firstButton.TabIndex = 44
        firstButton.Text = "||<<"
        firstButton.UseVisualStyleBackColor = False
        ' 
        ' deleteButton
        ' 
        deleteButton.BackColor = Color.Tomato
        deleteButton.Font = New Font("Rockwell Nova", 13.8F, FontStyle.Bold)
        deleteButton.ForeColor = Color.White
        deleteButton.Location = New Point(1677, 623)
        deleteButton.Name = "deleteButton"
        deleteButton.Size = New Size(197, 89)
        deleteButton.TabIndex = 43
        deleteButton.Text = "Delete"
        deleteButton.UseVisualStyleBackColor = False
        ' 
        ' updateButton
        ' 
        updateButton.BackColor = Color.CornflowerBlue
        updateButton.Font = New Font("Rockwell Nova", 13.8F, FontStyle.Bold)
        updateButton.ForeColor = Color.White
        updateButton.Location = New Point(1474, 623)
        updateButton.Name = "updateButton"
        updateButton.Size = New Size(197, 89)
        updateButton.TabIndex = 42
        updateButton.Text = "Update"
        updateButton.UseVisualStyleBackColor = False
        ' 
        ' addButton
        ' 
        addButton.BackColor = Color.LimeGreen
        addButton.Font = New Font("Rockwell Nova", 13.8F, FontStyle.Bold)
        addButton.ForeColor = Color.White
        addButton.Location = New Point(1271, 623)
        addButton.Name = "addButton"
        addButton.Size = New Size(197, 89)
        addButton.TabIndex = 41
        addButton.Text = "Add"
        addButton.UseVisualStyleBackColor = False
        ' 
        ' refreshButton
        ' 
        refreshButton.BackColor = Color.Gold
        refreshButton.Font = New Font("Rockwell Nova", 13.8F, FontStyle.Bold)
        refreshButton.ForeColor = Color.White
        refreshButton.Location = New Point(1068, 623)
        refreshButton.Name = "refreshButton"
        refreshButton.Size = New Size(197, 89)
        refreshButton.TabIndex = 40
        refreshButton.Text = "Refresh"
        refreshButton.UseVisualStyleBackColor = False
        ' 
        ' customerAdress
        ' 
        customerAdress.Font = New Font("Rockwell Nova", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        customerAdress.Location = New Point(1354, 512)
        customerAdress.MinimumSize = New Size(491, 43)
        customerAdress.Name = "customerAdress"
        customerAdress.Size = New Size(491, 43)
        customerAdress.TabIndex = 56
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Microsoft Sans Serif", 16.2F, FontStyle.Bold)
        Label8.Location = New Point(1098, 512)
        Label8.Name = "Label8"
        Label8.Size = New Size(142, 32)
        Label8.TabIndex = 55
        Label8.Text = "Address :"
        ' 
        ' phoneNumber
        ' 
        phoneNumber.Font = New Font("Rockwell Nova", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        phoneNumber.Location = New Point(1351, 434)
        phoneNumber.MinimumSize = New Size(491, 43)
        phoneNumber.Name = "phoneNumber"
        phoneNumber.Size = New Size(494, 43)
        phoneNumber.TabIndex = 53
        ' 
        ' customerName
        ' 
        customerName.Font = New Font("Rockwell Nova", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        customerName.Location = New Point(1351, 355)
        customerName.MinimumSize = New Size(491, 43)
        customerName.Name = "customerName"
        customerName.Size = New Size(494, 43)
        customerName.TabIndex = 52
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Microsoft Sans Serif", 16.2F, FontStyle.Bold)
        Label5.Location = New Point(1098, 434)
        Label5.Name = "Label5"
        Label5.Size = New Size(229, 32)
        Label5.TabIndex = 49
        Label5.Text = "Phone number :"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Microsoft Sans Serif", 16.2F, FontStyle.Bold)
        Label4.Location = New Point(1098, 362)
        Label4.Name = "Label4"
        Label4.Size = New Size(244, 32)
        Label4.TabIndex = 48
        Label4.Text = "Customer name :"
        ' 
        ' Timer1
        ' 
        ' 
        ' searchBox
        ' 
        searchBox.BackColor = Color.White
        searchBox.Font = New Font("Rockwell Nova", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        searchBox.ForeColor = Color.DimGray
        searchBox.Location = New Point(1351, 284)
        searchBox.MinimumSize = New Size(491, 43)
        searchBox.Name = "searchBox"
        searchBox.Size = New Size(494, 43)
        searchBox.TabIndex = 58
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Font = New Font("Microsoft Sans Serif", 16.2F, FontStyle.Bold)
        Label11.Location = New Point(1094, 291)
        Label11.Name = "Label11"
        Label11.Size = New Size(204, 32)
        Label11.TabIndex = 57
        Label11.Text = "Search by ID :"
        ' 
        ' customerspage
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1924, 1033)
        Controls.Add(searchBox)
        Controls.Add(Label11)
        Controls.Add(customerAdress)
        Controls.Add(Label8)
        Controls.Add(phoneNumber)
        Controls.Add(customerName)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(lastButton)
        Controls.Add(forwardButton)
        Controls.Add(backButton)
        Controls.Add(firstButton)
        Controls.Add(deleteButton)
        Controls.Add(updateButton)
        Controls.Add(addButton)
        Controls.Add(refreshButton)
        Controls.Add(Label3)
        Controls.Add(allcustomers)
        Controls.Add(DateTime)
        Controls.Add(username)
        Controls.Add(homeButton)
        Controls.Add(PictureBox1)
        Controls.Add(Label1)
        Controls.Add(Label2)
        Name = "customerspage"
        Text = "customers"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(allcustomers, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents homeButton As Button
    Friend WithEvents username As Label
    Friend WithEvents DateTime As Label
    Friend WithEvents allcustomers As DataGridView
    Friend WithEvents Label3 As Label
    Friend WithEvents lastButton As Button
    Friend WithEvents forwardButton As Button
    Friend WithEvents backButton As Button
    Friend WithEvents firstButton As Button
    Friend WithEvents deleteButton As Button
    Friend WithEvents updateButton As Button
    Friend WithEvents addButton As Button
    Friend WithEvents refreshButton As Button
    Friend WithEvents customerAdress As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents phoneNumber As TextBox
    Friend WithEvents customerName As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Timer1 As Timer
    Friend WithEvents searchBox As TextBox
    Friend WithEvents Label11 As Label
End Class
