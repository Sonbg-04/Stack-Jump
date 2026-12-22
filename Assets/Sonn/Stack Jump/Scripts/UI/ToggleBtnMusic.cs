using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Sonn.StackJump
{
    public class ToggleBtnMusic : ToggleButton
    {
        public static event Action<bool> OnMusicStateChanged;

        private void OnEnable()
        {
            OnMusicStateChanged += SyncState;
            SyncState(Pref.GetBool(GamePref.IsMusicOn.ToString(), true));
        }

        private void OnDisable()
        {
            OnMusicStateChanged -= SyncState;
        }

        private void SyncState(bool isOn)
        {
            m_isOn = isOn;
            UpdateSprite();
        }

        public override void ClickEvent()
        {
            m_isOn = !m_isOn;
            Pref.SetBool(GamePref.IsMusicOn.ToString(), m_isOn);
            if (AudioManager.Ins != null)
            {
                if (AudioManager.Ins.backgroundSource) AudioManager.Ins.backgroundSource.mute = !m_isOn;
                if (AudioManager.Ins.menuSource) AudioManager.Ins.menuSource.mute = !m_isOn;
            }
            OnMusicStateChanged?.Invoke(m_isOn);
        }
    }
}
