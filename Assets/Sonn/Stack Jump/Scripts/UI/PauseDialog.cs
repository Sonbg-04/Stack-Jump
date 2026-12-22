using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Sonn.StackJump
{
    public class PauseDialog : Dialog
    {
        public override void Show(bool isShow)
        {
            base.Show(isShow);
            if (!isShow)
            {
                return;
            }
            if (AudioManager.Ins)
            {
                AudioManager.Ins.PauseMusic(AudioManager.Ins.backgroundSource);
            }
            Time.timeScale = 0f;
        }

        public override void CloseDialog()
        {
            base.CloseDialog();
            Time.timeScale = 1f;
            if (AudioManager.Ins)
            {
                AudioManager.Ins.ResumeMusic(AudioManager.Ins.backgroundSource);
            }
        }

        public void BackToHome()
        {
            base.CloseDialog();
            Time.timeScale = 1f;
            if (AudioManager.Ins)
            {
                AudioManager.Ins.StopMusic(AudioManager.Ins.backgroundSource);
            }
            SceneManager.LoadScene(GameScene.Mainmenu.ToString());
        }

        public void Replay()
        {
            base.CloseDialog();
            Time.timeScale = 1f;
            if (AudioManager.Ins)
            {
                AudioManager.Ins.StopMusic(AudioManager.Ins.backgroundSource);
            }
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
