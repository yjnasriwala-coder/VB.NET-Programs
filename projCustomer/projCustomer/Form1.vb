Imports System.Data
Imports System.Data.SqlClient
Public Class frmCustomer
    Dim cn As SqlConnection
    Dim cmd As SqlCommand
    Dim ds As DataSet
    Private Sub btnAdd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        Dim gender As String = ""
        If rbMale.Checked = True Then
            gender = "Male"
        Else
            gender = "Female"
        End If
        cn = New SqlConnection("Data Source=.\SQLEXPRESS;AttachDbFilename=D:\Personal\Yashvi\sem 4\VB programs\VB\projCustomer\projCustomer\Database1.mdf;Integrated Security=True;User Instance=True")
        cmd = New SqlCommand("insert into tblcusto (cid,cname,dob,gender,city) values (@cid,@cname,@dob,@gender,@city)", cn)
        cmd.Parameters.Add("@cid", SqlDbType.Int).Value = CInt(txtcid.Text())
        cmd.Parameters.Add("@cname", SqlDbType.VarChar).Value = txtcname.Text()
        cmd.Parameters.Add("@dob", SqlDbType.Date).Value = dtpdob.Text()
        cmd.Parameters.Add("@gender", SqlDbType.VarChar).Value = gender
        cmd.Parameters.Add("@city", SqlDbType.VarChar).Value = cmbcity.Text
        cn.Open()
        cmd.ExecuteNonQuery()
        cn.Close()
        MessageBox.Show("Inserted!!")
        clearcontrol()
        displayControl()
    End Sub
    Public Sub clearcontrol()
        txtcid.Clear()
        txtcname.Clear()
    End Sub
    Private Sub displayControl()
        'Dim strcity, strcond As String
        'strcity = cmbcity.Text
        'If strcity = "" Then
        'strcond = ""
        'Else
        'strcond = " Where city ='" + strcity + "'"
        'End If
        cn = New SqlConnection("Data Source=.\SQLEXPRESS;AttachDbFilename=D:\Personal\Yashvi\sem 4\VB programs\VB\projCustomer\projCustomer\Database1.mdf;Integrated Security=True;User Instance=True")
        cmd = New SqlCommand("select * from tblcusto where city='Surat'", cn)
        Dim da As New SqlDataAdapter(cmd)
        ds = New DataSet
        da.Fill(ds, "tblcusto")
        dgvcusto.DataSource = ds.Tables("tblcusto")
    End Sub
    Private Sub btnUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        Dim gender As String = ""
        If rbMale.Checked = True Then
            gender = "Male"
        Else
            gender = "Female"
        End If
        cn = New SqlConnection("Data Source=.\SQLEXPRESS;AttachDbFilename=D:\Personal\Yashvi\sem 4\VB programs\VB\projCustomer\projCustomer\Database1.mdf;Integrated Security=True;User Instance=True")
        cmd = New SqlCommand("update tblcusto set cid=@cid,cname=@cname,dob=@dob,gender=@gender,city=@city where cid=@cid", cn)
        cmd.Parameters.Add("@cid", SqlDbType.Int).Value = CInt(txtcid.Text())
        cmd.Parameters.Add("@cname", SqlDbType.VarChar).Value = txtcname.Text()
        cmd.Parameters.Add("@dob", SqlDbType.Date).Value = dtpdob.Text()
        cmd.Parameters.Add("@gender", SqlDbType.VarChar).Value = gender
        cmd.Parameters.Add("@city", SqlDbType.VarChar).Value = cmbcity.Text
        cn.Open()
        cmd.ExecuteNonQuery()
        cn.Close()
        MessageBox.Show("Updated!!")
        ' displayControl()
        clearcontrol()
    End Sub
    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        Dim gender As String = ""
        If rbMale.Checked = True Then
            gender = "Male"
        Else
            gender = "Female"
        End If
        cn = New SqlConnection("Data Source=.\SQLEXPRESS;AttachDbFilename=D:\Personal\Yashvi\sem 4\VB programs\VB\projCustomer\projCustomer\Database1.mdf;Integrated Security=True;User Instance=True")
        cmd = New SqlCommand("delete from tblcusto where cid=@cid", cn)
        cmd.Parameters.Add("@cid", SqlDbType.Int).Value = CInt(txtcid.Text())
        cn.Open()
        cmd.ExecuteNonQuery()
        cn.Close()
        MessageBox.Show("Deleted!!")
        displayControl()
        clearcontrol()
    End Sub
    Private Sub GroupBox1_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GroupBox1.Enter

    End Sub
    Private Sub frmCustomer_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        ' displayControl()
        'loadcombo()
    End Sub
    Private Sub btnReport_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnReport.Click
        displayControl()
    End Sub

    Private Sub btnAddCity_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAddCity.Click
        Dim city As String = ""
        city = InputBox("Enter city name: ")
        cmbcity.Items.Add(city)
    End Sub
    'Private Sub loadcombo()
    'cn = New SqlConnection("Data Source=.\SQLEXPRESS;AttachDbFilename=D:\Personal\Yashvi\sem 4\VB programs\VB\projCustomer\projCustomer\Database1.mdf;Integrated Security=True;User Instance=True")
    'cmd = New SqlCommand("select distinct(city) from tblcusto", cn)
    'Dim dr As SqlDataReader
    '   cn.Open()
    'dr = cmd.ExecuteReader
    'While dr.Read
    'cmb.Items.Add(dr(0))
    'End While
    'dr.Close()
    'cn.Close()
    'End Sub
    Private Sub cmb_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmb.SelectedIndexChanged
        Dim strcity As String = ""
        strcity = cmb.SelectedItem
        Dim dv As DataView = New DataView(ds.Tables(0))
        dv.RowFilter = "city ='" + strcity + "'"
        dgvcusto.DataSource = dv
    End Sub
    Private Sub btnGo_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnGo.Click
        cn = New SqlConnection("Data Source=.\SQLEXPRESS;AttachDbFilename=D:\Personal\Yashvi\sem 4\VB programs\VB\projCustomer\projCustomer\Database1.mdf;Integrated Security=True;User Instance=True")
        cmd = New SqlCommand("select * from tblcusto where cid = " + txtcid.Text, cn)
        Dim dr As SqlDataReader
        cn.Open()
        dr = cmd.ExecuteReader
        If dr.HasRows Then
            dr.Read()
            txtcname.Text = dr(1)
            If dr(3).ToString = "Male" Then
                rbMale.Checked = True
            Else
                rbFemale.Checked = True
            End If
            dtpdob.Value = CDate(dr(2).ToString)
            Dim scity As String = dr(4)
            cmbcity.Text = scity

            dr.Close()
        Else
            MessageBox.Show(txtcid.Text + " customer Not found")
        End If
        cn.Close()
    End Sub

    Private Sub txtcid_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtcid.KeyPress
        If e.KeyChar = vbCr Then
            btnGo_Click(sender, e)
        End If
    End Sub

    Private Sub txtcid_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtcid.TextChanged

    End Sub
End Class