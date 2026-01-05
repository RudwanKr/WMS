Imports System.Globalization
Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Partial Class exproducts

    Private allProducts As DataGridView

    ' Constructor that accepts a DataGridView
    Public Sub New(dgv As DataGridView)
        InitializeComponent()
        allProducts = dgv
    End Sub
    'Private Sub exproducts_Load(sender As Object, e As EventArgs) Handles MyBase.Load
    '    Label1.Text = allProducts.RowCount.ToString
    '    For Each row As DataGridViewRow In allProducts.Rows
    '        Dim cellValue As Object = row.Cells(7).Value

    '        If cellValue IsNot Nothing Then
    '            Dim dateString As String = cellValue.ToString()
    '            Dim format As String = "M/d/yyyy" ' Specify the expected format (day/month/year)

    '            Dim date1 As Date
    '            If Date.TryParseExact(dateString, format, Nothing, DateTimeStyles.None, date1) Then
    '                ' Successfully parsed the date
    '                Dim date2 As Date = Date.Now

    '                Dim comparisonResult As Integer = Date.Compare(date1, date2)

    '                If comparisonResult > 0 Then
    '                    If Not row.IsNewRow Then
    '                        Dim item As New ListViewItem
    '                        If row.Cells(1).Value IsNot Nothing Then
    '                            item.Text = row.Cells(1).Value.ToString() ' Set the item name
    '                        Else
    '                            ' Handle the case when the value is null (e.g., provide a default value)
    '                            item.Text = "N/A"
    '                        End If
    '                        ' Similar checks for other columns
    '                        item.SubItems.Add(row.Cells(2).Value.ToString()) ' Add quantity as subitem
    '                        item.SubItems.Add(date1.ToString("MM/dd/yyyy")) ' Add formatted expiration date as subitem
    '                        ' ...
    '                        expiredProductsList.Items.Add(item)
    '                    End If
    '                End If
    '            Else
    '                    ' Handle the case when parsing fails (invalid date format)
    '                    ' You can log an error or take appropriate action
    '                End If
    '        Else
    '            ' Handle the case when the cell value is null
    '            ' You can log an error or take appropriate action
    '        End If
    '    Next
    'End Sub
    Private Sub exproducts_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        For Each row As DataGridViewRow In allProducts.Rows
            ' Skip the new row
            If row.IsNewRow Then Continue For

            ' Check if the cell value in column 7 exists
            If row.Cells(7).Value IsNot Nothing AndAlso Not String.IsNullOrEmpty(row.Cells(7).Value.ToString()) Then
                Dim dateString As String = row.Cells(7).Value.ToString()
                Dim date1 As Date

                ' Try parsing the date
                If Date.TryParse(dateString, date1) Then
                    Dim date2 As Date = Date.Now
                    Dim comparisonResult As Integer = Date.Compare(date1, date2)

                    ' Add to ListView if the date is in the future
                    If comparisonResult < 0 Then
                        Dim item As New ListViewItem

                        ' Set the product name
                        If row.Cells(2).Value IsNot Nothing Then
                            item.Text = row.Cells(2).Value.ToString()
                        Else
                            item.Text = "N/A"
                        End If

                        ' Set other subitems (e.g., quantity and expiration date)
                        item.SubItems.Add(If(row.Cells(1).Value IsNot Nothing, row.Cells(1).Value.ToString(), "0"))
                        item.SubItems.Add(date1.ToString("MM/dd/yyyy"))

                        ' Add the item to the ListView
                        expiredProductsList.Items.Add(item)
                    End If
                Else
                    Debug.WriteLine("Invalid date format: " & dateString)
                End If
            Else
                Debug.WriteLine("Empty or missing value in column 7 for row: " & row.Index)
            End If
        Next
    End Sub

End Class