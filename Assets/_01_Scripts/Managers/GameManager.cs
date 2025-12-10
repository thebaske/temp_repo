using _01_Scripts.Gameplay;
using _01_Scripts.Ui;
using UnityEngine;

namespace _01_Scripts.Managers
{
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private SlingshotController slingshotController;
        
        public void PrepareForLaunch()
        {
            CamController.Instance.UseLaunchCam();
            UpgradesCanvas.Instance.ClosePanel();

            slingshotController.CanLaunch = true;
        }
    }
}
