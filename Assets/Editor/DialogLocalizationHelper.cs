using System.Collections.Generic;
using System.IO;
using System.Text;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using YG.LanguageLegacy;

public class DialogLocalizationHelper : EditorWindow
{
    [MenuItem("Tools/Dialog Localization Helper")]
    public static void ShowWindow()
    {
        GetWindow<DialogLocalizationHelper>("Localization Helper");
    }

    private void OnGUI()
    {
        GUILayout.Label("1. Установка компонента LanguageYG", EditorStyles.boldLabel);

        if (GUILayout.Button("Добавить LanguageYG ТОЛЬКО в префабы"))
        {
            SetupLanguageYGInPrefabs();
            AssetDatabase.SaveAssets();
            Debug.Log("Установка LanguageYG в префабы завершена!");
        }

        if (GUILayout.Button("Добавить LanguageYG ТОЛЬКО в сцены"))
        {
            SetupLanguageYGInAllScenes();
            Debug.Log("Установка LanguageYG в сцены завершена!");
        }

        GUILayout.Space(10);
        GUILayout.Label("2. Экспорт и импорт переводов (Префабы + Сцены)", EditorStyles.boldLabel);

        if (GUILayout.Button("Экспортировать все тексты в CSV"))
        {
            ExportToCSV();
        }

        if (GUILayout.Button("Импортировать переводы из CSV (Google Таблицы)"))
        {
            ImportFromCSV();
            AssetDatabase.SaveAssets();
            Debug.Log("Импорт переводов завершен!");
        }

        GUILayout.Space(10);
        if (GUILayout.Button("Удалить дубликаты LanguageYG во всех префабах и сценах"))
        {
            RemoveDuplicateLanguageYG();
            AssetDatabase.SaveAssets();
            Debug.Log("Очистка дубликатов LanguageYG завершена!");
        }

        GUILayout.Space(10);
        if (GUILayout.Button("Починить ссылки LanguageYG (Serialize) во всех префабах и сценах"))
        {
            FixLanguageYGReferences();
            AssetDatabase.SaveAssets();
            Debug.Log("Ссылки LanguageYG успешно обновлены!");
        }

        GUILayout.Space(10);
        if (GUILayout.Button("Обновить поле RU из TextMeshPro во всех сценах"))
        {
            SyncRuFromTMPInAllScenes();
        }

    }

    private static void SetupLanguageYGInPrefabs()
    {
        string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets" });
        int addedCount = 0;

        foreach (string guid in prefabGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (path.Contains("PluginYourGames") || path.Contains("TextMesh Pro")) continue;

            GameObject prefabRoot = PrefabUtility.LoadPrefabContents(path);
            bool modified = false;

            foreach (var tmp in prefabRoot.GetComponentsInChildren<TextMeshProUGUI>(true))
            {
                if (ShouldSkipText(tmp.text)) continue;

                if (tmp.GetComponent<LanguageYG>() == null)
                {
                    var langYG = tmp.gameObject.AddComponent<LanguageYG>();
                    langYG.ru = tmp.text;
                    modified = true;
                    addedCount++;
                }
            }

            if (modified)
            {
                PrefabUtility.SaveAsPrefabAsset(prefabRoot, path);
            }
            PrefabUtility.UnloadPrefabContents(prefabRoot);
        }

        Debug.Log($"Префабы: добавлено LanguageYG на {addedCount} объектов.");
    }

    private static void SetupLanguageYGInAllScenes()
    {
        foreach (var scene in EditorBuildSettings.scenes)
        {
            if (!scene.enabled) continue;

            var openedScene = EditorSceneManager.OpenScene(scene.path);
            var tmpObjects = Resources.FindObjectsOfTypeAll<TextMeshProUGUI>();
            int addedCount = 0;

            foreach (var tmp in tmpObjects)
            {
                if (EditorUtility.IsPersistent(tmp.transform.root.gameObject)) continue;
                if (ShouldSkipText(tmp.text)) continue;

                if (tmp.GetComponent<LanguageYG>() == null)
                {
                    var langYG = tmp.gameObject.AddComponent<LanguageYG>();
                    langYG.ru = tmp.text;
                    EditorUtility.SetDirty(tmp.gameObject);
                    addedCount++;
                }
            }

            if (addedCount > 0)
            {
                EditorSceneManager.SaveScene(openedScene);
            }
        }
    }

    private static void ExportToCSV()
    {
        string path = EditorUtility.SaveFilePanel("Сохранить CSV с переводами", "", "dialogs_localization", "csv");
        if (string.IsNullOrEmpty(path)) return;

        var sb = new StringBuilder();
        sb.AppendLine("Type;ContainerPath;ObjectPath;RU;EN");

        string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets" });
        foreach (string guid in prefabGuids)
        {
            string assetPath = AssetDatabase.GUIDToAssetPath(guid);
            if (assetPath.Contains("PluginYourGames") || assetPath.Contains("TextMesh Pro")) continue;

            GameObject prefabRoot = PrefabUtility.LoadPrefabContents(assetPath);
            foreach (var lang in prefabRoot.GetComponentsInChildren<LanguageYG>(true))
            {
                string objPath = GetGameObjectPath(lang.transform);
                sb.AppendLine($"PREFAB;{assetPath};{objPath};{EscapeCSV(lang.ru)};{EscapeCSV(lang.en)}");
            }
            PrefabUtility.UnloadPrefabContents(prefabRoot);
        }

        foreach (var scene in EditorBuildSettings.scenes)
        {
            if (!scene.enabled) continue;

            var openedScene = EditorSceneManager.OpenScene(scene.path);
            foreach (var lang in Resources.FindObjectsOfTypeAll<LanguageYG>())
            {
                if (EditorUtility.IsPersistent(lang.transform.root.gameObject)) continue;

                if (PrefabUtility.IsPartOfPrefabInstance(lang) && !PrefabUtility.HasPrefabInstanceAnyOverrides(lang.gameObject, false))
                    continue;

                string objPath = GetGameObjectPath(lang.transform);
                sb.AppendLine($"SCENE;{openedScene.name};{objPath};{EscapeCSV(lang.ru)};{EscapeCSV(lang.en)}");
            }
        }

        File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
        Debug.Log($"Экспорт завершен: {path}");
    }

    private static void ImportFromCSV()
    {
        string path = EditorUtility.OpenFilePanel("Выберите CSV с переводами", "", "csv");
        if (string.IsNullOrEmpty(path)) return;

        string content = File.ReadAllText(path, Encoding.UTF8);
        var rows = ParseCSV(content, ',');

        if (rows.Count < 2)
        {
            Debug.LogError("CSV файл пуст или имеет неверный формат.");
            return;
        }

        // Если файл сохранен через точку с запятой, перепарсим с ';'
        if (rows[0].Count == 1 && rows[0][0].Contains(";"))
        {
            rows = ParseCSV(content, ';');
        }

        var translations = new Dictionary<string, string>();
        int loadedCount = 0;

        for (int i = 1; i < rows.Count; i++)
        {
            var parts = rows[i];
            if (parts.Count < 5) continue;

            string key = $"{parts[0].Trim()}|{parts[1].Trim()}|{parts[2].Trim()}";
            string enText = UnescapeCSV(parts[4]);

            if (!string.IsNullOrWhiteSpace(enText))
            {
                translations[key] = enText;
                loadedCount++;
            }
        }

        Debug.Log($"Найдено {loadedCount} переведенных строк в CSV. Начинаю запись...");

        int updatedPrefabs = 0;
        string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets" });
        foreach (string guid in prefabGuids)
        {
            string assetPath = AssetDatabase.GUIDToAssetPath(guid);
            if (assetPath.Contains("PluginYourGames") || assetPath.Contains("TextMesh Pro")) continue;

            GameObject prefabRoot = PrefabUtility.LoadPrefabContents(assetPath);
            bool modified = false;

            foreach (var lang in prefabRoot.GetComponentsInChildren<LanguageYG>(true))
            {
                string key = $"PREFAB|{assetPath}|{GetGameObjectPath(lang.transform)}";
                if (translations.TryGetValue(key, out string enText))
                {
                    lang.en = enText;
                    modified = true;
                    updatedPrefabs++;
                }
            }

            if (modified)
            {
                PrefabUtility.SaveAsPrefabAsset(prefabRoot, assetPath);
            }
            PrefabUtility.UnloadPrefabContents(prefabRoot);
        }

        int updatedScenesObj = 0;
        foreach (var scene in EditorBuildSettings.scenes)
        {
            if (!scene.enabled) continue;

            var openedScene = EditorSceneManager.OpenScene(scene.path);
            bool sceneModified = false;

            foreach (var lang in Resources.FindObjectsOfTypeAll<LanguageYG>())
            {
                if (EditorUtility.IsPersistent(lang.transform.root.gameObject)) continue;

                string key = $"SCENE|{openedScene.name}|{GetGameObjectPath(lang.transform)}";
                if (translations.TryGetValue(key, out string enText))
                {
                    lang.en = enText;
                    EditorUtility.SetDirty(lang);
                    sceneModified = true;
                    updatedScenesObj++;
                }
            }

            if (sceneModified)
            {
                EditorSceneManager.SaveScene(openedScene);
            }
        }

        Debug.Log($"Готово! Обновлено объектов: в префабах — {updatedPrefabs}, в сценах — {updatedScenesObj}.");
    }

    private static List<List<string>> ParseCSV(string text, char delimiter)
    {
        var result = new List<List<string>>();
        var currentRow = new List<string>();
        var currentField = new StringBuilder();
        bool inQuotes = false;

        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];

            if (inQuotes)
            {
                if (c == '"')
                {
                    if (i + 1 < text.Length && text[i + 1] == '"')
                    {
                        currentField.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = false;
                    }
                }
                else
                {
                    currentField.Append(c);
                }
            }
            else
            {
                if (c == '"')
                {
                    inQuotes = true;
                }
                else if (c == delimiter)
                {
                    currentRow.Add(currentField.ToString());
                    currentField.Clear();
                }
                else if (c == '\r')
                {
                    // Игнорируем символ возврата каретки
                }
                else if (c == '\n')
                {
                    currentRow.Add(currentField.ToString());
                    currentField.Clear();
                    result.Add(currentRow);
                    currentRow = new List<string>();
                }
                else
                {
                    currentField.Append(c);
                }
            }
        }
        if (currentField.Length > 0 || currentRow.Count > 0)
        {
            currentRow.Add(currentField.ToString());
            result.Add(currentRow);
        }
        return result;
    }
    private static bool ShouldSkipText(string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return true;
        if (double.TryParse(text.Trim(), out _)) return true;
        return false;
    }
    private static string GetGameObjectPath(Transform t)
    {
        string path = t.name;
        while (t.parent != null)
        {
            t = t.parent;
            path = t.name + "/" + path;
        }
        return path;
    }
    private static string EscapeCSV(string text)
    {
        if (string.IsNullOrEmpty(text)) return "";
        return text.Replace("\n", "\\n").Replace("\r", "");
    }

    private static string UnescapeCSV(string text)
    {
        if (string.IsNullOrEmpty(text)) return "";
        return text.Replace("\\n", "\n");
    }

    private static void RemoveDuplicateLanguageYG()
    {
        int removedInPrefabs = 0;
        string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets" });

        foreach (string guid in prefabGuids)
        {
            string assetPath = AssetDatabase.GUIDToAssetPath(guid);
            if (assetPath.Contains("PluginYourGames") || assetPath.Contains("TextMesh Pro")) continue;

            GameObject prefabRoot = PrefabUtility.LoadPrefabContents(assetPath);
            bool modified = false;

            foreach (var tmp in prefabRoot.GetComponentsInChildren<TextMeshProUGUI>(true))
            {
                var comps = tmp.GetComponents<LanguageYG>();
                if (comps.Length > 1)
                {
                    // Выбираем тот компонент, у которого заполнено поле en
                    LanguageYG keeper = comps[0];
                    foreach (var c in comps)
                    {
                        if (!string.IsNullOrWhiteSpace(c.en))
                        {
                            keeper = c;
                            break;
                        }
                    }

                    foreach (var c in comps)
                    {
                        if (c != keeper)
                        {
                            Object.DestroyImmediate(c, true);
                            removedInPrefabs++;
                            modified = true;
                        }
                    }
                }
            }

            if (modified)
            {
                PrefabUtility.SaveAsPrefabAsset(prefabRoot, assetPath);
            }
            PrefabUtility.UnloadPrefabContents(prefabRoot);
        }

        int removedInScenes = 0;
        foreach (var scene in EditorBuildSettings.scenes)
        {
            if (!scene.enabled) continue;

            var openedScene = EditorSceneManager.OpenScene(scene.path);
            bool sceneModified = false;

            foreach (var tmp in Resources.FindObjectsOfTypeAll<TextMeshProUGUI>())
            {
                if (EditorUtility.IsPersistent(tmp.transform.root.gameObject)) continue;

                var comps = tmp.GetComponents<LanguageYG>();
                if (comps.Length > 1)
                {
                    LanguageYG keeper = comps[0];
                    foreach (var c in comps)
                    {
                        if (!string.IsNullOrWhiteSpace(c.en))
                        {
                            keeper = c;
                            break;
                        }
                    }

                    foreach (var c in comps)
                    {
                        if (c != keeper)
                        {
                            Object.DestroyImmediate(c);
                            removedInScenes++;
                            sceneModified = true;
                        }
                    }
                }
            }

            if (sceneModified)
            {
                EditorSceneManager.SaveScene(openedScene);
            }
        }

        Debug.Log($"Удалено дубликатов: в префабах — {removedInPrefabs}, в сценах — {removedInScenes}.");
    }

    private static void FixLanguageYGReferences()
    {
        int fixedPrefabs = 0;
        string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets" });

        foreach (string guid in prefabGuids)
        {
            string assetPath = AssetDatabase.GUIDToAssetPath(guid);
            if (assetPath.Contains("PluginYourGames") || assetPath.Contains("TextMesh Pro")) continue;

            GameObject prefabRoot = PrefabUtility.LoadPrefabContents(assetPath);
            bool modified = false;

            foreach (var lang in prefabRoot.GetComponentsInChildren<LanguageYG>(true))
            {
                if (AssignTMPToLanguageYG(lang))
                {
                    modified = true;
                    fixedPrefabs++;
                }
            }

            if (modified)
            {
                PrefabUtility.SaveAsPrefabAsset(prefabRoot, assetPath);
            }
            PrefabUtility.UnloadPrefabContents(prefabRoot);
        }

        int fixedScenes = 0;
        foreach (var scene in EditorBuildSettings.scenes)
        {
            if (!scene.enabled) continue;

            var openedScene = EditorSceneManager.OpenScene(scene.path);
            bool sceneModified = false;

            foreach (var lang in Resources.FindObjectsOfTypeAll<LanguageYG>())
            {
                if (EditorUtility.IsPersistent(lang.transform.root.gameObject)) continue;

                if (AssignTMPToLanguageYG(lang))
                {
                    EditorUtility.SetDirty(lang);
                    sceneModified = true;
                    fixedScenes++;
                }
            }

            if (sceneModified)
            {
                EditorSceneManager.SaveScene(openedScene);
            }
        }

        Debug.Log($"Привязаны ссылки TMPro: в префабах — {fixedPrefabs}, в сценах — {fixedScenes}.");
    }

    private static bool AssignTMPToLanguageYG(LanguageYG lang)
    {
        var tmp = lang.GetComponent<TextMeshProUGUI>();
        if (tmp == null) return false;

        // Вызываем штатный метод инициализации LanguageYG, если он есть, и записываем ссылку через SerializedObject
        SerializedObject so = new SerializedObject(lang);
        bool changed = false;

        var tmpProp = so.FindProperty("textMPComponent");
        if (tmpProp != null && tmpProp.objectReferenceValue != tmp)
        {
            tmpProp.objectReferenceValue = tmp;
            changed = true;
        }

        // На случай, если в вашей версии YG поле называется иначе (например, componentTextField)
        var altProp = so.FindProperty("componentTextField");
        if (altProp != null && altProp.objectReferenceValue != tmp)
        {
            altProp.objectReferenceValue = tmp;
            changed = true;
        }

        if (changed)
        {
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        return true;
    }

    private static void SyncRuFromTMPInAllScenes()
    {
        int totalUpdated = 0;

        foreach (var scene in EditorBuildSettings.scenes)
        {
            if (!scene.enabled) continue;

            var openedScene = EditorSceneManager.OpenScene(scene.path);
            bool sceneModified = false;

            foreach (var lang in Resources.FindObjectsOfTypeAll<LanguageYG>())
            {
                if (EditorUtility.IsPersistent(lang.transform.root.gameObject)) continue;

                var tmp = lang.GetComponent<TextMeshProUGUI>();
                if (tmp == null) continue;

                // Пропускаем, если в TMPro сейчас пусто или уже загрузился английский перевод
                if (string.IsNullOrWhiteSpace(tmp.text)) continue;

                // Если текст в TMPro отличается от поля ru в LanguageYG — обновляем ru
                if (lang.ru != tmp.text)
                {
                    Undo.RecordObject(lang, "Sync RU from TMPro");
                    lang.ru = tmp.text;

                    // Помечаем изменение для системы префабов Unity (чтобы override сохранился в сцене)
                    PrefabUtility.RecordPrefabInstancePropertyModifications(lang);
                    EditorUtility.SetDirty(lang);

                    sceneModified = true;
                    totalUpdated++;
                }
            }

            if (sceneModified)
            {
                EditorSceneManager.SaveScene(openedScene);
            }
        }

        Debug.Log($"Синхронизация завершена! Обновлено полей RU в сценах: {totalUpdated}");
    }

}