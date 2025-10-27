using UnityEngine;

public class OptionsState : UIState
{
    public OptionsState(UIManager uiManager) : base(uiManager) { }

    public override void Enter()
    {
        Debug.Log("Entrando al estado de Opciones");
        m_uiManager.mainMenuPanel.SetActive(false);
        m_uiManager.pauseMenuPanel.SetActive(false);
        m_uiManager.InGameHudPanel.SetActive(false);
        m_uiManager.optionsPanel.SetActive(true);

        Time.timeScale = 0f; // pausa
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public override void Exit()
    {
        Debug.Log("Saliendo del estado de Opciones");
        m_uiManager.optionsPanel.SetActive(false);
    }

    // 🔹 Método para el botón "Volver" → vuelve siempre al menú principal
    public void ReturnToMainMenu()
    {
        m_uiManager.ChangeState(m_uiManager.MainMenuState);
    }
}
