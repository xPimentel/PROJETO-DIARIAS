using System;
using System.Data;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Xml.Linq;
using System.Text;
using System.Collections;
using System.DirectoryServices;

/// <summary>
/// Summary description for LdapAutentications
/// </summary>
/// 
namespace FormsAuth
{
    public class LdapAuthentication
    {
        private string _path;
        private string _filterAttribute;
        private DirectoryEntry entry;
        private string domainAndUsername;
        private string _pwd;


        public LdapAuthentication(string path)
        {
            _path = path;
        }

        public bool IsAuthenticated(string domain, string username, string pwd)
        {
            domainAndUsername = domain + @"\" + username;
            _pwd = pwd;
            entry = new DirectoryEntry(_path, domainAndUsername, pwd);

            try
            {
                //Bind to the native AdsObject to force authentication.
                object obj = entry.NativeObject;

                DirectorySearcher search = new DirectorySearcher(entry);

                search.Filter = "(SAMAccountName=" + username + ")";
                search.PropertiesToLoad.Add("cn");
                SearchResult result = search.FindOne();

                if (null == result)
                {
                    return false;
                }

                //Update the new path to the user in the directory.
                _path = result.Path;
                _filterAttribute = (string)result.Properties["cn"][0];
            }
            catch (Exception)
            {
                return false;
            }

            return true;
        }

        public string GetGroups()
        {
            DirectorySearcher search = new DirectorySearcher(_path);
            search.Filter = "(cn=" + _filterAttribute + ")";
            search.PropertiesToLoad.Add("memberOf");
            StringBuilder groupNames = new StringBuilder();

            try
            {
                SearchResult result = search.FindOne();
                int propertyCount = result.Properties["memberOf"].Count;
                string dn;
                int equalsIndex, commaIndex;

                for (int propertyCounter = 0; propertyCounter < propertyCount; propertyCounter++)
                {
                    dn = (string)result.Properties["memberOf"][propertyCounter];
                    equalsIndex = dn.IndexOf("=", 1);
                    commaIndex = dn.IndexOf(",", 1);
                    if (-1 == equalsIndex)
                    {
                        return null;
                    }
                    groupNames.Append(dn.Substring((equalsIndex + 1), (commaIndex - equalsIndex) - 1));
                    groupNames.Append("|");
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error obtaining group names. " + ex.Message);
            }
            return groupNames.ToString();
        }



        public String getUsuario()
        {
            string resposta = "";
            string valor = "";
            string DisplayName = "";
            entry = new DirectoryEntry(_path, domainAndUsername, _pwd);

            //Nome 
            try
            {
                valor = entry.Properties["DisplayName"].Value.ToString();
            }
            catch (Exception ex)
            {
                valor = ex.Message;
            }
            resposta += valor + "|";
            DisplayName = valor;


            //usuario
            try
            {
                valor = entry.Properties["samAccountName"].Value.ToString();
            }
            catch (Exception ex)
            {
                valor = ex.Message;
            }
            resposta += valor + "|";

            //Gerencia / Subgerencia
            try
            {
                valor = entry.Properties["Description"].Value.ToString();
            }
            catch (Exception ex)
            {
                valor = ex.Message;
            }
            resposta += valor + "|";

            //setor
            /* try
             {
                 valor = entry.Properties["physicalDeliveryOfficeName"].Value.ToString();
             }
             catch (Exception ex)
             {
                 valor = ex.Message;
             }
             resposta += "<physicalDeliveryOfficeName>" + valor + "</physicalDeliveryOfficeName>";*/


            //Titulo ou cargo
            try
            {
                valor = entry.Properties["title"].Value.ToString();
            }
            catch (Exception ex)
            {
                valor = ex.Message;
            }
            resposta += valor + "|";

            //departamento - esta sendo usado para (empresa+matricula) 
            try
            {
                valor = entry.Properties["department"].Value.ToString();
            }
            catch (Exception ex)
            {
                valor = ex.Message;
            }
            resposta += valor + "|";

            //Telefone / ramal - esta sendo usado para (empresa+matricula) 
            try
            {
                valor = entry.Properties["telephoneNumber"].Value.ToString();
            }
            catch (Exception ex)
            {
                valor = ex.Message;
            }
            resposta += valor + "|";

            //companhia
            /*  try
              {
                  valor = entry.Properties["company"].Value.ToString();
              }
              catch (Exception ex)
              {
                  valor = ex.Message;
              }
              resposta += "<Company>" + valor + "</Company>";*/

            //email
            try
            {
                valor = entry.Properties["mail"].Value.ToString();
            }
            catch (Exception ex)
            {
                valor = ex.Message + "  -  ";
                try
                {
                    //valor = getMailContactXml(_path, DisplayName).GetElementsByTagName("mail").Item(0).InnerText;
                }
                catch (Exception ex1)
                {
                    valor += ex1.Message;
                }
            }
            resposta += valor;

            //
            /* try
             {
                 valor = entry.Properties["whenCreated"].Value.ToString();
             }
             catch (Exception ex)
             {
                 valor = ex.Message;
             }
             resposta += "<whenCreated>" + valor + "</whenCreated>";


             //
             try
             {
                 valor = entry.Properties["whenChanged"].Value.ToString();
             }
             catch (Exception ex)
             {
                 valor = ex.Message;
             }
             resposta += "<whenChanged>" + valor + "</whenChanged>";


             //
             try
             {
                 valor = entry.Properties["wWWHomePage"].Value.ToString();
             }
             catch (Exception ex)
             {
                 valor = ex.Message;
             }
             resposta += "<wWWHomePage>" + valor + "</wWWHomePage>";


             //grupos
             string grupos = "";
             foreach (string groupName in entry.Properties["memberOf"])
             {
                 int inicio = groupName.IndexOf("CN=") + 3;
                 int fim = groupName.IndexOf(",OU") - inicio;
                 try
                 {
                     valor = groupName.Substring(inicio, fim);
                 }
                 catch (Exception ex)
                 {
                     valor = ex.Message;
                 }
                 grupos += "<Grupo>" + valor + "</Grupo>";
             }
             resposta += "<Grupos>" + grupos + "</Grupos>";*/
            //resposta += "</Usuario>";
            return resposta;
        }




    }
}
