<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_customerdetails_a196452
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
        Me.lbl_id = New System.Windows.Forms.Label()
        Me.txt_name = New System.Windows.Forms.Label()
        Me.txt_id = New System.Windows.Forms.Label()
        Me.btn_back = New System.Windows.Forms.Button()
        Me.grd_cust = New System.Windows.Forms.DataGridView()
        Me.btn_ins = New System.Windows.Forms.Button()
        Me.btn_upd = New System.Windows.Forms.Button()
        CType(Me.grd_cust, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lbl_title
        '
        Me.lbl_title.AutoSize = True
        Me.lbl_title.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.lbl_title.Font = New System.Drawing.Font("Lucida Bright", 21.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_title.Location = New System.Drawing.Point(36, 33)
        Me.lbl_title.Name = "lbl_title"
        Me.lbl_title.Size = New System.Drawing.Size(166, 33)
        Me.lbl_title.TabIndex = 0
        Me.lbl_title.Text = "Customers"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.White
        Me.Label1.Font = New System.Drawing.Font("Lucida Bright", 27.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(12, 12)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(216, 42)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Customers"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Label2.Font = New System.Drawing.Font("Lucida Bright", 26.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(20, 22)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(199, 39)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "Customers"
        '
        'lbl_name
        '
        Me.lbl_name.AutoSize = True
        Me.lbl_name.BackColor = System.Drawing.Color.White
        Me.lbl_name.Font = New System.Drawing.Font("Lucida Bright", 27.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_name.Location = New System.Drawing.Point(12, 157)
        Me.lbl_name.Name = "lbl_name"
        Me.lbl_name.Size = New System.Drawing.Size(131, 42)
        Me.lbl_name.TabIndex = 2
        Me.lbl_name.Text = "Name:"
        '
        'lbl_id
        '
        Me.lbl_id.AutoSize = True
        Me.lbl_id.BackColor = System.Drawing.Color.White
        Me.lbl_id.Font = New System.Drawing.Font("Lucida Bright", 27.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_id.Location = New System.Drawing.Point(12, 339)
        Me.lbl_id.Name = "lbl_id"
        Me.lbl_id.Size = New System.Drawing.Size(68, 42)
        Me.lbl_id.TabIndex = 2
        Me.lbl_id.Text = "ID:"
        '
        'txt_name
        '
        Me.txt_name.AutoSize = True
        Me.txt_name.BackColor = System.Drawing.Color.White
        Me.txt_name.Font = New System.Drawing.Font("Lucida Bright", 27.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_name.Location = New System.Drawing.Point(12, 209)
        Me.txt_name.MaximumSize = New System.Drawing.Size(250, 0)
        Me.txt_name.Name = "txt_name"
        Me.txt_name.Size = New System.Drawing.Size(28, 42)
        Me.txt_name.TabIndex = 3
        Me.txt_name.Text = "-"
        '
        'txt_id
        '
        Me.txt_id.AutoSize = True
        Me.txt_id.BackColor = System.Drawing.Color.White
        Me.txt_id.Font = New System.Drawing.Font("Lucida Bright", 27.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txt_id.Location = New System.Drawing.Point(12, 395)
        Me.txt_id.MaximumSize = New System.Drawing.Size(250, 0)
        Me.txt_id.Name = "txt_id"
        Me.txt_id.Size = New System.Drawing.Size(28, 42)
        Me.txt_id.TabIndex = 2
        Me.txt_id.Text = "-"
        '
        'btn_back
        '
        Me.btn_back.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btn_back.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.btn_back.Font = New System.Drawing.Font("Lucida Bright", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_back.Location = New System.Drawing.Point(12, 470)
        Me.btn_back.Name = "btn_back"
        Me.btn_back.Size = New System.Drawing.Size(94, 42)
        Me.btn_back.TabIndex = 19
        Me.btn_back.Text = "BACK"
        Me.btn_back.UseVisualStyleBackColor = False
        '
        'grd_cust
        '
        Me.grd_cust.AllowUserToAddRows = False
        Me.grd_cust.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.grd_cust.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.grd_cust.Location = New System.Drawing.Point(282, 12)
        Me.grd_cust.Name = "grd_cust"
        Me.grd_cust.Size = New System.Drawing.Size(226, 500)
        Me.grd_cust.TabIndex = 20
        '
        'btn_ins
        '
        Me.btn_ins.BackColor = System.Drawing.Color.LimeGreen
        Me.btn_ins.Font = New System.Drawing.Font("Lucida Bright", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_ins.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.btn_ins.Location = New System.Drawing.Point(12, 69)
        Me.btn_ins.Name = "btn_ins"
        Me.btn_ins.Size = New System.Drawing.Size(108, 46)
        Me.btn_ins.TabIndex = 21
        Me.btn_ins.Text = "➕ INSERT"
        Me.btn_ins.UseVisualStyleBackColor = False
        '
        'btn_upd
        '
        Me.btn_upd.BackColor = System.Drawing.Color.DodgerBlue
        Me.btn_upd.Font = New System.Drawing.Font("Lucida Bright", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_upd.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.btn_upd.Location = New System.Drawing.Point(126, 69)
        Me.btn_upd.Name = "btn_upd"
        Me.btn_upd.Size = New System.Drawing.Size(108, 46)
        Me.btn_upd.TabIndex = 21
        Me.btn_upd.Text = "▲ UPDATE"
        Me.btn_upd.UseVisualStyleBackColor = False
        '
        'frm_customerdetails_a196452
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.ClientSize = New System.Drawing.Size(520, 529)
        Me.Controls.Add(Me.btn_upd)
        Me.Controls.Add(Me.btn_ins)
        Me.Controls.Add(Me.grd_cust)
        Me.Controls.Add(Me.btn_back)
        Me.Controls.Add(Me.txt_name)
        Me.Controls.Add(Me.txt_id)
        Me.Controls.Add(Me.lbl_id)
        Me.Controls.Add(Me.lbl_name)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.lbl_title)
        Me.Name = "frm_customerdetails_a196452"
        Me.Text = "Bizzy Bags - Customers"
        CType(Me.grd_cust, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lbl_title As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents lbl_name As Label
    Friend WithEvents lbl_id As Label
    Friend WithEvents txt_name As Label
    Friend WithEvents txt_id As Label
    Friend WithEvents btn_back As Button
    Friend WithEvents grd_cust As DataGridView
    Friend WithEvents btn_ins As Button
    Friend WithEvents btn_upd As Button
End Class
