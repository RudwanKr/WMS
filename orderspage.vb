Imports System.Data.SqlClient
Imports System.Runtime.CompilerServices
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox

Public Class orderspage
    Private sqlCon As New SqlConnection("Server=RUDWANKHMER; database=WMS; integrated security =true")
    Dim adapter1 As New SqlDataAdapter
    Dim adapter2 As New SqlDataAdapter
    Dim dt As New DataTable
    Dim dt2 As New DataTable
    Dim cmdb As New SqlCommandBuilder
    Dim position As Integer
    Dim totalPriceVar As Double = 0

    Private Sub orderspage_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        username.Text = globalUsername
        Timer1.Enabled = True
        totalPrice.Text = totalPriceVar
        Dim query As String

        ' Load products into dt
        query = "select * from products"
        adapter1 = New SqlDataAdapter(query, sqlCon)
        adapter1.Fill(dt)
        allProducts.DataSource = dt

        dt.Constraints.Add("Primary", dt.Columns("productID"), True)

        ' Load customers into dt2
        query = "select * from customers"
        adapter2 = New SqlDataAdapter(query, sqlCon)
        adapter2.Fill(dt2)
        dt2.Constraints.Add("Primary", dt2.Columns("customerID"), True)

        For Each row As DataRow In dt2.Rows
            ' Add the value from the "Name" column to the combo box
            allCustomers.Items.Add(row("customer_Name").ToString())
        Next

        allProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

    End Sub
    Private Sub searchCustomerBox_Validated(sender As Object, e As EventArgs) Handles searchCustomerBox.TextChanged
        ' Check if the searchBox contains a valid integer
        Dim searchId As Integer
        If Integer.TryParse(searchCustomerBox.Text, searchId) Then
            ' If it's a valid integer, try to find the row
            Dim row As DataRow = dt2.Rows.Find(searchId)
            Dim ID As Integer

            If row IsNot Nothing Then
                ID = row(0)
                CustomerName.Text = row(1).ToString()
            Else
                ' If no row found, clear the fields
                CustomerName.Clear()
            End If
        Else
            ' If the input is not a valid integer, clear the fields
            CustomerName.Clear()
        End If
    End Sub
    Private Sub searchProductBox_Validated(sender As Object, e As EventArgs) Handles searchProductBox.TextChanged
        ' Check if the searchBox contains a valid integer
        Dim searchId As Integer
        If Integer.TryParse(searchProductBox.Text, searchId) Then
            ' If it's a valid integer, try to find the row
            Dim row As DataRow = dt.Rows.Find(searchId)
            Dim ID As Integer

            If row IsNot Nothing Then
                ID = row(0)
                prodID.Text = row(0).ToString()
                prodName.Text = row(1).ToString()
                prodQuantity.Text = 1
                prodPrice.Text = row(4).ToString()
            Else
                ' If no row found, clear the fields
                prodID.Clear()
                prodName.Clear()
                prodQuantity.Clear()
                prodPrice.Clear()
            End If
        Else
            ' If the input is not a valid integer, clear the fields
            prodID.Clear()
            prodName.Clear()
            prodQuantity.Clear()
            prodPrice.Clear()
        End If
    End Sub
    Dim carttable As New DataTable

    Private Sub AddToCart_Click(sender As Object, e As EventArgs) Handles AddToCart.Click
        ' Validate user input
        If prodID.Text = "" Or prodName.Text = "" Or prodQuantity.Text = "" Or prodPrice.Text = "" Then
            MsgBox("Product ID, Name, Quantity, and Price cannot be empty.", MsgBoxStyle.Exclamation, "Empty Fields")
            Return
        End If

        ' Convert inputs to appropriate data types
        Dim productID As String = prodID.Text
        Dim quantity As Integer
        Dim price As Double

        If Not Integer.TryParse(prodQuantity.Text, quantity) OrElse quantity <= 0 Then
            MsgBox("Please enter a valid quantity.", MsgBoxStyle.Exclamation, "Invalid Quantity")
            Return
        End If

        If Not Double.TryParse(prodPrice.Text, price) OrElse price <= 0 Then
            MsgBox("Please enter a valid price.", MsgBoxStyle.Exclamation, "Invalid Price")
            Return
        End If

        Dim x As Integer = 0
        ' Check if the product already exists in the cart
        For Each dgvRow As DataGridViewRow In cart.Rows
            If dgvRow.Cells("productID").Value?.ToString() = productID Then
                dgvRow.Cells("quantity").Value += quantity
                dgvRow.Cells("total").Value += (quantity * price)
                x += quantity
                totalPriceVar += (quantity * price)
                totalPrice.Text = totalPriceVar
                subtractProductsTable(x, productID)
                Return
            End If
        Next

        ' Calculate the total price for the product
        Dim total As Double = quantity * price

        ' Add the product to the cartDataGridView
        Dim rowIndex As Integer = cart.Rows.Add()
        With cart.Rows(rowIndex)
            .Cells("productID").Value = productID
            .Cells("productName").Value = prodName.Text
            .Cells("Quantity").Value = quantity
            .Cells("productPrice").Value = price
            .Cells("Total").Value = total
            x += quantity
        End With

        ' update allproducts table
        subtractProductsTable(x, productID)
        totalPriceVar += total

        ' Optionally, display a success message
        MsgBox("Product added to cart successfully.", MsgBoxStyle.Information, "Success")
        totalPrice.Text = totalPriceVar
    End Sub
    Private Sub addQuentity_Click(sender As Object, e As EventArgs) Handles addQuentity.Click
        Dim currentQuanitity As Integer = Integer.Parse(prodQuantity.Text.ToString())
        currentQuanitity += 1
        prodQuantity.Text = currentQuanitity.ToString()
    End Sub
    Private Sub minusQuentity_Click(sender As Object, e As EventArgs) Handles minusQuentity.Click
        Dim currentQuanitity As Integer = Integer.Parse(prodQuantity.Text.ToString())
        currentQuanitity -= 1
        prodQuantity.Text = currentQuanitity.ToString()
    End Sub
    Private Sub subtractProductsTable(x As Integer, productID As String)
        Dim row As DataRow = dt.Rows.Find(productID)

        'Dim query As String
        'query = "select * from products"
        'adapter1 = New SqlDataAdapter(query, sqlCon)

        row("quantity") -= x
        'cmdb = New SqlCommandBuilder(adapter1)
        'adapter1.Update(dt)
    End Sub
    Private Sub updateProductsTable()
        ' Ensure the DataTable has the correct primary key (e.g., productID)
        dt.PrimaryKey = New DataColumn() {dt.Columns("productID")}

        Dim productID As Integer
        For Each dgvRow As DataGridViewRow In allProducts.Rows
            If Not dgvRow.IsNewRow Then ' Skip the new row (empty row at the end of DataGridView)
                productID = dgvRow.Cells(0).Value
                Dim row As DataRow = dt.Rows.Find(productID)

                If row IsNot Nothing Then
                    ' Update the corresponding DataTable row with the DataGridView values
                    row("quantity") = dgvRow.Cells(2).Value
                End If
            End If
        Next

        ' Accept all changes made to the DataTable
        dt.AcceptChanges()

        ' Prepare to update the database
        Dim query As String = "SELECT * FROM products"
        adapter1 = New SqlDataAdapter(query, sqlCon)
        cmdb = New SqlCommandBuilder(adapter1)

        ' Perform the update on the database
        adapter1.Update(dt)

        MsgBox("Products table updated successfully.")
    End Sub


    Private Sub cancel_Click(sender As Object, e As EventArgs) Handles cancel.Click

        If cart.Rows.Count > 0 Then
            ' Update quantities in AllItemsTable and remove rows from CartTable
            For Each cartRow As DataGridViewRow In cart.Rows
                Dim productID As String = If(cartRow.Cells(0).Value IsNot Nothing,
                                         cartRow.Cells(0).Value.ToString(),
                                         String.Empty)

                Dim allProductsRow As DataGridViewRow = allProducts.Rows.Cast(Of DataGridViewRow)().
                FirstOrDefault(Function(row) row.Cells("productID").Value.ToString() = productID)

                If allProductsRow IsNot Nothing Then
                    Dim originalQuantity As Integer = Convert.ToInt32(allProductsRow.Cells(2).Value)
                    Dim removedQuantity As Integer = Convert.ToInt32(cartRow.Cells(2).Value)
                    ' Add removed quantity back to AllItemsTable
                    allProductsRow.Cells("quantity").Value = originalQuantity + removedQuantity
                    updateProductsTable()
                End If
            Next

            ' Clear the cart (remove all rows from CartTable)
            cart.Rows.Clear()
            totalPriceVar = 0
            totalPrice.Text = totalPriceVar
        Else
            MessageBox.Show("The cart is empty.")
        End If
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        DateTime.Text = Date.Now.ToString("MM-dd-yyyy  hh:mm:ss")
    End Sub
    Private Sub homeButton_click(sender As Object, e As EventArgs) Handles homeButton.Click
        mainpage.Show()
        Me.Close()
    End Sub

    Private Sub ConfirmButton_Click(sender As Object, e As EventArgs) Handles ConfirmButton.Click
        ' Validate customer details
        If CustomerName.Text = "" Then
            MsgBox("Customer ID and Name cannot be empty", MsgBoxStyle.Exclamation, "Confirm error")
            Return
        End If

        ' Update the database for each product in the cart
        For Each cartRow As DataGridViewRow In cart.Rows
            Dim productID As String = cartRow.Cells("productID").Value?.ToString()
            Dim cartQuantity As Integer = Integer.Parse(cartRow.Cells("Quantity").Value.ToString())

            ' Update the PRODUCTS table in the database
            Dim query As String = "UPDATE PRODUCTS SET Quantity = Quantity - @cartQuantity WHERE ProductID = @productID"
            'Using connection As New SqlConnection("YourConnectionString")
            Using command As New SqlCommand(query, sqlCon)
                command.Parameters.AddWithValue("@cartQuantity", cartQuantity)
                command.Parameters.AddWithValue("@productID", productID)

                sqlCon.Open()
                command.ExecuteNonQuery()
            End Using
        Next

        ' Clear the cart and reset the total price
        cart.Rows.Clear()
        totalPriceVar = 0
        totalPrice.Text = totalPriceVar.ToString("F2")
        allCustomers.Text = ""
        CustomerName.Clear()
        prodID.Clear()
        prodName.Clear()
        prodPrice.Clear()
        prodQuantity.Clear()
        searchCustomerBox.Clear()
        searchProductBox.Clear()

        ' Display confirmation message
        MsgBox("Order confirmed and database updated successfully.", MsgBoxStyle.Information, "Order Confirmed")
    End Sub


    Private Sub refreshProducts_Click(sender As Object, e As EventArgs) Handles refreshProducts.Click
        Dim query As String
        query = "select * from products"
        adapter1 = New SqlDataAdapter(query, sqlCon)
        adapter1.Fill(dt)
        allProducts.DataSource = dt

    End Sub

    'Private Sub allCustomers_SelectedIndexChanged(sender As Object, e As EventArgs) Handles allCustomers.SelectedIndexChanged
    '    Dim st As String = allCustomers.SelectedItem.ToString
    '    Dim row As DataRow = dt2.Rows.Find(st)

    '    If row IsNot Nothing Then
    '        customerID.Text = row(0).ToString()
    '        CustomerName.Text = row(1).ToString()
    '    Else
    '        ' If no row found, clear the fields
    '        customerID.Clear()
    '        CustomerName.Clear()
    '    End If

    'End Sub
    Private Sub allCustomers_SelectedIndexChanged(sender As Object, e As EventArgs) Handles allCustomers.SelectedIndexChanged

        Dim st As String = allCustomers.SelectedItem.ToString()
        CustomerName.Text = st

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