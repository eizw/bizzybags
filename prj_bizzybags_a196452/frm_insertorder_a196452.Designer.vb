<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_insertorder_a196452
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.lbl_title = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.lbl_name = New System.Windows.Forms.Label()
        Me.cmb_cust = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.cmb_staff = New System.Windows.Forms.ComboBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txt_desc = New System.Windows.Forms.RichTextBox()
        Me.txt_id = New System.Windows.Forms.Label()
        Me.txt_color = New System.Windows.Forms.Label()
        Me.txt_qty = New System.Windows.Forms.TextBox()
        Me.txt_price = New System.Windows.Forms.TextBox()
        Me.txt_name = New System.Windows.Forms.RichTextBox()
        Me.pic_product = New System.Windows.Forms.PictureBox()
        Me.grd_prod = New System.Windows.Forms.DataGridView()
        Me.grd_items = New System.Windows.Forms.DataGridView()
        Me.txt_brand = New System.Windows.Forms.Label()
        Me.btn_ins = New System.Windows.Forms.Button()
        Me.btn_back = New System.Windows.Forms.Button()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.btn_ins_alt = New System.Windows.Forms.Button()
        Me.txt_cust = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txt_staff = New System.Windows.Forms.TextBox()
        Me.btn_new = New System.Windows.Forms.Button()
        Me.txt_order = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txt_date = New System.Windows.Forms.TextBox()
        Me.grd_price = New System.Windows.Forms.DataGridView()
        Me.txt_price_total = New System.Windows.Forms.TextBox()
        Me.btn_del = New System.Windows.Forms.Button()
        CType(Me.pic_product, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grd_prod, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grd_items, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grd_price, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lbl_title
        '
        Me.lbl_title.AutoSize = True
        Me.lbl_title.BackColor = System.Drawing.Color.White
        Me.lbl_title.Font = New System.Drawing.Font("Lucida Bright", 27.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_title.Location = New System.Drawing.Point(12, 9)
        Me.lbl_title.Name = "lbl_title"
        Me.lbl_title.Size = New System.Drawing.Size(222, 42)
        Me.lbl_title.TabIndex = 5
        Me.lbl_title.Text = "New Order"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Label1.Font = New System.Drawing.Font("Lucida Bright", 26.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(31, 11)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(210, 40)
        Me.Label1.TabIndex = 6
        Me.Label1.Text = "New Order"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Label2.Font = New System.Drawing.Font("Lucida Bright", 21.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(77, 16)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(172, 33)
        Me.Label2.TabIndex = 7
        Me.Label2.Text = "New Order"
        '
        'lbl_name
        '
        Me.lbl_name.AutoSize = True
        Me.lbl_name.BackColor = System.Drawing.Color.White
        Me.lbl_name.Font = New System.Drawing.Font("Lucida Bright", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_name.Location = New System.Drawing.Point(12, 76)
        Me.lbl_name.Name = "lbl_name"
        Me.lbl_name.Size = New System.Drawing.Size(204, 28)
        Me.lbl_name.TabIndex = 8
        Me.lbl_name.Text = "Select Customer:"
        '
        'cmb_cust
        '
        Me.cmb_cust.Font = New System.Drawing.Font("Lucida Bright", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmb_cust.FormattingEnabled = True
        Me.cmb_cust.Location = New System.Drawing.Point(12, 107)
        Me.cmb_cust.Name = "cmb_cust"
        Me.cmb_cust.Size = New System.Drawing.Size(318, 32)
        Me.cmb_cust.TabIndex = 9
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.White
        Me.Label3.Font = New System.Drawing.Font("Lucida Bright", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(12, 162)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(145, 28)
        Me.Label3.TabIndex = 8
        Me.Label3.Text = "Select Staff:"
        '
        'cmb_staff
        '
        Me.cmb_staff.Font = New System.Drawing.Font("Lucida Bright", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmb_staff.FormattingEnabled = True
        Me.cmb_staff.Location = New System.Drawing.Point(12, 193)
        Me.cmb_staff.Name = "cmb_staff"
        Me.cmb_staff.Size = New System.Drawing.Size(318, 32)
        Me.cmb_staff.TabIndex = 9
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.White
        Me.Label4.Font = New System.Drawing.Font("Lucida Bright", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(12, 307)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(195, 28)
        Me.Label4.TabIndex = 8
        Me.Label4.Text = "Select Products:"
        '
        'txt_desc
        '
        Me.txt_desc.Location = New System.Drawing.Point(662, 546)
        Me.txt_desc.Name = "txt_desc"
        Me.txt_desc.ReadOnly = True
        Me.txt_desc.Size = New System.Drawing.Size(258, 94)
        Me.txt_desc.TabIndex = 23
        Me.txt_desc.Text = ""
        '
        'txt_id
        '
        Me.txt_id.AutoSize = True
        Me.txt_id.BackColor = System.Drawing.Color.White
        Me.txt_id.Font = New System.Drawing.Font("Lucida Bright", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_id.Location = New System.Drawing.Point(663, 519)
        Me.txt_id.MaximumSize = New System.Drawing.Size(258, 0)
        Me.txt_id.Name = "txt_id"
        Me.txt_id.Size = New System.Drawing.Size(54, 15)
        Me.txt_id.TabIndex = 22
        Me.txt_id.Text = "Item ID:"
        '
        'txt_color
        '
        Me.txt_color.AutoSize = True
        Me.txt_color.BackColor = System.Drawing.Color.White
        Me.txt_color.Font = New System.Drawing.Font("Lucida Bright", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_color.Location = New System.Drawing.Point(662, 496)
        Me.txt_color.MaximumSize = New System.Drawing.Size(258, 0)
        Me.txt_color.Name = "txt_color"
        Me.txt_color.Size = New System.Drawing.Size(69, 20)
        Me.txt_color.TabIndex = 21
        Me.txt_color.Text = "Color : -"
        '
        'txt_qty
        '
        Me.txt_qty.BackColor = System.Drawing.Color.White
        Me.txt_qty.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txt_qty.Font = New System.Drawing.Font("Lucida Bright", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_qty.Location = New System.Drawing.Point(826, 507)
        Me.txt_qty.Multiline = True
        Me.txt_qty.Name = "txt_qty"
        Me.txt_qty.ReadOnly = True
        Me.txt_qty.Size = New System.Drawing.Size(94, 24)
        Me.txt_qty.TabIndex = 17
        Me.txt_qty.Text = "qty"
        Me.txt_qty.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txt_price
        '
        Me.txt_price.BackColor = System.Drawing.Color.White
        Me.txt_price.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txt_price.Font = New System.Drawing.Font("Lucida Bright", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_price.Location = New System.Drawing.Point(826, 472)
        Me.txt_price.Name = "txt_price"
        Me.txt_price.ReadOnly = True
        Me.txt_price.Size = New System.Drawing.Size(94, 29)
        Me.txt_price.TabIndex = 18
        Me.txt_price.Text = "$-"
        Me.txt_price.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txt_name
        '
        Me.txt_name.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txt_name.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txt_name.Font = New System.Drawing.Font("Lucida Bright", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_name.ForeColor = System.Drawing.SystemColors.WindowText
        Me.txt_name.Location = New System.Drawing.Point(796, 338)
        Me.txt_name.Name = "txt_name"
        Me.txt_name.ReadOnly = True
        Me.txt_name.Size = New System.Drawing.Size(124, 128)
        Me.txt_name.TabIndex = 20
        Me.txt_name.Text = ""
        '
        'pic_product
        '
        Me.pic_product.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.pic_product.Location = New System.Drawing.Point(662, 338)
        Me.pic_product.Name = "pic_product"
        Me.pic_product.Size = New System.Drawing.Size(128, 128)
        Me.pic_product.TabIndex = 19
        Me.pic_product.TabStop = False
        '
        'grd_prod
        '
        Me.grd_prod.AllowUserToAddRows = False
        Me.grd_prod.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.grd_prod.Location = New System.Drawing.Point(433, 338)
        Me.grd_prod.Name = "grd_prod"
        Me.grd_prod.ReadOnly = True
        Me.grd_prod.RowHeadersVisible = False
        Me.grd_prod.Size = New System.Drawing.Size(223, 254)
        Me.grd_prod.TabIndex = 24
        '
        'grd_items
        '
        Me.grd_items.AllowUserToAddRows = False
        Me.grd_items.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.grd_items.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.grd_items.Location = New System.Drawing.Point(12, 339)
        Me.grd_items.Name = "grd_items"
        Me.grd_items.RowHeadersVisible = False
        Me.grd_items.Size = New System.Drawing.Size(204, 253)
        Me.grd_items.TabIndex = 25
        '
        'txt_brand
        '
        Me.txt_brand.AutoSize = True
        Me.txt_brand.BackColor = System.Drawing.Color.White
        Me.txt_brand.Font = New System.Drawing.Font("Lucida Bright", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_brand.Location = New System.Drawing.Point(662, 469)
        Me.txt_brand.MaximumSize = New System.Drawing.Size(258, 0)
        Me.txt_brand.Name = "txt_brand"
        Me.txt_brand.Size = New System.Drawing.Size(16, 22)
        Me.txt_brand.TabIndex = 26
        Me.txt_brand.Text = "-"
        '
        'btn_ins
        '
        Me.btn_ins.BackColor = System.Drawing.Color.DodgerBlue
        Me.btn_ins.Font = New System.Drawing.Font("Lucida Bright", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_ins.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.btn_ins.Location = New System.Drawing.Point(532, 598)
        Me.btn_ins.Name = "btn_ins"
        Me.btn_ins.Size = New System.Drawing.Size(124, 42)
        Me.btn_ins.TabIndex = 27
        Me.btn_ins.Text = "◀ ADD ITEM"
        Me.btn_ins.UseVisualStyleBackColor = False
        '
        'btn_back
        '
        Me.btn_back.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btn_back.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.btn_back.Font = New System.Drawing.Font("Lucida Bright", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_back.Location = New System.Drawing.Point(826, 12)
        Me.btn_back.Name = "btn_back"
        Me.btn_back.Size = New System.Drawing.Size(94, 42)
        Me.btn_back.TabIndex = 28
        Me.btn_back.Text = "BACK"
        Me.btn_back.UseVisualStyleBackColor = False
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.Color.White
        Me.Label5.Font = New System.Drawing.Font("Lucida Bright", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(608, 76)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(131, 28)
        Me.Label5.TabIndex = 8
        Me.Label5.Text = "Customer:"
        '
        'btn_ins_alt
        '
        Me.btn_ins_alt.BackColor = System.Drawing.Color.RoyalBlue
        Me.btn_ins_alt.Font = New System.Drawing.Font("Lucida Bright", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_ins_alt.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.btn_ins_alt.Location = New System.Drawing.Point(12, 598)
        Me.btn_ins_alt.Name = "btn_ins_alt"
        Me.btn_ins_alt.Size = New System.Drawing.Size(124, 42)
        Me.btn_ins_alt.TabIndex = 27
        Me.btn_ins_alt.Text = "▲ ADD ROW"
        Me.btn_ins_alt.UseVisualStyleBackColor = False
        '
        'txt_cust
        '
        Me.txt_cust.Font = New System.Drawing.Font("Lucida Bright", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_cust.Location = New System.Drawing.Point(609, 107)
        Me.txt_cust.Name = "txt_cust"
        Me.txt_cust.ReadOnly = True
        Me.txt_cust.Size = New System.Drawing.Size(311, 32)
        Me.txt_cust.TabIndex = 29
        Me.txt_cust.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.BackColor = System.Drawing.Color.White
        Me.Label6.Font = New System.Drawing.Font("Lucida Bright", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(608, 162)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(72, 28)
        Me.Label6.TabIndex = 8
        Me.Label6.Text = "Staff:"
        '
        'txt_staff
        '
        Me.txt_staff.Font = New System.Drawing.Font("Lucida Bright", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_staff.Location = New System.Drawing.Point(609, 193)
        Me.txt_staff.Name = "txt_staff"
        Me.txt_staff.ReadOnly = True
        Me.txt_staff.Size = New System.Drawing.Size(311, 32)
        Me.txt_staff.TabIndex = 29
        Me.txt_staff.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'btn_new
        '
        Me.btn_new.BackColor = System.Drawing.Color.LimeGreen
        Me.btn_new.Font = New System.Drawing.Font("Lucida Bright", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_new.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.btn_new.Location = New System.Drawing.Point(760, 646)
        Me.btn_new.Name = "btn_new"
        Me.btn_new.Size = New System.Drawing.Size(160, 42)
        Me.btn_new.TabIndex = 30
        Me.btn_new.Text = "➕ MAKE ORDER"
        Me.btn_new.UseVisualStyleBackColor = False
        '
        'txt_order
        '
        Me.txt_order.AutoSize = True
        Me.txt_order.BackColor = System.Drawing.Color.White
        Me.txt_order.Font = New System.Drawing.Font("Lucida Bright", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_order.Location = New System.Drawing.Point(12, 256)
        Me.txt_order.Name = "txt_order"
        Me.txt_order.Size = New System.Drawing.Size(133, 28)
        Me.txt_order.TabIndex = 8
        Me.txt_order.Text = "Order ID: -"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.BackColor = System.Drawing.Color.White
        Me.Label7.Font = New System.Drawing.Font("Lucida Bright", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(606, 256)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(144, 28)
        Me.Label7.TabIndex = 8
        Me.Label7.Text = "Order Date:"
        '
        'txt_date
        '
        Me.txt_date.Font = New System.Drawing.Font("Lucida Bright", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_date.Location = New System.Drawing.Point(756, 256)
        Me.txt_date.Name = "txt_date"
        Me.txt_date.Size = New System.Drawing.Size(164, 30)
        Me.txt_date.TabIndex = 29
        Me.txt_date.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'grd_price
        '
        Me.grd_price.AllowUserToAddRows = False
        Me.grd_price.AllowUserToDeleteRows = False
        Me.grd_price.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.grd_price.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.grd_price.Location = New System.Drawing.Point(222, 338)
        Me.grd_price.Name = "grd_price"
        Me.grd_price.ReadOnly = True
        Me.grd_price.RowHeadersVisible = False
        Me.grd_price.Size = New System.Drawing.Size(205, 254)
        Me.grd_price.TabIndex = 24
        '
        'txt_price_total
        '
        Me.txt_price_total.BackColor = System.Drawing.Color.White
        Me.txt_price_total.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txt_price_total.Font = New System.Drawing.Font("Lucida Bright", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_price_total.Location = New System.Drawing.Point(303, 598)
        Me.txt_price_total.Name = "txt_price_total"
        Me.txt_price_total.ReadOnly = True
        Me.txt_price_total.Size = New System.Drawing.Size(124, 29)
        Me.txt_price_total.TabIndex = 18
        Me.txt_price_total.Text = "$-"
        Me.txt_price_total.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'btn_del
        '
        Me.btn_del.BackColor = System.Drawing.Color.Red
        Me.btn_del.Font = New System.Drawing.Font("Lucida Bright", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_del.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.btn_del.Location = New System.Drawing.Point(142, 598)
        Me.btn_del.Name = "btn_del"
        Me.btn_del.Size = New System.Drawing.Size(74, 42)
        Me.btn_del.TabIndex = 27
        Me.btn_del.Text = "🗑️"
        Me.btn_del.UseVisualStyleBackColor = False
        '
        'frm_insertorder_a196452
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(932, 700)
        Me.Controls.Add(Me.btn_new)
        Me.Controls.Add(Me.txt_date)
        Me.Controls.Add(Me.txt_staff)
        Me.Controls.Add(Me.txt_cust)
        Me.Controls.Add(Me.btn_back)
        Me.Controls.Add(Me.btn_del)
        Me.Controls.Add(Me.btn_ins_alt)
        Me.Controls.Add(Me.btn_ins)
        Me.Controls.Add(Me.txt_brand)
        Me.Controls.Add(Me.grd_items)
        Me.Controls.Add(Me.grd_price)
        Me.Controls.Add(Me.grd_prod)
        Me.Controls.Add(Me.txt_desc)
        Me.Controls.Add(Me.txt_id)
        Me.Controls.Add(Me.txt_color)
        Me.Controls.Add(Me.txt_qty)
        Me.Controls.Add(Me.txt_price_total)
        Me.Controls.Add(Me.txt_price)
        Me.Controls.Add(Me.txt_name)
        Me.Controls.Add(Me.pic_product)
        Me.Controls.Add(Me.cmb_staff)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.cmb_cust)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.txt_order)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.lbl_name)
        Me.Controls.Add(Me.lbl_title)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Label2)
        Me.Name = "frm_insertorder_a196452"
        Me.Text = "frm_insertorder_a196452"
        CType(Me.pic_product, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grd_prod, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grd_items, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grd_price, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lbl_title As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents lbl_name As Label
    Friend WithEvents cmb_cust As ComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents cmb_staff As ComboBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txt_desc As RichTextBox
    Friend WithEvents txt_id As Label
    Friend WithEvents txt_color As Label
    Friend WithEvents txt_qty As TextBox
    Friend WithEvents txt_price As TextBox
    Friend WithEvents txt_name As RichTextBox
    Friend WithEvents pic_product As PictureBox
    Friend WithEvents grd_prod As DataGridView
    Friend WithEvents grd_items As DataGridView
    Friend WithEvents txt_brand As Label
    Friend WithEvents btn_ins As Button
    Friend WithEvents btn_back As Button
    Friend WithEvents Label5 As Label
    Friend WithEvents btn_ins_alt As Button
    Friend WithEvents txt_cust As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents txt_staff As TextBox
    Friend WithEvents btn_new As Button
    Friend WithEvents txt_order As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents txt_date As TextBox
    Friend WithEvents grd_price As DataGridView
    Friend WithEvents txt_price_total As TextBox
    Friend WithEvents btn_del As Button
End Class
