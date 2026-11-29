using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField] private UnityEngine.EventSystems.EventSystem eventSystem;
    [SerializeField] private GameObject MainMenuPannel;
    [SerializeField] private Selectable MainMenuPannelToSelect;
    [SerializeField] private GameObject SettingsMenuPannel;
    [SerializeField] private Selectable SettingsMenuPannelToSelect;
    [SerializeField] private GameObject RoleSelectionPanel;
    [SerializeField] private Selectable RoleSelectionPanelToSelect;
    [SerializeField] private GameObject ControllerSwapPanel;
    [SerializeField] private Selectable ControllerSwapPanelToSelect;
    [SerializeField] private GameObject ScoreScreenPannel;
    [SerializeField] private Selectable ScoreScreenPannelToSelect;
    [SerializeField] private GameObject HidingHUDPannel;
    [SerializeField] private GameObject HuntingHUDPannel;
    [SerializeField] private GameObject PauseMenuPannel;
    [SerializeField] private Selectable PauseMenuPannelToSelect;

    private void Awake() {
        HideAllPanels();
        MainMenuPannel.SetActive(true);
    }

    private void HideAllPanels() {
        MainMenuPannel.SetActive(false);
        SettingsMenuPannel.SetActive(false);
        RoleSelectionPanel.SetActive(false);
        ControllerSwapPanel.SetActive(false);
        ScoreScreenPannel.SetActive(false);
        HidingHUDPannel.SetActive(false);
        HuntingHUDPannel.SetActive(false);
        PauseMenuPannel.SetActive(false);
    }

    private void ShowPanel(GameObject panel, Selectable toSelect = null) {
        HideAllPanels();
        panel.SetActive(true);

        if (toSelect != null) {
            eventSystem.SetSelectedGameObject(toSelect.gameObject);
        }
    }

    public void ShowMainMenu() {
        ShowPanel(MainMenuPannel, MainMenuPannelToSelect);
    }

    public void ShowSettingsMenu() {
        ShowPanel(SettingsMenuPannel, SettingsMenuPannelToSelect);
    }

    public void ShowRoleSelection() {
        ShowPanel(RoleSelectionPanel, RoleSelectionPanelToSelect);
    }

    public void ShowScoreScreen() {
        ShowPanel(ScoreScreenPannel, ScoreScreenPannelToSelect);
    }

    public void ShowHidingHUD() {
        ShowPanel(HidingHUDPannel);
    }

    public void ShowHuntingHUD() {
        ShowPanel(HuntingHUDPannel);
    }

    public void ShowPauseMenu() {
        ShowPanel(PauseMenuPannel, PauseMenuPannelToSelect);
    }

    public void ShowControllerSwap() {
        ShowPanel(ControllerSwapPanel, ControllerSwapPanelToSelect);
    }

    public HidingPanelManager GetHidingHUD() {
        return HidingHUDPannel.GetComponent<HidingPanelManager>();
    }

    public HuntingPanelManager GetHuntingHUD() {
        return HuntingHUDPannel.GetComponent<HuntingPanelManager>();
    }

    public ScorePanelManager GetScorePanel() {
        return ScoreScreenPannel.GetComponent<ScorePanelManager>();
    }

    public void QuitGame() {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit ();
#endif
    }
}
