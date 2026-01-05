<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class allorders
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
        Label2 = New Label()
        Label1 = New Label()
        DataGridView1 = New DataGridView()
        deleteButton = New Button()
        updateButton = New Button()
        customerName = New TextBox()
        Label6 = New Label()
        Label3 = New Label()
        productQuantity = New TextBox()
        Label4 = New Label()
        ProductName = New ComboBox()
        productPrice = New TextBox()
        Label5 = New Label()
        totalPrice = New TextBox()
        Label7 = New Label()
        homeButton = New Button()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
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
        Label1.Size = New Size(271, 62)
        Label1.TabIndex = 4
        Label1.Text = "All orders"
        ' 
        ' DataGridView1
        ' 
        DataGridView1.BackgroundColor = Color.LightSteelBlue
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(12, 132)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.Size = New Size(697, 562)
        DataGridView1.TabIndex = 5
        ' 
        ' deleteButton
        ' 
        deleteButton.BackColor = Color.Tomato
        deleteButton.Font = New Font("Rockwell Nova", 13.8F, FontStyle.Bold)
        deleteButton.ForeColor = Color.White
        deleteButton.Location = New Point(941, 605)
        deleteButton.Name = "deleteButton"
        deleteButton.Size = New Size(197, 89)
        deleteButton.TabIndex = 14
        deleteButton.Text = "Delete"
        deleteButton.UseVisualStyleBackColor = False
        ' 
        ' updateButton
        ' 
        updateButton.BackColor = Color.CornflowerBlue
        updateButton.Font = New Font("Rockwell Nova", 13.8F, FontStyle.Bold)
        updateButton.ForeColor = Color.White
        updateButton.Location = New Point(738, 605)
        updateButton.Name = "updateButton"
        updateButton.Size = New Size(197, 89)
        updateButton.TabIndex = 13
        updateButton.Text = "Update"
        updateButton.UseVisualStyleBackColor = False
        ' 
        ' customerName
        ' 
        customerName.Font = New Font("Rockwell Nova", 13.8F)
        customerName.Location = New Point(738, 172)
        customerName.Name = "customerName"
        customerName.Size = New Size(312, 38)
        customerName.TabIndex = 50
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Rockwell Nova", 13.8F)
        Label6.Location = New Point(738, 138)
        Label6.Name = "Label6"
        Label6.Size = New Size(210, 31)
        Label6.TabIndex = 49
        Label6.Text = "Customer name :"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Rockwell Nova", 13.8F)
        Label3.Location = New Point(738, 217)
        Label3.Name = "Label3"
        Label3.Size = New Size(186, 31)
        Label3.TabIndex = 51
        Label3.Text = "Product name :"
        ' 
        ' productQuantity
        ' 
        productQuantity.Font = New Font("Rockwell Nova", 13.8F)
        productQuantity.Location = New Point(738, 331)
        productQuantity.Name = "productQuantity"
        productQuantity.Size = New Size(312, 38)
        productQuantity.TabIndex = 54
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Rockwell Nova", 13.8F)
        Label4.Location = New Point(738, 297)
        Label4.Name = "Label4"
        Label4.Size = New Size(126, 31)
        Label4.TabIndex = 53
        Label4.Text = "Quantity :"
        ' 
        ' ProductName
        ' 
        ProductName.Font = New Font("Rockwell Nova", 13.8F)
        ProductName.FormattingEnabled = True
        ProductName.Location = New Point(738, 251)
        ProductName.Name = "ProductName"
        ProductName.Size = New Size(312, 39)
        ProductName.TabIndex = 55
        ' 
        ' productPrice
        ' 
        productPrice.BackColor = Color.White
        productPrice.Font = New Font("Rockwell Nova", 13.8F)
        productPrice.Location = New Point(738, 412)
        productPrice.Name = "productPrice"
        productPrice.ReadOnly = True
        productPrice.Size = New Size(312, 38)
        productPrice.TabIndex = 57
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Rockwell Nova", 13.8F)
        Label5.Location = New Point(738, 378)
        Label5.Name = "Label5"
        Label5.Size = New Size(85, 31)
        Label5.TabIndex = 56
        Label5.Text = "Price :"
        ' 
        ' totalPrice
        ' 
        totalPrice.BackColor = Color.White
        totalPrice.Font = New Font("Rockwell Nova", 13.8F)
        totalPrice.Location = New Point(738, 549)
        totalPrice.Name = "totalPrice"
        totalPrice.ReadOnly = True
        totalPrice.Size = New Size(312, 38)
        totalPrice.TabIndex = 59
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Rockwell Nova", 13.8F)
        Label7.Location = New Point(738, 515)
        Label7.Name = "Label7"
        Label7.Size = New Size(150, 31)
        Label7.TabIndex = 58
        Label7.Text = "Total price :"
        ' 
        ' homeButton
        ' 
        homeButton.BackColor = Color.WhiteSmoke
        homeButton.Font = New Font("Microsoft Sans Serif", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        homeButton.Location = New Point(350, 7)
        homeButton.Name = "homeButton"
        homeButton.Size = New Size(190, 106)
        homeButton.TabIndex = 60
        homeButton.Text = "Home"
        homeButton.UseVisualStyleBackColor = False
        ' 
        ' allorders
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1165, 706)
        Controls.Add(homeButton)
        Controls.Add(totalPrice)
        Controls.Add(Label7)
        Controls.Add(productPrice)
        Controls.Add(Label5)
        Controls.Add(ProductName)
        Controls.Add(productQuantity)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(customerName)
        Controls.Add(Label6)
        Controls.Add(deleteButton)
        Controls.Add(updateButton)
        Controls.Add(DataGridView1)
        Controls.Add(Label1)
        Controls.Add(Label2)
        Name = "allorders"
        Text = "allorders"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents deleteButton As Button
    Friend WithEvents updateButton As Button
    Friend WithEvents customerName As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents productQuantity As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents ProductName As ComboBox
    Friend WithEvents productPrice As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents totalPrice As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents homeButton As Button
End Class
