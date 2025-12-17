<%@ Page Title="Student Registration"
    Language="vb"
    AutoEventWireup="false"
    MasterPageFile="~/Site.Master"
    CodeBehind="StudentReg.aspx.vb"
    Inherits="demo3.StudentReg" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <div class="container mt-4">
        <h3 class="text-center mb-4">Student Registration Form</h3>

        <asp:HiddenField ID="hfStudentId" runat="server" />

        <table class="table table-bordered w-50 mx-auto">
            <tr>
                <td>First Name</td>
                <td><asp:TextBox ID="txtFirstName" runat="server" CssClass="form-control" /></td>
            </tr>

            <tr>
                <td>Middle Name</td>
                <td><asp:TextBox ID="txtMiddleName" runat="server" CssClass="form-control" /></td>
            </tr>

            <tr>
                <td>Last Name</td>
                <td><asp:TextBox ID="txtLastName" runat="server" CssClass="form-control" /></td>
            </tr>

            <tr>
                <td>Age</td>
                <td><asp:TextBox ID="txtAge" runat="server" CssClass="form-control" /></td>
            </tr>

            <tr>
                <td>Gender</td>
                <td>
                    <asp:RadioButton ID="rbMale" runat="server" GroupName="g1" Text="Male" />
                    <asp:RadioButton ID="rbFemale" runat="server" GroupName="g1" Text="Female" />
                </td>
            </tr>

            <tr>
                <td>City</td>
                <td><asp:TextBox ID="txtCity" runat="server" CssClass="form-control" /></td>
            </tr>

            <tr>
                <td>Education</td>
                <td><asp:TextBox ID="txtEducation" runat="server" CssClass="form-control" /></td>
            </tr>

            <tr>
                <td>Address</td>
                <td>
                    <asp:TextBox ID="txtAddress" runat="server"
                        TextMode="MultiLine" Rows="3" CssClass="form-control" />
                </td>
            </tr>

            <tr>
                <td>Country</td>
                <td>
                    <asp:DropDownList ID="ddlCountry" runat="server"
                        CssClass="form-control"
                        AutoPostBack="true"
                        OnSelectedIndexChanged="ddlCountry_SelectedIndexChanged">
                    </asp:DropDownList>
                </td>
            </tr>

            <tr>
                <td>State</td>
                <td>
                    <asp:DropDownList ID="ddlState" runat="server" CssClass="form-control">
                    </asp:DropDownList>
                </td>
            </tr>

            <tr>
                <td>Email</td>
                <td><asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" /></td>
            </tr>

            <tr>
                <td>Contact No</td>
                <td><asp:TextBox ID="txtContact" runat="server" CssClass="form-control" /></td>
            </tr>

            <tr>
                <td colspan="2" class="text-center">
                    <asp:Button ID="btnSave" runat="server"
                        Text="Save / Update"
                        CssClass="btn btn-success"
                        OnClick="btnSave_Click" />

                    <asp:Button ID="btnClear" runat="server"
                        Text="Clear"
                        CssClass="btn btn-secondary ms-2"
                        OnClick="btnClear_Click" />
                </td>
            </tr>
        </table>

        <hr />

        <!-- GRID (FORM-BASED EDIT + DELETE) -->
        <asp:GridView ID="gvStudent" runat="server"
            AutoGenerateColumns="False"
            CssClass="table table-striped"
            DataKeyNames="StudentId"
            OnRowEditing="gvStudent_RowEditing"
            OnRowDeleting="gvStudent_RowDeleting">

            <Columns>
                <asp:BoundField DataField="FirstName" HeaderText="First Name" />
                <asp:BoundField DataField="LastName" HeaderText="Last Name" />
                <asp:BoundField DataField="CountryName" HeaderText="Country" />
                <asp:BoundField DataField="StateName" HeaderText="State" />

                <asp:TemplateField HeaderText="Action">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkEdit"
                            runat="server"
                            Text="Edit"
                            CommandName="Edit"
                            CssClass="btn btn-sm btn-primary" />

                        <asp:LinkButton ID="lnkDelete"
                            runat="server"
                            Text="Delete"
                            CommandName="Delete"
                            CssClass="btn btn-sm btn-danger"
                            OnClientClick="return confirm('Are you sure?');" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>

        </asp:GridView>

    </div>

</asp:Content>
