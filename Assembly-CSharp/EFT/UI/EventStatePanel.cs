using System;
using System.Collections;
using System.Runtime.CompilerServices;
using EFT.UI.Screens;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001D8E RID: 7566
	public class EventStatePanel : BattleUIPanel
	{
		// Token: 0x0600E7BB RID: 59323 RVA: 0x00212626 File Offset: 0x00210826
		public void StartAction(string text, float duration)
		{
			this.StopAction();
			this.coroutine_2 = base.StartCoroutine(this.method_2(duration));
		}

		// Token: 0x0600E7BC RID: 59324 RVA: 0x00212641 File Offset: 0x00210841
		public void StopAction()
		{
			if (this.coroutine_2 != null)
			{
				base.StopCoroutine(this.coroutine_2);
				this.coroutine_2 = null;
			}
			this._actionImage.fillAmount = 0f;
		}

		// Token: 0x0600E7BD RID: 59325 RVA: 0x005B17BC File Offset: 0x005AF9BC
		public void Show(string text, bool paused)
		{
			this.StopAction();
			this._baseImage.color = (paused ? this._inactiveColor : this._activeColor);
			this._glowImage.color = (paused ? this._inactiveColor : this._activeColor);
			this.string_0 = text;
			base.ShowGameObject();
			if (this.coroutine_0 != null)
			{
				base.StopCoroutine(this.coroutine_0);
				this.coroutine_0 = null;
			}
			if (this.coroutine_1 != null)
			{
				base.StopCoroutine(this.coroutine_1);
				this.coroutine_1 = null;
			}
			float num = (float)(this.dateTime - EFTDateTimeClass.UtcNow).TotalSeconds;
			CurrentScreenSingletonClass instance = CurrentScreenSingletonClass.Instance;
			instance.OnScreenChanged += this.method_0;
			base.AddDisposable(new Action(this.method_3));
			this.method_0(instance.CurrentScreenController.ScreenType);
			if (!paused && num > 0f)
			{
				this.coroutine_0 = base.StartCoroutine(base.Co_ShowInfoPanel(0f, 1f));
				this.coroutine_1 = base.StartCoroutine(this.method_1(num));
				return;
			}
			this._label.text = (this.string_0.Localized(null) ?? "");
		}

		// Token: 0x0600E7BE RID: 59326 RVA: 0x005B18FC File Offset: 0x005AFAFC
		public void method_0(EEftScreenType screenType)
		{
			if (screenType == EEftScreenType.BattleUI)
			{
				this._infoPanel.GetComponent<RectTransform>().rotation = Quaternion.identity;
				return;
			}
			this._infoPanel.GetComponent<RectTransform>().rotation = Quaternion.Euler(0f, 90f, 90f);
		}

		// Token: 0x0600E7BF RID: 59327 RVA: 0x0021266E File Offset: 0x0021086E
		public IEnumerator method_1(float time)
		{
			EventStatePanel.Class2769 @class = new EventStatePanel.Class2769(0);
			@class.eventStatePanel_0 = this;
			@class.time = time;
			return @class;
		}

		// Token: 0x0600E7C0 RID: 59328 RVA: 0x00212684 File Offset: 0x00210884
		public IEnumerator method_2(float duration)
		{
			EventStatePanel.Class2768 @class = new EventStatePanel.Class2768(0);
			@class.eventStatePanel_0 = this;
			@class.duration = duration;
			return @class;
		}

		// Token: 0x0600E7C2 RID: 59330 RVA: 0x002126A2 File Offset: 0x002108A2
		[CompilerGenerated]
		public void method_3()
		{
			CurrentScreenSingletonClass.Instance.OnScreenChanged -= this.method_0;
		}

		// Token: 0x0400AF7E RID: 44926
		[SerializeField]
		private CustomTextMeshProUGUI _label;

		// Token: 0x0400AF7F RID: 44927
		[SerializeField]
		private Color _inactiveColor;

		// Token: 0x0400AF80 RID: 44928
		[SerializeField]
		private Color _activeColor;

		// Token: 0x0400AF81 RID: 44929
		[SerializeField]
		private Image _baseImage;

		// Token: 0x0400AF82 RID: 44930
		[SerializeField]
		private Image _actionImage;

		// Token: 0x0400AF83 RID: 44931
		[SerializeField]
		private Image _glowImage;

		// Token: 0x0400AF84 RID: 44932
		private Coroutine coroutine_0;

		// Token: 0x0400AF85 RID: 44933
		private Coroutine coroutine_1;

		// Token: 0x0400AF86 RID: 44934
		private Coroutine coroutine_2;

		// Token: 0x0400AF87 RID: 44935
		[NonSerialized]
		public DateTime dateTime;

		// Token: 0x0400AF88 RID: 44936
		private string string_0;
	}
}
