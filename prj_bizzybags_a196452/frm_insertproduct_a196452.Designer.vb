<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frm_insertproduct_a196452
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
        Me.btn_back = New System.Windows.Forms.Button()
        Me.txt_qty = New System.Windows.Forms.TextBox()
        Me.txt_price = New System.Windows.Forms.TextBox()
        Me.txt_id = New System.Windows.Forms.Label()
        Me.txt_desc = New System.Windows.Forms.RichTextBox()
        Me.txt_name = New System.Windows.Forms.RichTextBox()
        Me.grd_product = New System.Windows.Forms.DataGridView()
        Me.txt_brand = New System.Windows.Forms.Label()
        Me.txt_color = New System.Windows.Forms.Label()
        Me.lbl_title = New System.Windows.Forms.Label()
        Me.pic_product = New System.Windows.Forms.PictureBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.btn_insert = New System.Windows.Forms.Button()
        Me.txt_ins_id = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.lbl_insert = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txt_ins_name = New System.Windows.Forms.RichTextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txt_ins_price = New System.Windows.Forms.RichTextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txt_ins_brand = New System.Windows.Forms.RichTextBox()
        Me.txt_ins_color = New System.Windows.Forms.RichTextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.txt_ins_qty = New System.Windows.Forms.RichTextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.txt_ins_desc = New System.Windows.Forms.RichTextBox()
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
        Me.pic_ins = New System.Windows.Forms.PictureBox()
        Me.btn_pic = New System.Windows.Forms.Button()
        Me.txt_ins_pic = New System.Windows.Forms.TextBox()
        CType(Me.grd_product, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pic_product, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pic_ins, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btn_back
        '
        Me.btn_back.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btn_back.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.btn_back.Font = New System.Drawing.Font("Lucida Bright", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_back.Location = New System.Drawing.Point(1092, 10)
        Me.btn_back.Name = "btn_back"
        Me.btn_back.Size = New System.Drawing.Size(94, 42)
        Me.btn_back.TabIndex = 31
        Me.btn_back.Text = "BACK"
        Me.btn_back.UseVisualStyleBackColor = False
        '
        'txt_qty
        '
        Me.txt_qty.BackColor = System.Drawing.Color.White
        Me.txt_qty.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txt_qty.Font = New System.Drawing.Font("Lucida Bright", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_qty.Location = New System.Drawing.Point(685, 493)
        Me.txt_qty.Multiline = True
        Me.txt_qty.Name = "txt_qty"
        Me.txt_qty.ReadOnly = True
        Me.txt_qty.Size = New System.Drawing.Size(94, 24)
        Me.txt_qty.TabIndex = 19
        Me.txt_qty.Text = "qty"
        Me.txt_qty.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txt_price
        '
        Me.txt_price.BackColor = System.Drawing.Color.White
        Me.txt_price.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txt_price.Font = New System.Drawing.Font("Lucida Bright", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_price.Location = New System.Drawing.Point(685, 455)
        Me.txt_price.Name = "txt_price"
        Me.txt_price.ReadOnly = True
        Me.txt_price.Size = New System.Drawing.Size(94, 29)
        Me.txt_price.TabIndex = 20
        Me.txt_price.Text = "$-"
        Me.txt_price.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txt_id
        '
        Me.txt_id.AutoSize = True
        Me.txt_id.BackColor = System.Drawing.Color.White
        Me.txt_id.Font = New System.Drawing.Font("Lucida Bright", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_id.Location = New System.Drawing.Point(438, 509)
        Me.txt_id.MaximumSize = New System.Drawing.Size(258, 0)
        Me.txt_id.Name = "txt_id"
        Me.txt_id.Size = New System.Drawing.Size(54, 15)
        Me.txt_id.TabIndex = 30
        Me.txt_id.Text = "Item ID:"
        '
        'txt_desc
        '
        Me.txt_desc.Location = New System.Drawing.Point(438, 527)
        Me.txt_desc.Name = "txt_desc"
        Me.txt_desc.ReadOnly = True
        Me.txt_desc.Size = New System.Drawing.Size(341, 120)
        Me.txt_desc.TabIndex = 29
        Me.txt_desc.Text = ""
        '
        'txt_name
        '
        Me.txt_name.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.txt_name.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.txt_name.Font = New System.Drawing.Font("Lucida Bright", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_name.ForeColor = System.Drawing.SystemColors.WindowText
        Me.txt_name.Location = New System.Drawing.Point(438, 333)
        Me.txt_name.Name = "txt_name"
        Me.txt_name.ReadOnly = True
        Me.txt_name.Size = New System.Drawing.Size(341, 116)
        Me.txt_name.TabIndex = 28
        Me.txt_name.Text = ""
        '
        'grd_product
        '
        Me.grd_product.AllowUserToAddRows = False
        Me.grd_product.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.grd_product.GridColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.grd_product.Location = New System.Drawing.Point(12, 57)
        Me.grd_product.Name = "grd_product"
        Me.grd_product.Size = New System.Drawing.Size(411, 590)
        Me.grd_product.TabIndex = 27
        '
        'txt_brand
        '
        Me.txt_brand.AutoSize = True
        Me.txt_brand.BackColor = System.Drawing.Color.White
        Me.txt_brand.Font = New System.Drawing.Font("Lucida Bright", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_brand.Location = New System.Drawing.Point(437, 452)
        Me.txt_brand.MaximumSize = New System.Drawing.Size(258, 0)
        Me.txt_brand.Name = "txt_brand"
        Me.txt_brand.Size = New System.Drawing.Size(16, 22)
        Me.txt_brand.TabIndex = 22
        Me.txt_brand.Text = "-"
        '
        'txt_color
        '
        Me.txt_color.AutoSize = True
        Me.txt_color.BackColor = System.Drawing.Color.White
        Me.txt_color.Font = New System.Drawing.Font("Lucida Bright", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_color.Location = New System.Drawing.Point(437, 480)
        Me.txt_color.MaximumSize = New System.Drawing.Size(258, 0)
        Me.txt_color.Name = "txt_color"
        Me.txt_color.Size = New System.Drawing.Size(69, 20)
        Me.txt_color.TabIndex = 23
        Me.txt_color.Text = "Color : -"
        '
        'lbl_title
        '
        Me.lbl_title.AutoSize = True
        Me.lbl_title.BackColor = System.Drawing.Color.White
        Me.lbl_title.Font = New System.Drawing.Font("Lucida Bright", 27.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_title.Location = New System.Drawing.Point(12, 12)
        Me.lbl_title.Name = "lbl_title"
        Me.lbl_title.Size = New System.Drawing.Size(183, 42)
        Me.lbl_title.TabIndex = 24
        Me.lbl_title.Text = "Products"
        '
        'pic_product
        '
        Me.pic_product.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.pic_product.Location = New System.Drawing.Point(438, 57)
        Me.pic_product.Name = "pic_product"
        Me.pic_product.Size = New System.Drawing.Size(341, 270)
        Me.pic_product.TabIndex = 21
        Me.pic_product.TabStop = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Label1.Font = New System.Drawing.Font("Lucida Bright", 26.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(28, 14)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(173, 40)
        Me.Label1.TabIndex = 25
        Me.Label1.Text = "Products"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Label2.Font = New System.Drawing.Font("Lucida Bright", 21.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(68, 19)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(143, 33)
        Me.Label2.TabIndex = 26
        Me.Label2.Text = "Products"
        '
        'btn_insert
        '
        Me.btn_insert.BackColor = System.Drawing.Color.SkyBlue
        Me.btn_insert.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.btn_insert.Font = New System.Drawing.Font("Lucida Bright", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_insert.Location = New System.Drawing.Point(795, 602)
        Me.btn_insert.Name = "btn_insert"
        Me.btn_insert.Size = New System.Drawing.Size(94, 42)
        Me.btn_insert.TabIndex = 43
        Me.btn_insert.Text = "INSERT"
        Me.btn_insert.UseVisualStyleBackColor = False
        '
        'txt_ins_id
        '
        Me.txt_ins_id.AutoSize = True
        Me.txt_ins_id.BackColor = System.Drawing.Color.White
        Me.txt_ins_id.Font = New System.Drawing.Font("Lucida Bright", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_ins_id.Location = New System.Drawing.Point(843, 572)
        Me.txt_ins_id.MaximumSize = New System.Drawing.Size(250, 0)
        Me.txt_ins_id.Name = "txt_ins_id"
        Me.txt_ins_id.Size = New System.Drawing.Size(16, 24)
        Me.txt_ins_id.TabIndex = 40
        Me.txt_ins_id.Text = "-"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.White
        Me.Label3.Font = New System.Drawing.Font("Lucida Bright", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(797, 572)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(40, 23)
        Me.Label3.TabIndex = 41
        Me.Label3.Text = "ID:"
        '
        'lbl_insert
        '
        Me.lbl_insert.AutoSize = True
        Me.lbl_insert.BackColor = System.Drawing.Color.White
        Me.lbl_insert.Font = New System.Drawing.Font("Lucida Bright", 27.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_insert.Location = New System.Drawing.Point(794, 57)
        Me.lbl_insert.Name = "lbl_insert"
        Me.lbl_insert.Size = New System.Drawing.Size(156, 42)
        Me.lbl_insert.TabIndex = 38
        Me.lbl_insert.Text = "INSERT"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Label6.Font = New System.Drawing.Font("Lucida Bright", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(834, 78)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(138, 33)
        Me.Label6.TabIndex = 39
        Me.Label6.Text = "Products"
        '
        'txt_ins_name
        '
        Me.txt_ins_name.Font = New System.Drawing.Font("Lucida Bright", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_ins_name.Location = New System.Drawing.Point(795, 158)
        Me.txt_ins_name.Name = "txt_ins_name"
        Me.txt_ins_name.Size = New System.Drawing.Size(213, 74)
        Me.txt_ins_name.TabIndex = 44
        Me.txt_ins_name.Text = ""
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.White
        Me.Label4.Font = New System.Drawing.Font("Lucida Bright", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(795, 122)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(101, 33)
        Me.Label4.TabIndex = 42
        Me.Label4.Text = "Name:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.Color.White
        Me.Label5.Font = New System.Drawing.Font("Lucida Bright", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(795, 249)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(117, 33)
        Me.Label5.TabIndex = 42
        Me.Label5.Text = "Price: $"
        '
        'txt_ins_price
        '
        Me.txt_ins_price.Font = New System.Drawing.Font("Lucida Bright", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_ins_price.Location = New System.Drawing.Point(918, 249)
        Me.txt_ins_price.Name = "txt_ins_price"
        Me.txt_ins_price.Size = New System.Drawing.Size(90, 33)
        Me.txt_ins_price.TabIndex = 44
        Me.txt_ins_price.Text = ""
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.BackColor = System.Drawing.Color.White
        Me.Label7.Font = New System.Drawing.Font("Lucida Bright", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(796, 300)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(88, 28)
        Me.Label7.TabIndex = 42
        Me.Label7.Text = "Brand:"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.BackColor = System.Drawing.Color.White
        Me.Label8.Font = New System.Drawing.Font("Lucida Bright", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(796, 343)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(80, 28)
        Me.Label8.TabIndex = 42
        Me.Label8.Text = "Color:"
        '
        'txt_ins_brand
        '
        Me.txt_ins_brand.Font = New System.Drawing.Font("Lucida Bright", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_ins_brand.Location = New System.Drawing.Point(890, 300)
        Me.txt_ins_brand.Name = "txt_ins_brand"
        Me.txt_ins_brand.Size = New System.Drawing.Size(118, 28)
        Me.txt_ins_brand.TabIndex = 44
        Me.txt_ins_brand.Text = ""
        '
        'txt_ins_color
        '
        Me.txt_ins_color.Font = New System.Drawing.Font("Lucida Bright", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_ins_color.Location = New System.Drawing.Point(882, 344)
        Me.txt_ins_color.Name = "txt_ins_color"
        Me.txt_ins_color.Size = New System.Drawing.Size(126, 28)
        Me.txt_ins_color.TabIndex = 44
        Me.txt_ins_color.Text = ""
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.BackColor = System.Drawing.Color.White
        Me.Label9.Font = New System.Drawing.Font("Lucida Bright", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(796, 378)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(102, 23)
        Me.Label9.TabIndex = 42
        Me.Label9.Text = "Quantity:"
        '
        'txt_ins_qty
        '
        Me.txt_ins_qty.Font = New System.Drawing.Font("Lucida Bright", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_ins_qty.Location = New System.Drawing.Point(904, 378)
        Me.txt_ins_qty.Name = "txt_ins_qty"
        Me.txt_ins_qty.Size = New System.Drawing.Size(104, 23)
        Me.txt_ins_qty.TabIndex = 44
        Me.txt_ins_qty.Text = ""
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.BackColor = System.Drawing.Color.White
        Me.Label10.Font = New System.Drawing.Font("Lucida Bright", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(795, 408)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(153, 28)
        Me.Label10.TabIndex = 42
        Me.Label10.Text = "Description:"
        '
        'txt_ins_desc
        '
        Me.txt_ins_desc.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_ins_desc.Location = New System.Drawing.Point(795, 439)
        Me.txt_ins_desc.Name = "txt_ins_desc"
        Me.txt_ins_desc.Size = New System.Drawing.Size(391, 129)
        Me.txt_ins_desc.TabIndex = 44
        Me.txt_ins_desc.Text = ""
        '
        'OpenFileDialog1
        '
        Me.OpenFileDialog1.FileName = "OpenFileDialog1"
        '
        'pic_ins
        '
        Me.pic_ins.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.pic_ins.Location = New System.Drawing.Point(1014, 122)
        Me.pic_ins.Name = "pic_ins"
        Me.pic_ins.Size = New System.Drawing.Size(172, 160)
        Me.pic_ins.TabIndex = 45
        Me.pic_ins.TabStop = False
        '
        'btn_pic
        '
        Me.btn_pic.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.btn_pic.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.btn_pic.Font = New System.Drawing.Font("Lucida Bright", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_pic.Location = New System.Drawing.Point(1014, 314)
        Me.btn_pic.Name = "btn_pic"
        Me.btn_pic.Size = New System.Drawing.Size(172, 30)
        Me.btn_pic.TabIndex = 31
        Me.btn_pic.Text = "Upload picture..."
        Me.btn_pic.UseVisualStyleBackColor = False
        '
        'txt_ins_pic
        '
        Me.txt_ins_pic.Location = New System.Drawing.Point(1014, 288)
        Me.txt_ins_pic.Name = "txt_ins_pic"
        Me.txt_ins_pic.ReadOnly = True
        Me.txt_ins_pic.Size = New System.Drawing.Size(172, 20)
        Me.txt_ins_pic.TabIndex = 46
        '
        'frm_insertproduct_a196452
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1198, 656)
        Me.Controls.Add(Me.txt_ins_pic)
        Me.Controls.Add(Me.pic_ins)
        Me.Controls.Add(Me.txt_ins_color)
        Me.Controls.Add(Me.txt_ins_brand)
        Me.Controls.Add(Me.txt_ins_qty)
        Me.Controls.Add(Me.txt_ins_price)
        Me.Controls.Add(Me.txt_ins_desc)
        Me.Controls.Add(Me.txt_ins_name)
        Me.Controls.Add(Me.btn_insert)
        Me.Controls.Add(Me.txt_ins_id)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.lbl_insert)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.btn_pic)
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
        Me.Name = "frm_insertproduct_a196452"
        Me.Text = "frm_insertproduct_a196452"
        CType(Me.grd_product, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pic_product, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pic_ins, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btn_back As Button
    Friend WithEvents txt_qty As TextBox
    Friend WithEvents txt_price As TextBox
    Friend WithEvents txt_id As Label
    Friend WithEvents txt_desc As RichTextBox
    Friend WithEvents txt_name As RichTextBox
    Friend WithEvents grd_product As DataGridView
    Friend WithEvents txt_brand As Label
    Friend WithEvents txt_color As Label
    Friend WithEvents lbl_title As Label
    Friend WithEvents pic_product As PictureBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents btn_insert As Button
    Friend WithEvents txt_ins_id As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents lbl_insert As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents txt_ins_name As RichTextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents txt_ins_price As RichTextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents txt_ins_brand As RichTextBox
    Friend WithEvents txt_ins_color As RichTextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents txt_ins_qty As RichTextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents txt_ins_desc As RichTextBox
    Friend WithEvents OpenFileDialog1 As OpenFileDialog
    Friend WithEvents pic_ins As PictureBox
    Friend WithEvents btn_pic As Button
    Friend WithEvents txt_ins_pic As TextBox
End Class
