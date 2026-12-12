<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtpid = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtname = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.cmbptype = New System.Windows.Forms.ComboBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.dtpsdate = New System.Windows.Forms.DateTimePicker()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.btninsert = New System.Windows.Forms.Button()
        Me.btndelete = New System.Windows.Forms.Button()
        Me.btnsearch = New System.Windows.Forms.Button()
        Me.dgvmaster = New System.Windows.Forms.DataGridView()
        Me.cmbdur = New System.Windows.Forms.ComboBox()
        CType(Me.dgvmaster, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(45, 52)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(104, 25)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Project Id :"
        '
        'txtpid
        '
        Me.txtpid.Location = New System.Drawing.Point(155, 52)
        Me.txtpid.Name = "txtpid"
        Me.txtpid.Size = New System.Drawing.Size(179, 30)
        Me.txtpid.TabIndex = 1
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(45, 114)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(140, 25)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Project Name :"
        '
        'txtname
        '
        Me.txtname.Location = New System.Drawing.Point(191, 109)
        Me.txtname.Name = "txtname"
        Me.txtname.Size = New System.Drawing.Size(187, 30)
        Me.txtname.TabIndex = 3
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(45, 183)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(125, 25)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "Project type :"
        '
        'cmbptype
        '
        Me.cmbptype.FormattingEnabled = True
        Me.cmbptype.Items.AddRange(New Object() {"Window Based", "Web Based", "Mobile"})
        Me.cmbptype.Location = New System.Drawing.Point(176, 180)
        Me.cmbptype.Name = "cmbptype"
        Me.cmbptype.Size = New System.Drawing.Size(184, 33)
        Me.cmbptype.TabIndex = 5
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(45, 250)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(110, 25)
        Me.Label4.TabIndex = 6
        Me.Label4.Text = "Start Date :"
        '
        'dtpsdate
        '
        Me.dtpsdate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpsdate.Location = New System.Drawing.Point(161, 250)
        Me.dtpsdate.Name = "dtpsdate"
        Me.dtpsdate.Size = New System.Drawing.Size(200, 30)
        Me.dtpsdate.TabIndex = 7
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(45, 316)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(96, 25)
        Me.Label5.TabIndex = 8
        Me.Label5.Text = "Duration :"
        '
        'btninsert
        '
        Me.btninsert.Location = New System.Drawing.Point(679, 52)
        Me.btninsert.Name = "btninsert"
        Me.btninsert.Size = New System.Drawing.Size(230, 56)
        Me.btninsert.TabIndex = 10
        Me.btninsert.Text = "Insert"
        Me.btninsert.UseVisualStyleBackColor = True
        '
        'btndelete
        '
        Me.btndelete.Location = New System.Drawing.Point(679, 180)
        Me.btndelete.Name = "btndelete"
        Me.btndelete.Size = New System.Drawing.Size(230, 56)
        Me.btndelete.TabIndex = 11
        Me.btndelete.Text = "Delete"
        Me.btndelete.UseVisualStyleBackColor = True
        '
        'btnsearch
        '
        Me.btnsearch.Location = New System.Drawing.Point(679, 330)
        Me.btnsearch.Name = "btnsearch"
        Me.btnsearch.Size = New System.Drawing.Size(230, 56)
        Me.btnsearch.TabIndex = 12
        Me.btnsearch.Text = "Search"
        Me.btnsearch.UseVisualStyleBackColor = True
        '
        'dgvmaster
        '
        Me.dgvmaster.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvmaster.Location = New System.Drawing.Point(37, 573)
        Me.dgvmaster.Name = "dgvmaster"
        Me.dgvmaster.RowTemplate.Height = 24
        Me.dgvmaster.Size = New System.Drawing.Size(1066, 385)
        Me.dgvmaster.TabIndex = 13
        '
        'cmbdur
        '
        Me.cmbdur.FormattingEnabled = True
        Me.cmbdur.Items.AddRange(New Object() {"1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12"})
        Me.cmbdur.Location = New System.Drawing.Point(155, 316)
        Me.cmbdur.Name = "cmbdur"
        Me.cmbdur.Size = New System.Drawing.Size(206, 33)
        Me.cmbdur.TabIndex = 14
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(12.0!, 25.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1165, 1028)
        Me.Controls.Add(Me.cmbdur)
        Me.Controls.Add(Me.dgvmaster)
        Me.Controls.Add(Me.btnsearch)
        Me.Controls.Add(Me.btndelete)
        Me.Controls.Add(Me.btninsert)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.dtpsdate)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.cmbptype)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.txtname)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txtpid)
        Me.Controls.Add(Me.Label1)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Name = "Form1"
        Me.Text = "Form1"
        CType(Me.dgvmaster, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtpid As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtname As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents cmbptype As System.Windows.Forms.ComboBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents dtpsdate As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents btninsert As System.Windows.Forms.Button
    Friend WithEvents btndelete As System.Windows.Forms.Button
    Friend WithEvents btnsearch As System.Windows.Forms.Button
    Friend WithEvents dgvmaster As System.Windows.Forms.DataGridView
    Friend WithEvents cmbdur As System.Windows.Forms.ComboBox

End Class
