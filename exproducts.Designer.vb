<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class exproducts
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
        expiredProductsList = New ListView()
        Quentity = New ColumnHeader()
        productName = New ColumnHeader()
        Expired_date = New ColumnHeader()
        Label1 = New Label()
        SuspendLayout()
        ' 
        ' expiredProductsList
        ' 
        expiredProductsList.Columns.AddRange(New ColumnHeader() {Quentity, productName, Expired_date})
        expiredProductsList.Font = New Font("Microsoft Sans Serif", 12.2F, FontStyle.Bold)
        expiredProductsList.Location = New Point(12, 48)
        expiredProductsList.Name = "expiredProductsList"
        expiredProductsList.Size = New Size(604, 443)
        expiredProductsList.TabIndex = 1
        expiredProductsList.UseCompatibleStateImageBehavior = False
        expiredProductsList.View = View.Details
        ' 
        ' Quentity
        ' 
        Quentity.DisplayIndex = 1
        Quentity.Text = "Product Quentity"
        Quentity.Width = 200
        ' 
        ' productName
        ' 
        productName.DisplayIndex = 0
        productName.Text = "Product Name"
        productName.Width = 200
        ' 
        ' Expired_date
        ' 
        Expired_date.Text = "Expired Date"
        Expired_date.Width = 200
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Microsoft Sans Serif", 12.2F, FontStyle.Bold)
        Label1.Location = New Point(12, 20)
        Label1.Name = "Label1"
        Label1.Size = New Size(222, 25)
        Label1.TabIndex = 2
        Label1.Text = "All expired products"
        ' 
        ' exproducts
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(631, 503)
        Controls.Add(Label1)
        Controls.Add(expiredProductsList)
        Name = "exproducts"
        Text = "exproducts"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents expiredProductsList As ListView
    Friend WithEvents Quentity As ColumnHeader
    Friend WithEvents productName As ColumnHeader
    Friend WithEvents Expired_date As ColumnHeader
    Friend WithEvents Label1 As Label
End Class
