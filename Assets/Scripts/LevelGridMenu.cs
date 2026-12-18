using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using YG;

public class LevelGridMenu : MonoBehaviour
{
    public Button buttonPrefab;
    public Transform gridParent;
    // Start is called before the first frame update
    void Awake()
    {
        GenerateButtons();
    }

    private void GenerateButtons()
    {
        for (int i = 2; i < SceneUtility.GetBuildIndexByScenePath("Assets/Scenes/ExtraLevels/_ORDERED/1.1_StartExtraLevels.unity") - 1; i++)
        {
            Button newButton = Instantiate(buttonPrefab);
            newButton.transform.SetParent(gridParent, false);

            TextMeshProUGUI buttonText = newButton.GetComponentInChildren<TextMeshProUGUI>();
            if (buttonText != null)
            {
                if (i == 2)
                {
                    if (YG2.lang == "ru")
                        buttonText.text = "Пролог";
                    else
                        buttonText.text = "Prologue";

                    buttonText.fontSize = 70;
                }
                else if (i == 4)
                {
                    if (YG2.lang == "ru")
                        buttonText.text = "Обучение";
                    else
                        buttonText.text = "Tutorial";

                    buttonText.fontSize = 70;
                }
                else
                {
                    buttonText.text = (i - 2).ToString();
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
