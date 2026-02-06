Public Class frm_insertproduct_a196452
    Dim defaultpicture As String = Application.StartupPath & "\pictures\defaultbag.png"
    Dim current_id As String
    Private Sub frm_insertproduct_a196452_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        refresh_grid()
        get_image(pic_product, defaultpicture)
        get_image(pic_ins, defaultpicture)
        current_id = generate_id()
        txt_ins_id.Text = current_id
    End Sub

    Private Sub refresh_grid()
        grd_product.DataSource = run_sql_query("SELECT * FROM TBL_PRODUCT_A196452")
    End Sub

    Private Sub get_current_id()
        Dim current_row As Integer = grd_product.CurrentRow.Index
        txt_name.Text = grd_product(1, current_row).Value
        txt_price.Text = "$" & Math.Round(grd_product(2, current_row).Value, 2)
        txt_brand.Text = grd_product(3, current_row).Value
        txt_color.Text = "Color :" & grd_product(4, current_row).Value
        txt_desc.Text = grd_product(5, current_row).Value
        txt_qty.Text = grd_product(6, current_row).Value & " left"
        txt_id.Text = "Item ID : " & grd_product(0, current_row).Value
        Try
            get_image(pic_product, "pictures/" & grd_product(0, current_row).Value & ".jpg")
        Catch ex As Exception
            get_image(pic_product, defaultpicture)
        End Try
    End Sub

    Private Sub grd_product_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles grd_product.CellClick
        get_current_id()
    End Sub

    Private Function generate_id() As String
        Dim last_id As String = run_sql_query("SELECT MAX(FLD_PRODUCT_ID + 0) AS LASTID FROM TBL_PRODUCT_A196452").Rows(0).Item("LASTID")
        Dim new_id As String = last_id + 1
        Return new_id
    End Function

    Private Sub clear_fields()
        current_id = generate_id()
        txt_ins_id.Text = current_id
        txt_ins_name.Text = ""
        txt_ins_price.Text = ""
        txt_ins_brand.Text = ""
        txt_ins_color.Text = ""
        txt_ins_desc.Text = ""
        txt_ins_qty.Text = ""
        get_image(pic_ins, defaultpicture)
    End Sub

    Private Sub btn_insert_Click(sender As Object, e As EventArgs) Handles btn_insert.Click
        run_sql_command("INSERT INTO TBL_PRODUCT_A196452 VALUES ('" & current_id & "', '" &
            txt_ins_name.Text & "', " &
            txt_ins_price.Text & ", '" &
            txt_ins_brand.Text & "', '" &
            txt_ins_color.Text & "', '" &
            txt_ins_desc.Text & "', " &
            txt_ins_qty.Text & ")")
        frm_productdetails_a196452.refresh_grid()

        If txt_ins_pic.Text <> "" Then
            My.Computer.FileSystem.CopyFile(txt_ins_pic.Text, "pictures\" & current_id & ".jpg")
        End If
        Beep()
        MsgBox("You have successfully inserted the product """ & current_id & """.")
        refresh_grid()
        clear_fields()
    End Sub

    Private Sub btn_back_Click(sender As Object, e As EventArgs) Handles btn_back.Click
        Me.Hide()
        frm_productdetails_a196452.Show()
    End Sub

    Private Sub btn_pic_Click(sender As Object, e As EventArgs) Handles btn_pic.Click
        Dim mydesktop As String = My.Computer.FileSystem.SpecialDirectories.Desktop
        OpenFileDialog1.InitialDirectory = mydesktop
        OpenFileDialog1.FileName = ""
        OpenFileDialog1.Filter = "JPG files (*.jpg)|*.jpg"
        OpenFileDialog1.ShowDialog()
        get_image(pic_ins, OpenFileDialog1.FileName)
        txt_ins_pic.Text = OpenFileDialog1.FileName
    End Sub
End Class