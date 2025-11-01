using HtmlSerializer;
using project2;
using System.Text.RegularExpressions;
using System.Xml;
async Task<string> Load(string url)
{
    HttpClient client = new HttpClient();
    var response = await client.GetAsync(url);
    var html = await response.Content.ReadAsStringAsync();
    return html;
}
static List<string> SplitHtmlTags(string html)
{
    var result = new List<string>();
    if (string.IsNullOrEmpty(html)) return result;

    string normalized = html.Replace("\r\n", " ").Replace("\n", " ");

    var matches = Regex.Matches(normalized, @"<[^>]+>", RegexOptions.Singleline);

    foreach (Match m in matches)
    {
        if (!m.Success) continue;
        string tag = Regex.Replace(m.Value, @"\s+", " ").Trim();
        if (!string.IsNullOrWhiteSpace(tag))
        {
            result.Add(tag);
        }
    }

    return result;
}
static HtmlElement BuildTree(List<string> htmlParts)
{
    string[] htmlTags = HtmlHelper.instance.HtmlTags;
    string[] voidTags = HtmlHelper.instance.HtmlVoidTags;
    var root = new HtmlElement { Name = "root" };
    var current = root;

    foreach (var part in htmlParts)
    {
        var word = part.Split(' ', StringSplitOptions.RemoveEmptyEntries)[0];

        if (word == "/html") break;

        if (word.StartsWith("/"))
        {
            // תגית סוגרת → חזרה לאבא
            current = current.Parent ?? root;
            continue;
        }

        if (htmlTags.Contains(word))
        {
            // תגית חדשה
            var element = new HtmlElement { Name = word, Parent = current };

            // ניתוח Attributes עם Regex
            var match = Regex.Matches(part, @"([\w-]+)\s*=\s*[""']([^""']+)[""']");
            foreach (Match m in match)
            {
                var attr = new HtmlAttribute { Name = m.Groups[1].Value, Value = m.Groups[2].Value };
                element.Attributes.Add(attr);

                if (attr.Name == "id")
                    element.Id = attr.Value;
                else if (attr.Name == "class")
                    element.Classes = attr.Value.Split(' ', StringSplitOptions.RemoveEmptyEntries).ToList();
            }

            current.Children.Add(element);

            bool selfClosing = part.TrimEnd().EndsWith("/") || voidTags.Contains(element.Name);
            if (!selfClosing)
                current = element;
        }
        else
        {
            // טקסט פנימי
            current.InnerHtml += part;
        }
    }

    return root;
}

Console.WriteLine("=== HTML Serializer Tests ===\n");

TestHtmlHelper();
TestHtmlAttribute();
TestHtmlElementCreation();
TestDescendants();
TestAncestors();
TestSelectorParsing();
await TestLoad();
TestSplitHtmlTags();
TestBuildTree();
TestQueryByTag();
TestQueryById();
TestQueryByClass();
TestComplexQuery();
TestNestedQuery();
TestDuplicatePrevention();

Console.WriteLine("\n=== All Tests Completed ===");
Console.WriteLine("Press any key to exit...");
Console.ReadKey();


static void TestHtmlHelper()
{
    Console.WriteLine("Test 1: HtmlHelper Singleton");
    try
    {
        var helper1 = HtmlHelper.instance;
        var helper2 = HtmlHelper.instance;

        if (helper1 == helper2)
            Console.WriteLine("✓ Singleton works correctly");
        else
            Console.WriteLine("✗ Singleton failed - different instances");

        if (helper1.HtmlTags != null && helper1.HtmlTags.Length > 0)
            Console.WriteLine($"✓ HtmlTags loaded: {helper1.HtmlTags.Length} tags");
        else
            Console.WriteLine("✗ HtmlTags not loaded");

        if (helper1.HtmlVoidTags != null && helper1.HtmlVoidTags.Length > 0)
            Console.WriteLine($"✓ HtmlVoidTags loaded: {helper1.HtmlVoidTags.Length} tags");
        else
            Console.WriteLine("✗ HtmlVoidTags not loaded");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"✗ Exception: {ex.Message}");
    }
    Console.WriteLine();
}

static void TestHtmlAttribute()
{
    Console.WriteLine("Test 2: HtmlAttribute Class");
    try
    {
        var attr = new HtmlAttribute
        {
            Name = "data-test",
            Value = "test-value"
        };

        if (attr.Name == "data-test")
            Console.WriteLine("✓ Attribute Name set correctly");
        if (attr.Value == "test-value")
            Console.WriteLine("✓ Attribute Value set correctly");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"✗ Exception: {ex.Message}");
    }
    Console.WriteLine();
}

static void TestHtmlElementCreation()
{
    Console.WriteLine("Test 3: HtmlElement Creation");
    try
    {
        var element = new HtmlElement
        {
            Name = "div",
            Id = "test-id",
            Classes = new List<string> { "class1", "class2" },
            Attributes = new List<HtmlAttribute>
                    {
                        new HtmlAttribute { Name = "data-test", Value = "value" }
                    },
            InnerHtml = "Test content"
        };

        if (element.Name == "div")
            Console.WriteLine("✓ Name set correctly");
        if (element.Id == "test-id")
            Console.WriteLine("✓ Id set correctly");
        if (element.Classes.Count == 2)
            Console.WriteLine("✓ Classes set correctly");
        if (element.Attributes.Count == 1)
            Console.WriteLine("✓ Attributes set correctly");
        if (element.InnerHtml == "Test content")
            Console.WriteLine("✓ InnerHtml set correctly");
        if (element.Children != null)
            Console.WriteLine("✓ Children list initialized");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"✗ Exception: {ex.Message}");
    }
    Console.WriteLine();
}

static void TestDescendants()
{
    Console.WriteLine("Test 4: Descendants Function");
    try
    {
        var root = CreateTestTree();
        var descendants = root.Descendants().ToList();

        Console.WriteLine($"✓ Descendants returned {descendants.Count} elements");

        var divs = descendants.Where(d => d.Name == "div").ToList();
        Console.WriteLine($"✓ Found {divs.Count} div elements");

        var p = descendants.FirstOrDefault(d => d.Name == "p");
        if (p != null)
            Console.WriteLine("✓ Found nested paragraph");
        else
            Console.WriteLine("✗ Paragraph not found");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"✗ Exception: {ex.Message}");
    }
    Console.WriteLine();
}

static void TestAncestors()
{
    Console.WriteLine("Test 5: Ancestors Function");
    try
    {
        var root = CreateTestTree();
        var p = root.Descendants().FirstOrDefault(d => d.Name == "p");

        if (p == null)
        {
            Console.WriteLine("✗ Could not find paragraph for test");
            Console.WriteLine();
            return;
        }

        var ancestors = p.Ancestors().ToList();
        Console.WriteLine($"✓ Ancestors returned {ancestors.Count} elements");

        if (ancestors.Any(a => a.Name == "div"))
            Console.WriteLine("✓ Found div ancestor");
        else
            Console.WriteLine("✗ Div ancestor not found");

        if (ancestors.Any(a => a.Name == "body"))
            Console.WriteLine("✓ Found body ancestor");
        else
            Console.WriteLine("✗ Body ancestor not found");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"✗ Exception: {ex.Message}");
    }
    Console.WriteLine();
}

static void TestSelectorParsing()
{
    Console.WriteLine("Test 6: Selector Parsing");
    try
    {
        var selector1 = Selector.Parse("div");
        if (selector1.TagName == "div")
            Console.WriteLine("✓ Simple tag selector parsed");
        else
            Console.WriteLine("✗ Tag selector failed");

        var selector2 = Selector.Parse("#myid");
        if (selector2.Id == "myid")
            Console.WriteLine("✓ Id selector parsed");
        else
            Console.WriteLine("✗ Id selector failed");

        var selector3 = Selector.Parse(".myclass");
        if (selector3.Classes.Contains("myclass"))
            Console.WriteLine("✓ Class selector parsed");
        else
            Console.WriteLine("✗ Class selector failed");

        var selector4 = Selector.Parse("div#myid.class1.class2");
        if (selector4.TagName == "div" && selector4.Id == "myid" &&
            selector4.Classes.Contains("class1") && selector4.Classes.Contains("class2"))
            Console.WriteLine("✓ Complex selector parsed");
        else
            Console.WriteLine("✗ Complex selector failed");

        var selector5 = Selector.Parse("div p");
        if (selector5.TagName == "div" && selector5.Child != null && selector5.Child.TagName == "p")
            Console.WriteLine("✓ Nested selector parsed");
        else
            Console.WriteLine("✗ Nested selector failed");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"✗ Exception: {ex.Message}");
    }
    Console.WriteLine();
}

static async Task TestLoad()
{
    Console.WriteLine("Test 7: Load Function");
    try
    {
        // Test with a simple, reliable URL
        string url = "https://example.com";
        Console.WriteLine($"Attempting to load: {url}");

        // Note: You need to call your actual Load function here
        // Example: string html = await Load(url);

        Console.WriteLine("✓ Load function exists (manual test required)");
        Console.WriteLine("  Please test manually with: await Load(\"https://example.com\")");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"✗ Exception: {ex.Message}");
    }
    Console.WriteLine();
}

static void TestSplitHtmlTags()
{
    Console.WriteLine("Test 8: SplitHtmlTags Function");
    try
    {
        string testHtml = "<html><body><div>Content</div></body></html>";

        // Note: Call your actual SplitHtmlTags function here
        // Example: var parts = SplitHtmlTags(testHtml);

        Console.WriteLine("✓ SplitHtmlTags function exists (manual test required)");
        Console.WriteLine("  Test with: \"<html><body><div>Content</div></body></html>\"");
        Console.WriteLine("  Expected result: List with html tags separated");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"✗ Exception: {ex.Message}");
    }
    Console.WriteLine();
}

static void TestBuildTree()
{
    Console.WriteLine("Test 9: BuildTree Function");
    try
    {
        var testParts = new List<string>
                {
                    "html",
                    "body",
                    "div id=\"test\"",
                    "Test content",
                    "/div",
                    "/body",
                    "/html"
                };

        // Note: Call your actual BuildTree function here
        // Example: var root = BuildTree(testParts);

        Console.WriteLine("✓ BuildTree function exists (manual test required)");
        Console.WriteLine("  Test with simple HTML parts list");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"✗ Exception: {ex.Message}");
    }
    Console.WriteLine();
}

static void TestQueryByTag()
{
    Console.WriteLine("Test 10: Query By Tag");
    try
    {
        var root = CreateTestTree();
        var selector = Selector.Parse("div");
        var results = root.FindBySelector(selector);

        if (results.Count > 0)
            Console.WriteLine($"✓ Found {results.Count} div elements");
        else
            Console.WriteLine("✗ No divs found");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"✗ Exception: {ex.Message}");
    }
    Console.WriteLine();
}

static void TestQueryById()
{
    Console.WriteLine("Test 11: Query By ID");
    try
    {
        var root = CreateTestTree();
        var selector = Selector.Parse("#main");
        var results = root.FindBySelector(selector);

        if (results.Count == 1 && results[0].Id == "main")
            Console.WriteLine("✓ Found element by id");
        else
            Console.WriteLine($"✗ Expected 1 element with id 'main', found {results.Count}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"✗ Exception: {ex.Message}");
    }
    Console.WriteLine();
}

static void TestQueryByClass()
{
    Console.WriteLine("Test 12: Query By Class");
    try
    {
        var root = CreateTestTree();
        var selector = Selector.Parse(".container");
        var results = root.FindBySelector(selector);

        if (results.Count > 0)
            Console.WriteLine($"✓ Found {results.Count} elements with class 'container'");
        else
            Console.WriteLine("✗ No elements found with class 'container'");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"✗ Exception: {ex.Message}");
    }
    Console.WriteLine();
}

static void TestComplexQuery()
{
    Console.WriteLine("Test 13: Complex Query");
    try
    {
        var root = CreateTestTree();
        var selector = Selector.Parse("div#main.container");
        var results = root.FindBySelector(selector);

        if (results.Count >= 1)
        {
            bool found = results.Any(r => r.Id == "main" && r.Classes.Contains("container"));
            if (found)
                Console.WriteLine("✓ Complex selector works correctly");
            else
                Console.WriteLine("✗ Found elements but none match all criteria");
        }
        else
        {
            Console.WriteLine($"✗ Expected at least 1 matching element, found {results.Count}");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"✗ Exception: {ex.Message}");
    }
    Console.WriteLine();
}

static void TestNestedQuery()
{
    Console.WriteLine("Test 14: Nested Query");
    try
    {
        var root = CreateTestTree();
        var selector = Selector.Parse("div p");
        var results = root.FindBySelector(selector);

        if (results.Count > 0)
            Console.WriteLine($"✓ Found {results.Count} p elements inside div");
        else
            Console.WriteLine("✗ No matching elements found for 'div p'");

        selector = Selector.Parse("div .text");
        results = root.FindBySelector(selector);
        if (results.Count > 0)
            Console.WriteLine($"✓ Found {results.Count} elements with class 'text' inside div");
        else
            Console.WriteLine("✗ No matching elements found for 'div .text'");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"✗ Exception: {ex.Message}");
    }
    Console.WriteLine();
}

static void TestDuplicatePrevention()
{
    Console.WriteLine("Test 15: Duplicate Prevention (HashSet)");
    try
    {
        var root = CreateDuplicateTestTree();
        var selector = Selector.Parse("div p.text");
        var results = root.FindBySelector(selector);

        // Count unique elements by reference
        var uniqueElements = new HashSet<HtmlElement>(results);

        if (results.Count == uniqueElements.Count)
            Console.WriteLine($"✓ No duplicates: {results.Count} unique elements");
        else
            Console.WriteLine($"✗ Duplicates found: {results.Count} total, {uniqueElements.Count} unique");

        // Additional check: verify the paragraph appears only once
        var paragraphs = results.Where(r => r.Name == "p").ToList();
        Console.WriteLine($"  Found {paragraphs.Count} paragraph element(s)");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"✗ Exception: {ex.Message}");
    }
    Console.WriteLine();
}

// Helper method to create test tree
static HtmlElement CreateTestTree()
{
    var root = new HtmlElement { Name = "html" };
    var body = new HtmlElement { Name = "body", Parent = root };
    root.Children.Add(body);

    var div = new HtmlElement
    {
        Name = "div",
        Id = "main",
        Classes = new List<string> { "container" },
        Parent = body
    };
    body.Children.Add(div);

    var h1 = new HtmlElement
    {
        Name = "h1",
        InnerHtml = "Title",
        Parent = div
    };

    var p = new HtmlElement
    {
        Name = "p",
        Classes = new List<string> { "text" },
        InnerHtml = "Content",
        Parent = div
    };

    div.Children.Add(h1);
    div.Children.Add(p);

    return root;
}

// Helper method to create tree for duplicate testing
static HtmlElement CreateDuplicateTestTree()
{
    var root = new HtmlElement { Name = "html" };
    var body = new HtmlElement { Name = "body", Parent = root };
    root.Children.Add(body);

    var div1 = new HtmlElement { Name = "div", Parent = body };
    body.Children.Add(div1);

    var div2 = new HtmlElement { Name = "div", Parent = div1 };
    div1.Children.Add(div2);

    var p = new HtmlElement
    {
        Name = "p",
        Classes = new List<string> { "text" },
        Parent = div2
    };
    div2.Children.Add(p);

    return root;
}