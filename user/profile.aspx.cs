using System;
using System.Data;
using System.Drawing;
using System.Web;
using System.Web.UI;

namespace QueueSense.User
{
    public partial class Profile : Page
    {
        protected void Page_Init(object sender, EventArgs e)
        {
            security_email_helper.BindPageSecurity(this);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                fillText();
            }
        }

        int getSessionUserId()
        {
            if (Session["uid"] != null)
            {
                int uid;
                if (int.TryParse(Session["uid"].ToString(), out uid) && uid > 0) return uid;
            }
            string email = Session["unm"] as string ?? "";
            if (!string.IsNullOrEmpty(email))
            {
                var reg = new register_bl();
                DataSet ds = reg.selectbyEmail(email);
                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    int uid = Convert.ToInt32(ds.Tables[0].Rows[0]["Id"]);
                    Session["uid"] = uid;
                    return uid;
                }
            }
            return 0;
        }

        void fillText()
        {
            int userId = getSessionUserId();
            if (userId <= 0)
            {
                Response.Redirect("~/login.aspx", true);
                return;
            }

            var regi = new register_bl();
            DataSet ds = regi.selectbyId(userId);
            if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
            {
                Response.Redirect("~/login.aspx", true);
                return;
            }

            DataRow row = ds.Tables[0].Rows[0];
            txtnm.Text = row["Name"].ToString();
            txteml.Text = row["Email"].ToString();
            txtmbl.Text = row["Phone"].ToString();

            string status = row.Table.Columns.Contains("AccountStatus") && row["AccountStatus"] != DBNull.Value
                ? row["AccountStatus"].ToString().Trim() : "Active";
            lblAccountStatus.Text = HttpUtility.HtmlEncode(status);

            bool isDemo = row.Table.Columns.Contains("IsDemo") && row["IsDemo"] != DBNull.Value && Convert.ToBoolean(row["IsDemo"]);
            lblDemoBadge.Visible = isDemo;

            string imgPath = row["Image"] != DBNull.Value ? row["Image"].ToString().Trim() : "";
            ViewState["img"] = imgPath;
            if (security_email_helper.IsSafeRelativeImagePath(imgPath))
            {
                imgProfile.ImageUrl = "~/" + imgPath;
                imgProfile.Visible = true;
            }
            else
            {
                imgProfile.Visible = false;
            }

            Session["name"] = txtnm.Text;
            Session["unm"] = txteml.Text;
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (!security_email_helper.ValidateCsrf(this))
            {
                ShowMsg(lblMsg, "Security verification failed. Please refresh.", false);
                return;
            }

            int userId = getSessionUserId();
            if (userId <= 0)
            {
                Response.Redirect("~/login.aspx", true);
                return;
            }

            string imgPath = ViewState["img"] != null ? ViewState["img"].ToString() : "";
            if (flpimg.HasFile)
            {
                string savedPath;
                string uploadErr;
                if (!security_email_helper.ValidateAndSaveImage(flpimg.PostedFile, Server, out savedPath, out uploadErr))
                {
                    ShowMsg(lblMsg, uploadErr, false);
                    return;
                }
                imgPath = savedPath;
            }

            var regi = new register_bl();
            string err;
            if (!regi.updateProfile(userId, txtnm.Text, txteml.Text, txtmbl.Text, imgPath, out err))
            {
                ShowMsg(lblMsg, err, false);
                return;
            }

            Session["unm"] = txteml.Text.Trim().ToLowerInvariant();
            Session["name"] = txtnm.Text.Trim();

            var notif = new notification_bl();
            notif.insertForUser(Session["unm"].ToString(), Session["name"].ToString(), "Profile Updated", "Your profile information was updated successfully.", "info");

            ShowMsg(lblMsg, "Profile updated successfully!", true);
            fillText();
        }

        protected void btnChangePass_Click(object sender, EventArgs e)
        {
            if (!security_email_helper.ValidateCsrf(this))
            {
                ShowMsg(lblPassMsg, "Security verification failed. Please refresh.", false);
                return;
            }

            int userId = getSessionUserId();
            if (userId <= 0)
            {
                Response.Redirect("~/login.aspx", true);
                return;
            }

            string curPass = txtCurrentPass.Text ?? "";
            string newPass = txtNewPass.Text ?? "";
            string cfmPass = txtConfirmPass.Text ?? "";

            if (string.IsNullOrEmpty(curPass))
            {
                ShowMsg(lblPassMsg, "Please enter your current password.", false);
                return;
            }
            if (newPass != cfmPass)
            {
                ShowMsg(lblPassMsg, "New password and confirmation do not match.", false);
                return;
            }

            var regi = new register_bl();
            string err;
            if (!regi.changeUserPassword(userId, curPass, newPass, out err))
            {
                ShowMsg(lblPassMsg, err, false);
                return;
            }

            txtCurrentPass.Text = "";
            txtNewPass.Text = "";
            txtConfirmPass.Text = "";
            ShowMsg(lblPassMsg, "Password updated successfully!", true);
        }

        private void ShowMsg(System.Web.UI.WebControls.Label lbl, string message, bool ok)
        {
            lbl.Text = HttpUtility.HtmlEncode(message);
            lbl.ForeColor = ok ? Color.FromArgb(4, 120, 87) : Color.FromArgb(185, 28, 28);
        }
    }
}
