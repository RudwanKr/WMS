Imports System.Data.SqlClient
Imports System.Reflection.Emit
Imports System.Xml.Serialization

Public Class registerpage
    Private sqlCon As New SqlConnection("Server=RUDWANKHMER; Database=WMS; Integrated Security=True;")
    Dim adapter As New SqlDataAdapter
    Dim dt As New DataTable
    Dim cmdb As New SqlCommandBuilder(adapter)

    ' This will be used to handle DataTable updates
    Private Sub register_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.MaximizeBox = False

        ' Load existing users into DataTable to check if the username exists
        Dim query As String = "SELECT * FROM Users"
        adapter.SelectCommand = New SqlCommand(query, sqlCon)

        ' Fill the DataTable with data from the Users table
        adapter.Fill(dt)

        ' Optional: You can set primary key constraints here if needed (e.g., userID)
        If Not dt.Columns.Contains("userID") Then
            dt.Columns.Add("userID", GetType(Integer))
            dt.Constraints.Add("Primary", dt.Columns("userID"), True)
        End If
    End Sub

    Private Sub registerbutton_Click(sender As Object, e As EventArgs) Handles registerButton.Click
        ' Get the username, password, and other data from the input fields
        Dim usrname As String = username.Text
        Dim flname As String = fullName.Text
        Dim pssword As String = password.Text
        Dim confpssword As String = confirmPassword.Text
        Dim phoneNo As String = confirmPassword.Text

        ' Check if the username, password, and full name fields are not empty
        If String.IsNullOrEmpty(usrname) Or String.IsNullOrEmpty(pssword) Or String.IsNullOrEmpty(flname) Then
            lblMessage.Text = "Username, Password, and Fullname cannot be empty."
            lblMessage.ForeColor = Color.Red
            Return
        End If

        ' Check if the username already exists
        If ValidateCredentials(usrname) Then
            lblMessage.Text = "The username already exists."
            lblMessage.ForeColor = Color.Red
        ElseIf pssword <> confpssword Then
            lblMessage.Text = "The password is not matched"
            lblMessage.ForeColor = Color.Red
        Else
            ' Add the new user to the DataTable (this is temporary before updating the DB)
            Dim row As DataRow = dt.NewRow()
            row("username") = usrname
            row("full_name") = flname
            row("password") = pssword
            row("phone_Number") = phoneNo

            Dim newID As Integer = 1
            For Each line As DataRow In dt.Rows
                If line("userID") = newID Then
                    newID += 1 ' Increment ID if it's already used
                Else
                    Exit For ' Found an available ID, break out of loop
                End If
            Next
            row("userID") = newID

            ' Add the row to the DataTable
            dt.Rows.Add(row)

            ' Generate the SQL command and update the database
            cmdb = New SqlCommandBuilder(adapter)
            adapter.Update(dt)

            ' Show success message and open the main page
            lblMessage.Text = "Registration successful!"
            lblMessage.ForeColor = Color.Green
            globalUsername = usrname
            mainpage.Show()
            Me.Hide()
        End If
    End Sub

    Private Function ValidateCredentials(usrname As String) As Boolean
        ' Check if the username already exists in the DataTable
        Dim rows() As DataRow = dt.Select("Username = '" & usrname & "'")

        ' If there are any rows found with the same username, it means the username already exists
        If rows.Length > 0 Then
            Return True
        Else
            Return False
        End If
    End Function

    Private Sub login_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles login.LinkClicked
        loginpage.Show()
        Me.Hide()
    End Sub
    Protected Overrides ReadOnly Property CreateParams As CreateParams
        Get
            Dim cp As CreateParams = MyBase.CreateParams
            ' Disable the close button by modifying the system menu
            Const CS_NOCLOSE As Integer = &H200
            cp.ClassStyle = cp.ClassStyle Or CS_NOCLOSE
            Return cp
        End Get
    End Property

End Class
