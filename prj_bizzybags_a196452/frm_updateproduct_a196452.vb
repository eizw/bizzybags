Public Class frm_updateproduct_a196452
    Dim defaultpicture As String = Application.StartupPath & "\pictures\defaultbag.png"
    Dim current_id As String
    Private Sub frm_updateproduct_a196452_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        refresh_grid()
        get_image(pic_product, defaultpicture)
    End Sub

    Private Sub refresh_grid()
        grd_product.DataSource = run_sql_query("SELECT * FROM TBL_PRODUCT_A196452")
    End Sub

    Private Sub get_current_id()
        Dim current_row As Integer = grd_product.CurrentRow.Index
        current_id = grd_product(0, current_row).Value
        txt_ins_name.Text = grd_product(1, current_row).Value
        txt_ins_price.Text = Math.Round(grd_product(2, current_row).Value, 2)
        txt_ins_brand.Text = grd_product(3, current_row).Value
        txt_ins_color.Text = grd_product(4, current_row).Value
        txt_ins_desc.Text = grd_product(5, current_row).Value
        txt_ins_qty.Text = grd_product(6, current_row).Value
        txt_ins_id.Text = current_id
        Try
            get_image(pic_product, "pictures/" & current_id & ".jpg")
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
        current_id = ""
        txt_ins_id.Text = ""
        txt_ins_name.Text = ""
        txt_ins_price.Text = ""
        txt_ins_brand.Text = ""
        txt_ins_color.Text = ""
        txt_ins_desc.Text = ""
        txt_ins_qty.Text = ""
        get_image(pic_product, defaultpicture)
    End Sub

    Private Sub btn_back_Click(sender As Object, e As EventArgs) Handles btn_back.Click
        Me.Hide()
        frm_productdetails_a196452.Show()
    End Sub

    Private Sub btn_update_Click(sender As Object, e As EventArgs) Handles btn_update.Click
        If current_id = "" Then
            MsgBox("Please select a Product first.")
        Else
            run_sql_command("UPDATE TBL_PRODUCT_A196452 SET " &
                "FLD_PRODUCT_NAME = '" & txt_ins_name.Text & "', " &
                "FLD_PRICE = " & txt_ins_price.Text & ", " &
                "FLD_BRAND = '" & txt_ins_brand.Text & "', " &
                "FLD_COLOR = '" & txt_ins_color.Text & "', " &
                "FLD_DESCRIPTION = '" & txt_ins_desc.Text & "', " &
                "FLD_QUANTITY = " & txt_ins_qty.Text & " " &
                "WHERE FLD_PRODUCT_ID = '" & current_id & "'")
            frm_productdetails_a196452.refresh_grid()

            Beep()
            MsgBox("You have successfully updated Product """ & current_id & """.")
            refresh_grid()
            clear_fields()

        End If
    End Sub

    Private Sub btn_delete_Click(sender As Object, e As EventArgs) Handles btn_delete.Click
        If current_id = "" Then
            MsgBox("Please select a Product first.")
        Else
            Dim delete_confirmation = MsgBox("Are you sure you would like to delete Product """ & current_id & """?", MsgBoxStyle.YesNo)
            If delete_confirmation = MsgBoxResult.Yes Then
                run_sql_command("DELETE FROM TBL_PRODUCT_A196452 WHERE FLD_PRODUCT_ID='" & current_id & "'")
                frm_productdetails_a196452.refresh_grid()

                Dim curr_img = "pictures/" & current_id & ".jpg"
                If System.IO.File.Exists(curr_img) = True Then
                    pic_product.BackgroundImage.Dispose()
                    System.IO.File.Delete(curr_img)
                End If

                Beep()
                MsgBox("The record of Product """ & current_id & """ has been successfully deleted.")
                clear_fields()
                refresh_grid()
            End If
        End If

    End Sub
End Class