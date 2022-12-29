using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIController : MonoBehaviour
{
    public static UIController instance;

    [SerializeField]
    private GameObject HUD;

    [SerializeField]
    private GameObject levelUpUI;

    [SerializeField]
    private GameObject pauseUI;

    private Dictionary<UIType, GameObject> UIDictionary = new Dictionary<UIType, GameObject>();


    private void Awake() 
    {
        instance = this;
    }

    private void Start() 
    {
        UIDictionary.Add(UIType.HUD, HUD);
        UIDictionary.Add(UIType.LEVEL_UP, levelUpUI);
        UIDictionary.Add(UIType.PAUSE, pauseUI);
    }

    private void OnEnable() 
    {
        PlayerController.levelUpEvent += delegate { ToggleUI(UIType.LEVEL_UP, true); };
    }

    private void OnDisable() 
    {   
        PlayerController.levelUpEvent -= delegate { ToggleUI(UIType.LEVEL_UP, true); };
    }


    public void ToggleUI(UIType UI, bool setActive)
    {
        if(UIDictionary.ContainsKey(UI) && UIDictionary[UI] != null)
        {
            UIDictionary[UI].SetActive(setActive);
        }

        else
        {
            Debug.LogWarning($"[WARNING]: {UI} doesn't exists in the UI Dictionary");
        }
    }

    public bool IsUIActive(UIType UI)
    {
        if(UIDictionary.ContainsKey(UI) && UIDictionary[UI] != null)
        {
            return UIDictionary[UI].activeInHierarchy;
        }

        Debug.LogWarning($"[WARNING]: {UI} doesn't exists in the UI Dictionary");
        
        return false;
    }
}
