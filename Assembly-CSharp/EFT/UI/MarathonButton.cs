using System;
using System.Collections.Generic;
using Comfort.Common;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001DB6 RID: 7606
	public class MarathonButton : ButtonFeedback
	{
		// Token: 0x0600E8FA RID: 59642 RVA: 0x005B491C File Offset: 0x005B2B1C
		public void Show(RaidSettings raidSettings, ESideType side, Action<RaidSettings> toggleMarathon)
		{
			this.raidSettings_0 = raidSettings;
			this.action_0 = toggleMarathon;
			if (Singleton<BackendConfigSettingsClass>.Instance.runddansSettings.active && side == ESideType.Pmc)
			{
				this.Display();
				this.Interactable = true;
				this._stateData[this.raidSettings_0.transitionType.HasFlag(ELocationTransition.Event)].Apply(this._button);
				this.method_1(this.bool_0, true);
				return;
			}
			ref this.raidSettings_0.transitionType.RemoveFlag(ELocationTransition.Event);
			this.Close();
		}

		// Token: 0x0600E8FB RID: 59643 RVA: 0x005B49B0 File Offset: 0x005B2BB0
		public void method_1(bool state, bool forced = false)
		{
			this._stateData[this.raidSettings_0.transitionType.HasFlag(ELocationTransition.Event)].Hover(this._button, state);
			this.tween_0 = (state ? GClass1038.FadeSwitchImages(this.tween_0, this._button.background, this._button.hover, 0.5f, 0f, 1f, forced) : GClass1038.FadeSwitchImages(this.tween_0, this._button.hover, this._button.background, 0.5f, 0f, 1f, forced));
			Tween tween = this.tween_1;
			if (tween != null)
			{
				tween.Complete();
			}
			this.tween_1 = this._buttonDescriptionCanvasGroup.DOFade(state ? 1f : 0f, forced ? 0f : 0.5f);
		}

		// Token: 0x0600E8FC RID: 59644 RVA: 0x00213934 File Offset: 0x00211B34
		public override void PointerEnterHandler()
		{
			base.PointerEnterHandler();
			this.bool_0 = true;
			this.method_1(true, false);
		}

		// Token: 0x0600E8FD RID: 59645 RVA: 0x0021394B File Offset: 0x00211B4B
		public override void PointerExitHandler()
		{
			base.PointerExitHandler();
			this.bool_0 = false;
			this.method_1(false, false);
		}

		// Token: 0x0600E8FE RID: 59646 RVA: 0x005B4A9C File Offset: 0x005B2C9C
		public override void OnPointerClick(PointerEventData eventData)
		{
			base.OnPointerClick(eventData);
			if (this.raidSettings_0.transitionType.HasFlag(ELocationTransition.Event))
			{
				ref this.raidSettings_0.transitionType.RemoveFlag(ELocationTransition.Event);
			}
			else
			{
				ref this.raidSettings_0.transitionType.AddFlag(ELocationTransition.Event);
			}
			this.action_0(this.raidSettings_0);
		}

		// Token: 0x0400B08E RID: 45198
		[SerializeField]
		private MarathonButton.ButtonContext _button;

		// Token: 0x0400B08F RID: 45199
		[SerializeField]
		private CanvasGroup _buttonDescriptionCanvasGroup;

		// Token: 0x0400B090 RID: 45200
		[SerializeField]
		private readonly Dictionary<bool, MarathonButton.ButtonState> _stateData = new Dictionary<bool, MarathonButton.ButtonState>();

		// Token: 0x0400B091 RID: 45201
		private Tween tween_0;

		// Token: 0x0400B092 RID: 45202
		private Tween tween_1;

		// Token: 0x0400B093 RID: 45203
		private bool bool_0;

		// Token: 0x0400B094 RID: 45204
		private RaidSettings raidSettings_0;

		// Token: 0x0400B095 RID: 45205
		private Action<RaidSettings> action_0;

		// Token: 0x020033FF RID: 13311
		[Serializable]
		public class HoverColor
		{
			// Token: 0x040114DD RID: 70877
			public Color Idle;

			// Token: 0x040114DE RID: 70878
			public Color Hover;
		}

		// Token: 0x02003400 RID: 13312
		[Serializable]
		public class ButtonState
		{
			// Token: 0x06014A47 RID: 84551 RVA: 0x006F5A18 File Offset: 0x006F3C18
			public void Apply(MarathonButton.ButtonContext context)
			{
				context.icon.sprite = this.icon;
				context.background.sprite = this.backgroundIcon;
				context.hover.sprite = this.hoverIcon;
				context.label.text = ("Runddans/" + this.labelText).Localized(null);
				context.description.text = ("Runddans/" + this.descriptionText).Localized(null);
			}

			// Token: 0x06014A48 RID: 84552 RVA: 0x006F5A9C File Offset: 0x006F3C9C
			public void Hover(MarathonButton.ButtonContext context, bool hovered)
			{
				context.icon.color = (hovered ? this.iconColor.Hover : this.iconColor.Idle);
				context.label.color = (context.description.color = (hovered ? this.textColor.Hover : this.textColor.Idle));
			}

			// Token: 0x040114DF RID: 70879
			public Sprite icon;

			// Token: 0x040114E0 RID: 70880
			public Sprite backgroundIcon;

			// Token: 0x040114E1 RID: 70881
			public Sprite hoverIcon;

			// Token: 0x040114E2 RID: 70882
			public string labelText;

			// Token: 0x040114E3 RID: 70883
			public string descriptionText;

			// Token: 0x040114E4 RID: 70884
			public MarathonButton.HoverColor textColor;

			// Token: 0x040114E5 RID: 70885
			public MarathonButton.HoverColor iconColor;
		}

		// Token: 0x02003401 RID: 13313
		[Serializable]
		public class ButtonContext
		{
			// Token: 0x040114E6 RID: 70886
			public Image icon;

			// Token: 0x040114E7 RID: 70887
			public TextMeshProUGUI label;

			// Token: 0x040114E8 RID: 70888
			public TextMeshProUGUI description;

			// Token: 0x040114E9 RID: 70889
			public Image background;

			// Token: 0x040114EA RID: 70890
			public Image hover;
		}
	}
}
