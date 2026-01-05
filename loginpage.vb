Imports System.Data.SqlClient
Partial Class loginpage
    Private sqlCon As New SqlConnection("Server=RUDWANKHMER; Database=WMS; Integrated Security=True;")
    Dim adapter As New SqlDataAdapter
    Dim dt As New DataTable

    ' Event when the login button is clicked
    Private Sub loginbutton_Click(sender As Object, e As EventArgs) Handles loginButton.Click
        ' Get the username and password from textboxes
        Dim usrname As String = username.Text
        Dim pssword As String = password.Text

        ' Check if the username and password fields are not empty
        If String.IsNullOrEmpty(usrname) Or String.IsNullOrEmpty(pssword) Then
            lblMessage.Text = "Username and Password cannot be empty."
            lblMessage.ForeColor = Color.Red
            Return
        End If

        ' Call the method to validate the credentials
        If ValidateCredentials(usrname, pssword) Then
            lblMessage.Text = "Login successful!"
            lblMessage.ForeColor = Color.Green
            globalUsername = username.Text
            mainpage.Show()
            Me.Hide()

            lblMessage.Text = ""
            username.Clear()
            password.Clear()

        Else
            lblMessage.Text = "Invalid username or password."
            lblMessage.ForeColor = Color.Red
        End If
    End Sub

    ' Method to validate the username and password against the database
    Private Function ValidateCredentials(usrname As String, pssword As String) As Boolean
        ' Define the query to select users from the Users table
        Dim query As String = "SELECT * FROM Users WHERE Username = @Username AND Password = @Password"

        ' Create a new SQL connection and command
        Using conn As New SqlConnection("Server=RUDWANKHMER; Database=WMS; Integrated Security=True;")
            Using cmd As New SqlCommand(query, conn)
                ' Add parameters to prevent SQL injection
                cmd.Parameters.AddWithValue("@Username", usrname)
                cmd.Parameters.AddWithValue("@Password", pssword)

                ' Initialize the SqlDataAdapter to fill the DataTable
                adapter.SelectCommand = cmd

                ' Clear any previous data in the DataTable
                dt.Clear()

                Try
                    ' Open the connection
                    conn.Open()

                    ' Fill the DataTable with the result of the query
                    adapter.Fill(dt)

                    ' Check if any rows are returned (meaning the user is found)
                    If dt.Rows.Count > 0 Then
                        Return True
                    Else
                        Return False
                    End If
                Catch ex As Exception
                    MessageBox.Show("An error occurred: " & ex.Message)
                    Return False
                End Try
            End Using
        End Using
    End Function

    Private Sub register_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles register.LinkClicked
        Me.Hide()
        registerpage.Show()
    End Sub
End Class
