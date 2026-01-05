<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class mainpage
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(mainpage))
        Label2 = New Label()
        Label1 = New Label()
        PictureBox1 = New PictureBox()
        orders = New PictureBox()
        products = New PictureBox()
        customers = New PictureBox()
        users = New PictureBox()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        DateTime = New Label()
        username = New Label()
        Timer1 = New Timer(components)
        Button1 = New Button()
        poweOff = New PictureBox()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(orders, ComponentModel.ISupportInitialize).BeginInit()
        CType(products, ComponentModel.ISupportInitialize).BeginInit()
        CType(customers, ComponentModel.ISupportInitialize).BeginInit()
        CType(users, ComponentModel.ISupportInitialize).BeginInit()
        CType(poweOff, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.LightSteelBlue
        Label2.ForeColor = Color.LightSteelBlue
        Label2.Location = New Point(0, 0)
        Label2.Name = "Label2"
        Label2.Padding = New Padding(1155, 100, 0, 0)
        Label2.Size = New Size(1167, 120)
        Label2.TabIndex = 1
        Label2.Text = "."
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.LightSteelBlue
        Label1.Font = New Font("Rockwell Nova", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.White
        Label1.Location = New Point(12, 41)
        Label1.Name = "Label1"
        Label1.Size = New Size(643, 41)
        Label1.TabIndex = 2
        Label1.Text = "WAREHOUSE MANAGEMENT SYSTEM"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackColor = Color.LightSteelBlue
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(661, 0)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(164, 119)
        PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox1.TabIndex = 3
        PictureBox1.TabStop = False
        ' 
        ' orders
        ' 
        orders.BackColor = Color.LightSteelBlue
        orders.Image = My.Resources.Resources.orders2
        orders.Location = New Point(47, 377)
        orders.Name = "orders"
        orders.Padding = New Padding(10)
        orders.Size = New Size(173, 161)
        orders.SizeMode = PictureBoxSizeMode.StretchImage
        orders.TabIndex = 4
        orders.TabStop = False
        ' 
        ' products
        ' 
        products.BackColor = Color.LightSteelBlue
        products.Image = CType(resources.GetObject("products.Image"), Image)
        products.Location = New Point(47, 157)
        products.Name = "products"
        products.Padding = New Padding(10)
        products.Size = New Size(173, 161)
        products.SizeMode = PictureBoxSizeMode.StretchImage
        products.TabIndex = 5
        products.TabStop = False
        ' 
        ' customers
        ' 
        customers.BackColor = Color.LightSteelBlue
        customers.Image = CType(resources.GetObject("customers.Image"), Image)
        customers.Location = New Point(536, 157)
        customers.Name = "customers"
        customers.Padding = New Padding(10)
        customers.Size = New Size(173, 161)
        customers.SizeMode = PictureBoxSizeMode.StretchImage
        customers.TabIndex = 6
        customers.TabStop = False
        ' 
        ' users
        ' 
        users.BackColor = Color.LightSteelBlue
        users.Image = CType(resources.GetObject("users.Image"), Image)
        users.Location = New Point(536, 377)
        users.Name = "users"
        users.Padding = New Padding(10)
        users.Size = New Size(173, 161)
        users.SizeMode = PictureBoxSizeMode.StretchImage
        users.TabIndex = 7
        users.TabStop = False
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Rockwell Nova", 18F, FontStyle.Bold)
        Label3.Location = New Point(226, 220)
        Label3.Name = "Label3"
        Label3.Size = New Size(159, 41)
        Label3.TabIndex = 8
        Label3.Text = "Products"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Rockwell Nova", 18F, FontStyle.Bold)
        Label4.Location = New Point(226, 442)
        Label4.Name = "Label4"
        Label4.Size = New Size(130, 41)
        Label4.TabIndex = 9
        Label4.Text = "Orders"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Rockwell Nova", 18F, FontStyle.Bold)
        Label5.Location = New Point(715, 220)
        Label5.Name = "Label5"
        Label5.Size = New Size(190, 41)
        Label5.TabIndex = 10
        Label5.Text = "Customers"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Rockwell Nova", 18F, FontStyle.Bold)
        Label6.Location = New Point(715, 442)
        Label6.Name = "Label6"
        Label6.Size = New Size(105, 41)
        Label6.TabIndex = 11
        Label6.Text = "Users"
        ' 
        ' DateTime
        ' 
        DateTime.AutoSize = True
        DateTime.BackColor = Color.LightSteelBlue
        DateTime.Font = New Font("Microsoft Sans Serif", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        DateTime.ForeColor = Color.White
        DateTime.Location = New Point(848, 65)
        DateTime.Name = "DateTime"
        DateTime.Size = New Size(144, 32)
        DateTime.TabIndex = 35
        DateTime.Text = "Date time"
        ' 
        ' username
        ' 
        username.AutoSize = True
        username.BackColor = Color.LightSteelBlue
        username.Font = New Font("Microsoft Sans Serif", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        username.ForeColor = Color.White
        username.Location = New Point(848, 26)
        username.Name = "username"
        username.Size = New Size(0, 32)
        username.TabIndex = 34
        ' 
        ' Timer1
        ' 
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.Tomato
        Button1.Font = New Font("Rockwell Nova", 15F, FontStyle.Bold)
        Button1.ForeColor = Color.White
        Button1.Location = New Point(980, 501)
        Button1.Name = "Button1"
        Button1.Size = New Size(173, 63)
        Button1.TabIndex = 36
        Button1.Text = "Logout"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' poweOff
        ' 
        poweOff.BackColor = Color.White
        poweOff.BorderStyle = BorderStyle.FixedSingle
        poweOff.Image = CType(resources.GetObject("poweOff.Image"), Image)
        poweOff.Location = New Point(980, 370)
        poweOff.Name = "poweOff"
        poweOff.Padding = New Padding(5)
        poweOff.Size = New Size(173, 125)
        poweOff.SizeMode = PictureBoxSizeMode.Zoom
        poweOff.TabIndex = 37
        poweOff.TabStop = False
        ' 
        ' mainpage
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1165, 576)
        Controls.Add(poweOff)
        Controls.Add(Button1)
        Controls.Add(DateTime)
        Controls.Add(username)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(users)
        Controls.Add(customers)
        Controls.Add(products)
        Controls.Add(orders)
        Controls.Add(PictureBox1)
        Controls.Add(Label1)
        Controls.Add(Label2)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Name = "mainpage"
        Text = "main"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(orders, ComponentModel.ISupportInitialize).EndInit()
        CType(products, ComponentModel.ISupportInitialize).EndInit()
        CType(customers, ComponentModel.ISupportInitialize).EndInit()
        CType(users, ComponentModel.ISupportInitialize).EndInit()
        CType(poweOff, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents orders As PictureBox
    Friend WithEvents products As PictureBox
    Friend WithEvents customers As PictureBox
    Friend WithEvents users As PictureBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents DateTime As Label
    Friend WithEvents username As Label
    Friend WithEvents Timer1 As Timer
    Friend WithEvents Button1 As Button
    Friend WithEvents poweOff As PictureBox
End Class
