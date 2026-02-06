Public Class frm_staffdetails_a196452
    Dim current_id As String
    Private Sub frm_staffdetails_a196452_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'lst_id.DataSource = run_sql_query("SELECT FLD_ID FROM TBL_STAFF_A196452")
        'lst_id.DisplayMember = "FLD_ID"

        grd_staff.DataSource = run_sql_query("SELECT * FROM TBL_STAFF_A196452")
    End Sub

    Private Sub get_current_staff()
        Dim current_row As Integer = grd_staff.CurrentRow.Index
        current_id = grd_staff(0, current_row).Value
        txt_id.Text = current_id
        txt_name.Text = grd_staff(1, current_row).Value
    End Sub

    Private Sub btn_back_Click(sender As Object, e As EventArgs) Handles btn_back.Click
        Me.Hide()
        frm_mainmenu_a196452.Show()
    End Sub

    Private Sub grd_staff_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles grd_staff.CellClick
        get_current_staff()
    End Sub

    Private Sub btn_ins_Click(sender As Object, e As EventArgs) Handles btn_ins.Click
        Me.Hide()
        frm_insertstaff_a196452.Show()
    End Sub

    Private Sub btn_upd_Click(sender As Object, e As EventArgs) Handles btn_upd.Click
        Me.Hide()
        frm_updatestaff_a196452.Show()
    End Sub
End Class