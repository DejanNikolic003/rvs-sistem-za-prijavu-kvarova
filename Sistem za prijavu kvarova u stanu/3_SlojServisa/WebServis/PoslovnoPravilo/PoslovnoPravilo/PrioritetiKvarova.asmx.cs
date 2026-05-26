using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
//
using System.Data; 

namespace PoslovnoPravilo
{
    /// <summary>
    /// Summary description for Service1
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class PrioritetiKvarova : System.Web.Services.WebService
    {

        [WebMethod]
        public DataSet UcitajPrioritete()
        {
            DataSet prioriteti = new DataSet();
            prioriteti.ReadXml(Server.MapPath("~/") + "XML/PrioritetiKvarova.XML");

            return prioriteti;
        }

        [WebMethod]
        public string DajPrioritet(string pomVrstaKvara)
        {
            string prioritet = "STANDARDNO";

            DataSet prioriteti = this.UcitajPrioritete();

            DataRow[] result = prioriteti.Tables[0]
                .Select("VrstaKvara='" + pomVrstaKvara + "'");


            if (result.Length > 0)
            {
                prioritet = result[0]["Prioritet"].ToString();
            }

            return prioritet;
        }


    }
}