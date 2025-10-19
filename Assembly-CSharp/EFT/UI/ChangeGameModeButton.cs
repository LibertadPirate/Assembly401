using System;
using System.Collections.Generic;
using System.Linq;
using Comfort.Common;
using DG.Tweening;
using Diz.Binding;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001DAC RID: 7596
	public class ChangeGameModeButton : ButtonFeedback
	{
		// Token: 0x170027F9 RID: 10233
		// (get) Token: 0x0600E895 RID: 59541 RVA: 0x0021331E File Offset: 0x0021151E
		public IBindableEvent OnClick
		{
			get
			{
				return this.bindableEvent_0;
			}
		}

		// Token: 0x0600E896 RID: 59542 RVA: 0x005B34F0 File Offset: 0x005B16F0
		public void Show(ESessionMode sessionMode, Profile profile)
		{
			BackendConfigSettingsClass.GClass1745 pveSettings = Singleton<BackendConfigSettingsClass>.Instance.PveSettings;
			string text;
			if (profile != null)
			{
				if ((text = profile.Info.GameVersion) != null)
				{
					goto IL_25;
				}
			}
			text = string.Empty;
			IL_25:
			string value = text;
			bool flag = profile != null && profile.Info.HasPveGame;
			this.bool_0 = (pveSettings.ModeEnabled && (pveSettings.AvailableVersions.Contains(value) || flag));
			this._availableState.SetActive(this.bool_0);
			this._notAvailableState.SetActive(!this.bool_0);
			if (!this.bool_0)
			{
				return;
			}
			this.esessionMode_0 = ((sessionMode == ESessionMode.Regular) ? ESessionMode.Pve : ESessionMode.Regular);
			this._buttonLabel.text = this.esessionMode_0.LocalizedEnum(null);
			this._buttonDescription.text = string.Format("ModeChange/Description/{0}", this.esessionMode_0).Localized(null);
			this._backgroundIdle.sprite = ((this.esessionMode_0 == ESessionMode.Regular) ? this._regularIdle : this._pveIdle);
			this._backgroundHovered.sprite = ((this.esessionMode_0 == ESessionMode.Regular) ? this._regularHover : this._pveHover);
			this.method_1(false, true);
			this._pmcImage.color = this._stateData[this.esessionMode_0].PmcColor;
		}

		// Token: 0x0600E897 RID: 59543 RVA: 0x005B3638 File Offset: 0x005B1838
		public void method_1(bool state, bool forced = false)
		{
			ChangeGameModeButton.ButtonData buttonData = this._stateData[this.esessionMode_0];
			this._buttonDescription.color = buttonData.HoverTextColor;
			this._buttonDescriptionIcon.color = buttonData.HoverTextColor;
			this._buttonLabel.color = (state ? buttonData.HoverTextColor : buttonData.IdleTextColor);
			this.tween_0 = (state ? GClass1038.FadeSwitchImages(this.tween_0, this._backgroundIdle, this._backgroundHovered, 0.5f, 0f, 1f, forced) : GClass1038.FadeSwitchImages(this.tween_0, this._backgroundHovered, this._backgroundIdle, 0.5f, 0f, 1f, forced));
			Tween tween = this.tween_1;
			if (tween != null)
			{
				tween.Complete();
			}
			this.tween_1 = this._buttonDescriptionCanvasGroup.DOFade(state ? 1f : 0f, forced ? 0f : 0.5f);
		}

		// Token: 0x0600E898 RID: 59544 RVA: 0x00213326 File Offset: 0x00211526
		public override void PointerEnterHandler()
		{
			if (!this.bool_0)
			{
				return;
			}
			base.PointerEnterHandler();
			this._spriteAnimationPlayer.OnMouseOver();
			this.method_1(true, false);
		}

		// Token: 0x0600E899 RID: 59545 RVA: 0x0021334A File Offset: 0x0021154A
		public override void PointerExitHandler()
		{
			if (!this.bool_0)
			{
				return;
			}
			base.PointerExitHandler();
			this._spriteAnimationPlayer.OnMouseExit();
			this.method_1(false, false);
		}

		// Token: 0x0600E89A RID: 59546 RVA: 0x0021336E File Offset: 0x0021156E
		public override void OnPointerClick(PointerEventData eventData)
		{
			if (!this.bool_0)
			{
				return;
			}
			base.OnPointerClick(eventData);
			this.bindableEvent_0.Invoke();
		}

		// Token: 0x0400B033 RID: 45107
		[SerializeField]
		private GameObject _availableState;

		// Token: 0x0400B034 RID: 45108
		[SerializeField]
		private GameObject _notAvailableState;

		// Token: 0x0400B035 RID: 45109
		[SerializeField]
		private SpriteAnimationPlayer _spriteAnimationPlayer;

		// Token: 0x0400B036 RID: 45110
		[SerializeField]
		private TextMeshProUGUI _buttonLabel;

		// Token: 0x0400B037 RID: 45111
		[SerializeField]
		private TextMeshProUGUI _buttonDescription;

		// Token: 0x0400B038 RID: 45112
		[SerializeField]
		private CanvasGroup _buttonDescriptionCanvasGroup;

		// Token: 0x0400B039 RID: 45113
		[SerializeField]
		private Image _buttonDescriptionIcon;

		// Token: 0x0400B03A RID: 45114
		[SerializeField]
		private Image _backgroundHovered;

		// Token: 0x0400B03B RID: 45115
		[SerializeField]
		private Image _backgroundIdle;

		// Token: 0x0400B03C RID: 45116
		[SerializeField]
		private Image _pmcImage;

		// Token: 0x0400B03D RID: 45117
		[SerializeField]
		private Sprite _pveIdle;

		// Token: 0x0400B03E RID: 45118
		[SerializeField]
		private Sprite _regularIdle;

		// Token: 0x0400B03F RID: 45119
		[SerializeField]
		private Sprite _pveHover;

		// Token: 0x0400B040 RID: 45120
		[SerializeField]
		private Sprite _regularHover;

		// Token: 0x0400B041 RID: 45121
		[SerializeField]
		private readonly Dictionary<ESessionMode, ChangeGameModeButton.ButtonData> _stateData = new Dictionary<ESessionMode, ChangeGameModeButton.ButtonData>(GClass866<ESessionMode>.EqualityComparer);

		// Token: 0x0400B042 RID: 45122
		private ESessionMode esessionMode_0;

		// Token: 0x0400B043 RID: 45123
		private Tween tween_0;

		// Token: 0x0400B044 RID: 45124
		private Tween tween_1;

		// Token: 0x0400B045 RID: 45125
		private bool bool_0;

		// Token: 0x0400B046 RID: 45126
		private readonly BindableEvent bindableEvent_0 = new BindableEvent();

		// Token: 0x020033F4 RID: 13300
		[Serializable]
		public class ButtonData
		{
			// Token: 0x040114C2 RID: 70850
			public Color IdleTextColor;

			// Token: 0x040114C3 RID: 70851
			public Color HoverTextColor;

			// Token: 0x040114C4 RID: 70852
			public Color PmcColor;
		}
	}
}
