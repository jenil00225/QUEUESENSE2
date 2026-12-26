using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace QueueSense.Admin
{
    public partial class Settings : Page
    {
        protected global::System.Web.UI.WebControls.Label lblUpdated;
        protected global::System.Web.UI.WebControls.TextBox txtPlatformName;
        protected global::System.Web.UI.WebControls.TextBox txtSupportEmail;
        protected global::System.Web.UI.WebControls.TextBox txtTokenPrefix;
        protected global::System.Web.UI.WebControls.TextBox txtLowMax;
        protected global::System.Web.UI.WebControls.TextBox txtModMax;
        protected global::System.Web.UI.WebControls.CheckBox chkAutoNotifs;
        protected global::System.Web.UI.WebControls.CheckBox chkAllowReg;
        protected global::System.Web.UI.WebControls.Label lblMsg;

        // About CMS Controls
        protected global::System.Web.UI.WebControls.Label lblAboutMsg;
        protected global::System.Web.UI.WebControls.TextBox txtAboutBadge;
        protected global::System.Web.UI.WebControls.TextBox txtAboutTitle;
        protected global::System.Web.UI.WebControls.TextBox txtAboutDesc;
        protected global::System.Web.UI.WebControls.TextBox txtP1Title;
        protected global::System.Web.UI.WebControls.TextBox txtP1Desc;
        protected global::System.Web.UI.WebControls.TextBox txtP2Title;
        protected global::System.Web.UI.WebControls.TextBox txtP2Desc;
        protected global::System.Web.UI.WebControls.TextBox txtP3Title;
        protected global::System.Web.UI.WebControls.TextBox txtP3Desc;
        protected global::System.Web.UI.WebControls.TextBox txtProjTitle;
        protected global::System.Web.UI.WebControls.TextBox txtProjGuide;
        protected global::System.Web.UI.WebControls.TextBox txtDepartment;
        protected global::System.Web.UI.WebControls.TextBox txtTechStack;

        // How It Works CMS Controls
        protected global::System.Web.UI.WebControls.Label lblHowMsg;
        protected global::System.Web.UI.WebControls.TextBox txtHowBadge;
        protected global::System.Web.UI.WebControls.TextBox txtHowTitle;
        protected global::System.Web.UI.WebControls.TextBox txtHowDesc;
        protected global::System.Web.UI.WebControls.TextBox txtHowCtaTitle;
        protected global::System.Web.UI.WebControls.TextBox txtHowCtaDesc;
        protected global::System.Web.UI.WebControls.TextBox txtStepNo;
        protected global::System.Web.UI.WebControls.TextBox txtStepTag;
        protected global::System.Web.UI.WebControls.TextBox txtStepTitle;
        protected global::System.Web.UI.WebControls.DropDownList ddlStepColor;
        protected global::System.Web.UI.WebControls.TextBox txtStepDesc;
        protected global::System.Web.UI.WebControls.Button btnSaveStep;
        protected global::System.Web.UI.WebControls.GridView GridViewSteps;
        protected global::System.Web.UI.WebControls.Button btnRefreshAudit;
        protected global::System.Web.UI.WebControls.GridView GridViewAuditLogs;

        admin_bl adm;
        DataSet ds;

        protected void Page_Init(object sender, EventArgs e)
        {
            app_security.ApplyCsrfProtection(this);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                loadSettings();
                loadAboutCms();
                loadHowCms();
                loadAuditLogs();
            }
        }

        void loadSettings()
        {
            adm = new admin_bl();
            ds = adm.GetSettings();

            if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                DataRow r = ds.Tables[0].Rows[0];
                txtPlatformName.Text = r["PlatformName"].ToString();
                txtSupportEmail.Text = r["SupportEmail"].ToString();
                txtTokenPrefix.Text = r["TokenPrefix"].ToString();
                txtLowMax.Text = r["LowCrowdMaxPct"].ToString();
                txtModMax.Text = r["ModerateCrowdMaxPct"].ToString();
                chkAutoNotifs.Checked = Convert.ToBoolean(r["AutoNotifications"]);
                chkAllowReg.Checked = Convert.ToBoolean(r["AllowRegistrations"]);
                lblUpdated.Text = "Last Updated: " + Convert.ToDateTime(r["UpdatedAt"]).ToString("dd MMM yyyy, hh:mm tt");
            }
        }

        void loadAboutCms()
        {
            adm = new admin_bl();
            DataSet dsA = adm.GetAboutPage();
            if (dsA.Tables.Count > 0 && dsA.Tables[0].Rows.Count > 0)
            {
                DataRow r = dsA.Tables[0].Rows[0];
                txtAboutBadge.Text = r["BadgeText"].ToString();
                txtAboutTitle.Text = r["Title"].ToString();
                txtAboutDesc.Text = r["Description"].ToString();
                txtP1Title.Text = r["Pillar1Title"].ToString();
                txtP1Desc.Text = r["Pillar1Desc"].ToString();
                txtP2Title.Text = r["Pillar2Title"].ToString();
                txtP2Desc.Text = r["Pillar2Desc"].ToString();
                txtP3Title.Text = r["Pillar3Title"].ToString();
                txtP3Desc.Text = r["Pillar3Desc"].ToString();
                txtProjTitle.Text = r["ProjectTitle"].ToString();
                txtProjGuide.Text = r["ProjectGuide"].ToString();
                txtDepartment.Text = r["Department"].ToString();
                txtTechStack.Text = r["TechStack"].ToString();
            }
        }

        void loadHowCms()
        {
            adm = new admin_bl();
            DataSet dsH = adm.GetHowItWorksHeader();
            if (dsH.Tables.Count > 0 && dsH.Tables[0].Rows.Count > 0)
            {
                DataRow r = dsH.Tables[0].Rows[0];
                txtHowBadge.Text = r["BadgeText"].ToString();
                txtHowTitle.Text = r["Title"].ToString();
                txtHowDesc.Text = r["Description"].ToString();
                txtHowCtaTitle.Text = r["CtaTitle"].ToString();
                txtHowCtaDesc.Text = r["CtaDescription"].ToString();
            }

            GridViewSteps.DataSource = adm.GetHowItWorksSteps();
            GridViewSteps.DataBind();
        }

        void loadAuditLogs()
        {
            GridViewAuditLogs.DataSource = app_security.GetAuditLogs(100);
            GridViewAuditLogs.DataBind();
        }

        protected void btnRefreshAudit_Click(object sender, EventArgs e)
        {
            loadAuditLogs();
        }

        protected void btnSaveSettings_Click(object sender, EventArgs e)
        {
            int lowPct = 50;
            int modPct = 80;
            int.TryParse(txtLowMax.Text.Trim(), out lowPct);
            int.TryParse(txtModMax.Text.Trim(), out modPct);

            if (lowPct < 10) lowPct = 10;
            if (lowPct > 90) lowPct = 90;
            if (modPct <= lowPct) modPct = Math.Min(100, lowPct + 10);

            string prefix = string.IsNullOrWhiteSpace(txtTokenPrefix.Text) ? "T-" : txtTokenPrefix.Text.Trim();
            string pName = string.IsNullOrWhiteSpace(txtPlatformName.Text) ? "QueueSense" : txtPlatformName.Text.Trim();
            string email = string.IsNullOrWhiteSpace(txtSupportEmail.Text) ? "admin@queuesense.io" : txtSupportEmail.Text.Trim();

            if (!app_security.IsValidEmail(email))
            {
                lblMsg.CssClass = "block text-xs font-semibold text-rose-700 pt-1";
                lblMsg.Text = "Please enter a valid Support Email address.";
                return;
            }

            adm = new admin_bl();
            adm.UpdateSettings(pName, email, lowPct, modPct, prefix, chkAutoNotifs.Checked, chkAllowReg.Checked);

            app_security.LogAudit("admin", app_security.GetSessionString("unm"), "SettingsUpdated", "Settings", "1",
                "LowMax=" + lowPct + ", ModMax=" + modPct + ", Prefix=" + prefix + ", AllowReg=" + chkAllowReg.Checked);

            lblMsg.CssClass = "block text-xs font-semibold text-emerald-700 pt-1";
            lblMsg.Text = "Platform settings saved to SQL database successfully!";
            loadSettings();
            loadAuditLogs();
        }

        protected void btnResetDefaults_Click(object sender, EventArgs e)
        {
            adm = new admin_bl();
            adm.ResetSettingsDefaults();
            app_security.LogAudit("admin", app_security.GetSessionString("unm"), "SettingsResetDefaults", "Settings", "1", "Reset platform settings to defaults.");
            lblMsg.CssClass = "block text-xs font-semibold text-emerald-700 pt-1";
            lblMsg.Text = "Settings reset to default values.";
            loadSettings();
            loadAuditLogs();
        }

        protected void btnSaveAbout_Click(object sender, EventArgs e)
        {
            adm = new admin_bl();
            adm.UpdateAboutPage(
                txtAboutBadge.Text.Trim(),
                txtAboutTitle.Text.Trim(),
                txtAboutDesc.Text.Trim(),
                txtP1Title.Text.Trim(),
                txtP1Desc.Text.Trim(),
                txtP2Title.Text.Trim(),
                txtP2Desc.Text.Trim(),
                txtP3Title.Text.Trim(),
                txtP3Desc.Text.Trim(),
                txtProjTitle.Text.Trim(),
                txtProjGuide.Text.Trim(),
                txtDepartment.Text.Trim(),
                txtTechStack.Text.Trim()
            );
            app_security.LogAudit("admin", app_security.GetSessionString("unm"), "AboutCmsUpdated", "AboutPage", "1", "Updated public About page content.");
            lblAboutMsg.Text = "About Us page updated! Public about.aspx now shows these changes.";
            loadAuditLogs();
        }

        protected void btnSaveHowHeader_Click(object sender, EventArgs e)
        {
            adm = new admin_bl();
            adm.UpdateHowItWorksHeader(
                txtHowBadge.Text.Trim(),
                txtHowTitle.Text.Trim(),
                txtHowDesc.Text.Trim(),
                txtHowCtaTitle.Text.Trim(),
                txtHowCtaDesc.Text.Trim()
            );
            app_security.LogAudit("admin", app_security.GetSessionString("unm"), "HowHeaderCmsUpdated", "HowItWorksPage", "1", "Updated public How It Works header.");
            lblHowMsg.Text = "How It Works header & CTA updated! Public how-it-works.aspx now shows these changes.";
            loadAuditLogs();
        }

        protected void btnSaveStep_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtStepTitle.Text) || string.IsNullOrWhiteSpace(txtStepDesc.Text))
            {
                lblHowMsg.CssClass = "block text-xs font-semibold text-rose-700";
                lblHowMsg.Text = "Step Title and Step Description are required.";
                return;
            }

            int stepNo = 1;
            int.TryParse(txtStepNo.Text.Trim(), out stepNo);
            if (stepNo <= 0) stepNo = 1;

            adm = new admin_bl();
            string adminEmail = app_security.GetSessionString("unm");

            if (btnSaveStep.Text == "Update Step" && ViewState["stepId"] != null)
            {
                int sid = Convert.ToInt32(ViewState["stepId"]);
                adm.UpdateHowItWorksStep(
                    sid,
                    stepNo,
                    txtStepTag.Text.Trim(),
                    txtStepTitle.Text.Trim(),
                    txtStepDesc.Text.Trim(),
                    ddlStepColor.SelectedValue
                );
                app_security.LogAudit("admin", adminEmail, "HowStepUpdated", "HowItWorksSteps", sid.ToString(), "Updated step #" + stepNo + ": " + txtStepTitle.Text.Trim());
                lblHowMsg.CssClass = "block text-xs font-semibold text-emerald-700";
                lblHowMsg.Text = "Workflow step updated!";
                btnSaveStep.Text = "Add Step";
                ViewState["stepId"] = null;
            }
            else
            {
                adm.AddHowItWorksStep(
                    stepNo,
                    txtStepTag.Text.Trim(),
                    txtStepTitle.Text.Trim(),
                    txtStepDesc.Text.Trim(),
                    ddlStepColor.SelectedValue
                );
                app_security.LogAudit("admin", adminEmail, "HowStepAdded", "HowItWorksSteps", stepNo.ToString(), "Added step #" + stepNo + ": " + txtStepTitle.Text.Trim());
                lblHowMsg.CssClass = "block text-xs font-semibold text-emerald-700";
                lblHowMsg.Text = "New workflow step added to how-it-works.aspx!";
            }

            txtStepNo.Text = "";
            txtStepTag.Text = "";
            txtStepTitle.Text = "";
            txtStepDesc.Text = "";
            loadHowCms();
            loadAuditLogs();
        }

        protected void GridViewSteps_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            adm = new admin_bl();
            int id = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "cmd_edt_step")
            {
                DataSet dsStep = adm.GetHowItWorksStepById(id);
                if (dsStep.Tables.Count > 0 && dsStep.Tables[0].Rows.Count > 0)
                {
                    DataRow r = dsStep.Tables[0].Rows[0];
                    ViewState["stepId"] = id;
                    txtStepNo.Text = r["StepNumber"].ToString();
                    txtStepTag.Text = r["TagText"].ToString();
                    txtStepTitle.Text = r["StepTitle"].ToString();
                    txtStepDesc.Text = r["StepDescription"].ToString();
                    string col = r["BadgeColor"].ToString();
                    if (ddlStepColor.Items.FindByValue(col) != null)
                    {
                        ddlStepColor.SelectedValue = col;
                    }
                    btnSaveStep.Text = "Update Step";
                }
            }
            else if (e.CommandName == "cmd_del_step")
            {
                adm.DeleteHowItWorksStep(id);
                app_security.LogAudit("admin", app_security.GetSessionString("unm"), "HowStepDeleted", "HowItWorksSteps", id.ToString(), "Deleted workflow step.");
                lblHowMsg.CssClass = "block text-xs font-semibold text-emerald-700";
                lblHowMsg.Text = "Workflow step deleted from how-it-works.aspx.";
                loadHowCms();
                loadAuditLogs();
            }
        }
    }
}
