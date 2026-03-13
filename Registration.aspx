  <%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Registration.aspx.cs" Inherits="RegistrationForm.Registration" %>

<!DOCTYPE html>

<html>
<head runat="server">
<title>Registration Form</title>

<link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet">
<link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.0/css/all.min.css">

<style>

body{
background: linear-gradient(135deg,#4facfe,#00f2fe);
min-height:100vh;
display:flex;
align-items:center;
justify-content:center;
}

.form-box{
width:650px;
padding:35px;
background:white;
border-radius:15px;
box-shadow:0px 10px 30px rgba(0,0,0,0.2);
}

h2{
text-align:center;
margin-bottom:25px;
font-weight:700;
}

label{
font-weight:600;
}

.btn-primary{
padding:10px 30px;
border-radius:30px;
font-size:18px;
}

</style>

</head>

<body>

<form id="form1" runat="server">

<div class="form-box">

<h2><i class="fa fa-user-plus"></i> Registration Form</h2>

<asp:ValidationSummary
ID="ValidationSummary1"
runat="server"
HeaderText="Please fix the following errors:"
CssClass="alert alert-danger"
/>

<!-- First Name -->

<div class="mb-3">
<label>First Name</label>

<asp:TextBox ID="txtFirstName" CssClass="form-control" runat="server"></asp:TextBox>

<asp:RequiredFieldValidator
ID="rfvFirstName"
runat="server"
ControlToValidate="txtFirstName"
ErrorMessage="First Name is required"
ForeColor="Red"/>

<asp:RegularExpressionValidator
ID="revFirstName"
runat="server"
ControlToValidate="txtFirstName"
ValidationExpression="^[a-zA-Z]+$"
ErrorMessage="Only letters allowed"
ForeColor="Red"/>

</div>

<!-- Last Name -->

<div class="mb-3">
<label>Last Name</label>

<asp:TextBox ID="txtLastName" CssClass="form-control" runat="server"></asp:TextBox>

<asp:RequiredFieldValidator
ID="rfvLastName"
runat="server"
ControlToValidate="txtLastName"
ErrorMessage="Last Name required"
ForeColor="Red"/>

<asp:RegularExpressionValidator
ID="revLastName"
runat="server"
ControlToValidate="txtLastName"
ValidationExpression="^[a-zA-Z]+$"
ErrorMessage="Only letters allowed"
ForeColor="Red"/>

</div>

<!-- Contact -->

<div class="mb-3">
<label>Contact</label>

<asp:TextBox ID="txtContact" CssClass="form-control" runat="server"></asp:TextBox>

<asp:RequiredFieldValidator
ID="rfvContact"
runat="server"
ControlToValidate="txtContact"
ErrorMessage="Contact required"
ForeColor="Red"/>

<asp:RegularExpressionValidator
ID="revContact"
runat="server"
ControlToValidate="txtContact"
ValidationExpression="^[0-9]{10}$"
ErrorMessage="Enter valid 10 digit number"
ForeColor="Red"/>

</div>

<!-- Email -->

<div class="mb-3">
<label>Email</label>

<asp:TextBox ID="txtEmail" CssClass="form-control" runat="server"></asp:TextBox>

<asp:RequiredFieldValidator
ID="rfvEmail"
runat="server"
ControlToValidate="txtEmail"
ErrorMessage="Email required"
ForeColor="Red"/>

<asp:RegularExpressionValidator
ID="revEmail"
runat="server"
ControlToValidate="txtEmail"
ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*.\w+([-.]\w+)*"
ErrorMessage="Invalid Email"
ForeColor="Red"/>

</div>

<!-- DOB -->

<div class="mb-3">
<label>Date Of Birth</label>

<asp:TextBox
ID="txtDOB"
runat="server"
CssClass="form-control"
TextMode="Date">
</asp:TextBox>

<asp:RequiredFieldValidator
ID="rfvDOB"
runat="server"
ControlToValidate="txtDOB"
ErrorMessage="DOB required"
ForeColor="Red"/>

</div>

<!-- Gender -->

<div class="mb-3">

<label>Gender</label><br/>

<asp:RadioButton ID="rbMale" runat="server" Text=" Male" GroupName="Gender"/>
<asp:RadioButton ID="rbFemale" runat="server" Text=" Female" GroupName="Gender"/>

<asp:CustomValidator
ID="cvGender"
runat="server"
ErrorMessage="Please select gender"
ForeColor="Red"
OnServerValidate="ValidateGender"/>

</div>

<!-- Address -->

<div class="mb-3">

<label>Address</label>

<asp:TextBox
ID="txtAddress"
runat="server"
TextMode="MultiLine"
Rows="3"
CssClass="form-control"></asp:TextBox>

<asp:RequiredFieldValidator
ID="rfvAddress"
runat="server"
ControlToValidate="txtAddress"
ErrorMessage="Address required"
ForeColor="Red"/>

</div>

<!-- Vaccinated -->

<div class="mb-3">

<label>Vaccinated</label><br/>

<asp:CheckBox
ID="chkVaccinated"
Text=" Yes"
AutoPostBack="true"
OnCheckedChanged="chkVaccinated_CheckedChanged"
runat="server"/>

</div>

<div class="mb-3">
<asp:FileUpload ID="FileUpload1" runat="server" Visible="false"/>
</div>

<div class="text-center">

<asp:Button
ID="btnSubmit"
Text="Register"
CssClass="btn btn-primary"
runat="server"
OnClick="btnSubmit_Click"/>

</div>

<br/>

<asp:Label ID="lblMessage" runat="server" CssClass="text-success"></asp:Label>
<asp:Label ID="lblNumber" runat="server"></asp:Label>
<asp:Label ID="lblLoop" runat="server"></asp:Label>
<asp:Label ID="lblWLoop" runat="server"></asp:Label>
<asp:Label ID="lblRef" runat="server"></asp:Label>
<asp:Label ID="lblArray" runat="server"></asp:Label>
<asp:Label ID="lblResult" runat="server"></asp:Label>

</div>
        <br/>

<asp:GridView 
ID="GridView1" 
runat="server" 
AutoGenerateColumns="False"
DataKeyNames="Id"
OnRowEditing="GridView1_RowEditing"
OnRowUpdating="GridView1_RowUpdating"
OnRowCancelingEdit="GridView1_RowCancelingEdit"
OnRowDeleting="GridView1_RowDeleting"
CssClass="table table-bordered">

<Columns>

<asp:BoundField DataField="Id" HeaderText="ID" ReadOnly="True"/>

<asp:BoundField DataField="FirstName" HeaderText="First Name"/>

<asp:BoundField DataField="LastName" HeaderText="Last Name"/>

<asp:BoundField DataField="Contact" HeaderText="Contact"/>

<asp:BoundField DataField="Email" HeaderText="Email"/>

<asp:BoundField DataField="DOB" HeaderText="DOB"/>

<asp:BoundField DataField="Gender" HeaderText="Gender"/>

<asp:BoundField DataField="Address" HeaderText="Address"/>

<asp:BoundField DataField="Vaccinated" HeaderText="Vaccinated"/>

<asp:CommandField 
ShowEditButton="true" 
ShowDeleteButton="true"
CausesValidation="false"/>

</Columns>

</asp:GridView>
<asp:HyperLink 
    ID="HyperLink1" 
    runat="server" 
    NavigateUrl="Welcome.aspx">
    Open Welcome Page
</asp:HyperLink>

    <asp:HiddenField ID="HiddenField1" runat="server" />

</form>


</body>
</html>
