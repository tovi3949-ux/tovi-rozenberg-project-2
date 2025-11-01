using project2;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HtmlSerializer
{
    public class Selector
    {
        public string TagName { get; set; }
        public string Id { get; set; }
        public List<string> Classes { get; set; } = new();
        public Selector Parent { get; set; }
        public Selector Child { get; set; }

        public static Selector Parse(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                throw new ArgumentException("Query cannot be empty");

            var parts = query.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            Selector root = new Selector();
            Selector current = root;

            foreach (var part in parts)
            {
                var selector = new Selector();
                string temp = part;

                // ניתוח לפי '#'
                var idSplit = temp.Split('#');
                if (idSplit.Length > 1)
                {
                    temp = idSplit[0]; // החלק לפני ה-#
                    var afterId = idSplit[1]; // החלק אחרי ה-#

                    // אם יש נקודה אחרי ה-id, נפריד
                    var idParts = afterId.Split('.');
                    selector.Id = idParts[0];

                    // אם יש classes אחרי ה-id, נוסיף אותם
                    if (idParts.Length > 1)
                    {
                        selector.Classes.AddRange(idParts.Skip(1));
                    }
                }

                // ניתוח לפי '.' (רק מה שנשאר ב-temp)
                var classSplit = temp.Split('.', StringSplitOptions.RemoveEmptyEntries);
                if (classSplit.Length > 1)
                {
                    // יש tag name ו-classes
                    if (!string.IsNullOrEmpty(classSplit[0]))
                    {
                        var lower = classSplit[0].ToLower();
                        if (HtmlHelper.instance.HtmlTags.Contains(lower) ||
                            HtmlHelper.instance.HtmlVoidTags.Contains(lower))
                        {
                            selector.TagName = classSplit[0];
                        }
                    }
                    selector.Classes.AddRange(classSplit.Skip(1));
                }
                else if (classSplit.Length == 1)
                {
                    // רק tag name (בלי classes)
                    var maybeTag = classSplit[0];
                    if (!string.IsNullOrEmpty(maybeTag))
                    {
                        var lower = maybeTag.ToLower();
                        if (HtmlHelper.instance.HtmlTags.Contains(lower) ||
                            HtmlHelper.instance.HtmlVoidTags.Contains(lower))
                        {
                            selector.TagName = maybeTag;
                        }
                    }
                }

                // הגדרת יחסי הורה/ילד
                current.Child = selector;
                selector.Parent = current;
                current = selector;
            }

            return root.Child; // מחזירים את השורש האמיתי
        }
    }
}
