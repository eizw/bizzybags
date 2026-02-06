Public Class frm_productdetails_a196452
    Dim defaultpicture As String = Application.StartupPath & "\pictures\defaultbag.png"
    Dim current_code As Integer = 1
    Private Sub frm_productdetails_a196452_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        refresh_grid()
        get_image(pic_product, defaultpicture)
    End Sub

    Public Sub refresh_grid()
        grd_product.DataSource = run_sql_query("SELECT * FROM TBL_PRODUCT_A196452")
    End Sub

    Private Sub get_current_code()
        Dim current_row As Integer = grd_product.CurrentRow.Index
        current_code = grd_product(0, current_row).Value
        txt_name.Text = grd_product(1, current_row).Value
        txt_price.Text = "$" & Math.Round(grd_product(2, current_row).Value, 2)
        txt_brand.Text = grd_product(3, current_row).Value
        txt_color.Text = "Color :" & grd_product(4, current_row).Value
        txt_desc.Text = grd_product(5, current_row).Value
        txt_qty.Text = grd_product(6, current_row).Value & " left"
        txt_id.Text = "Item ID : " & current_code
        Try
            get_image(pic_product, "pictures/" & current_code & ".jpg")
        Catch ex As Exception
            get_image(pic_product, defaultpicture)
        End Try
    End Sub

    Private Sub grd_product_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles grd_product.CellClick
        get_current_code()
    End Sub

    Private Sub btn_back_Click(sender As Object, e As EventArgs) Handles btn_back.Click
        Me.Hide()
        frm_mainmenu_a196452.Show()
    End Sub

    Private Sub btn_upd_Click(sender As Object, e As EventArgs) Handles btn_upd.Click
        Me.Hide()
        frm_updateproduct_a196452.Show()
    End Sub

    Private Sub btn_ins_Click(sender As Object, e As EventArgs) Handles btn_ins.Click
        Me.Hide()
        frm_insertproduct_a196452.Show()
    End Sub
End Class