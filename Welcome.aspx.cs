using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace RegistrationForm
{
    public partial class Welcome : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Session["username"] != null)
                {
                    lblUser.Text += "Session Value: " + Session["username"] + "<br/>";
                }

                if (Request.Cookies["username"] != null)
                {
                    lblUser.Text += "Cookie Value: " + Request.Cookies["username"].Value + "<br/>";
                }

                if (Request.QueryString["name"] != null)
                {
                    lblUser.Text += "Query String Value: " + Request.QueryString["name"] + "<br/>";
                }

                if (Application["TotalUsers"] != null)
                {
                    lblUser.Text += "Application Users: " + Application["TotalUsers"] + "<br/>";
                }

                if (Cache["username"] != null)
                {
                    lblUser.Text += "Cache Value: " + Cache["username"] + "<br/>";
                }
            }
        }
    }
}
