using System;
using System.Web.UI;

namespace QueueSense
{
    public partial class SiteMaster : MasterPage
    {
        /// <summary>
        /// Set this property from the content page's Page_Load to control which
        /// nav link is highlighted. Values match data-active used in original pages:
        /// "home", "explore", "compare", "how-it-works", "about"
        /// </summary>
        public string ActivePage { get; set; } = "";

        protected void Page_Load(object sender, EventArgs e)
        {
        }
    }
}
