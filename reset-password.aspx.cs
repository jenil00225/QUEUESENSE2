using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace QueueSense
{
    public partial class ResetPassword : Page
    {
        protected global::System.Web.UI.WebControls.TextBox txtNewPass;
        protected global::System.Web.UI.WebControls.TextBox txtConfirmPass;
        protected global::System.Web.UI.WebControls.Label lblMsg;

        protected void Page_Load(object sender, EventArgs e) { }

        protected void BtnReset_Click(object sender, EventArgs e)
        {
            string rawToken = (Request.QueryString["token"] ?? "").Trim();
            string newPass = (txtNewPass.Text ?? "").Trim();
            string confPass = (txtConfirmPass.Text ?? "").Trim();

            if (rawToken == "")
            {
                lblMsg.Text = "Invalid or missing reset token.";
                return;
            }
            if (newPass.Length < 6 || newPass != confPass)
            {
                lblMsg.Text = "Passwords must match and be at least 6 characters.";
                return;
            }

            string tokenHash = ForgotPassword.ComputeSha256(rawToken);
            string connStr = ConfigurationManager.ConnectionStrings["db"].ConnectionString;

            using (SqlConnection con = new SqlConnection(connStr))
            {
                con.Open();
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    try
                    {
                        SqlCommand cmdFind = new SqlCommand(
                            "SELECT TOP 1 Id, Role, Email FROM PasswordResetTokens WHERE TokenHash=@hash AND IsUsed=0 AND ExpiresAt > GETDATE()", con, tx);
                        cmdFind.Parameters.AddWithValue("@hash", tokenHash);
                        SqlDataAdapter da = new SqlDataAdapter(cmdFind);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        if (dt.Rows.Count == 0)
                        {
                            tx.Rollback();
                            lblMsg.Text = "This reset link is invalid, expired, or has already been used.";
                            return;
                        }

                        int tokenId = Convert.ToInt32(dt.Rows[0]["Id"]);
                        string role = dt.Rows[0]["Role"].ToString();
                        string email = dt.Rows[0]["Email"].ToString();
                        string newHash = business_bl.HashPassword(newPass);

                        string table = role == "business" ? "Business" : "Register";
                        SqlCommand cmdUpd = new SqlCommand(
                            "UPDATE " + table + " SET PasswordHash=@ph, Password='' WHERE LTRIM(RTRIM(LOWER(Email)))=LTRIM(RTRIM(LOWER(@eml)))", con, tx);
                        cmdUpd.Parameters.AddWithValue("@ph", newHash);
                        cmdUpd.Parameters.AddWithValue("@eml", email);
                        cmdUpd.ExecuteNonQuery();

                        SqlCommand cmdUse = new SqlCommand("UPDATE PasswordResetTokens SET IsUsed=1 WHERE Id=@id", con, tx);
                        cmdUse.Parameters.AddWithValue("@id", tokenId);
                        cmdUse.ExecuteNonQuery();

                        tx.Commit();
                        lblMsg.Text = "Password updated successfully! You can now sign in.";
                    }
                    catch
                    {
                        tx.Rollback();
                        lblMsg.Text = "Unable to reset password right now. Please try again.";
                    }
                }
            }
        }
    }
}
