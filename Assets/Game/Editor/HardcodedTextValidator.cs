using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using AF.Core.Editor;
using UnityEditor;

namespace HaulHop.Editor
{
    /// <summary>
    /// Warns about player-facing text that is not localized: a UXML text attribute without a LocalizedString binding, and a
    /// literal assigned to a label's text in code. It cannot see a literal that reaches the screen another way (a list of names
    /// run through a lookup, as the quality levels once were), so it narrows the problem and does not close it.
    /// </summary>
    public sealed class HardcodedTextValidator : IValidator
    {
        private const string UI_FOLDER = "Assets/Game/UI";
        private const string SCRIPTS_FOLDER = "Assets/Game/Scripts";

        private static readonly string[] _textAttributes = { "text", "label", "tooltip", "placeholder-text" };
        private static readonly Regex _codeText = new Regex(@"\.(?:text|tooltip)\s*=\s*\$?""(?<value>[^""]*)""",RegexOptions.Compiled);
        private static readonly Regex _interpolation = new Regex(@"\{[^}]*\}", RegexOptions.Compiled);
        private static readonly Regex _word = new Regex(@"\p{L}{2,}", RegexOptions.Compiled);

        public void ValidateAssets(ValidationReport report)
        {
            foreach (var guid in AssetDatabase.FindAssets("t:VisualTreeAsset", new[] { UI_FOLDER }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                foreach (var issue in CheckUxml(File.ReadAllText(path)))
                    report.Warning($"{path}: {issue}");
            }
            foreach (var guid in AssetDatabase.FindAssets("t:MonoScript", new[] { SCRIPTS_FOLDER }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                foreach (var issue in CheckCode(File.ReadAllText(path)))
                    report.Warning($"{path}: {issue}");
            }
        }

        internal static IEnumerable<string> CheckUxml(string uxml)
        {
            var document = XDocument.Parse(uxml);
            foreach (var element in document.Descendants())
            {
                var bound = element.Elements().Where(child => child.Name.LocalName == "Bindings")
                    .SelectMany(bindings => bindings.Elements())
                    .Select(binding => (string)binding.Attribute("property"))
                    .ToList();
                foreach (var name in _textAttributes)
                {
                    var value = (string)element.Attribute(name);
                    if (HasWords(value) && !bound.Contains(name))
                        yield return $"<{element.Name.LocalName}{NameOf(element)}> {name}=\"{value}\" is not localized (add a LocalizedString binding).";
                }
            }
        }

        internal static IEnumerable<string> CheckCode(string source)
        {
            foreach (Match match in _codeText.Matches(source))
            {
                var value = match.Groups["value"].Value;
                if (HasWords(_interpolation.Replace(value, string.Empty)))
                    yield return $"a text literal is assigned in code: {match.Value.Trim()} (use UiText.Get or a LocalizedString).";
            }
        }

        private static bool HasWords(string value) => !string.IsNullOrEmpty(value) && _word.IsMatch(value);

        private static string NameOf(XElement element)
        {
            var name = (string)element.Attribute("name");
            return string.IsNullOrEmpty(name) ? string.Empty : $" name=\"{name}\"";
        }
    }
}
