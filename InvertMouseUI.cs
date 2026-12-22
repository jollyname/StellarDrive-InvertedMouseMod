using System.Linq;
using HarmonyLib;
using MelonLoader;
using UnityEngine;
using UnityEngine.UI;

namespace InvertedMouse
{
    internal static class InvertMouseUI
    {
        const string RowNameX = "InvertMouseX";
        const string RowNameY = "InvertMouseY";

        public static void Build(MonoBehaviour devToolSettings)
        {
            var devToolToggle = Traverse.Create(devToolSettings).Field("toggle").GetValue<Toggle>();
            if (devToolToggle == null) return;

            GameObject templateRow = devToolSettings.gameObject;
            Transform menuList = templateRow.transform.parent;

            // OnEnable runs every time the menu opens
            if (menuList == null || menuList.Find(RowNameX) != null) return;

            CreateRow(templateRow, menuList, RowNameX, "Invert mouse X", Settings.InvertX);
            CreateRow(templateRow, menuList, RowNameY, "Invert mouse Y", Settings.InvertY);
        }

        static void CreateRow(GameObject templateRow, Transform menuList, string rowName, string labelText, MelonPreferences_Entry<bool> preference)
        {
            // We put the new row in an empty inactive gameobject so that its script don't run and then unparent it from it
            var inactiveHolder = new GameObject("InvertMouseHolder");
            inactiveHolder.SetActive(false);
            GameObject newRow = Object.Instantiate(templateRow, inactiveHolder.transform);
            newRow.name = rowName;

            RemoveCopiedScripts(newRow);
            ConnectCheckbox(newRow, preference);

            var label = newRow.GetComponentsInChildren<TMPro.TMP_Text>(true).FirstOrDefault();
            if (label != null) label.text = labelText;

            newRow.transform.SetParent(menuList, false);
            newRow.transform.SetSiblingIndex(templateRow.transform.GetSiblingIndex() + 1);

            Object.Destroy(inactiveHolder);
        }

        static void RemoveCopiedScripts(GameObject newRow)
        {
            foreach (var component in newRow.GetComponentsInChildren<MonoBehaviour>(true).ToArray())
            {
                string typeName = component.GetType().Name;
                bool isDevToolScript = typeName == "DevToolSettings";
                bool isLocalizationScript = typeName.Contains("Localize"); // Would overwrite the label

                if (isDevToolScript || isLocalizationScript)
                    Object.DestroyImmediate(component);
            }
        }

        static void ConnectCheckbox(GameObject newRow, MelonPreferences_Entry<bool> preference)
        {
            var checkbox = newRow.GetComponentInChildren<Toggle>(true);
            if (checkbox == null) return;

            checkbox.onValueChanged.RemoveAllListeners();
            checkbox.SetIsOnWithoutNotify(preference.Value);

            checkbox.onValueChanged.AddListener(isOn =>
            {
                preference.Value = isOn;
                MelonPreferences.Save();
                InputInverter.Apply();
            });
        }
    }
}