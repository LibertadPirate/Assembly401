using System;
using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;

namespace EFT.UI.BattleTimer
{
	// Token: 0x02001FD9 RID: 8153
	public class MainTimerPanel : TimerPanel
	{
		// Token: 0x170029ED RID: 10733
		// (get) Token: 0x0600FB78 RID: 64376 RVA: 0x00221E00 File Offset: 0x00220000
		public override bool DisplayTime
		{
			get
			{
				return this._canvasGroup != null && this._canvasGroup.alpha > 0f;
			}
		}

		// Token: 0x0600FB79 RID: 64377 RVA: 0x00221E24 File Offset: 0x00220024
		public void Show(DateTime dateTime, StringBuilder stringBuilder, EMainTimerState state)
		{
			base.Show(dateTime, stringBuilder);
			this.UI.AddDisposable(LocaleManagerClass.LocaleManagerClass.AddLocaleUpdateListener(new Action(this.method_0)));
			this.SetState(state);
		}

		// Token: 0x0600FB7A RID: 64378 RVA: 0x00221E56 File Offset: 0x00220056
		public void SetState(EMainTimerState state)
		{
			this.emainTimerState_0 = state;
			this.method_0();
		}

		// Token: 0x0600FB7B RID: 64379 RVA: 0x00221E65 File Offset: 0x00220065
		public void method_0()
		{
			if (this == null)
			{
				return;
			}
			this._currentState.text = this.emainTimerState_0.ToString().Localized(null);
		}

		// Token: 0x0600FB7C RID: 64380 RVA: 0x005FC978 File Offset: 0x005FAB78
		public override void UpdateTimer()
		{
			base.UpdateTimer();
			bool flag = this.TimeSpan.TotalSeconds < 600.0;
			this._canvasGroup.ignoreParentGroups = flag;
			this._canvasGroup.blocksRaycasts = !flag;
			if (flag && !this.ForcePull)
			{
				this.ForcePull = true;
				this.DisplayTimer();
				if (base.TimerText.color != this._warningColor)
				{
					base.TimerText.color = this._warningColor;
				}
			}
		}

		// Token: 0x0600FB7D RID: 64381 RVA: 0x00221E93 File Offset: 0x00220093
		public void DisplayTimer()
		{
			this._canvasGroup.alpha = 1f;
			base.UpdateTimer();
		}

		// Token: 0x0600FB7E RID: 64382 RVA: 0x00221EAB File Offset: 0x002200AB
		public void HideTimer()
		{
			this._canvasGroup.alpha = 0f;
		}

		// Token: 0x0600FB7F RID: 64383 RVA: 0x00221EBD File Offset: 0x002200BD
		public IEnumerator Co_HideTimer(Action callback)
		{
			if (!this.ForcePull)
			{
				while (this._canvasGroup.alpha > 0f)
				{
					this._canvasGroup.alpha -= Time.deltaTime;
					yield return null;
				}
				this.HideTimer();
			}
			callback();
			yield break;
		}

		// Token: 0x0400C17A RID: 49530
		private const int int_0 = 600;

		// Token: 0x0400C17B RID: 49531
		[SerializeField]
		private CanvasGroup _canvasGroup;

		// Token: 0x0400C17C RID: 49532
		[SerializeField]
		private TextMeshProUGUI _currentState;

		// Token: 0x0400C17D RID: 49533
		[SerializeField]
		private Color _warningColor;

		// Token: 0x0400C17E RID: 49534
		private EMainTimerState emainTimerState_0;

		// Token: 0x0400C17F RID: 49535
		public bool ForcePull;
	}
}
