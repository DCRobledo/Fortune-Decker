using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIController : MonoBehaviour
{
    public static UIController instance;

    [SerializeField]
    private GameObject levelUpUI;

    private Dictionary<UIType, GameObject> UIDictionary = new Dictionary<UIType, GameObject>();


    private void Awake() 
    {
        instance = this;
    }

    private void Start() 
    {
        UIDictionary.Add(UIType.LEVEL_UP, levelUpUI);
    }

    private void OnEnable() 
    {
        PlayerController.levelUpEvent += delegate { ToggleUI(UIType.LEVEL_UP, true); };
    }

    private void OnDisable() 
    {   
        PlayerController.levelUpEvent += delegate { ToggleUI(UIType.LEVEL_UP, true); };
    }


    private void ToggleUI(UIType UI, bool setActive)
    {
        if(UIDictionary.ContainsKey(UI) && UIDictionary[UI] != null)
        {
            UIDictionary[UI].SetActive(setActive);
        }
    }
}
