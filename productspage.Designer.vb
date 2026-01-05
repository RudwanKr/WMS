<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class productspage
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(productspage))
        Dim DataGridViewCellStyle2 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Label2 = New Label()
        Label1 = New Label()
        PictureBox1 = New PictureBox()
        allproducts = New DataGridView()
        Label3 = New Label()
        refreshButton = New Button()
        addButton = New Button()
        updateButton = New Button()
        deleteButton = New Button()
        lastButton = New Button()
        forwardButton = New Button()
        backButton = New Button()
        firstButton = New Button()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        prodName = New TextBox()
        prodQuantity = New TextBox()
        prodDescribe = New TextBox()
        prodPrice = New TextBox()
        Label8 = New Label()
        piecesInBox = New TextBox()
        Label9 = New Label()
        Label10 = New Label()
        manDate = New DateTimePicker()
        expDate = New DateTimePicker()
        username = New Label()
        DateTime = New Label()
        Timer1 = New Timer(components)
        homeButton = New Button()
        searchBox = New TextBox()
        Label11 = New Label()
        refreshProducts = New Button()
        expiredProductsBTN = New Button()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(allproducts, ComponentModel.ISupportInitialize).BeginInit()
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
        Label1.Size = New Size(248, 62)
        Label1.TabIndex = 3
        Label1.Text = "Products"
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
        PictureBox1.TabIndex = 6
        PictureBox1.TabStop = False
        ' 
        ' allproducts
        ' 
        allproducts.AllowUserToAddRows = False
        allproducts.AllowUserToDeleteRows = False
        allproducts.AllowUserToResizeColumns = False
        allproducts.AllowUserToResizeRows = False
        allproducts.BackgroundColor = Color.LightSteelBlue
        allproducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        allproducts.Location = New Point(26, 202)
        allproducts.Name = "allproducts"
        allproducts.ReadOnly = True
        allproducts.RowHeadersWidth = 51
        DataGridViewCellStyle2.ForeColor = Color.Black
        DataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(CByte(192), CByte(192), CByte(255))
        DataGridViewCellStyle2.WrapMode = DataGridViewTriState.True
        allproducts.RowsDefaultCellStyle = DataGridViewCellStyle2
        allproducts.Size = New Size(1054, 806)
        allproducts.TabIndex = 7
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Rockwell Nova", 19.8000011F, FontStyle.Bold)
        Label3.Location = New Point(26, 152)
        Label3.Name = "Label3"
        Label3.Size = New Size(238, 47)
        Label3.TabIndex = 8
        Label3.Text = "All products"
        ' 
        ' refreshButton
        ' 
        refreshButton.BackColor = Color.Gold
        refreshButton.Font = New Font("Rockwell Nova", 13.8F, FontStyle.Bold)
        refreshButton.ForeColor = Color.White
        refreshButton.Location = New Point(1139, 823)
        refreshButton.Name = "refreshButton"
        refreshButton.Size = New Size(180, 89)
        refreshButton.TabIndex = 9
        refreshButton.Text = "Refresh"
        refreshButton.UseVisualStyleBackColor = False
        ' 
        ' addButton
        ' 
        addButton.BackColor = Color.LimeGreen
        addButton.Font = New Font("Rockwell Nova", 13.8F, FontStyle.Bold)
        addButton.ForeColor = Color.White
        addButton.Location = New Point(1325, 823)
        addButton.Name = "addButton"
        addButton.Size = New Size(180, 89)
        addButton.TabIndex = 10
        addButton.Text = "Add"
        addButton.UseVisualStyleBackColor = False
        ' 
        ' updateButton
        ' 
        updateButton.BackColor = Color.CornflowerBlue
        updateButton.Font = New Font("Rockwell Nova", 13.8F, FontStyle.Bold)
        updateButton.ForeColor = Color.White
        updateButton.Location = New Point(1511, 823)
        updateButton.Name = "updateButton"
        updateButton.Size = New Size(180, 89)
        updateButton.TabIndex = 11
        updateButton.Text = "Update"
        updateButton.UseVisualStyleBackColor = False
        ' 
        ' deleteButton
        ' 
        deleteButton.BackColor = Color.Tomato
        deleteButton.Font = New Font("Rockwell Nova", 13.8F, FontStyle.Bold)
        deleteButton.ForeColor = Color.White
        deleteButton.Location = New Point(1697, 823)
        deleteButton.Name = "deleteButton"
        deleteButton.Size = New Size(180, 89)
        deleteButton.TabIndex = 12
        deleteButton.Text = "Delete"
        deleteButton.UseVisualStyleBackColor = False
        ' 
        ' lastButton
        ' 
        lastButton.BackColor = Color.White
        lastButton.Font = New Font("Rockwell Nova Extra Bold", 13.8F, FontStyle.Bold)
        lastButton.Location = New Point(1697, 918)
        lastButton.Name = "lastButton"
        lastButton.Size = New Size(180, 89)
        lastButton.TabIndex = 16
        lastButton.Text = ">>||"
        lastButton.UseVisualStyleBackColor = False
        ' 
        ' forwardButton
        ' 
        forwardButton.BackColor = Color.White
        forwardButton.Font = New Font("Rockwell Nova Extra Bold", 13.8F, FontStyle.Bold)
        forwardButton.Location = New Point(1511, 918)
        forwardButton.Name = "forwardButton"
        forwardButton.Size = New Size(180, 89)
        forwardButton.TabIndex = 15
        forwardButton.Text = ">"
        forwardButton.UseVisualStyleBackColor = False
        ' 
        ' backButton
        ' 
        backButton.BackColor = Color.White
        backButton.Font = New Font("Rockwell Nova Extra Bold", 13.8F, FontStyle.Bold)
        backButton.Location = New Point(1325, 918)
        backButton.Name = "backButton"
        backButton.Size = New Size(180, 89)
        backButton.TabIndex = 14
        backButton.Text = "<"
        backButton.UseVisualStyleBackColor = False
        ' 
        ' firstButton
        ' 
        firstButton.BackColor = Color.White
        firstButton.Font = New Font("Rockwell Nova Extra Bold", 13.8F, FontStyle.Bold)
        firstButton.Location = New Point(1139, 918)
        firstButton.Name = "firstButton"
        firstButton.Size = New Size(180, 89)
        firstButton.TabIndex = 13
        firstButton.Text = "||<<"
        firstButton.UseVisualStyleBackColor = False
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Microsoft Sans Serif", 16.2F, FontStyle.Bold)
        Label4.Location = New Point(1134, 275)
        Label4.Name = "Label4"
        Label4.Size = New Size(219, 32)
        Label4.TabIndex = 17
        Label4.Text = "Product name :"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Microsoft Sans Serif", 16.2F, FontStyle.Bold)
        Label5.Location = New Point(1134, 353)
        Label5.Name = "Label5"
        Label5.Size = New Size(146, 32)
        Label5.TabIndex = 18
        Label5.Text = "Quantity :"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Microsoft Sans Serif", 16.2F, FontStyle.Bold)
        Label6.Location = New Point(1134, 603)
        Label6.Name = "Label6"
        Label6.Size = New Size(185, 32)
        Label6.TabIndex = 19
        Label6.Text = "Description :"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Microsoft Sans Serif", 16.2F, FontStyle.Bold)
        Label7.Location = New Point(1134, 681)
        Label7.Name = "Label7"
        Label7.Size = New Size(161, 32)
        Label7.TabIndex = 20
        Label7.Text = "Man Date :"
        ' 
        ' prodName
        ' 
        prodName.Font = New Font("Rockwell Nova", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        prodName.Location = New Point(1378, 268)
        prodName.MinimumSize = New Size(491, 43)
        prodName.Name = "prodName"
        prodName.Size = New Size(494, 43)
        prodName.TabIndex = 21
        ' 
        ' prodQuantity
        ' 
        prodQuantity.Font = New Font("Rockwell Nova", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        prodQuantity.Location = New Point(1378, 353)
        prodQuantity.MinimumSize = New Size(491, 43)
        prodQuantity.Name = "prodQuantity"
        prodQuantity.Size = New Size(494, 43)
        prodQuantity.TabIndex = 22
        ' 
        ' prodDescribe
        ' 
        prodDescribe.Font = New Font("Rockwell Nova", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        prodDescribe.Location = New Point(1378, 603)
        prodDescribe.MinimumSize = New Size(491, 43)
        prodDescribe.Name = "prodDescribe"
        prodDescribe.Size = New Size(491, 43)
        prodDescribe.TabIndex = 23
        ' 
        ' prodPrice
        ' 
        prodPrice.Font = New Font("Rockwell Nova", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        prodPrice.Location = New Point(1378, 526)
        prodPrice.MinimumSize = New Size(491, 43)
        prodPrice.Name = "prodPrice"
        prodPrice.Size = New Size(491, 43)
        prodPrice.TabIndex = 26
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Microsoft Sans Serif", 16.2F, FontStyle.Bold)
        Label8.Location = New Point(1134, 526)
        Label8.Name = "Label8"
        Label8.Size = New Size(101, 32)
        Label8.TabIndex = 25
        Label8.Text = "Price :"
        ' 
        ' piecesInBox
        ' 
        piecesInBox.Font = New Font("Rockwell Nova", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        piecesInBox.Location = New Point(1378, 438)
        piecesInBox.MinimumSize = New Size(491, 43)
        piecesInBox.Name = "piecesInBox"
        piecesInBox.Size = New Size(494, 43)
        piecesInBox.TabIndex = 28
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Microsoft Sans Serif", 16.2F, FontStyle.Bold)
        Label9.Location = New Point(1134, 438)
        Label9.Name = "Label9"
        Label9.Size = New Size(213, 32)
        Label9.TabIndex = 27
        Label9.Text = "Pieces in box :"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Microsoft Sans Serif", 16.2F, FontStyle.Bold)
        Label10.Location = New Point(1134, 757)
        Label10.Name = "Label10"
        Label10.Size = New Size(151, 32)
        Label10.TabIndex = 29
        Label10.Text = "Exp date :"
        ' 
        ' manDate
        ' 
        manDate.CalendarFont = New Font("Rockwell Nova", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        manDate.Font = New Font("Rockwell Nova", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        manDate.Location = New Point(1378, 678)
        manDate.MinimumSize = New Size(0, 43)
        manDate.Name = "manDate"
        manDate.Size = New Size(491, 43)
        manDate.TabIndex = 30
        ' 
        ' expDate
        ' 
        expDate.CalendarFont = New Font("Rockwell Nova", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        expDate.Font = New Font("Rockwell Nova", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        expDate.Location = New Point(1378, 754)
        expDate.MinimumSize = New Size(0, 43)
        expDate.Name = "expDate"
        expDate.Size = New Size(491, 43)
        expDate.TabIndex = 31
        ' 
        ' username
        ' 
        username.AutoSize = True
        username.BackColor = Color.LightSteelBlue
        username.Font = New Font("Microsoft Sans Serif", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        username.ForeColor = Color.White
        username.Location = New Point(1597, 28)
        username.Name = "username"
        username.Size = New Size(97, 32)
        username.TabIndex = 32
        username.Text = "admin"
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
        DateTime.TabIndex = 33
        DateTime.Text = "Date time"
        ' 
        ' Timer1
        ' 
        ' 
        ' homeButton
        ' 
        homeButton.BackColor = Color.WhiteSmoke
        homeButton.Font = New Font("Microsoft Sans Serif", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        homeButton.Location = New Point(488, 7)
        homeButton.Name = "homeButton"
        homeButton.Size = New Size(190, 106)
        homeButton.TabIndex = 34
        homeButton.Text = "Home"
        homeButton.UseVisualStyleBackColor = False
        ' 
        ' searchBox
        ' 
        searchBox.BackColor = Color.White
        searchBox.Font = New Font("Rockwell Nova", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        searchBox.ForeColor = Color.DimGray
        searchBox.Location = New Point(1375, 201)
        searchBox.MinimumSize = New Size(491, 43)
        searchBox.Name = "searchBox"
        searchBox.Size = New Size(494, 43)
        searchBox.TabIndex = 36
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Font = New Font("Microsoft Sans Serif", 16.2F, FontStyle.Bold)
        Label11.Location = New Point(1131, 208)
        Label11.Name = "Label11"
        Label11.Size = New Size(204, 32)
        Label11.TabIndex = 35
        Label11.Text = "Search by ID :"
        ' 
        ' refreshProducts
        ' 
        refreshProducts.BackColor = Color.Gold
        refreshProducts.Font = New Font("Microsoft Sans Serif", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        refreshProducts.ForeColor = Color.White
        refreshProducts.Location = New Point(366, 126)
        refreshProducts.Name = "refreshProducts"
        refreshProducts.Size = New Size(354, 70)
        refreshProducts.TabIndex = 74
        refreshProducts.Text = "Refresh Products"
        refreshProducts.UseVisualStyleBackColor = False
        ' 
        ' expiredProductsBTN
        ' 
        expiredProductsBTN.BackColor = Color.IndianRed
        expiredProductsBTN.Font = New Font("Microsoft Sans Serif", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        expiredProductsBTN.ForeColor = Color.White
        expiredProductsBTN.Location = New Point(726, 126)
        expiredProductsBTN.Name = "expiredProductsBTN"
        expiredProductsBTN.Size = New Size(354, 70)
        expiredProductsBTN.TabIndex = 75
        expiredProductsBTN.Text = "Expired Products"
        expiredProductsBTN.UseVisualStyleBackColor = False
        ' 
        ' productspage
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1924, 1033)
        Controls.Add(expiredProductsBTN)
        Controls.Add(refreshProducts)
        Controls.Add(searchBox)
        Controls.Add(Label11)
        Controls.Add(homeButton)
        Controls.Add(DateTime)
        Controls.Add(username)
        Controls.Add(expDate)
        Controls.Add(manDate)
        Controls.Add(Label10)
        Controls.Add(piecesInBox)
        Controls.Add(Label9)
        Controls.Add(prodPrice)
        Controls.Add(Label8)
        Controls.Add(prodDescribe)
        Controls.Add(prodQuantity)
        Controls.Add(prodName)
        Controls.Add(Label7)
        Controls.Add(Label6)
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
        Controls.Add(allproducts)
        Controls.Add(PictureBox1)
        Controls.Add(Label1)
        Controls.Add(Label2)
        Name = "productspage"
        Text = "products"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(allproducts, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents allproducts As DataGridView
    Friend WithEvents Label3 As Label
    Friend WithEvents refreshButton As Button
    Friend WithEvents addButton As Button
    Friend WithEvents updateButton As Button
    Friend WithEvents deleteButton As Button
    Friend WithEvents lastButton As Button
    Friend WithEvents forwardButton As Button
    Friend WithEvents backButton As Button
    Friend WithEvents firstButton As Button
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents prodName As TextBox
    Friend WithEvents prodQuantity As TextBox
    Friend WithEvents prodDescribe As TextBox
    Friend WithEvents prodPrice As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents piecesInBox As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents manDate As DateTimePicker
    Friend WithEvents expDate As DateTimePicker
    Friend WithEvents username As Label
    Friend WithEvents DateTime As Label
    Friend WithEvents Timer1 As Timer
    Friend WithEvents homeButton As Button
    Friend WithEvents searchBox As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents refreshProducts As Button
    Friend WithEvents expiredProductsBTN As Button
End Class
