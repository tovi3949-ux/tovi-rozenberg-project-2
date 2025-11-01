using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace project2
{
        internal class HtmlHelper
        {
            private readonly static HtmlHelper _instance = new HtmlHelper();
            public static HtmlHelper instance =>  _instance;
            public string[] HtmlTags { get; } 
            public string[] HtmlVoidTags { get;  } 
            private HtmlHelper()
            {
                HtmlTags = JsonSerializer.Deserialize<string[]>(File.ReadAllText("HtmlTags.json"));
                HtmlVoidTags = JsonSerializer.Deserialize<string[]>(File.ReadAllText("HtmlVoidTags.json"));

            }
        }
}
