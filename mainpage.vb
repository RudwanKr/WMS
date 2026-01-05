Public Class mainpage

    Private Sub products_mousehover(sender As Object, e As EventArgs) Handles products.MouseHover
        products.BackColor = Color.LightSlateGray
    End Sub
    Private Sub products_mouseleave(sender As Object, e As EventArgs) Handles products.MouseLeave
        products.BackColor = Color.LightSteelBlue
    End Sub
    Private Sub customers_mousehover(sender As Object, e As EventArgs) Handles customers.MouseHover
        customers.BackColor = Color.LightSlateGray
    End Sub
    Private Sub customers_mouseleave(sender As Object, e As EventArgs) Handles customers.MouseLeave
        customers.BackColor = Color.LightSteelBlue
    End Sub
    Private Sub orders_mousehover(sender As Object, e As EventArgs) Handles orders.MouseHover
        orders.BackColor = Color.LightSlateGray
    End Sub
    Private Sub orders_mouseleave(sender As Object, e As EventArgs) Handles orders.MouseLeave
        orders.BackColor = Color.LightSteelBlue
    End Sub
    Private Sub users_mousehover(sender As Object, e As EventArgs) Handles users.MouseHover
        users.BackColor = Color.LightSlateGray
    End Sub
    Private Sub users_mouseleave(sender As Object, e As EventArgs) Handles users.MouseLeave
        users.BackColor = Color.LightSteelBlue
    End Sub

    Private Sub mainpage_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        username.Text = globalUsername
        Timer1.Enabled = True
        Me.MaximizeBox = False
    End Sub
    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        DateTime.Text = Date.Now.ToString("MM-dd-yyyy  hh:mm:ss")
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        globalUsername = Nothing
        Me.Close()
        loginpage.Show()
    End Sub

    Private Sub products_Click(sender As Object, e As EventArgs) Handles products.Click
        productspage.Show()
        Me.Hide()
    End Sub

    Private Sub customers_Click(sender As Object, e As EventArgs) Handles customers.Click
        customerspage.Show()
        Hide()
    End Sub

    Private Sub orders_Click(sender As Object, e As EventArgs) Handles orders.Click
        orderspage.Show()
        Me.Hide()
    End Sub

    Private Sub users_Click(sender As Object, e As EventArgs) Handles users.Click
        userspage.Show()
        Me.Hide()
    End Sub

    Private Sub poweOff_Click(sender As Object, e As EventArgs) Handles poweOff.Click
        loginpage.Close()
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