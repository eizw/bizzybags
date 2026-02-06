Public Class frm_updatecustomer_a196452
    Dim current_id As String
    Private Sub frm_updatecustomer_a196452_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        refresh_grid()
    End Sub

    Private Sub refresh_grid()
        grd_cust.DataSource = run_sql_query("SELECT * FROM TBL_CUSTOMER_A196452")
    End Sub
    Private Sub get_current_cust()
        Dim current_row As Integer = grd_cust.CurrentRow.Index
        current_id = grd_cust(0, current_row).Value
        txt_id.Text = current_id
        txt_name.Text = grd_cust(1, current_row).Value
    End Sub

    Private Sub btn_back_Click(sender As Object, e As EventArgs) Handles btn_back.Click
        Me.Hide()
        frm_customerdetails_a196452.Show()
    End Sub

    Private Sub grd_cust_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles grd_cust.CellClick
        get_current_cust()
    End Sub

    Private Sub clear_fields()
        current_id = ""
        txt_upd_name.Text = ""
        txt_id.Text = ""
        txt_name.Text = ""
    End Sub

    Private Sub btn_update_Click(sender As Object, e As EventArgs) Handles btn_update.Click
        If current_id = "" Then
            MsgBox("Please select a Customer first.")
        Else
            run_sql_command("UPDATE TBL_CUSTOMER_A196452 SET FLD_NAME='" & txt_upd_name.Text & "' WHERE FLD_ID='" & current_id & "'")

            Beep()
            MsgBox("You have successfully updated Customer """ & current_id & """.")
            clear_fields()
            refresh_grid()
        End If
    End Sub

    Private Sub btn_delete_Click(sender As Object, e As EventArgs) Handles btn_delete.Click
        If current_id = "" Then
            MsgBox("Please select a Customer first.")
        Else
            Dim delete_confirmation = MsgBox("Are you sure you would like to delete Customer """ & current_id & """?", MsgBoxStyle.YesNo)
            If delete_confirmation = MsgBoxResult.Yes Then
                Beep()
                run_sql_command("DELETE FROM TBL_CUSTOMER_A196452 WHERE FLD_ID='" & current_id & "'")
                MsgBox("The record of Customer """ & current_id & """ has been successfully deleted.")
                clear_fields()
                refresh_grid()
            End If
        End If
    End Sub
End Class