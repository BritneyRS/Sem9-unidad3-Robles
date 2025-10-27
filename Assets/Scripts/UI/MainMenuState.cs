using UnityEngine;


public class MainMenuState : UIState
{
    // Constructor que recibe una referencia al UIManager
    public MainMenuState(UIManager uiManager) : base(uiManager) { }

    
    public override void Enter()
    {
        Debug.Log("Entrando al estado de Menú Principal");
        m_uiManager.mainMenuPanel.SetActive(true);
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // Método llamado al salir del estado de menú principal
    public override void Exit()
    {
        Debug.Log("Saliendo del estado de Menú Principal");
        m_uiManager.mainMenuPanel.SetActive(false);
    }
}
