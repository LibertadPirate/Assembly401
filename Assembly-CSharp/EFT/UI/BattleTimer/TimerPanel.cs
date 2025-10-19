using System;
using System.Text;
using TMPro;
using UnityEngine;

namespace EFT.UI.BattleTimer
{
	// Token: 0x02001FDA RID: 8154
	public class TimerPanel : UIElement
	{
		// Token: 0x170029EE RID: 10734
		// (get) Token: 0x0600FB81 RID: 64385 RVA: 0x00221EDB File Offset: 0x002200DB
		public TextMeshProUGUI TimerText
		{
			get
			{
				return this._timerText;
			}
		}

		// Token: 0x170029EF RID: 10735
		// (get) Token: 0x0600FB82 RID: 64386 RVA: 0x00221EE3 File Offset: 0x002200E3
		public virtual bool DisplayTime
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600FB83 RID: 64387 RVA: 0x00221EE6 File Offset: 0x002200E6
		public void Show(DateTime dateTime, StringBuilder stringBuilder)
		{
			base.ShowGameObject();
			this.dateTime_0 = dateTime;
			this.stringBuilder_0 = stringBuilder;
		}

		// Token: 0x0600FB84 RID: 64388 RVA: 0x005FCA00 File Offset: 0x005FAC00
		public virtual void Update()
		{
			double utcNowUnix = EFTDateTimeClass.UtcNowUnix;
			if (utcNowUnix - this.double_0 < 1.0)
			{
				return;
			}
			this.double_0 = utcNowUnix;
			this.UpdateTimer();
		}

		// Token: 0x0600FB85 RID: 64389 RVA: 0x00221EFC File Offset: 0x002200FC
		public virtual void UpdateTimer()
		{
			this.TimeSpan = this.dateTime_0 - EFTDateTimeClass.UtcNow;
			if (this.DisplayTime && this.stringBuilder_0 != null)
			{
				this.SetTimerText(this.TimeSpan);
				return;
			}
		}

		// Token: 0x0600FB86 RID: 64390 RVA: 0x005FCA34 File Offset: 0x005FAC34
		public virtual void SetTimerText(TimeSpan timeSpan)
		{
			if (timeSpan.TotalSeconds <= 0.0)
			{
				this.TimerText.text = string.Empty;
				return;
			}
			this.stringBuilder_0.Length = 0;
			this.stringBuilder_0.AppendDigitalValue(timeSpan.Hours, 1);
			this.stringBuilder_0.Append(":");
			this.stringBuilder_0.AppendDigitalValue(timeSpan.Minutes, 2);
			this.stringBuilder_0.Append(":");
			this.stringBuilder_0.AppendDigitalValue(timeSpan.Seconds, 2);
			for (int i = this.stringBuilder_0.Length; i < this.stringBuilder_0.Capacity; i++)
			{
				this.stringBuilder_0.Append('\0');
			}
			this.TimerText.SetMonospaceText(this.stringBuilder_0.ToString(), true);
		}

		// Token: 0x0400C180 RID: 49536
		private const float float_0 = 1f;

		// Token: 0x0400C181 RID: 49537
		[SerializeField]
		private TextMeshProUGUI _timerText;

		// Token: 0x0400C182 RID: 49538
		protected TimeSpan TimeSpan;

		// Token: 0x0400C183 RID: 49539
		private DateTime dateTime_0;

		// Token: 0x0400C184 RID: 49540
		private StringBuilder stringBuilder_0;

		// Token: 0x0400C185 RID: 49541
		private string string_0;

		// Token: 0x0400C186 RID: 49542
		private double double_0;
	}
}
