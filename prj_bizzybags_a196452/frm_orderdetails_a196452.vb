Public Class frm_orderdetails_a196452
    Dim defaultpicture As String = Application.StartupPath & "\pictures\defaultbag.png"
    Dim current_code As Integer = 0
    Dim current_item As Integer = 0
    Private Sub frm_orderdetails_a196452_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        refresh_grid()

        get_image(pic_product, defaultpicture)
    End Sub

    Public Sub refresh_grid()
        grd_order.DataSource = run_sql_query("SELECT FLD_ORDER_ID, FLD_ORDER_DATE FROM TBL_ORDER_A196452")
    End Sub

    Private Sub get_current_code()
        Dim current_row As Integer = grd_order.CurrentRow.Index
        current_code = grd_order(0, current_row).Value
        txt_order.Text = "Order ID: " & current_code
        txt_date.Text = run_sql_query("SELECT FLD_ORDER_DATE FROM TBL_ORDER_A196452 WHERE FLD_ORDER_ID='" & current_code & "'").Rows(0).Item(0)

        grd_item.DataSource = run_sql_query("SELECT p.FLD_PRODUCT_ID, p.FLD_PRODUCT_NAME, o.FLD_QTY, p.FLD_PRICE, (o.FLD_QTY*p.FLD_PRICE) AS SUBTOTAL FROM TBL_PRODUCT_A196452 AS p, TBL_ORDERITEM_A196452 AS o " &
                                             "WHERE p.FLD_PRODUCT_ID = o.FLD_PRODUCT_ID " &
                                             "AND o.FLD_ORDER_ID = '" & current_code & "'")
        Dim sum As Double = 0
        For i As Integer = 0 To grd_item.Rows.Count - 1
            sum += grd_item(4, i).Value
        Next
        'grd_item(3, grd_item.Rows.Count - 1).Value = "TOTAL: "
        txt_total.Text = "$" & Math.Round(sum, 2) & ".00"
        Dim cust_and_staff As DataTable = run_sql_query("SELECT c.*, s.* FROM TBL_CUSTOMER_A196452 AS c, TBL_STAFF_A196452 AS s, TBL_ORDER_A196452 AS o " &
                                                        "WHERE c.FLD_ID = o.FLD_CUSTOMER_ID AND s.FLD_ID = o.FLD_STAFF_ID " &
                                                        "AND o.FLD_ORDER_ID = '" & current_code & "'")
        txt_cust.Text = cust_and_staff.Rows(0).Item(1) + " | ID: " & cust_and_staff.Rows(0).Item(0)
        txt_staff.Text = cust_and_staff.Rows(0).Item(3) + " | ID: " & cust_and_staff.Rows(0).Item(2)
    End Sub

    Private Sub get_current_item()
        Dim current_row As Integer = grd_item.CurrentRow.Index
        current_item = grd_item(0, current_row).Value

        txt_name.Text = grd_item(1, current_row).Value
        txt_price.Text = "$" & grd_item(3, current_row).Value & ".00"
        txt_qty.Text = "qty: " & grd_item(2, current_row).Value
        txt_id.Text = "Item ID : " & current_item
        Try
            get_image(pic_product, "pictures/" & current_item & ".jpg")
        Catch ex As Exception
            get_image(pic_product, defaultpicture)
        End Try
    End Sub

    Private Sub grd_item_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles grd_item.CellClick
        get_current_item()
    End Sub

    Private Sub grd_order_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles grd_order.CellClick
        get_current_code()
    End Sub

    Private Sub btn_back_Click(sender As Object, e As EventArgs) Handles btn_back.Click
        Me.Hide()
        frm_mainmenu_a196452.Show()
    End Sub

    Private Sub btn_ins_Click(sender As Object, e As EventArgs) Handles btn_ins.Click
        Me.Hide()
        frm_insertorder_a196452.Show()
    End Sub
End Class