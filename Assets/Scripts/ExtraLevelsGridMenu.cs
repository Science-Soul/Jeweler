using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using YG;

public class ExtraLevelsGridMenu : MonoBehaviour
{
    public Button buttonPrefab;
    public Transform gridParent;
    private int startExtraLevelsSceneIndex;
    // Start is called before the first frame update
    void Awake()
    {
        startExtraLevelsSceneIndex = SceneUtility.GetBuildIndexByScenePath("Assets/Scenes/ExtraLevels/_ORDERED/1.1_StartExtraLevels.unity");
        GenerateButtons();
    }

    private void GenerateButtons()
    {
        for (int i = startExtraLevelsSceneIndex - 1; i < SceneManager.sceneCountInBuildSettings - 1; i++)
        {
            Button newButton = Instantiate(buttonPrefab);
            newButton.transform.SetParent(gridParent, false);

            TextMeshProUGUI buttonText = newButton.GetComponentInChildren<TextMeshProUGUI>();
            if (buttonText != null)
            {
                if (i == startExtraLevelsSceneIndex)
                {
                    if (YG2.lang == "ru")
                        buttonText.text = "Обучение";
                    else
                        buttonText.text = "Tutorial";

                    buttonText.fontSize = 70;
                }
                else
                {
                    buttonText.text = (i - startExtraLevelsSceneIndex + 2).ToString();
                }
            }

            int buttonIndex = i;
            newButton.onClick.AddListener(() => OnButtonClick(buttonIndex));
        }
    }

    private void OnButtonClick(int index)
    {
        SceneManager.LoadSceneAsync(index + 1);
    }
}
