using UnityEngine;

public class UIManager : SingletonManager<UIManager>
{
    [SerializeField] GameObject GameOverUI;
    [SerializeField] GameObject StorePanel;
    [SerializeField] GameObject InventoryPanel;

    public void ShowGameOverUI()
    {
        GameOverUI.gameObject.SetActive(true);
    }

    public void ShowStorePanel()
    {
        StorePanel.gameObject.SetActive(true);
    }

    public void CloseStorePanel()
    {
        StorePanel.gameObject.SetActive(false);
    }

    public void ShowInventoryPanel()
    {
        
    }

}
