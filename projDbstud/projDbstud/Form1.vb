Imports System.Data
Imports System.Data.SqlClient
Public Class Form1
    Dim con As SqlConnection
    Dim cmd As SqlCommand

    Private Sub btninsert_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btninsert.Click
        If btninsert.Text = "Insert" Then
            btninsert.Text = "Save"
            unlockControls()
            txtsid.Text = getStudentId()
            txtname.Focus()
        Else
            con = getConnection() 'New SqlConnection("Data Source=.\SQLEXPRESS;AttachDbFilename=D:\Personal\Yashvi\sem 4\VB programs\VB\projDbstud\projDbstud\stud.mdf;Integrated Security=True;User Instance=True")
            cmd = New SqlCommand("insert into tblstud(sid,name,cname) values(@sid,@name,@cname)", con)
            cmd.Parameters.Add("@sid", SqlDbType.Int).Value = CInt(txtsid.Text)
            cmd.Parameters.Add("@name", SqlDbType.VarChar).Value = txtname.Text
            cmd.Parameters.Add("@cname", SqlDbType.VarChar).Value = lstcourse.Text
            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
            MessageBox.Show("RECORD INSERTED SUCCESSFULLY!!!")
            displayRecord()
            clearcontrol()
            lockControls()
            clearcontrol()
            btninsert.Text = "Insert"
        End If
    End Sub
    Private Sub btnupdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnupdate.Click
        con = New SqlConnection("Data Source=.\SQLEXPRESS;AttachDbFilename=D:\Personal\Yashvi\sem 4\VB programs\VB\projDbstud\projDbstud\stud.mdf;Integrated Security=True;User Instance=True")
        cmd = New SqlCommand("update tblstud set sid=@sid,name=@name,cname=@cname where sid=@sid", con)
        cmd.Parameters.Add("@sid", SqlDbType.Int).Value = CInt(txtsid.Text)
        cmd.Parameters.Add("@name", SqlDbType.VarChar).Value = txtname.Text
        cmd.Parameters.Add("@cname", SqlDbType.VarChar).Value = lstcourse.Text
        con.Open()
        cmd.ExecuteNonQuery()
        con.Close()
        MessageBox.Show("RECORD UPDATED SUCCESSFULL")
        displayRecord()
        clearcontrol()
    End Sub
    Private Sub btndelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btndelete.Click
        con = New SqlConnection("Data Source=.\SQLEXPRESS;AttachDbFilename=D:\Personal\Yashvi\sem 4\VB programs\VB\projDbstud\projDbstud\stud.mdf;Integrated Security=True;User Instance=True")
        cmd = New SqlCommand("delete from tblstud where sid=@sid", con)
        cmd.Parameters.Add("@sid", SqlDbType.Int).Value = CInt(txtsid.Text)
        con.Open()
        cmd.ExecuteNonQuery()
        con.Close()
        MessageBox.Show("RECORD DELETED")
        displayRecord()
        clearcontrol()
    End Sub
    Public Sub displayRecord()
        con = New SqlConnection("Data Source=.\SQLEXPRESS;AttachDbFilename=D:\Personal\Yashvi\sem 4\VB programs\VB\projDbstud\projDbstud\stud.mdf;Integrated Security=True;User Instance=True")
        cmd = New SqlCommand("select * from tblstud", con)
        Dim da As New SqlDataAdapter(cmd)
        Dim ds As New DataSet
        da.Fill(ds, "tblstud")
        dgvstud.DataSource = ds.Tables("tblstud")
    End Sub
    Public Sub clearcontrol()
        txtname.Clear()
        txtsid.Clear()
    End Sub

    Private Sub dgvstud_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvstud.CellContentClick

    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'lockControls()
        displayRecord()
    End Sub
    Private Sub lockControls()
        txtsid.Enabled = False
        txtname.Enabled = False
        lstcourse.Enabled = False
    End Sub
    Private Sub unlockControls()
        txtsid.Enabled = True
        txtname.Enabled = True
        lstcourse.Enabled = True
    End Sub

    Private Function getStudentId() As String
        con = New SqlConnection("Data Source=.\SQLEXPRESS;AttachDbFilename=D:\Personal\Yashvi\sem 4\VB programs\VB\projDbstud\projDbstud\stud.mdf;Integrated Security=True;User Instance=True")
        cmd = New SqlCommand("Select max(sid)+1 from tblstud", con)
        con.Open()
        Dim sid As Integer
        sid = cmd.ExecuteScalar()
        getStudentId = sid.ToString()
    End Function

    Private Function getConnection() As SqlConnection
        getConnection = New SqlConnection("Data Source=.\SQLEXPRESS;AttachDbFilename=D:\Personal\Yashvi\sem 4\VB programs\VB\projDbstud\projDbstud\stud.mdf;Integrated Security=True;User Instance=True")
    End Function

End Class
