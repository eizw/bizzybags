Public Class frm_insertorder_a196452
    Dim defaultpicture As String = Application.StartupPath & "\pictures\defaultbag.png"

    Dim current_order As String
    Dim current_item As String
    Dim current_cust As String
    Dim current_staff As String
    Private Sub frm_insertorder_a196452_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'init combobox
        cmb_cust.DataSource = run_sql_query("SELECT * FROM TBL_CUSTOMER_A196452")
        cmb_cust.DisplayMember = "FLD_ID"
        cmb_staff.DataSource = run_sql_query("SELECT * FROM TBL_STAFF_A196452")
        cmb_staff.DisplayMember = "FLD_ID"
        grd_prod.DataSource = run_sql_query("SELECT * FROM TBL_PRODUCT_A196452")

        'init columns
        grd_items.ColumnCount = 2
        grd_price.ColumnCount = 2
        grd_items.Columns(0).HeaderText = "FLD_PRODUCT_ID"
        grd_items.Columns(1).HeaderText = "FLD_QTY"
        grd_price.Columns(0).HeaderText = "FLD_PRICE"
        grd_price.Columns(1).HeaderText = "SUBTOTAL_PRICE"

        refresh_form()
    End Sub

    Private Sub get_current_product()
        Dim current_row As Integer = grd_prod.CurrentRow.Index
        current_item = grd_prod(0, current_row).Value

        txt_name.Text = grd_prod(1, current_row).Value
        txt_price.Text = "$" & grd_prod(2, current_row).Value & ".00"
        txt_brand.Text = grd_prod(3, current_row).Value
        txt_color.Text = "Color :" & grd_prod(4, current_row).Value
        txt_desc.Text = grd_prod(5, current_row).Value
        txt_qty.Text = grd_prod(6, current_row).Value & " left"
        txt_id.Text = "Item ID : " & current_item
        Try
            get_image(pic_product, "pictures/" & current_item & ".jpg")
        Catch ex As Exception
            get_image(pic_product, defaultpicture)
        End Try
    End Sub


    ' TRANSACTION FOR NEW ORDER
    Public Sub new_order_transaction()
        Dim mytransaction As OleDb.OleDbTransaction
        myconnection2.Open()
        mytransaction = myconnection2.BeginTransaction()
        Try
            Dim cust_id As String = current_cust
            Dim staff_id As String = current_staff
            Dim temp_date As Date = Date.ParseExact(txt_date.Text, "dd/MM/yyyy", Globalization.CultureInfo.InvariantCulture)
            Dim order_date As String = temp_date.ToString("MM/dd/yyyy")
            Dim ordersql As String = "INSERT INTO TBL_ORDER_A196452 VALUES ('" & current_order & "', '" &
                    order_date & "', '" &
                    staff_id & "', '" &
                    cust_id & "')"
            Dim orderwriter As New OleDb.OleDbCommand(ordersql, myconnection2, mytransaction)
            orderwriter.ExecuteNonQuery()

            For i As Integer = 0 To grd_items.RowCount - 1
                Dim product_id As String = grd_items(0, i).Value
                Dim product_qty As String = grd_items(1, i).Value
                Dim itemsql As String = "INSERT INTO TBL_ORDERITEM_A196452 VALUES ('" &
                    current_order & "', '" &
                    product_id & "', " &
                    product_qty & ")"
                Dim itemwriter As New OleDb.OleDbCommand(itemsql, myconnection2, mytransaction)
                itemwriter.ExecuteNonQuery()
            Next
            mytransaction.Commit()
            myconnection2.Close()
            Beep()
            MsgBox("New Order Created!")
            refresh_form()
            frm_orderdetails_a196452.refresh_grid()
        Catch ex As Exception
            Beep()
            MsgBox("Problem with creating Order:" & vbCrLf & vbCrLf & ex.Message)
            mytransaction.Rollback()
            myconnection2.Close()
        End Try
    End Sub

    Private Sub btn_back_Click(sender As Object, e As EventArgs) Handles btn_back.Click
        Me.Hide()
        frm_orderdetails_a196452.Show()
    End Sub

    Private Sub btn_ins_Click(sender As Object, e As EventArgs) Handles btn_ins.Click
        If current_item IsNot Nothing Then
            Dim check As Integer = -1
            For i As Integer = 0 To grd_items.RowCount - 1
                If grd_items(0, i).Value = current_item Then
                    check = i
                    Exit For
                End If
            Next

            If check > -1 Then
                grd_items(1, check).Value = grd_items(1, check).Value + 1
            Else
                grd_price.RowCount = grd_price.RowCount + 1
                grd_items.RowCount = grd_items.RowCount + 1
                Dim temp As Integer = grd_items.RowCount - 1
                grd_items(0, temp).Value = current_item
                grd_items(1, temp).Value = 1
                grd_price(0, temp).Value = "$" & Math.Round(grd_prod(2, grd_prod.CurrentRow.Index).Value, 2)
            End If
        End If
        refresh_price()
    End Sub

    Private Sub refresh_form()
        'init order
        Dim temp As DataTable = run_sql_query("SELECT MAX(FLD_ORDER_ID + 0) AS LASTID FROM TBL_ORDER_A196452")
        If IsDBNull(temp.Rows(0).Item(0)) Then
            current_order = 1
        Else
            current_order = temp.Rows(0).Item(0) + 1
        End If
        txt_order.Text = "Order ID: " & current_order
        txt_date.Text = Date.Now.ToString("dd/MM/yyyy")

        'init grids
        grd_items.Rows.Clear()
        grd_price.Rows.Clear()
    End Sub

    Private Sub grd_prod_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles grd_prod.CellClick, grd_price.CellClick
        get_current_product()
    End Sub

    Private Sub btn_ins_alt_Click(sender As Object, e As EventArgs) Handles btn_ins_alt.Click
        grd_items.RowCount = grd_items.RowCount + 1
        grd_price.RowCount = grd_price.RowCount + 1
    End Sub

    Private Sub cmb_cust_TextChanged(sender As Object, e As EventArgs) Handles cmb_cust.TextChanged
        current_cust = cmb_cust.Text
        Dim temp As DataTable = run_sql_query("SELECT * FROM TBL_CUSTOMER_A196452 WHERE FLD_ID = '" & cmb_cust.Text & "'")
        If temp.Rows.Count > 0 Then
            txt_cust.Text = temp.Rows(0).Item(0) & " | " & temp.Rows(0).Item(1)
        End If
    End Sub

    Private Sub cmb_staff_TextChanged(sender As Object, e As EventArgs) Handles cmb_staff.TextChanged
        current_staff = cmb_staff.Text
        Dim temp As DataTable = run_sql_query("SELECT * FROM TBL_STAFF_A196452 WHERE FLD_ID = '" & cmb_staff.Text & "'")
        If temp.Rows.Count > 0 Then
            txt_staff.Text = temp.Rows(0).Item(0) & " | " & temp.Rows(0).Item(1)
        End If
    End Sub

    Private Sub btn_new_Click(sender As Object, e As EventArgs) Handles btn_new.Click
        new_order_transaction()
    End Sub

    Private Sub grd_items_CellValueChanged(sender As Object, e As DataGridViewCellEventArgs) Handles grd_items.CellValueChanged
        refresh_price()
    End Sub

    Private Sub refresh_price()
        Dim sum As Integer = 0
        For i As Integer = 0 To grd_items.Rows.Count - 1
            If grd_items(0, i).Value IsNot Nothing Then
                If grd_price(0, i).Value Is Nothing Then
                    Dim temp As DataTable = run_sql_query("SELECT FLD_PRICE FROM TBL_PRODUCT_A196452 WHERE FLD_PRODUCT_ID='" & grd_items(0, i).Value & "'")
                    grd_price(0, i).Value = "$" & Math.Round(temp.Rows(0).Item(0), 2)
                End If
            End If
            If grd_items(1, i).Value IsNot Nothing Then
                Dim curr As Double = grd_items(1, i).Value * grd_price(0, i).Value
                grd_price(1, i).Value = "$" & Math.Round(curr, 2)
                sum += curr
            End If
        Next
        txt_price_total.Text = "$" & Math.Round(sum, 2)
    End Sub

    Private Sub btn_del_Click(sender As Object, e As EventArgs) Handles btn_del.Click
        If grd_items.Rows.Count > 0 Then
            grd_items.Rows.Remove(grd_items.Rows(grd_items.Rows.Count - 1))
            grd_price.Rows.Remove(grd_price.Rows(grd_price.Rows.Count - 1))
        End If
    End Sub
End Class