Imports System.Data.SqlClient

Public Class customerspage
    Private sqlCon As New SqlConnection("Server=RUDWANKHMER; database=WMS; integrated security =true")
    Dim adapter As New SqlDataAdapter
    Dim dt As New DataTable
    Dim cmdb As New SqlCommandBuilder
    Dim position As Integer

    Sub moveData()
        searchBox.Text = dt.Rows(position)(0)
        customerName.Text = dt.Rows(position)(1)
        phoneNumber.Text = dt.Rows(position)(2)
        customerAdress.Text = dt.Rows(position)(3)
    End Sub
    Private Sub customers_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        username.Text = globalUsername
        Timer1.Enabled = True
        Dim query As String = "select * from customers"
        adapter = New SqlDataAdapter(query, sqlCon)
        adapter.Fill(dt)
        allcustomers.DataSource = dt

        dt.Constraints.Add("Primary", dt.Columns("customerID"), True)

        allcustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    End Sub
    Private Sub Addbutton_Click(sender As Object, e As EventArgs) Handles addButton.Click
        Dim row As DataRow = dt.NewRow

        If customerName.Text = "" Or phoneNumber.Text = "" Or customerAdress.Text = "" Then
            MsgBox("Customer Name, Phone Number and Location cannot be empty.", MsgBoxStyle.Exclamation, "Empty fileds")
            Return
        End If

        Dim newID As Integer = 1
        For Each line As DataRow In dt.Rows
            If line("customerID") = newID Then
                newID += 1 ' Increment ID if it's already used
            Else
                Exit For ' Found an available ID, break out of loop
            End If
        Next
        row(0) = newID

        row(1) = customerName.Text
        row(2) = phoneNumber.Text
        row(3) = customerAdress.Text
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
                ID = row(0)
                customerName.Text = row(1).ToString()
                phoneNumber.Text = row(2).ToString()
                customerAdress.Text = row(3).ToString()
            Else
                ' If no row found, clear the fields
                customerName.Clear()
                phoneNumber.Clear()
                customerAdress.Clear()
            End If
        Else
            ' If the input is not a valid integer, clear the fields
            customerName.Clear()
            phoneNumber.Clear()
            customerAdress.Clear()
        End If
    End Sub
    Private Sub Updatebutton_Click(sender As Object, e As EventArgs) Handles updateButton.Click
        If searchBox.Text = "" Then
            MsgBox("Enter the ID of the customer in search box", MsgBoxStyle.Exclamation, "Empty search box")
        Else
            Dim row As DataRow = dt.Rows.Find(searchBox.Text)

            If row Is Nothing Then
                MsgBox("This user is not found", MsgBoxStyle.Exclamation, "Update")
            Else
                row(1) = customerName.Text
                row(2) = phoneNumber.Text
                row(3) = customerAdress.Text
                cmdb = New SqlCommandBuilder(adapter)
                adapter.Update(dt)
                MsgBox("Update done", MsgBoxStyle.Information, "Update")
            End If
        End If
    End Sub
    Private Sub Deletebutton_Click(sender As Object, e As EventArgs) Handles deleteButton.Click
        If searchBox.Text = "" Then
            MsgBox("Enter the ID of the customer in search box", MsgBoxStyle.Exclamation, "Empty search box")
        Else
            Dim result As DialogResult
            result = MessageBox.Show("Are you sure you want to delete?", "Title of the MessageBox", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

            If result = DialogResult.Yes Then
                Dim row As DataRow = dt.Rows.Find(searchBox.Text)
                If row Is Nothing Then
                    MsgBox("This customer is not found", MsgBoxStyle.Exclamation, "Delete")
                Else
                    row.Delete()
                    cmdb = New SqlCommandBuilder(adapter)
                    adapter.Update(dt)
                    MsgBox("Delete done", MsgBoxStyle.Information, "Delete")
                End If
            End If
        End If

    End Sub
    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        DateTime.Text = Date.Now.ToString("MM-dd-yyyy  hh:mm:ss")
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
            MsgBox("This is first customer", MsgBoxStyle.Exclamation, "Alert")
            position += 1
        Else
            moveData()
        End If
    End Sub

    Private Sub btnForward_Click(sender As Object, e As EventArgs) Handles forwardButton.Click
        position += 1
        If position > (dt.Rows.Count - 1) Then
            MsgBox("This is last customer", MsgBoxStyle.Exclamation, "Alert")
            position -= 1
        Else
            moveData()
        End If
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