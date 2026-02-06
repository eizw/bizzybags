Public Class frm_insertcustomer_a196452
    Dim current_id As String
    Private Sub frm_insertcustomer_a196452_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        refresh_grid()
        txt_ins_id.Text = generate_id()
        current_id = generate_id()
    End Sub

    Private Sub refresh_grid()
        grd_cust.DataSource = run_sql_query("SELECT * FROM TBL_CUSTOMER_A196452")
    End Sub
    Private Sub get_current_cust()
        Dim current_row As Integer = grd_cust.CurrentRow.Index
        txt_id.Text = grd_cust(0, current_row).Value
        txt_name.Text = grd_cust(1, current_row).Value
    End Sub

    Private Sub btn_back_Click(sender As Object, e As EventArgs) Handles btn_back.Click
        Me.Hide()
        frm_customerdetails_a196452.Show()
    End Sub

    Private Sub grd_cust_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles grd_cust.CellClick
        get_current_cust()
    End Sub

    Private Function generate_id() As String
        Dim last_id As String = run_sql_query("SELECT MAX(FLD_ID + 0) AS LASTID FROM TBL_CUSTOMER_A196452").Rows(0).Item("LASTID")
        Dim new_id As String = last_id + 1
        Return new_id
    End Function

    Private Sub btn_insert_Click(sender As Object, e As EventArgs) Handles btn_insert.Click
        run_sql_command("INSERT INTO TBL_CUSTOMER_A196452 VALUES ('" & current_id & "', '" & txt_ins_name.Text & "')")

        refresh_grid()
        txt_ins_id.Text = generate_id()
        txt_ins_name.Text = ""
    End Sub
End Class