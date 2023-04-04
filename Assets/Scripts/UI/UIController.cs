using System.Collections.Generic;

using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Canvas))]
public class UIController : MonoBehaviour
{
    public static UIController instance;

    private Canvas rootCanvas;
    
    // This list registers all the references to the UIs' objects in the scene
    [SerializeField]
    private List<GameUI> UIList = new List<GameUI>();

    // This dictionary connects each UI with its type, it is used to search for specific UIs
    private Dictionary<UIType, UIPage> UIDictionary = new Dictionary<UIType, UIPage>();

    // This stack controls which UIs are active in the game
    private Stack<UIPage> UIStack = new Stack<UIPage>();


    private void Awake() 
    {
        instance = this;

        rootCanvas = this.GetComponent<Canvas>();
    }

    private void Start() 
    {
        // Initialize the stack and populate the dictionary
        for(int i = 0; i < UIList.Count; i++)
        {
            UIDictionary.Add(UIList[i].type, UIList[i].page);

            if(UIList[i].activateOnStart)
            {
                PushPage(UIList[i].type);
            }
        }
    }

    private void OnEnable() 
    {
        BulletTimeSwitcher.enterBulletTimeEvent += delegate { PushPage(UIType.BULLET_TIME); };
        BulletTimeSwitcher.exitBulletTimeEvent  += delegate { PopPage(UIType.BULLET_TIME);  };
    }

    private void OnDisable() 
    {
        BulletTimeSwitcher.enterBulletTimeEvent -= delegate { PushPage(UIType.BULLET_TIME); };
        BulletTimeSwitcher.exitBulletTimeEvent  -= delegate { PopPage(UIType.BULLET_TIME);  };
    }

    private void OnCancel()
    {
        if (rootCanvas.enabled && rootCanvas.gameObject.activeInHierarchy)
        {
            if (UIStack.Count != 0)
            {
                PopPage();
            }
        }
    }


    public void PushPage(UIType type)
    {
        UIPage page = GetUIPage(type);

        if(page != null && !UIStack.Contains(page))
        {
            page.gameObject.SetActive(true);

            page.Enter();

            if(UIStack.Count > 0)
            {
                UIPage currentPage = UIStack.Peek();

                if(currentPage.ShouldExitOnNewPage())
                {
                    currentPage.Exit();
                }
            }

            UIStack.Push(page);
        }
    }

    public void PopPage()
    {
        if(UIStack.Count > 1)
        {
            UIPage page = UIStack.Pop();

            page.Exit();

            page.gameObject.SetActive(false);
        }

        else
        {
            Debug.LogWarning("[WARNING]: You are trying to pop a page but the UI stack only contains one page!");
        }
    }

    public void PopPage(UIType type)
    {
        UIPage page = GetUIPage(type);

        if(page == null || !IsPageOnTopOfStack(type))
        {
            Debug.LogWarning("[WARNING]: You are trying to pop a page which is not in top of the stack");
        }

        else
        {
            PopPage();
        }
    }



    public UIPage GetUIPage(UIType type)
    {
        if(UIDictionary.ContainsKey(type))
        {
            return UIDictionary[type];
        }

        else
        {
            Debug.LogWarning($"[WARNING]: You are trying to access {type.ToString()}, but that UI is not registered!");

            return null;
        }
    }

    public bool IsPageInStack(UIType type)
    {
        if(UIDictionary.ContainsKey(type))
        {
            return UIStack.Contains(UIDictionary[type]);
        }

        else
        {
            Debug.LogWarning($"[WARNING]: You are trying to access {type.ToString()}, but that UI is not registered!");

            return false;
        }
    }

    public bool IsPageOnTopOfStack(UIType type)
    {
        if(UIDictionary.ContainsKey(type))
        {
            return UIStack.Count > 0 && UIDictionary[type] == UIStack.Peek();
        }

        else
        {
            Debug.LogWarning($"[WARNING]: You are trying to access {type.ToString()}, but that UI is not registered!");

            return false;
        }
        
    }

    public bool IsUIActive()
    {
        return UIStack.Count > 1;
    }
}
