Imports System.Data.SqlClient
Imports System.Reflection.Emit

Public Class productspage
    Private sqlCon As New SqlConnection("Server=RUDWANKHMER; database=WMS; integrated security =true")
    Dim adapter As New SqlDataAdapter
    Dim dt As New DataTable
    Dim cmdb As New SqlCommandBuilder
    Dim position As Integer

    Sub moveData()
        searchBox.Text = dt.Rows(position)(0)
        prodName.Text = dt.Rows(position)(1)
        prodQuantity.Text = dt.Rows(position)(2)
        piecesInBox.Text = dt.Rows(position)(3)
        prodPrice.Text = dt.Rows(position)(4)
        prodDescribe.Text = dt.Rows(position)(5)
        manDate.Value = dt.Rows(position)(6)
        expDate.Value = dt.Rows(position)(7)
    End Sub
    Private Sub products_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        username.Text = globalUsername
        Timer1.Enabled = True
        Dim query As String = "select * from products"
        adapter = New SqlDataAdapter(query, sqlCon)
        adapter.Fill(dt)
        allproducts.DataSource = dt

        dt.Constraints.Add("Primary", dt.Columns("productID"), True)

        allproducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    End Sub
    Private Sub refreshButton_Click(sender As Object, e As EventArgs) Handles refreshButton.Click
        searchBox.Clear()
        prodName.Clear()
        prodQuantity.Clear()
        piecesInBox.Clear()
        prodPrice.Clear()
        prodDescribe.Clear()
        manDate.Value = Date.Now
        expDate.Value = Date.Now

        searchBox.Focus()
    End Sub
    Private Sub addbutton_click(sender As Object, e As EventArgs) Handles addButton.Click
        ' Validate input fields
        If prodName.Text = "" Or prodQuantity.Text = "" Or piecesInBox.Text = "" Or prodPrice.Text = "" Then
            MsgBox("Product Name, Quantity, Pieces, and Price cannot be empty.", MsgBoxStyle.Exclamation, "Empty Fields")
            Return
        End If

        ' Check if the product already exists in the DataTable by name
        Dim existingRow As DataRow = Nothing
        For Each row As DataRow In dt.Rows
            If row("product_Name").ToString().ToLower() = prodName.Text.ToLower() Then
                existingRow = row
                Exit For
            End If
        Next

        If existingRow IsNot Nothing Then
            ' If the product exists, update the quantity
            existingRow("Quantity") = Integer.Parse(existingRow("Quantity")) + Integer.Parse(prodQuantity.Text)
            MsgBox("Product already exists. Quantity updated successfully.", MsgBoxStyle.Information, "Update Successful")
        Else
            ' Add a new product if it doesn't exist
            Dim newID As Integer = 1
            For Each row As DataRow In dt.Rows
                If row("productID") = newID Then
                    newID += 1 ' Increment ID if it's already used
                Else
                    Exit For ' Found an available ID, break out of loop
                End If
            Next

            Dim newRow As DataRow = dt.NewRow()
            newRow(0) = newID
            newRow(1) = prodName.Text
            newRow(2) = prodQuantity.Text
            newRow(3) = piecesInBox.Text
            newRow(4) = prodPrice.Text
            newRow(5) = If(prodDescribe.Text = "", "", prodDescribe.Text)
            newRow(6) = manDate.Value.Date
            newRow(7) = expDate.Value.Date
            dt.Rows.Add(newRow)

            MsgBox("New product added successfully.", MsgBoxStyle.Information, "Add Successful")
        End If

        ' Update the database
        cmdb = New SqlCommandBuilder(adapter)
        adapter.Update(dt)
    End Sub

    Private Sub searchBox_Validated(sender As Object, e As EventArgs) Handles searchBox.TextChanged
        ' Check if the searchBox contains a valid integer
        Dim searchId As Integer
        If Integer.TryParse(searchBox.Text, searchId) Then
            ' If it's a valid integer, try to find the row
            Dim row As DataRow = dt.Rows.Find(searchId)
            Dim ID As Integer

            If row IsNot Nothing Then
                Id = row(0)
                prodName.Text = row(1).ToString()
                prodQuantity.Text = row(2).ToString()
                piecesInBox.Text = row(3).ToString()
                prodPrice.Text = row(4).ToString()
                prodDescribe.Text = row(5).ToString()
                manDate.Value = Convert.ToDateTime(row(6))
                expDate.Value = Convert.ToDateTime(row(7))
            Else
                ' If no row found, clear the fields
                prodName.Clear()
                prodQuantity.Clear()
                piecesInBox.Clear()
                prodPrice.Clear()
                prodDescribe.Clear()
                manDate.Value = Date.Now
                expDate.Value = Date.Now
            End If
        Else
            ' If the input is not a valid integer, clear the fields
            prodName.Clear()
            prodQuantity.Clear()
            piecesInBox.Clear()
            prodPrice.Clear()
            prodDescribe.Clear()
            manDate.Value = Date.Now
            expDate.Value = Date.Now
        End If
    End Sub
    Private Sub Updatebutton_Click(sender As Object, e As EventArgs) Handles updateButton.Click
        If searchBox.Text = "" Then
            MsgBox("Enter the ID of the product in search box", MsgBoxStyle.Exclamation, "Empty search box")
        Else
            Dim row As DataRow = dt.Rows.Find(searchBox.Text)

            If row Is Nothing Then
                MsgBox("This product is not found", MsgBoxStyle.Exclamation, "Update")
            Else
                row(1) = prodName.Text
                row(2) = prodQuantity.Text
                row(3) = piecesInBox.Text
                row(4) = prodPrice.Text
                If prodDescribe.Text = "" Then
                    row(5) = ""
                Else
                    row(5) = prodDescribe.Text
                End If
                row(6) = manDate.Value.Date
                row(7) = expDate.Value.Date
                cmdb = New SqlCommandBuilder(adapter)
                adapter.Update(dt)
                MsgBox("Update done", MsgBoxStyle.Information, "Update")
            End If
        End If
    End Sub
    Private Sub Deletebutton_Click(sender As Object, e As EventArgs) Handles deleteButton.Click
        If searchBox.Text = "" Then
            MsgBox("Enter the ID of the product in search box", MsgBoxStyle.Exclamation, "Empty search box")
        Else
            Dim result As DialogResult
            result = MessageBox.Show("Are you sure you want to delete?", "Title of the MessageBox", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

            If result = DialogResult.Yes Then
                Dim row As DataRow = dt.Rows.Find(searchBox.Text)
                If row Is Nothing Then
                    MsgBox("This product is not found", MsgBoxStyle.Exclamation, "Delete")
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
            MsgBox("This is first product", MsgBoxStyle.Exclamation, "Alert")
            position += 1
        Else
            moveData()
        End If
    End Sub

    Private Sub btnForward_Click(sender As Object, e As EventArgs) Handles forwardButton.Click
        position += 1
        If position > (dt.Rows.Count - 1) Then
            MsgBox("This is last product", MsgBoxStyle.Exclamation, "Alert")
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

    Private Sub refreshProducts_Click(sender As Object, e As EventArgs) Handles refreshProducts.Click
        Dim query As String
        query = "select * from products"
        Dim adapter1 = New SqlDataAdapter(query, sqlCon)
        adapter1.Fill(dt)
        allproducts.DataSource = dt

    End Sub

    Private Sub expiredProductsBTN_Click(sender As Object, e As EventArgs) Handles expiredProductsBTN.Click
        Dim form2 As New exproducts(allproducts)
        form2.Show()
    End Sub

    ' Assume you have two DateTimePicker controls: DateTimePicker1 and DateTimePicker2

    Private Sub expDate_ValueChanged(sender As Object, e As EventArgs) Handles expDate.ValueChanged
        ' Set the MinDate of DateTimePicker2 to the selected date in DateTimePicker1
        expDate.MinDate = manDate.Value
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