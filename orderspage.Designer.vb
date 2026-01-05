<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class orderspage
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(orderspage))
        Label2 = New Label()
        Label1 = New Label()
        PictureBox1 = New PictureBox()
        homeButton = New Button()
        DateTime = New Label()
        username = New Label()
        allProducts = New DataGridView()
        Label3 = New Label()
        cart = New DataGridView()
        productID = New DataGridViewTextBoxColumn()
        productName = New DataGridViewTextBoxColumn()
        Quantity = New DataGridViewTextBoxColumn()
        productPrice = New DataGridViewTextBoxColumn()
        total = New DataGridViewTextBoxColumn()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        CustomerName = New TextBox()
        Label9 = New Label()
        totalPrice = New TextBox()
        Label10 = New Label()
        Label11 = New Label()
        Label8 = New Label()
        prodName = New TextBox()
        prodID = New TextBox()
        Label12 = New Label()
        Label13 = New Label()
        prodPrice = New TextBox()
        prodQuantity = New TextBox()
        Label14 = New Label()
        Label15 = New Label()
        AddToCart = New Button()
        cancel = New Button()
        ConfirmButton = New Button()
        Timer1 = New Timer(components)
        searchCustomerBox = New TextBox()
        searchProductBox = New TextBox()
        refreshProducts = New Button()
        addQuentity = New Button()
        minusQuentity = New Button()
        allCustomers = New ComboBox()
        Label7 = New Label()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(allProducts, ComponentModel.ISupportInitialize).BeginInit()
        CType(cart, ComponentModel.ISupportInitialize).BeginInit()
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
        Label2.TabIndex = 3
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
        Label1.Size = New Size(203, 62)
        Label1.TabIndex = 4
        Label1.Text = "Orders"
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
        ' username
        ' 
        username.AutoSize = True
        username.BackColor = Color.LightSteelBlue
        username.Font = New Font("Microsoft Sans Serif", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        username.ForeColor = Color.White
        username.Location = New Point(1597, 28)
        username.Name = "username"
        username.Size = New Size(97, 32)
        username.TabIndex = 36
        username.Text = "admin"
        ' 
        ' allProducts
        ' 
        allProducts.AllowUserToAddRows = False
        allProducts.AllowUserToDeleteRows = False
        allProducts.BackgroundColor = Color.LightSteelBlue
        allProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        allProducts.Location = New Point(931, 161)
        allProducts.Name = "allProducts"
        allProducts.ReadOnly = True
        allProducts.RowHeadersWidth = 51
        allProducts.Size = New Size(951, 348)
        allProducts.TabIndex = 38
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Rockwell Nova", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(931, 120)
        Label3.Name = "Label3"
        Label3.Size = New Size(197, 38)
        Label3.TabIndex = 39
        Label3.Text = "All products"
        ' 
        ' cart
        ' 
        cart.AllowUserToAddRows = False
        cart.AllowUserToDeleteRows = False
        cart.BackgroundColor = Color.LightSteelBlue
        cart.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        cart.Columns.AddRange(New DataGridViewColumn() {productID, productName, Quantity, productPrice, total})
        cart.Location = New Point(12, 161)
        cart.Name = "cart"
        cart.ReadOnly = True
        cart.RowHeadersWidth = 51
        cart.Size = New Size(679, 294)
        cart.TabIndex = 40
        ' 
        ' productID
        ' 
        productID.HeaderText = "productID"
        productID.MinimumWidth = 6
        productID.Name = "productID"
        productID.ReadOnly = True
        productID.Width = 125
        ' 
        ' productName
        ' 
        productName.HeaderText = "productName"
        productName.MinimumWidth = 6
        productName.Name = "productName"
        productName.ReadOnly = True
        productName.Width = 125
        ' 
        ' Quantity
        ' 
        Quantity.HeaderText = "Quantity"
        Quantity.MinimumWidth = 6
        Quantity.Name = "Quantity"
        Quantity.ReadOnly = True
        Quantity.Width = 125
        ' 
        ' productPrice
        ' 
        productPrice.HeaderText = "productPrice"
        productPrice.MinimumWidth = 6
        productPrice.Name = "productPrice"
        productPrice.ReadOnly = True
        productPrice.Width = 125
        ' 
        ' total
        ' 
        total.HeaderText = "totalPrice"
        total.MinimumWidth = 6
        total.Name = "total"
        total.ReadOnly = True
        total.Width = 125
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Rockwell Nova", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(12, 120)
        Label4.Name = "Label4"
        Label4.Size = New Size(175, 38)
        Label4.TabIndex = 41
        Label4.Text = "Order cart"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Rockwell Nova", 13.8F)
        Label5.Location = New Point(128, 657)
        Label5.Name = "Label5"
        Label5.Size = New Size(172, 31)
        Label5.TabIndex = 44
        Label5.Text = "Search by ID :"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Rockwell Nova", 13.8F)
        Label6.Location = New Point(128, 806)
        Label6.Name = "Label6"
        Label6.Size = New Size(210, 31)
        Label6.TabIndex = 45
        Label6.Text = "Customer name :"
        ' 
        ' CustomerName
        ' 
        CustomerName.Font = New Font("Rockwell Nova", 13.8F)
        CustomerName.Location = New Point(128, 840)
        CustomerName.Name = "CustomerName"
        CustomerName.Size = New Size(312, 38)
        CustomerName.TabIndex = 48
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.BackColor = Color.DarkGray
        Label9.Font = New Font("Rockwell Nova", 16.2F)
        Label9.ForeColor = Color.White
        Label9.Location = New Point(12, 458)
        Label9.Name = "Label9"
        Label9.Padding = New Padding(0, 10, 495, 10)
        Label9.Size = New Size(681, 58)
        Label9.TabIndex = 52
        Label9.Text = "Total price :"
        ' 
        ' totalPrice
        ' 
        totalPrice.BackColor = Color.White
        totalPrice.Font = New Font("Rockwell Nova", 16.2F)
        totalPrice.ForeColor = Color.DarkGray
        totalPrice.Location = New Point(204, 466)
        totalPrice.Name = "totalPrice"
        totalPrice.ReadOnly = True
        totalPrice.Size = New Size(456, 43)
        totalPrice.TabIndex = 53
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.BackColor = Color.LightSteelBlue
        Label10.BorderStyle = BorderStyle.Fixed3D
        Label10.FlatStyle = FlatStyle.Flat
        Label10.Font = New Font("Rockwell Nova", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label10.Location = New Point(259, 550)
        Label10.Name = "Label10"
        Label10.Size = New Size(166, 40)
        Label10.TabIndex = 54
        Label10.Text = "Customer"
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.BackColor = Color.LightSteelBlue
        Label11.BorderStyle = BorderStyle.Fixed3D
        Label11.FlatStyle = FlatStyle.Flat
        Label11.Font = New Font("Rockwell Nova", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label11.Location = New Point(1291, 550)
        Label11.Name = "Label11"
        Label11.Size = New Size(136, 40)
        Label11.TabIndex = 55
        Label11.Text = "Prudoct"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Rockwell Nova", 13.8F)
        Label8.Location = New Point(927, 628)
        Label8.Name = "Label8"
        Label8.Size = New Size(104, 31)
        Label8.TabIndex = 57
        Label8.Text = "Search :"
        ' 
        ' prodName
        ' 
        prodName.BackColor = Color.White
        prodName.Font = New Font("Rockwell Nova", 13.8F)
        prodName.ForeColor = Color.DarkGray
        prodName.Location = New Point(927, 824)
        prodName.Name = "prodName"
        prodName.ReadOnly = True
        prodName.Size = New Size(312, 38)
        prodName.TabIndex = 61
        ' 
        ' prodID
        ' 
        prodID.BackColor = Color.White
        prodID.Font = New Font("Rockwell Nova", 13.8F)
        prodID.ForeColor = Color.DarkGray
        prodID.Location = New Point(927, 719)
        prodID.Name = "prodID"
        prodID.ReadOnly = True
        prodID.Size = New Size(312, 38)
        prodID.TabIndex = 60
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Font = New Font("Rockwell Nova", 13.8F)
        Label12.Location = New Point(927, 685)
        Label12.Name = "Label12"
        Label12.Size = New Size(148, 31)
        Label12.TabIndex = 59
        Label12.Text = "Product ID :"
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Font = New Font("Rockwell Nova", 13.8F)
        Label13.Location = New Point(927, 790)
        Label13.Name = "Label13"
        Label13.Size = New Size(186, 31)
        Label13.TabIndex = 58
        Label13.Text = "Product name :"
        ' 
        ' prodPrice
        ' 
        prodPrice.BackColor = Color.White
        prodPrice.Font = New Font("Rockwell Nova", 13.8F)
        prodPrice.ForeColor = Color.DarkGray
        prodPrice.Location = New Point(1422, 824)
        prodPrice.Name = "prodPrice"
        prodPrice.ReadOnly = True
        prodPrice.Size = New Size(329, 38)
        prodPrice.TabIndex = 65
        ' 
        ' prodQuantity
        ' 
        prodQuantity.Font = New Font("Rockwell Nova", 13.8F)
        prodQuantity.Location = New Point(1422, 719)
        prodQuantity.Name = "prodQuantity"
        prodQuantity.Size = New Size(163, 38)
        prodQuantity.TabIndex = 64
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.Font = New Font("Rockwell Nova", 13.8F)
        Label14.Location = New Point(1422, 685)
        Label14.Name = "Label14"
        Label14.Size = New Size(126, 31)
        Label14.TabIndex = 63
        Label14.Text = "Quantity :"
        ' 
        ' Label15
        ' 
        Label15.AutoSize = True
        Label15.Font = New Font("Rockwell Nova", 13.8F)
        Label15.Location = New Point(1422, 790)
        Label15.Name = "Label15"
        Label15.Size = New Size(85, 31)
        Label15.TabIndex = 62
        Label15.Text = "Price :"
        ' 
        ' AddToCart
        ' 
        AddToCart.Anchor = AnchorStyles.None
        AddToCart.BackColor = Color.FromArgb(CByte(0), CByte(192), CByte(192))
        AddToCart.FlatStyle = FlatStyle.Flat
        AddToCart.Font = New Font("Impact", 16.2F)
        AddToCart.ForeColor = Color.White
        AddToCart.Location = New Point(931, 908)
        AddToCart.Name = "AddToCart"
        AddToCart.Size = New Size(203, 91)
        AddToCart.TabIndex = 66
        AddToCart.Text = "Add to cart"
        AddToCart.UseVisualStyleBackColor = False
        ' 
        ' cancel
        ' 
        cancel.Anchor = AnchorStyles.None
        cancel.BackColor = Color.Red
        cancel.FlatStyle = FlatStyle.Flat
        cancel.Font = New Font("Impact", 15F)
        cancel.ForeColor = Color.White
        cancel.Location = New Point(1149, 908)
        cancel.Name = "cancel"
        cancel.Size = New Size(203, 91)
        cancel.TabIndex = 68
        cancel.Text = "Cancel"
        cancel.UseVisualStyleBackColor = False
        ' 
        ' ConfirmButton
        ' 
        ConfirmButton.Anchor = AnchorStyles.None
        ConfirmButton.BackColor = Color.FromArgb(CByte(0), CByte(180), CByte(0))
        ConfirmButton.FlatStyle = FlatStyle.Flat
        ConfirmButton.Font = New Font("Impact", 16.2F)
        ConfirmButton.ForeColor = Color.White
        ConfirmButton.Location = New Point(1633, 908)
        ConfirmButton.Name = "ConfirmButton"
        ConfirmButton.Size = New Size(249, 91)
        ConfirmButton.TabIndex = 69
        ConfirmButton.Text = "Confim order"
        ConfirmButton.UseVisualStyleBackColor = False
        ' 
        ' Timer1
        ' 
        ' 
        ' searchCustomerBox
        ' 
        searchCustomerBox.BackColor = Color.White
        searchCustomerBox.Font = New Font("Rockwell Nova", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        searchCustomerBox.ForeColor = Color.DimGray
        searchCustomerBox.Location = New Point(344, 645)
        searchCustomerBox.MinimumSize = New Size(0, 43)
        searchCustomerBox.Name = "searchCustomerBox"
        searchCustomerBox.Size = New Size(259, 43)
        searchCustomerBox.TabIndex = 71
        ' 
        ' searchProductBox
        ' 
        searchProductBox.BackColor = Color.White
        searchProductBox.Font = New Font("Rockwell Nova", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        searchProductBox.ForeColor = Color.DimGray
        searchProductBox.Location = New Point(1031, 616)
        searchProductBox.MinimumSize = New Size(0, 43)
        searchProductBox.Name = "searchProductBox"
        searchProductBox.Size = New Size(312, 43)
        searchProductBox.TabIndex = 72
        ' 
        ' refreshProducts
        ' 
        refreshProducts.BackColor = Color.WhiteSmoke
        refreshProducts.Font = New Font("Microsoft Sans Serif", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        refreshProducts.Location = New Point(718, 161)
        refreshProducts.Name = "refreshProducts"
        refreshProducts.Size = New Size(190, 106)
        refreshProducts.TabIndex = 73
        refreshProducts.Text = "Refresh Products"
        refreshProducts.UseVisualStyleBackColor = False
        ' 
        ' addQuentity
        ' 
        addQuentity.Font = New Font("Showcard Gothic", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        addQuentity.Location = New Point(1591, 719)
        addQuentity.Name = "addQuentity"
        addQuentity.Size = New Size(77, 38)
        addQuentity.TabIndex = 74
        addQuentity.Text = "+"
        addQuentity.UseVisualStyleBackColor = True
        ' 
        ' minusQuentity
        ' 
        minusQuentity.Font = New Font("Showcard Gothic", 10.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        minusQuentity.Location = New Point(1674, 719)
        minusQuentity.Name = "minusQuentity"
        minusQuentity.Size = New Size(77, 38)
        minusQuentity.TabIndex = 75
        minusQuentity.Text = "--"
        minusQuentity.UseVisualStyleBackColor = True
        ' 
        ' allCustomers
        ' 
        allCustomers.Font = New Font("Rockwell Nova", 12F)
        allCustomers.FormattingEnabled = True
        allCustomers.Location = New Point(344, 719)
        allCustomers.Name = "allCustomers"
        allCustomers.Size = New Size(259, 35)
        allCustomers.TabIndex = 76
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Rockwell Nova", 13.8F)
        Label7.Location = New Point(128, 719)
        Label7.Name = "Label7"
        Label7.Size = New Size(210, 31)
        Label7.TabIndex = 77
        Label7.Text = "Search by name :"
        ' 
        ' orderspage
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1924, 1033)
        Controls.Add(Label7)
        Controls.Add(allCustomers)
        Controls.Add(minusQuentity)
        Controls.Add(addQuentity)
        Controls.Add(refreshProducts)
        Controls.Add(searchProductBox)
        Controls.Add(searchCustomerBox)
        Controls.Add(ConfirmButton)
        Controls.Add(AddToCart)
        Controls.Add(cancel)
        Controls.Add(prodPrice)
        Controls.Add(prodQuantity)
        Controls.Add(Label14)
        Controls.Add(Label15)
        Controls.Add(prodName)
        Controls.Add(prodID)
        Controls.Add(Label12)
        Controls.Add(Label13)
        Controls.Add(Label8)
        Controls.Add(Label11)
        Controls.Add(Label10)
        Controls.Add(totalPrice)
        Controls.Add(Label9)
        Controls.Add(CustomerName)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(cart)
        Controls.Add(Label3)
        Controls.Add(allProducts)
        Controls.Add(DateTime)
        Controls.Add(username)
        Controls.Add(homeButton)
        Controls.Add(PictureBox1)
        Controls.Add(Label1)
        Controls.Add(Label2)
        Name = "orderspage"
        Text = "orders"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(allProducts, ComponentModel.ISupportInitialize).EndInit()
        CType(cart, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents homeButton As Button
    Friend WithEvents DateTime As Label
    Friend WithEvents username As Label
    Friend WithEvents allProducts As DataGridView
    Friend WithEvents Label3 As Label
    Friend WithEvents cart As DataGridView
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents CustomerName As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents totalPrice As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents prodName As TextBox
    Friend WithEvents prodID As TextBox
    Friend WithEvents Label12 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents prodPrice As TextBox
    Friend WithEvents prodQuantity As TextBox
    Friend WithEvents Label14 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents AddToCart As Button
    Friend WithEvents RemoveSelectedFromCart As Button
    Friend WithEvents cancel As Button
    Friend WithEvents ConfirmButton As Button
    Friend WithEvents Timer1 As Timer
    Friend WithEvents searchCustomerBox As TextBox
    Friend WithEvents searchProductBox As TextBox
    Friend WithEvents productID As DataGridViewTextBoxColumn
    Friend WithEvents productName As DataGridViewTextBoxColumn
    Friend WithEvents Quantity As DataGridViewTextBoxColumn
    Friend WithEvents productPrice As DataGridViewTextBoxColumn
    Friend WithEvents total As DataGridViewTextBoxColumn
    Friend WithEvents refreshProducts As Button
    Friend WithEvents addQuentity As Button
    Friend WithEvents minusQuentity As Button
    Friend WithEvents allCustomers As ComboBox
    Friend WithEvents Label7 As Label
End Class
