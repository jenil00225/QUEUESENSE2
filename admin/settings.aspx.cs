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

        settings_bl st;
        content_bl cms;
        DataSet ds;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                loadSettings();
                loadAboutCms();
                loadHowCms();
            }
        }

        void loadSettings()
        {
            st = new settings_bl();
            st.getcon();
            ds = st.select();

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
            cms = new content_bl();
            cms.getcon();
            DataSet dsA = cms.selectAbout();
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
            cms = new content_bl();
            cms.getcon();
            DataSet dsH = cms.selectHowHeader();
            if (dsH.Tables.Count > 0 && dsH.Tables[0].Rows.Count > 0)
            {
                DataRow r = dsH.Tables[0].Rows[0];
                txtHowBadge.Text = r["BadgeText"].ToString();
                txtHowTitle.Text = r["Title"].ToString();
                txtHowDesc.Text = r["Description"].ToString();
                txtHowCtaTitle.Text = r["CtaTitle"].ToString();
                txtHowCtaDesc.Text = r["CtaDescription"].ToString();
            }

            GridViewSteps.DataSource = cms.selectHowSteps();
            GridViewSteps.DataBind();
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

            st = new settings_bl();
            st.getcon();
            st.update(pName, email, lowPct, modPct, prefix, chkAutoNotifs.Checked, chkAllowReg.Checked);

            lblMsg.Text = "Platform settings saved to SQL database successfully!";
            loadSettings();
        }

        protected void btnResetDefaults_Click(object sender, EventArgs e)
        {
            st = new settings_bl();
            st.getcon();
            st.resetDefaults();
            lblMsg.Text = "Settings reset to default values.";
            loadSettings();
        }

        protected void btnSaveAbout_Click(object sender, EventArgs e)
        {
            cms = new content_bl();
            cms.getcon();
            cms.updateAbout(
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
            lblAboutMsg.Text = "About Us page updated! Public about.aspx now shows these changes.";
        }

        protected void btnSaveHowHeader_Click(object sender, EventArgs e)
        {
            cms = new content_bl();
            cms.getcon();
            cms.updateHowHeader(
                txtHowBadge.Text.Trim(),
                txtHowTitle.Text.Trim(),
                txtHowDesc.Text.Trim(),
                txtHowCtaTitle.Text.Trim(),
                txtHowCtaDesc.Text.Trim()
            );
            lblHowMsg.Text = "How It Works header & CTA updated! Public how-it-works.aspx now shows these changes.";
        }

        protected void btnSaveStep_Click(object sender, EventArgs e)
        {
            int stepNo = 1;
            int.TryParse(txtStepNo.Text.Trim(), out stepNo);
            if (stepNo <= 0) stepNo = 1;

            cms = new content_bl();
            cms.getcon();

            if (btnSaveStep.Text == "Update Step" && ViewState["stepId"] != null)
            {
                cms.updateHowStep(
                    Convert.ToInt32(ViewState["stepId"]),
                    stepNo,
                    txtStepTag.Text.Trim(),
                    txtStepTitle.Text.Trim(),
                    txtStepDesc.Text.Trim(),
                    ddlStepColor.SelectedValue
                );
                lblHowMsg.Text = "Workflow step updated!";
                btnSaveStep.Text = "Add Step";
                ViewState["stepId"] = null;
            }
            else
            {
                cms.insertHowStep(
                    stepNo,
                    txtStepTag.Text.Trim(),
                    txtStepTitle.Text.Trim(),
                    txtStepDesc.Text.Trim(),
                    ddlStepColor.SelectedValue
                );
                lblHowMsg.Text = "New workflow step added to how-it-works.aspx!";
            }

            txtStepNo.Text = "";
            txtStepTag.Text = "";
            txtStepTitle.Text = "";
            txtStepDesc.Text = "";
            loadHowCms();
        }

        protected void GridViewSteps_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            cms = new content_bl();
            cms.getcon();
            int id = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "cmd_edt_step")
            {
                DataSet dsStep = cms.selectHowStepById(id);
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
                cms.deleteHowStep(id);
                lblHowMsg.Text = "Workflow step deleted from how-it-works.aspx.";
                loadHowCms();
            }
        }
    }
}
