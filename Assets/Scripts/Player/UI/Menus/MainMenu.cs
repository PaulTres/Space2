using UnityEngine;
namespace Player.UI
{
    public class MainMenu : MenuPDA
    {
        [SerializeField] protected PlayerData playerTutorialShip;

        public void ShowCredits()
        {
            GameManager.LoadCredits();
        }

        public void StartTutorial()
        {
            GameManager.ChosenMissionIndex = -1;
            UnitData.PlayerChoice = playerTutorialShip;
            sceneFadeScript.FadeOut(() => GameManager.LoadTutorial());
        }

        public override void Pop()
        {
            if (windows.Count == 1) initialWindows[1].Open();
            else base.Pop();
        }

        public void Quit()
        {
            Application.Quit();
        }
    }
}
