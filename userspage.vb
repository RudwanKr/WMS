Imports System.Data.SqlClient

Public Class userspage
    Private sqlCon As New SqlConnection("Server=RUDWANKHMER; database=WMS; integrated security =true")
    Dim adapter As New SqlDataAdapter
    Dim dt As New DataTable
    Dim cmdb As New SqlCommandBuilder
    Dim position As Integer

    Sub moveData()
        searchBox.Text = dt.Rows(position)(0)
        usernameLabel.Text = dt.Rows(position)(1)
        fullName.Text = dt.Rows(position)(2)
        Password.Text = dt.Rows(position)(3)
        phoneNumber.Text = dt.Rows(position)(4)
    End Sub
    Private Sub users_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        username.Text = globalUsername
        Timer1.Enabled = True
        Dim query As String = "select * from users"
        adapter = New SqlDataAdapter(query, sqlCon)
        adapter.Fill(dt)
        allUsers.DataSource = dt

        dt.Constraints.Add("Primary", dt.Columns("userID"), True)

        allUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        If globalUsername.ToLower <> "admin" Then
            searchBox.Enabled = False
            addButton.Enabled = False
            deleteButton.Enabled = False
            refreshButton.Enabled = False
            firstButton.Enabled = False
            lastButton.Enabled = False
            backButton.Enabled = False
            forwardButton.Enabled = False
        End If

        ' Loop through all rows in the DataGridView
        Dim userID As String = Nothing

        For Each row As DataGridViewRow In allUsers.Rows
            If row.Cells("username").Value IsNot Nothing AndAlso row.Cells("username").Value.ToString() = globalUsername Then
                userID = row.Cells("userID").Value.ToString()
                Exit For
            End If
        Next

        searchBox.Text = userID.ToString()
    End Sub
    Private Sub Addbutton_Click(sender As Object, e As EventArgs) Handles addButton.Click
        Dim row As DataRow = dt.NewRow

        If usernameLabel.Text = "" Or fullName.Text = "" Or Password.Text = "" Then
            MsgBox("UserName, Full Name and Password cannot be empty.", MsgBoxStyle.Exclamation, "Empty fileds")
            Return
        End If

        Dim newID As Integer = 1
        For Each line As DataRow In dt.Rows
            If line("userID") = newID Then
                newID += 1 ' Increment ID if it's already used
            Else
                Exit For ' Found an available ID, break out of loop
            End If
        Next
        row(1) = newID

        row(0) = usernameLabel.Text
        row(2) = fullName.Text
        row(3) = Password.Text
        If phoneNumber.Text = "" Then
            row(4) = ""
        Else
            row(4) = phoneNumber.Text
        End If
        dt.Rows.Add(row)
        cmdb = New SqlCommandBuilder(adapter)
        adapter.Update(dt)
        MsgBox("Add done", MsgBoxStyle.Information, "add")
    End Sub
    Private Sub searchBox_Validated(sender As Object, e As EventArgs) Handles searchBox.TextChanged
        ' Check if the searchBox contains a valid integer
        Dim searchId As Integer
        If Integer.TryParse(searchBox.Text, searchId) Then
            ' If it's a valid integer, try to find the row
            Dim row As DataRow = dt.Rows.Find(searchId)
            Dim ID As Integer

            If row IsNot Nothing Then
                ID = row(1)
                usernameLabel.Text = row(0).ToString()
                fullName.Text = row(2).ToString()
                Password.Text = row(3).ToString()
                phoneNumber.Text = row(4).ToString()
            Else
                ' If no row found, clear the fields
                usernameLabel.Clear()
                fullName.Clear()
                Password.Clear()
                phoneNumber.Clear()
            End If
        Else
            ' If the input is not a valid integer, clear the fields
            usernameLabel.Clear()
            fullName.Clear()
            Password.Clear()
            phoneNumber.Clear()
        End If
    End Sub
    Private Sub Updatebutton_Click(sender As Object, e As EventArgs) Handles updateButton.Click
        If searchBox.Text = "" Then
            MsgBox("Enter the ID of the user in search box", MsgBoxStyle.Exclamation, "Empty search box")
        Else
            Dim row As DataRow = dt.Rows.Find(searchBox.Text)

            If row Is Nothing Then
                MsgBox("This user is not found", MsgBoxStyle.Exclamation, "Update")
            Else
                row(0) = usernameLabel.Text
                row(2) = fullName.Text
                row(3) = Password.Text
                If phoneNumber.Text = "" Then
                    row(4) = ""
                Else
                    row(4) = phoneNumber.Text
                End If
                cmdb = New SqlCommandBuilder(adapter)
                adapter.Update(dt)
                MsgBox("Update done", MsgBoxStyle.Information, "Update")
            End If
        End If
    End Sub
    Private Sub Deletebutton_Click(sender As Object, e As EventArgs) Handles deleteButton.Click
        If searchBox.Text = "" Then
            MsgBox("Enter the ID of the user in search box", MsgBoxStyle.Exclamation, "Empty search box")
        Else
            Dim result As DialogResult
            result = MessageBox.Show("Are you sure you want to delete?", "Title of the MessageBox", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

            If result = DialogResult.Yes Then
                Dim row As DataRow = dt.Rows.Find(searchBox.Text)
                If row Is Nothing Then
                    MsgBox("This user is not found", MsgBoxStyle.Exclamation, "Delete")
                Else
                    row.Delete()
                    cmdb = New SqlCommandBuilder(adapter)
                    adapter.Update(dt)
                    MsgBox("Delete done", MsgBoxStyle.Information, "Delete")
                End If
            End If
        End If

    End Sub
    Private Sub allusers_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles allUsers.CellFormatting
        ' Check if the current column is the "Password" column
        If allUsers.Columns(e.ColumnIndex).Name = "password" AndAlso e.Value IsNot Nothing Then
            ' Replace the cell value with asterisks
            e.Value = New String("*"c, e.Value.ToString().Length)
            e.FormattingApplied = True
        End If
    End Sub
    Private Sub refreshButton_Click(sender As Object, e As EventArgs) Handles refreshButton.Click
        searchBox.Clear()
        usernameLabel.Clear()
        fullName.Clear()
        Password.Clear()
        phoneNumber.Clear()

        searchBox.Focus()
    End Sub

    Private Sub btnFirst_Click(sender As Object, e As EventArgs) Handles firstButton.Click
        position = 0
        moveData()
    End Sub

    Private Sub btnLast_Click(sender As Object, e As EventArgs) Handles lastButton.Click
        position = dt.Rows.Count - 1
        moveData()
    End Sub

    Private Sub brnBackward_Click(sender As Object, e As EventArgs) Handles backButton.Click
        position -= 1
        If position < 0 Then
            MsgBox("This is first user", MsgBoxStyle.Exclamation, "Alert")
            position += 1
        Else
            moveData()
        End If
    End Sub

    Private Sub btnForward_Click(sender As Object, e As EventArgs) Handles forwardButton.Click
        position += 1
        If position > (dt.Rows.Count - 1) Then
            MsgBox("This is last user", MsgBoxStyle.Exclamation, "Alert")
            position -= 1
        Else
            moveData()
        End If
    End Sub
    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        DateTime.Text = Date.Now.ToString("MM-dd-yyyy  hh:mm:ss")
    End Sub
    Private Sub refreshButton_MouseHover(sender As Object, e As EventArgs) Handles refreshButton.MouseHover
        refreshButton.BackColor = Color.Goldenrod
    End Sub
    Private Sub refreshButton_MouseLeave(sender As Object, e As EventArgs) Handles refreshButton.MouseLeave
        refreshButton.BackColor = Color.Gold
    End Sub
    Private Sub addButton_MouseHover(sender As Object, e As EventArgs) Handles addButton.MouseHover
        addButton.BackColor = Color.ForestGreen
    End Sub
    Private Sub addButton_MouseLeave(sender As Object, e As EventArgs) Handles addButton.MouseLeave
        addButton.BackColor = Color.LimeGreen
    End Sub
    Private Sub updateButton_MouseHover(sender As Object, e As EventArgs) Handles updateButton.MouseHover
        updateButton.BackColor = Color.Navy
    End Sub
    Private Sub updateButton_MouseLeave(sender As Object, e As EventArgs) Handles updateButton.MouseLeave
        updateButton.BackColor = Color.CornflowerBlue
    End Sub
    Private Sub deleteButton_MouseHover(sender As Object, e As EventArgs) Handles deleteButton.MouseHover
        deleteButton.BackColor = Color.Firebrick
    End Sub
    Private Sub deleteButton_MouseLeave(sender As Object, e As EventArgs) Handles deleteButton.MouseLeave
        deleteButton.BackColor = Color.Tomato
    End Sub

    Private Sub firstButton_MouseHover(sender As Object, e As EventArgs) Handles firstButton.MouseHover
        firstButton.BackColor = Color.Silver
    End Sub
    Private Sub firstButton_MouseLeave(sender As Object, e As EventArgs) Handles firstButton.MouseLeave
        firstButton.BackColor = Color.White
    End Sub
    Private Sub lastButton_MouseHover(sender As Object, e As EventArgs) Handles lastButton.MouseHover
        lastButton.BackColor = Color.Silver
    End Sub
    Private Sub lastButton_MouseLeave(sender As Object, e As EventArgs) Handles lastButton.MouseLeave
        lastButton.BackColor = Color.White
    End Sub
    Private Sub backButton_MouseHover(sender As Object, e As EventArgs) Handles backButton.MouseHover
        backButton.BackColor = Color.Silver
    End Sub
    Private Sub backButton_MouseLeave(sender As Object, e As EventArgs) Handles backButton.MouseLeave
        backButton.BackColor = Color.White
    End Sub
    Private Sub forwardButton_MouseHover(sender As Object, e As EventArgs) Handles forwardButton.MouseHover
        forwardButton.BackColor = Color.Silver
    End Sub
    Private Sub forwardButton_MouseLeave(sender As Object, e As EventArgs) Handles forwardButton.MouseLeave
        forwardButton.BackColor = Color.White
    End Sub
    Private Sub homeButton_MouseHover(sender As Object, e As EventArgs) Handles homeButton.MouseHover
        homeButton.BackColor = Color.Silver
    End Sub
    Private Sub homeButton_MouseLeave(sender As Object, e As EventArgs) Handles homeButton.MouseLeave
        homeButton.BackColor = Color.WhiteSmoke
    End Sub
    Private Sub homeButton_click(sender As Object, e As EventArgs) Handles homeButton.Click
        mainpage.Show()
        Me.Close()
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