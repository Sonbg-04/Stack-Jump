using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Sonn.StackJump
{
    public class ToggleBtnSound : ToggleButton
    {
        public static event Action<bool> OnSoundStateChanged;

        private void OnEnable()
        {
            OnSoundStateChanged += SyncState;
            SyncState(Pref.GetBool(GamePref.IsSoundOn.ToString(), true));
        }

        private void OnDisable()
        {
            OnSoundStateChanged -= SyncState;
        }

        private void SyncState(bool isOn)
        {
            m_isOn = isOn;
            UpdateSprite();
        }

        public override void ClickEvent()
        {
            m_isOn = !m_isOn;
            Pref.SetBool(GamePref.IsSoundOn.ToString(), m_isOn);
            if (AudioManager.Ins != null)
            {
                if (AudioManager.Ins.bonusSource) AudioManager.Ins.bonusSource.mute = !m_isOn;
                if (AudioManager.Ins.btnClickSource) AudioManager.Ins.btnClickSource.mute = !m_isOn;
                if (AudioManager.Ins.gameOverSource) AudioManager.Ins.gameOverSource.mute = !m_isOn;
                if (AudioManager.Ins.jumpSource) AudioManager.Ins.jumpSource.mute = !m_isOn;
                if (AudioManager.Ins.landSource) AudioManager.Ins.landSource.mute = !m_isOn;
                if (AudioManager.Ins.newBestScoreSource) AudioManager.Ins.newBestScoreSource.mute = !m_isOn;
                if (AudioManager.Ins.scoreSource) AudioManager.Ins.scoreSource.mute = !m_isOn;
            }
            OnSoundStateChanged?.Invoke(m_isOn);
        }
    }
}
