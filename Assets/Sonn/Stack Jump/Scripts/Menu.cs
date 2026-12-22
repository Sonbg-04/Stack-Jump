using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Sonn.StackJump
{
    public class Menu : MonoBehaviour
    {
        void Start()
        {
            if (AudioManager.Ins == null)
            {
                return;
            }
            bool isMusicOn = Pref.GetBool(GamePref.IsMusicOn.ToString(), true);
            if (AudioManager.Ins.menuSource)
            {
                AudioManager.Ins.menuSource.mute = !isMusicOn;
            }
            if (AudioManager.Ins.backgroundSource)
            {
                AudioManager.Ins.backgroundSource.mute = !isMusicOn;
            }

            bool isSFXOn = Pref.GetBool(GamePref.IsSoundOn.ToString(), true);
            if (AudioManager.Ins.bonusSource) AudioManager.Ins.bonusSource.mute = !isSFXOn;
            if (AudioManager.Ins.btnClickSource) AudioManager.Ins.btnClickSource.mute = !isSFXOn;
            if (AudioManager.Ins.gameOverSource) AudioManager.Ins.gameOverSource.mute = !isSFXOn;
            if (AudioManager.Ins.jumpSource) AudioManager.Ins.jumpSource.mute = !isSFXOn;
            if (AudioManager.Ins.landSource) AudioManager.Ins.landSource.mute = !isSFXOn;
            if (AudioManager.Ins.newBestScoreSource) AudioManager.Ins.newBestScoreSource.mute = !isSFXOn;
            if (AudioManager.Ins.scoreSource) AudioManager.Ins.scoreSource.mute = !isSFXOn;
            AudioManager.Ins.PlayMusic(AudioManager.Ins.menuSource);
        }
    }
}
