using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;

public class SetLevelInstrumentsCount : EditorWindow
{
    [MenuItem("Tools/Set Instruments Count in All Scenes")]
    public static void UpdateAllScenes()
    {
        // 1. Папка, где лежат ваши 100 сцен
        string scenesFolder = "Assets/Scenes/ExtraLevels/_ORDERED";
        // 2. Имя объекта на сцене
        string targetObjectName = "Level";
        // 3. Точное имя поля в скрипте (проверьте опечатку Awailable / Available)
        string fieldName = "numberOfInstrumentsAwailable";
        // 4. Новое значение
        int newValue = 5;

        string[] sceneFiles = Directory.GetFiles(scenesFolder, "*.unity", SearchOption.AllDirectories);
        int updatedCount = 0;

        foreach (string scenePath in sceneFiles)
        {
            var scene = EditorSceneManager.OpenScene(scenePath);

            // Ищем объект Level (работает даже если объект выключен)
            GameObject levelObj = FindObjectInScene(scene, targetObjectName);
            if (levelObj == null)
            {
                Debug.LogWarning($"На сцене {scene.name} не найден объект {targetObjectName}.");
                continue;
            }

            // Перебираем все компоненты на объекте Level, чтобы найти нужный скрипт
            bool isFieldFound = false;
            foreach (Component comp in levelObj.GetComponents<Component>())
            {
                if (comp == null) continue;

                SerializedObject serializedComp = new SerializedObject(comp);
                SerializedProperty prop = serializedComp.FindProperty(fieldName);

                if (prop != null && prop.propertyType == SerializedPropertyType.Integer)
                {
                    prop.intValue = newValue;
                    serializedComp.ApplyModifiedProperties(); // Применяем изменения
                    isFieldFound = true;
                    break;
                }
            }

            if (isFieldFound)
            {
                EditorSceneManager.SaveScene(scene);
                updatedCount++;
            }
            else
            {
                Debug.LogWarning($"На сцене {scene.name} у объекта {targetObjectName} не найдено целочисленное поле '{fieldName}'.");
            }
        }

        Debug.Log($"Готово! Обновлено сцен: {updatedCount} из {sceneFiles.Length}");
    }

    private static GameObject FindObjectInScene(UnityEngine.SceneManagement.Scene scene, string objectName)
    {
        foreach (GameObject rootObj in scene.GetRootGameObjects())
        {
            if (rootObj.name == objectName)
                return rootObj;

            Transform foundChild = FindDeepChild(rootObj.transform, objectName);
            if (foundChild != null)
                return foundChild.gameObject;
        }
        return null;
    }

    private static Transform FindDeepChild(Transform parent, string childName)
    {
        foreach (Transform child in parent)
        {
            if (child.name == childName)
                return child;

            Transform result = FindDeepChild(child, childName);
            if (result != null)
                return result;
        }
        return null;
    }
}
