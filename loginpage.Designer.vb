Imports System.Data.SqlClient
'Imports System.Reflection.Emit
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class loginpage
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        username = New TextBox()
        password = New TextBox()
        loginButton = New Button()
        Label4 = New Label()
        register = New LinkLabel()
        lblMessage = New Label()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.LightSteelBlue
        Label1.Font = New Font("Rockwell Nova Cond", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.White
        Label1.Location = New Point(0, 0)
        Label1.MinimumSize = New Size(596, 67)
        Label1.Name = "Label1"
        Label1.Padding = New Padding(232, 10, 232, 10)
        Label1.Size = New Size(596, 67)
        Label1.TabIndex = 0
        Label1.Text = "Login"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Rockwell Nova Cond", 16.2F)
        Label2.Location = New Point(84, 150)
        Label2.Name = "Label2"
        Label2.Size = New Size(121, 38)
        Label2.TabIndex = 1
        Label2.Text = "User Name :"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Rockwell Nova Cond", 16.2F)
        Label3.Location = New Point(84, 200)
        Label3.Name = "Label3"
        Label3.Size = New Size(112, 38)
        Label3.TabIndex = 2
        Label3.Text = "Password :"
        ' 
        ' username
        ' 
        username.Font = New Font("Rockwell Nova Cond", 12F)
        username.Location = New Point(218, 150)
        username.Name = "username"
        username.Size = New Size(238, 34)
        username.TabIndex = 3
        ' 
        ' password
        ' 
        password.Font = New Font("Rockwell Nova Cond", 12F)
        password.Location = New Point(218, 204)
        password.Name = "password"
        password.PasswordChar = "*"c
        password.Size = New Size(238, 34)
        password.TabIndex = 4
        ' 
        ' loginButton
        ' 
        loginButton.BackColor = Color.LightSteelBlue
        loginButton.Font = New Font("Rockwell Nova", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        loginButton.ForeColor = Color.White
        loginButton.Location = New Point(218, 278)
        loginButton.Name = "loginButton"
        loginButton.Size = New Size(140, 48)
        loginButton.TabIndex = 5
        loginButton.Text = "Login"
        loginButton.UseVisualStyleBackColor = False
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Rockwell Nova Cond", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = Color.RosyBrown
        Label4.Location = New Point(150, 390)
        Label4.Name = "Label4"
        Label4.Size = New Size(167, 27)
        Label4.TabIndex = 7
        Label4.Text = "You don't have account?"
        ' 
        ' register
        ' 
        register.AutoSize = True
        register.Cursor = Cursors.Hand
        register.Font = New Font("Rockwell Nova", 12F, FontStyle.Bold)
        register.ForeColor = Color.YellowGreen
        register.LinkColor = Color.MidnightBlue
        register.Location = New Point(323, 390)
        register.Name = "register"
        register.Size = New Size(101, 27)
        register.TabIndex = 8
        register.TabStop = True
        register.Text = "Register"
        ' 
        ' lblMessage
        ' 
        lblMessage.Font = New Font("Rockwell Nova Cond", 12F)
        lblMessage.Location = New Point(117, 345)
        lblMessage.Name = "lblMessage"
        lblMessage.Size = New Size(339, 27)
        lblMessage.TabIndex = 9
        lblMessage.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' loginpage
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(595, 473)
        Controls.Add(lblMessage)
        Controls.Add(register)
        Controls.Add(Label4)
        Controls.Add(loginButton)
        Controls.Add(password)
        Controls.Add(username)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "loginpage"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents username As TextBox
    Friend WithEvents password As TextBox
    Friend WithEvents loginButton As Button
    Friend WithEvents Label4 As Label
    Friend WithEvents register As LinkLabel
    Private lblMessage As Label

    'my code start here

End Class
