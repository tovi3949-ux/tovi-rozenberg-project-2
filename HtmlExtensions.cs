using HtmlSerializer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace project2
{
    public static class HtmlExtensions
    {
        public static List<HtmlElement> FindBySelector(this HtmlElement element, Selector selector)
        {
            var results = new HashSet<HtmlElement>();
            FindRecursive(element, selector, results);
            return results.ToList();
        }

        private static void FindRecursive(HtmlElement element, Selector selector, HashSet<HtmlElement> results)
        {
            if (selector == null) return;

            var descendants = element.Descendants();

            // שלב 1: מציאת התאמות לסלקטור הנוכחי
            var matched = descendants.Where(e => Matches(e, selector)).ToList();

            // שלב 2: אם יש סלקטור בן - המשך ברקורסיה
            if (selector.Child != null)
            {
                foreach (var match in matched)
                    FindRecursive(match, selector.Child, results);
            }
            else
            {
                // סלקטור אחרון – נוסיף את ההתאמות לתוצאה
                foreach (var match in matched)
                    results.Add(match);
            }
        }

        private static bool Matches(HtmlElement element, Selector selector)
        {
            if (!string.IsNullOrEmpty(selector.TagName) &&
                !string.Equals(element.Name, selector.TagName, System.StringComparison.OrdinalIgnoreCase))
                return false;

            if (!string.IsNullOrEmpty(selector.Id) &&
                selector.Id != element.Id)
                return false;

            if (selector.Classes.Any() &&
                !selector.Classes.All(c => element.Classes.Contains(c)))
                return false;

            return true;
        }
    }
}
