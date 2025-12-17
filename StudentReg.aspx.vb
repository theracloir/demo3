Imports System.Data
Imports System.Data.SqlClient
Imports System.Configuration

Public Class StudentReg
    Inherits System.Web.UI.Page

    '================ CONNECTION =================
    Dim con As New SqlConnection(
        ConfigurationManager.ConnectionStrings("DBCS").ConnectionString)

    '================ PAGE LOAD =================
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            BindCountry()
            BindGrid()
        End If
    End Sub

    '================ BIND COUNTRY =================
    Private Sub BindCountry()
        Dim cmd As New SqlCommand("SELECT CountryId, CountryName FROM CountryMaster", con)
        Dim da As New SqlDataAdapter(cmd)
        Dim dt As New DataTable
        da.Fill(dt)

        ddlCountry.DataSource = dt
        ddlCountry.DataTextField = "CountryName"
        ddlCountry.DataValueField = "CountryId"
        ddlCountry.DataBind()
        ddlCountry.Items.Insert(0, New ListItem("--Select Country--", "0"))
    End Sub

    '================ BIND STATE =================
    Protected Sub ddlCountry_SelectedIndexChanged(ByVal sender As Object, ByVal e As EventArgs)
        Dim cmd As New SqlCommand(
            "SELECT StateId, StateName FROM StateMaster WHERE CountryId=@CountryId", con)
        cmd.Parameters.AddWithValue("@CountryId", ddlCountry.SelectedValue)

        Dim da As New SqlDataAdapter(cmd)
        Dim dt As New DataTable
        da.Fill(dt)

        ddlState.DataSource = dt
        ddlState.DataTextField = "StateName"
        ddlState.DataValueField = "StateId"
        ddlState.DataBind()
        ddlState.Items.Insert(0, New ListItem("--Select State--", "0"))
    End Sub

    '================ SAVE / UPDATE =================
    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As EventArgs)

        If hfStudentId.Value = "" Then
            '---------- INSERT ----------
            Dim cmd As New SqlCommand("sp_InsertStu", con)
            cmd.CommandType = CommandType.StoredProcedure

            cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text)
            cmd.Parameters.AddWithValue("@MiddleName", txtMiddleName.Text)
            cmd.Parameters.AddWithValue("@LastName", txtLastName.Text)
            cmd.Parameters.AddWithValue("@Age", txtAge.Text)
            cmd.Parameters.AddWithValue("@Gender", If(rbMale.Checked, "Male", "Female"))
            cmd.Parameters.AddWithValue("@City", txtCity.Text)
            cmd.Parameters.AddWithValue("@Education", txtEducation.Text)
            cmd.Parameters.AddWithValue("@Address", txtAddress.Text)
            cmd.Parameters.AddWithValue("@CountryId", ddlCountry.SelectedValue)
            cmd.Parameters.AddWithValue("@StateId", ddlState.SelectedValue)
            cmd.Parameters.AddWithValue("@Email", txtEmail.Text)
            cmd.Parameters.AddWithValue("@ContactNo", txtContact.Text)

            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()

        Else
            '---------- UPDATE ----------
            Dim cmd As New SqlCommand("sp_UpdateStu", con)
            cmd.CommandType = CommandType.StoredProcedure

            cmd.Parameters.AddWithValue("@StudentId", hfStudentId.Value)
            cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text)
            cmd.Parameters.AddWithValue("@MiddleName", txtMiddleName.Text)
            cmd.Parameters.AddWithValue("@LastName", txtLastName.Text)
            cmd.Parameters.AddWithValue("@Age", txtAge.Text)
            cmd.Parameters.AddWithValue("@Gender", If(rbMale.Checked, "Male", "Female"))
            cmd.Parameters.AddWithValue("@City", txtCity.Text)
            cmd.Parameters.AddWithValue("@Education", txtEducation.Text)
            cmd.Parameters.AddWithValue("@Address", txtAddress.Text)
            cmd.Parameters.AddWithValue("@CountryId", ddlCountry.SelectedValue)
            cmd.Parameters.AddWithValue("@StateId", ddlState.SelectedValue)
            cmd.Parameters.AddWithValue("@Email", txtEmail.Text)
            cmd.Parameters.AddWithValue("@ContactNo", txtContact.Text)

            con.Open()
            cmd.ExecuteNonQuery()
            con.Close()
        End If

        ClearForm()
        BindGrid()
    End Sub

    '================ BIND GRID =================
    Private Sub BindGrid()
        Dim cmd As New SqlCommand("sp_GetStu", con)
        cmd.CommandType = CommandType.StoredProcedure

        Dim da As New SqlDataAdapter(cmd)
        Dim dt As New DataTable
        da.Fill(dt)

        gvStudent.DataSource = dt
        gvStudent.DataBind()
    End Sub

    '================ EDIT (FORM BASED) =================
    Protected Sub gvStudent_RowEditing(ByVal sender As Object, ByVal e As GridViewEditEventArgs)

        Dim studentId As Integer = gvStudent.DataKeys(e.NewEditIndex).Value

        Dim cmd As New SqlCommand("sp_GetStuById", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@StudentId", studentId)

        Dim da As New SqlDataAdapter(cmd)
        Dim dt As New DataTable
        da.Fill(dt)

        If dt.Rows.Count > 0 Then
            hfStudentId.Value = studentId.ToString()

            txtFirstName.Text = dt.Rows(0)("FirstName").ToString()
            txtMiddleName.Text = dt.Rows(0)("MiddleName").ToString()
            txtLastName.Text = dt.Rows(0)("LastName").ToString()
            txtAge.Text = dt.Rows(0)("Age").ToString()
            txtCity.Text = dt.Rows(0)("City").ToString()
            txtEducation.Text = dt.Rows(0)("Education").ToString()
            txtAddress.Text = dt.Rows(0)("Address").ToString()
            txtEmail.Text = dt.Rows(0)("Email").ToString()
            txtContact.Text = dt.Rows(0)("ContactNo").ToString()

            If dt.Rows(0)("Gender").ToString() = "Male" Then
                rbMale.Checked = True
            Else
                rbFemale.Checked = True
            End If

            ddlCountry.SelectedValue = dt.Rows(0)("CountryId").ToString()
            ddlCountry_SelectedIndexChanged(Nothing, Nothing)
            ddlState.SelectedValue = dt.Rows(0)("StateId").ToString()
        End If
    End Sub

    '================ DELETE =================
    Protected Sub gvStudent_RowDeleting(ByVal sender As Object, ByVal e As GridViewDeleteEventArgs)
        Dim studentId As Integer = gvStudent.DataKeys(e.RowIndex).Value

        Dim cmd As New SqlCommand("sp_DeleteStu", con)
        cmd.CommandType = CommandType.StoredProcedure
        cmd.Parameters.AddWithValue("@StudentId", studentId)

        con.Open()
        cmd.ExecuteNonQuery()
        con.Close()

        BindGrid()
    End Sub

    '================ CLEAR =================
    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As EventArgs)
        ClearForm()
    End Sub

    Private Sub ClearForm()
        hfStudentId.Value = ""
        txtFirstName.Text = ""
        txtMiddleName.Text = ""
        txtLastName.Text = ""
        txtAge.Text = ""
        rbMale.Checked = False
        rbFemale.Checked = False
        txtCity.Text = ""
        txtEducation.Text = ""
        txtAddress.Text = ""
        ddlCountry.SelectedIndex = 0
        ddlState.Items.Clear()
        txtEmail.Text = ""
        txtContact.Text = ""
    End Sub

End Class
