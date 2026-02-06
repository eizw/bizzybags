Public Class frm_mainmenu_a196452
    Private Sub frm_mainmenu_a196452_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim current_date As String = Date.Now.ToString("dd/MM/yyyy")

        lbl_date.Text = current_date
    End Sub

    Private Sub btn_product_Click(sender As Object, e As EventArgs) Handles btn_product.Click
        frm_productdetails_a196452.Show()
        Me.Hide()
    End Sub

    Private Sub btn_customer_Click(sender As Object, e As EventArgs) Handles btn_customer.Click
        frm_customerdetails_a196452.Show()
        Me.Hide()
    End Sub

    Private Sub btn_order_Click(sender As Object, e As EventArgs) Handles btn_order.Click
        frm_orderdetails_a196452.Show()
        Me.Hide()
    End Sub

    Private Sub btn_staff_Click(sender As Object, e As EventArgs) Handles btn_staff.Click
        frm_staffdetails_a196452.Show()
        Me.Hide()
    End Sub



    'EXIT BUTTON
    Private Sub btn_exit_Click(sender As Object, e As EventArgs) Handles btn_exit.Click
        End
    End Sub
End Class