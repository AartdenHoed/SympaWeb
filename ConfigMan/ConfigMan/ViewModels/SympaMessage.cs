using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ConfigMan.ViewModels
{
    
    public class SympaMessage
    {
    public string Error { get { return "E"; } } 
    public string Warning { get { return "W"; } }
    public string Info { get { return "I"; } }
    public string Tekst { get; set; }
    public string Level { get; set; }
    public string Title { get; set; }

    public void Fill(string title, string lvl, string msg)
        {
        if (!String.IsNullOrEmpty(this.Tekst))
        {
            this.Tekst = msg.Replace("<", "(").Replace(">", ")");
        }
        this.Level = lvl;
        this.Title = title;
              

        }
    }

}
