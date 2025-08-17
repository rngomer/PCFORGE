using DataAccsesLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.DynamicData.ModelProviders;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PCFORGE.Adminpanel
{
    public partial class KullanıcıListele : System.Web.UI.Page
    {
        DataModel dm=new DataModel();
        protected void Page_Load(object sender, EventArgs e)
        {
            ListeDoldur();
        }

        protected void lv_kullanıcı_ItemCommand(object sender, ListViewCommandEventArgs e)
        {

        }
        public void ListeDoldur()
        {
            lv_kullanıcı.DataSource = dm.KullaniciListele();
            lv_kullanıcı.DataBind();
        }
    }
}