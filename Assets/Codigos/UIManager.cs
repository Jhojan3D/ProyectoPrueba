using Unity.VisualScripting;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private GameObject cargarPanel;
    [SerializeField] private GameObject opcionesPanel;
    [SerializeField] private GameObject creitosPanel;

    private GameObject actualPanel;

    private void Start()
    {
        actualPanel = menuPanel;
    }

    public void ShowMainMenuPanel()
    {
        ChangePanel(menuPanel);
    }

    public void ShowMainCargaPanel()
    {
        ChangePanel (cargarPanel);
    }
    

    private void ChangePanel(GameObject newPanel)
    {
        actualPanel.SetActive(false);
        newPanel.SetActive(true);
        actualPanel = newPanel;
    }


}
