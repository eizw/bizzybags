<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frm_mainmenu_a196452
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
        Me.lbl_welcome = New System.Windows.Forms.Label()
        Me.btn_customer = New System.Windows.Forms.Button()
        Me.lbl_title = New System.Windows.Forms.Label()
        Me.lbl_desc = New System.Windows.Forms.Label()
        Me.btn_staff = New System.Windows.Forms.Button()
        Me.btn_product = New System.Windows.Forms.Button()
        Me.btn_order = New System.Windows.Forms.Button()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.Button5 = New System.Windows.Forms.Button()
        Me.Button6 = New System.Windows.Forms.Button()
        Me.lbl_date = New System.Windows.Forms.Label()
        Me.btn_exit = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'lbl_welcome
        '
        Me.lbl_welcome.AutoSize = True
        Me.lbl_welcome.BackColor = System.Drawing.Color.White
        Me.lbl_welcome.Font = New System.Drawing.Font("Lucida Sans", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_welcome.Location = New System.Drawing.Point(133, 106)
        Me.lbl_welcome.Name = "lbl_welcome"
        Me.lbl_welcome.Size = New System.Drawing.Size(273, 22)
        Me.lbl_welcome.TabIndex = 0
        Me.lbl_welcome.Text = "The best bags in business."
        '
        'btn_customer
        '
        Me.btn_customer.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btn_customer.Font = New System.Drawing.Font("Lucida Bright", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_customer.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.btn_customer.Location = New System.Drawing.Point(57, 276)
        Me.btn_customer.Name = "btn_customer"
        Me.btn_customer.Size = New System.Drawing.Size(199, 58)
        Me.btn_customer.TabIndex = 4
        Me.btn_customer.Text = "👤 Customers"
        Me.btn_customer.UseVisualStyleBackColor = False
        '
        'lbl_title
        '
        Me.lbl_title.AutoSize = True
        Me.lbl_title.BackColor = System.Drawing.Color.White
        Me.lbl_title.Font = New System.Drawing.Font("Lucida Bright", 48.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_title.Location = New System.Drawing.Point(84, 34)
        Me.lbl_title.Name = "lbl_title"
        Me.lbl_title.Size = New System.Drawing.Size(376, 72)
        Me.lbl_title.TabIndex = 0
        Me.lbl_title.Text = "Bizzy Bags" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10)
        '
        'lbl_desc
        '
        Me.lbl_desc.AutoSize = True
        Me.lbl_desc.Font = New System.Drawing.Font("Lucida Bright", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_desc.Location = New System.Drawing.Point(156, 151)
        Me.lbl_desc.Name = "lbl_desc"
        Me.lbl_desc.Size = New System.Drawing.Size(229, 22)
        Me.lbl_desc.TabIndex = 0
        Me.lbl_desc.Text = "Our available datasets:"
        '
        'btn_staff
        '
        Me.btn_staff.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btn_staff.Font = New System.Drawing.Font("Lucida Bright", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_staff.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.btn_staff.Location = New System.Drawing.Point(57, 403)
        Me.btn_staff.Name = "btn_staff"
        Me.btn_staff.Size = New System.Drawing.Size(199, 58)
        Me.btn_staff.TabIndex = 4
        Me.btn_staff.Text = "🛠️ Staff"
        Me.btn_staff.UseVisualStyleBackColor = False
        '
        'btn_product
        '
        Me.btn_product.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btn_product.Font = New System.Drawing.Font("Lucida Bright", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_product.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.btn_product.Location = New System.Drawing.Point(290, 229)
        Me.btn_product.Name = "btn_product"
        Me.btn_product.Size = New System.Drawing.Size(199, 58)
        Me.btn_product.TabIndex = 4
        Me.btn_product.Text = "💼 Product Catalog"
        Me.btn_product.UseVisualStyleBackColor = False
        '
        'btn_order
        '
        Me.btn_order.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btn_order.Font = New System.Drawing.Font("Lucida Bright", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_order.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.btn_order.Location = New System.Drawing.Point(290, 339)
        Me.btn_order.Name = "btn_order"
        Me.btn_order.Size = New System.Drawing.Size(199, 58)
        Me.btn_order.TabIndex = 4
        Me.btn_order.Text = "📝 View Orders"
        Me.btn_order.UseVisualStyleBackColor = False
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Button1.Enabled = False
        Me.Button1.Location = New System.Drawing.Point(115, 335)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(85, 10)
        Me.Button1.TabIndex = 5
        Me.Button1.Text = "Button1"
        Me.Button1.UseVisualStyleBackColor = False
        '
        'Button2
        '
        Me.Button2.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Button2.Enabled = False
        Me.Button2.Location = New System.Drawing.Point(115, 393)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(85, 10)
        Me.Button2.TabIndex = 5
        Me.Button2.Text = "Button1"
        Me.Button2.UseVisualStyleBackColor = False
        '
        'Button3
        '
        Me.Button3.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Button3.Enabled = False
        Me.Button3.Location = New System.Drawing.Point(32, 351)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(252, 36)
        Me.Button3.TabIndex = 5
        Me.Button3.UseVisualStyleBackColor = False
        '
        'Button4
        '
        Me.Button4.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Button4.Enabled = False
        Me.Button4.Location = New System.Drawing.Point(348, 292)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(85, 10)
        Me.Button4.TabIndex = 5
        Me.Button4.Text = "Button1"
        Me.Button4.UseVisualStyleBackColor = False
        '
        'Button5
        '
        Me.Button5.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Button5.Enabled = False
        Me.Button5.Location = New System.Drawing.Point(348, 308)
        Me.Button5.Name = "Button5"
        Me.Button5.Size = New System.Drawing.Size(85, 10)
        Me.Button5.TabIndex = 5
        Me.Button5.Text = "Button1"
        Me.Button5.UseVisualStyleBackColor = False
        '
        'Button6
        '
        Me.Button6.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Button6.Enabled = False
        Me.Button6.Location = New System.Drawing.Point(348, 325)
        Me.Button6.Name = "Button6"
        Me.Button6.Size = New System.Drawing.Size(85, 10)
        Me.Button6.TabIndex = 5
        Me.Button6.Text = "Button1"
        Me.Button6.UseVisualStyleBackColor = False
        '
        'lbl_date
        '
        Me.lbl_date.AutoSize = True
        Me.lbl_date.BackColor = System.Drawing.Color.White
        Me.lbl_date.Font = New System.Drawing.Font("Lucida Sans", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_date.Location = New System.Drawing.Point(429, 514)
        Me.lbl_date.Name = "lbl_date"
        Me.lbl_date.Size = New System.Drawing.Size(48, 18)
        Me.lbl_date.TabIndex = 0
        Me.lbl_date.Text = "Date"
        '
        'btn_exit
        '
        Me.btn_exit.BackColor = System.Drawing.Color.White
        Me.btn_exit.Font = New System.Drawing.Font("Lucida Bright", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_exit.ForeColor = System.Drawing.Color.Black
        Me.btn_exit.Location = New System.Drawing.Point(6, 496)
        Me.btn_exit.Name = "btn_exit"
        Me.btn_exit.Size = New System.Drawing.Size(68, 36)
        Me.btn_exit.TabIndex = 4
        Me.btn_exit.Text = "EXIT"
        Me.btn_exit.UseVisualStyleBackColor = False
        '
        'frm_mainmenu_a196452
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.BackgroundImage = Global.prj_bizzybags_a196452.My.Resources.Resources.background
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.ClientSize = New System.Drawing.Size(536, 534)
        Me.Controls.Add(Me.Button3)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.Button6)
        Me.Controls.Add(Me.Button5)
        Me.Controls.Add(Me.Button4)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.lbl_title)
        Me.Controls.Add(Me.lbl_desc)
        Me.Controls.Add(Me.lbl_date)
        Me.Controls.Add(Me.lbl_welcome)
        Me.Controls.Add(Me.btn_order)
        Me.Controls.Add(Me.btn_exit)
        Me.Controls.Add(Me.btn_staff)
        Me.Controls.Add(Me.btn_product)
        Me.Controls.Add(Me.btn_customer)
        Me.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Name = "frm_mainmenu_a196452"
        Me.Text = "Bizzy Bags"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lbl_welcome As Label
    Friend WithEvents btn_customer As Button
    Friend WithEvents lbl_title As Label
    Friend WithEvents lbl_desc As Label
    Friend WithEvents btn_staff As Button
    Friend WithEvents btn_product As Button
    Friend WithEvents btn_order As Button
    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents Button4 As Button
    Friend WithEvents Button5 As Button
    Friend WithEvents Button6 As Button
    Friend WithEvents lbl_date As Label
    Friend WithEvents btn_exit As Button
End Class
