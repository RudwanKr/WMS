<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class registerpage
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
        registerButton = New Button()
        password = New TextBox()
        username = New TextBox()
        Label3 = New Label()
        Label2 = New Label()
        Label1 = New Label()
        fullName = New TextBox()
        Label4 = New Label()
        confirmPassword = New TextBox()
        Label5 = New Label()
        login = New LinkLabel()
        Label6 = New Label()
        lblMessage = New Label()
        phoneNumber = New TextBox()
        Label7 = New Label()
        SuspendLayout()
        ' 
        ' registerButton
        ' 
        registerButton.BackColor = Color.LightSteelBlue
        registerButton.Font = New Font("Rockwell Nova", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        registerButton.ForeColor = Color.White
        registerButton.Location = New Point(216, 338)
        registerButton.Name = "registerButton"
        registerButton.Size = New Size(140, 48)
        registerButton.TabIndex = 13
        registerButton.Text = "Register"
        registerButton.UseVisualStyleBackColor = False
        ' 
        ' password
        ' 
        password.Font = New Font("Rockwell Nova Cond", 12F)
        password.Location = New Point(258, 188)
        password.Name = "password"
        password.PasswordChar = "*"c
        password.Size = New Size(238, 34)
        password.TabIndex = 11
        ' 
        ' username
        ' 
        username.Font = New Font("Rockwell Nova Cond", 12F)
        username.Location = New Point(258, 78)
        username.Name = "username"
        username.Size = New Size(238, 34)
        username.TabIndex = 10
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Rockwell Nova Cond", 16.2F)
        Label3.Location = New Point(78, 184)
        Label3.Name = "Label3"
        Label3.Size = New Size(102, 38)
        Label3.TabIndex = 9
        Label3.Text = "Password"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Rockwell Nova Cond", 16.2F)
        Label2.Location = New Point(78, 78)
        Label2.Name = "Label2"
        Label2.Size = New Size(111, 38)
        Label2.TabIndex = 8
        Label2.Text = "User Name"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.LightSteelBlue
        Label1.Font = New Font("Rockwell Nova Cond", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.White
        Label1.Location = New Point(0, 0)
        Label1.Name = "Label1"
        Label1.Padding = New Padding(232, 10, 232, 10)
        Label1.Size = New Size(596, 67)
        Label1.TabIndex = 7
        Label1.Text = "Register"
        ' 
        ' fullName
        ' 
        fullName.Font = New Font("Rockwell Nova Cond", 12F)
        fullName.Location = New Point(258, 132)
        fullName.Name = "fullName"
        fullName.Size = New Size(238, 34)
        fullName.TabIndex = 15
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Rockwell Nova Cond", 16.2F)
        Label4.Location = New Point(78, 132)
        Label4.Name = "Label4"
        Label4.Size = New Size(105, 38)
        Label4.TabIndex = 14
        Label4.Text = "Full Name"
        ' 
        ' confirmPassword
        ' 
        confirmPassword.Font = New Font("Rockwell Nova Cond", 12F)
        confirmPassword.Location = New Point(258, 241)
        confirmPassword.Name = "confirmPassword"
        confirmPassword.PasswordChar = "*"c
        confirmPassword.Size = New Size(238, 34)
        confirmPassword.TabIndex = 17
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Rockwell Nova Cond", 16.2F)
        Label5.Location = New Point(78, 237)
        Label5.Name = "Label5"
        Label5.Size = New Size(174, 38)
        Label5.TabIndex = 16
        Label5.Text = "Confirm Password"
        ' 
        ' login
        ' 
        login.AutoSize = True
        login.Cursor = Cursors.Hand
        login.Font = New Font("Rockwell Nova", 12F, FontStyle.Bold)
        login.ForeColor = Color.YellowGreen
        login.LinkColor = Color.MidnightBlue
        login.Location = New Point(329, 422)
        login.Name = "login"
        login.Size = New Size(73, 27)
        login.TabIndex = 19
        login.TabStop = True
        login.Text = "Login"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Rockwell Nova Cond", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label6.ForeColor = Color.RosyBrown
        Label6.Location = New Point(166, 422)
        Label6.Name = "Label6"
        Label6.Size = New Size(157, 27)
        Label6.TabIndex = 18
        Label6.Text = "Already have account?"
        ' 
        ' lblMessage
        ' 
        lblMessage.Font = New Font("Rockwell Nova Cond", 12F)
        lblMessage.Location = New Point(121, 395)
        lblMessage.Name = "lblMessage"
        lblMessage.Size = New Size(339, 27)
        lblMessage.TabIndex = 20
        lblMessage.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' phoneNumber
        ' 
        phoneNumber.Font = New Font("Rockwell Nova Cond", 12F)
        phoneNumber.Location = New Point(258, 294)
        phoneNumber.Name = "phoneNumber"
        phoneNumber.Size = New Size(238, 34)
        phoneNumber.TabIndex = 22
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Rockwell Nova Cond", 16.2F)
        Label7.Location = New Point(78, 290)
        Label7.Name = "Label7"
        Label7.Size = New Size(141, 38)
        Label7.TabIndex = 21
        Label7.Text = "Phone number"
        ' 
        ' registerpage
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(595, 473)
        Controls.Add(phoneNumber)
        Controls.Add(Label7)
        Controls.Add(lblMessage)
        Controls.Add(login)
        Controls.Add(Label6)
        Controls.Add(confirmPassword)
        Controls.Add(Label5)
        Controls.Add(fullName)
        Controls.Add(Label4)
        Controls.Add(registerButton)
        Controls.Add(password)
        Controls.Add(username)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "registerpage"
        Text = "Form2"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents registerButton As Button
    Friend WithEvents password As TextBox
    Friend WithEvents username As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents fullName As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents confirmPassword As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents login As LinkLabel
    Friend WithEvents Label6 As Label
    Private WithEvents lblMessage As Label
    Friend WithEvents phoneNumber As TextBox
    Friend WithEvents Label7 As Label
End Class
