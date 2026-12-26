using System;
using System.Collections.Generic;
using System.Linq;using static Monsajem_Incs.Collection.Array.Extentions;using Monsajem_Incs.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Monsajem_Incs.HttpService.NewHttpService.JavaScript
{
    public class Storage :
        Ref_js
    {
        public void SetItem(String_js Key,String_js Value)
        {
            js.SendJS(HowGet + $".setItem({Key.HowGet},{Value.HowGet});");
        }
        public String_js GetItem(String_js Key)
        {
            return new String_js()
            {
                HowGet = this.HowGet + ".getItem(" + Key.HowGet + ")"
            };
        }
        public void RemoveItem(String_js Key)
        {
            js.SendJS(HowGet + $".removeItem({Key.HowGet});");
        }
        public Bool_js Contains(String_js Key)
        {
            return new Bool_js()
            {
                HowGet = GetItem(Key).HowGet + "!=null"
            };
        }
        public String_js Key(Number_js Index)
        {
            return new String_js()
            {
                HowGet = this.HowGet + $".key({Index.HowGet})"
            };
        }
        public new void Clear()
        {
            js.SendJS(HowGet + $".clear();");
        }
        public Number_js length()
        {
            return new Number_js()
            {
                HowGet = this.HowGet + ".length"
            };
        }

        public void ClearScripts()
        {
            js.SendJS("while (" + HowGet + ".scripts.length > 0) { " + HowGet + ".scripts[0].outerHTML = ''; };");
        }
    }
}
