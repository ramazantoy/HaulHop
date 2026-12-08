using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HaulHop.Loading;
using HaulHop.Menu;
using HaulHop.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Localization;
using UnityEngine.Localization;
using UnityEngine.Localization.Tables;
using UnityEngine.UIElements;

namespace HaulHop.Tests.Menu
{
    /// <summary>
    /// What ties the menu's UXML to code and to the string table: names the presenters look up, and localized text. The
    /// validators check LocalizedString fields only, not bindings in UXML, and a name typo would surface only at runtime.
    /// </summary>
    public sealed class MenuUxmlTests
    {
        private const string MENU_UXML = "Assets/Game/UI/Menu/Menu.uxml";
        private const string LOADING_UXML = "Assets/Game/UI/Loading/Loading.uxml";
        private const string PAUSE_UXML = "Assets/Game/UI/Pause/Pause.uxml";
        private static readonly string[] _languages = { "en", "tr" };

        [Test]
        public void EveryElementTheCodeLooksUpIsInTheUxml()
        {
            var root = Load(MENU_UXML);
            var missing = ConstantValues(typeof(MenuElements)).Where(name => root.Q(name) == null).ToList();
            Assert.That(missing, Is.Empty, "Missing in Menu.uxml");
        }

        [Test]
        public void EveryElementThePauseMenuLooksUpIsInItsUxml()
        {
            var root = Load(PAUSE_UXML);
            var missing = ConstantValues(typeof(HaulHop.Pause.PauseElements)).Where(name => root.Q(name) == null).ToList();
            Assert.That(missing, Is.Empty, "Missing in Pause.uxml");
        }

        [Test]
        public void ThePauseMenuHasTheSettingsScreenAndPromptBarTheirPresentersNeed()
        {
            var root = Load(PAUSE_UXML);
            var missing = new[] { MenuElements.SETTINGS_SCREEN, MenuElements.SETTINGS_BACK_BUTTON, MenuElements.LANGUAGE_FIELD, MenuElements.PROMPT_BAR }
                .Where(name => root.Q(name) == null).ToList();
            Assert.That(missing, Is.Empty, "Missing in Pause.uxml (the settings template or the prompt bar)");
        }

        [Test]
        public void EveryElementTheLoadingScreenLooksUpIsInItsUxml()
        {
            var root = Load(LOADING_UXML);
            var missing = ConstantValues(typeof(LoadingElements)).Where(name => root.Q(name) == null).ToList();
            Assert.That(missing, Is.Empty, "Missing in Loading.uxml");
        }

        [TestCase(MENU_UXML)]
        [TestCase(LOADING_UXML)]
        [TestCase(PAUSE_UXML)]
        public void EveryBoundTextIsInTheStringTable(string uxml)
        {
            var keys = new List<string>();
            var infos = new List<BindingInfo>();
            Load(uxml).Query<VisualElement>().ForEach(element =>
            {
                infos.Clear();
                element.GetBindingInfos(infos);
                foreach (var info in infos)
                {
                    var text = (LocalizedString)info.binding;
                    Assert.That(text.TableReference.TableCollectionName, Is.EqualTo(UiText.TABLE), element.name);
                    keys.Add(text.TableEntryReference.Key);
                }
            });

            Assert.That(keys, Is.Not.Empty);
            AssertTranslated(keys);
        }

        [Test]
        public void EveryKeyTheCodeBuildsTextFromIsInTheStringTable() =>
            AssertTranslated(ConstantValues(typeof(UiText)).Where(value => value != UiText.TABLE).ToList());

        [Test]
        public void EveryPromptLabelIsInTheStringTable() =>
            AssertTranslated(ConstantValues(typeof(UiActions)).Where(value => value.StartsWith("prompt.")).ToList());

        private static VisualElement Load(string path)
        {
            var tree = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(path);
            Assert.That(tree, Is.Not.Null, path);
            return tree.CloneTree();
        }

        private static IEnumerable<string> ConstantValues(System.Type type) =>
            type.GetFields(BindingFlags.Public | BindingFlags.Static)
                .Where(field => field.IsLiteral && field.FieldType == typeof(string))
                .Select(field => (string)field.GetRawConstantValue());

        private static void AssertTranslated(IReadOnlyCollection<string> keys)
        {
            var collection = LocalizationEditorSettings.GetStringTableCollection(UiText.TABLE);
            Assert.That(collection, Is.Not.Null, UiText.TABLE);
            foreach (var language in _languages)
            {
                var table = (StringTable)collection.GetTable(language);
                var untranslated = keys.Where(key => string.IsNullOrWhiteSpace(table.GetEntry(key)?.Value)).ToList();
                Assert.That(untranslated, Is.Empty, $"No {language} text");
            }
        }
    }
}
