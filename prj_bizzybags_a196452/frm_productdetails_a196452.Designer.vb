<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frm_productdetails_a196452
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.pic_product = New System.Windows.Forms.PictureBox()
        Me.lbl_title = New System.Windows.Forms.Label()
        Me.grd_product = New System.Windows.Forms.DataGridView()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txt_brand = New System.Windows.Forms.Label()
        Me.txt_color = New System.Windows.Forms.Label()
        Me.txt_name = New System.Windows.Forms.RichTextBox()
        Me.txt_desc = New System.Windows.Forms.RichTextBox()
        Me.txt_id = New System.Windows.Forms.Label()
        Me.txt_price = New System.Windows.Forms.TextBox()
        Me.txt_qty = New System.Windows.Forms.TextBox()
        Me.btn_back = New System.Windows.Forms.Button()
        Me.btn_ins = New System.Windows.Forms.Button()
        Me.btn_upd = New System.Windows.Forms.Button()
        CType(Me.pic_product, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.grd_product, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pic_product
        '
        Me.pic_product.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.pic_product.Location = New System.Drawing.Point(438, 54)
        Me.pic_product.Name = "pic_product"
        Me.pic_product.Size = New System.Drawing.Size(341, 270)
        Me.pic_product.TabIndex = 0
        Me.pic_product.TabStop = False
        '
        'lbl_title
        '
        Me.lbl_title.AutoSize = True
        Me.lbl_title.BackColor = System.Drawing.Color.White
        Me.lbl_title.Font = New System.Drawing.Font("Lucida Bright", 27.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_title.Location = New System.Drawing.Point(12, 8)
        Me.lbl_title.Name = "lbl_title"
        Me.lbl_title.Size = New System.Drawing.Size(313, 42)
        Me.lbl_title.TabIndex = 1
        Me.lbl_title.Text = "Product Catalog"
        '
        'grd_product
        '
        Me.grd_product.AllowUserToAddRows = False
        Me.grd_product.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.grd_product.GridColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.grd_product.Location = New System.Drawing.Point(12, 54)
        Me.grd_product.Name = "grd_product"
        Me.grd_product.Size = New System.Drawing.Size(411, 590)
        Me.grd_product.TabIndex = 2
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Label1.Font = New System.Drawing.Font("Lucida Bright", 26.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(37, 10)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(297, 40)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Product Catalog"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Label2.Font = New System.Drawing.Font("Lucida Bright", 21.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(99, 15)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(244, 33)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Product Catalog"
        '
        'txt_brand
        '
        Me.txt_brand.AutoSize = True
        Me.txt_brand.BackColor = System.Drawing.Color.White
        Me.txt_brand.Font = New System.Drawing.Font("Lucida Bright", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_brand.Location = New System.Drawing.Point(437, 449)
        Me.txt_brand.MaximumSize = New System.Drawing.Size(258, 0)
        Me.txt_brand.Name = "txt_brand"
        Me.txt_brand.Size = New System.Drawing.Size(16, 22)
        Me.txt_brand.TabIndex = 1
        Me.txt_brand.Text = "-"
        '
        'txt_color
        '
        Me.txt_color.AutoSize = True
        Me.txt_color.BackColor = System.Drawing.Color.White
        Me.txt_color.Font = New System.Drawing.Font("Lucida Bright", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_color.Location = New System.Drawing.Point(437, 477)
        Me.txt_color.MaximumSize = New System.Drawing.Size(258, 0)
        Me.txt_color.Name = "txt_color"
        Me.txt_color.Size = New System.Drawing.Size(69, 20)
        Me.txt_color.TabIndex = 1
        Me.txt_color.Text = "Color : -"
        '
        'txt_name
        '
        Me.txt_name.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txt_name.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txt_name.Font = New System.Drawing.Font("Lucida Bright", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_name.ForeColor = System.Drawing.SystemColors.WindowText
        Me.txt_name.Location = New System.Drawing.Point(438, 330)
        Me.txt_name.Name = "txt_name"
        Me.txt_name.ReadOnly = True
        Me.txt_name.Size = New System.Drawing.Size(341, 116)
        Me.txt_name.TabIndex = 4
        Me.txt_name.Text = ""
        '
        'txt_desc
        '
        Me.txt_desc.Location = New System.Drawing.Point(438, 524)
        Me.txt_desc.Name = "txt_desc"
        Me.txt_desc.ReadOnly = True
        Me.txt_desc.Size = New System.Drawing.Size(341, 120)
        Me.txt_desc.TabIndex = 5
        Me.txt_desc.Text = ""
        '
        'txt_id
        '
        Me.txt_id.AutoSize = True
        Me.txt_id.BackColor = System.Drawing.Color.White
        Me.txt_id.Font = New System.Drawing.Font("Lucida Bright", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_id.Location = New System.Drawing.Point(438, 506)
        Me.txt_id.MaximumSize = New System.Drawing.Size(258, 0)
        Me.txt_id.Name = "txt_id"
        Me.txt_id.Size = New System.Drawing.Size(54, 15)
        Me.txt_id.TabIndex = 6
        Me.txt_id.Text = "Item ID:"
        '
        'txt_price
        '
        Me.txt_price.BackColor = System.Drawing.Color.White
        Me.txt_price.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txt_price.Font = New System.Drawing.Font("Lucida Bright", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_price.Location = New System.Drawing.Point(685, 452)
        Me.txt_price.Name = "txt_price"
        Me.txt_price.ReadOnly = True
        Me.txt_price.Size = New System.Drawing.Size(94, 29)
        Me.txt_price.TabIndex = 0
        Me.txt_price.Text = "$-"
        Me.txt_price.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txt_qty
        '
        Me.txt_qty.BackColor = System.Drawing.Color.White
        Me.txt_qty.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txt_qty.Font = New System.Drawing.Font("Lucida Bright", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_qty.Location = New System.Drawing.Point(685, 490)
        Me.txt_qty.Multiline = True
        Me.txt_qty.Name = "txt_qty"
        Me.txt_qty.ReadOnly = True
        Me.txt_qty.Size = New System.Drawing.Size(94, 24)
        Me.txt_qty.TabIndex = 0
        Me.txt_qty.Text = "qty"
        Me.txt_qty.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'btn_back
        '
        Me.btn_back.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btn_back.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.btn_back.Font = New System.Drawing.Font("Lucida Bright", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_back.Location = New System.Drawing.Point(685, 6)
        Me.btn_back.Name = "btn_back"
        Me.btn_back.Size = New System.Drawing.Size(94, 42)
        Me.btn_back.TabIndex = 18
        Me.btn_back.Text = "BACK"
        Me.btn_back.UseVisualStyleBackColor = False
        '
        'btn_ins
        '
        Me.btn_ins.BackColor = System.Drawing.Color.LimeGreen
        Me.btn_ins.Font = New System.Drawing.Font("Lucida Bright", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_ins.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.btn_ins.Location = New System.Drawing.Point(349, 8)
        Me.btn_ins.Name = "btn_ins"
        Me.btn_ins.Size = New System.Drawing.Size(88, 42)
        Me.btn_ins.TabIndex = 25
        Me.btn_ins.Text = "➕ INSERT"
        Me.btn_ins.UseVisualStyleBackColor = False
        '
        'btn_upd
        '
        Me.btn_upd.BackColor = System.Drawing.Color.DodgerBlue
        Me.btn_upd.Font = New System.Drawing.Font("Lucida Bright", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_upd.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.btn_upd.Location = New System.Drawing.Point(443, 8)
        Me.btn_upd.Name = "btn_upd"
        Me.btn_upd.Size = New System.Drawing.Size(88, 42)
        Me.btn_upd.TabIndex = 25
        Me.btn_upd.Text = "▲ UPDATE"
        Me.btn_upd.UseVisualStyleBackColor = False
        '
        'frm_productdetails_a196452
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(791, 656)
        Me.Controls.Add(Me.btn_upd)
        Me.Controls.Add(Me.btn_ins)
        Me.Controls.Add(Me.btn_back)
        Me.Controls.Add(Me.txt_qty)
        Me.Controls.Add(Me.txt_price)
        Me.Controls.Add(Me.txt_id)
        Me.Controls.Add(Me.txt_desc)
        Me.Controls.Add(Me.txt_name)
        Me.Controls.Add(Me.grd_product)
        Me.Controls.Add(Me.txt_brand)
        Me.Controls.Add(Me.txt_color)
        Me.Controls.Add(Me.lbl_title)
        Me.Controls.Add(Me.pic_product)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Label2)
        Me.Name = "frm_productdetails_a196452"
        Me.Text = "Bizzy Bags - Products"
        CType(Me.pic_product, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.grd_product, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents pic_product As PictureBox
    Friend WithEvents lbl_title As Label
    Friend WithEvents grd_product As DataGridView
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txt_brand As Label
    Friend WithEvents txt_color As Label
    Friend WithEvents txt_name As RichTextBox
    Friend WithEvents txt_desc As RichTextBox
    Friend WithEvents txt_id As Label
    Friend WithEvents txt_price As TextBox
    Friend WithEvents txt_qty As TextBox
    Friend WithEvents btn_back As Button
    Friend WithEvents btn_ins As Button
    Friend WithEvents btn_upd As Button
End Class
