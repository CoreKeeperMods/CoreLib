using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace CoreLib.Submodule.UserInterface
{
    public class ToggleButton : ButtonUIElement
    {
        public SpriteRenderer onSprite;
        public SpriteRenderer offSprite;
        public bool initialValue;
        
        private bool state;

        public Toggle.ToggleEvent onValueChanged;

        protected override void Awake()
        {
            base.Awake();
            state = initialValue;
        }

        protected override void LateUpdate()
        {
            base.LateUpdate();

            onSprite.gameObject.SetActive(state);
            offSprite.gameObject.SetActive(!state);
        }

        public void SetState(bool state)
        {
            this.state = state;
        }
        
        public override void OnLeftClicked(bool mod1, bool mod2)
        {
            if (!canBeClicked)
                return;
            onLeftClick?.Invoke();
            
            SetState(!state);
            onValueChanged?.Invoke(state);

            if (!playClickSoundEffect)
                return;
            AudioManager.SfxUI(Manager.audio.InspectorFriendlySfxIDToSfxID(clickSoundEffect), clickSoundPitch, false, pitchDev: 0.0f);
        }
        
    }
}