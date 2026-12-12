Imports System.Data
Imports System.Data.SqlClient
Public Class Form1
    Dim con As New SqlConnection("Data Source=.\SQLEXPRESS;AttachDbFilename=D:\Personal\Yashvi\sem 4\VB programs\VB\projMaster\projMaster\Master.mdf;Integrated Security=True;User Instance=True")
    Private Sub Label3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label3.Click
    End Sub
    Private Sub btninsert_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btninsert.Click
        Dim cmd As New SqlCommand("insert into tblmaster (pid,pname,ptype,sdate,duration) values (@pid,@pname,@ptype,@sdate,@duration)", con)
        cmd.Parameters.Add("@pid", SqlDbType.Int).Value = CInt(txtpid.Text())
        cmd.Parameters.Add("@pname", SqlDbType.VarChar).Value = txtname.Text()
        cmd.Parameters.Add("@ptype", SqlDbType.VarChar).Value = cmbptype.Text()
        cmd.Parameters.Add("@sdate", SqlDbType.Date).Value = dtpsdate.Text()
        cmd.Parameters.Add("@duration", SqlDbType.Int).Value = CInt(cmbdur.Text())
        con.Open()
        cmd.ExecuteNonQuery()
        con.Close()
        MessageBox.Show("Record inserted!!")
        displayControls()
        clearControl()
    End Sub
    Public Sub displatrecods()
        Dim cmd As New SqlCommand("select * from tblcusto where city='Surat'", con)
        Dim da As New SqlDataAdapter(cmd)
        Dim ds As New DataSet
        da.Fill(ds, "tblcusto")
        dgvmaster.DataSource = ds.Tables("tblcusto")
    End Sub
    Public Sub displayControls()
        Dim cmd As New SqlCommand("select * from tblmaster", con)
        Dim da As New SqlDataAdapter(cmd)
        Dim ds As New DataSet
        da.Fill(ds, "tblmaster")
        dgvmaster.DataSource = ds.Tables("tblmaster")
    End Sub
    Private Sub clearControl()
        txtpid.Clear()
        txtname.Clear()
        dtpsdate.Value = DateTime.Now.Date
    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        displayControls()
    End Sub

    Private Sub btndelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btndelete.Click
        Dim cmd As New SqlCommand("delete from tblmaster where pid=@pid", con)
        cmd.Parameters.Add("@pid", SqlDbType.Int).Value = CInt(txtpid.Text())
        con.Open()
        cmd.ExecuteNonQuery()
        con.Close()
        MessageBox.Show("Record deleted!!!")
        displayControls()
        clearControl()
    End Sub

    Private Sub btnsearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnsearch.Click
        Dim cmd As New SqlCommand("select * from tblmaster where ptype=@ptype AND DATEDIFF(MONTH,sdate,GETDATE())>6 ", con)
        cmd.Parameters.Add("@ptype", SqlDbType.VarChar).Value = cmbdur.Text()
        Dim da As New SqlDataAdapter(cmd)
        Dim ds As New DataSet
        con.Open()
        da.Fill(ds, "tblmaster")
        con.Close()
        dgvmaster.DataSource = ds.Tables("tblmaster")
        MessageBox.Show("Filtered data!!")
        displayControls()
        clearControl()
    End Sub
End Class
