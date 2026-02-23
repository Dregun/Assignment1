using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Events;
using UnityEngine.UI;

public class CharacterSelectScreen : MonoBehaviour
{
    public FixerSO[] fixerList;
    public Transform parent;
    public GameObject buttonPrefab;
    public UnityEvent OnCharacterSelected;
    public static CharacterSelectScreen Instance;
    public List<Button> buttonList;
    void Start()
    {
        Instance = this;
    }
    public void InstantiateCharacterSelect()
    {
        foreach (FixerSO fixer in fixerList)
        {
            GameObject tmp = Instantiate(buttonPrefab, parent);
            Image portrait = tmp.GetComponentsInChildren<Image>()[1];
            portrait.sprite = fixer.association;
            Button b = tmp.GetComponent<Button>();
            buttonList.Add(b);
            b.onClick.AddListener(delegate
            {
                SelectFixer(fixer);
            });
        }
    }

    public void SelectFixer(FixerSO fixer)
    {
        CharacterSelectSingleton.Instance.SetFixer(fixer);
        OnCharacterSelected?.Invoke();
    }
    public void DisableButtons()
    {
        foreach (Button b in buttonList)
        {
            b.enabled = false;
        }
    }

    public void EnableButtons()
    {
        foreach (Button b in buttonList)
        {
            b.enabled = true;
        }
    }
}
