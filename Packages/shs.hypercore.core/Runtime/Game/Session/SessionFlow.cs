using System;
using UnityEngine.SceneManagement;

namespace SHS.HyperCore.Session.Game
{
    public class SessionFlow : SessionFlowHelper
    {
        public override void LoadGamePlay(Action onComplete)
        {
            
        }

        public override void LoadMenu(Action onComplete)
        {
            SceneManager.LoadScene("MainGame");
        }

        public override void LoadResults(Action onComplete)
        {
        }
    }
}