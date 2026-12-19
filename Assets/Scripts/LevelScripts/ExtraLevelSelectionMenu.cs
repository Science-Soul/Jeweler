using UnityEngine;
using UnityEngine.UI;

public class ExtraLevelSelectionMenu : MonoBehaviour
{
    private Button[] levelButtons;

    void Start()
    {
        levelButtons = gameObject.GetComponentsInChildren<Button>();
        for (int i = 0; i < levelButtons.Length; i++)
        {
            if (i <= GameSaves.highestUnlockedExtraLevelIndexDelta - 1) // build index 0 => main menu, поэтому надо отнять единицу
            {
                levelButtons[i].interactable = true;
                levelButtons[i].GetComponent<Image>().color = Color.white;
            }
            else
            {
                levelButtons[i].interactable = false;
                levelButtons[i].GetComponent<Image>().color = Color.gray;
            }
        }
    }
}
