using System;
using System.Text;
using EFT.Interactive;
using TMPro;
using UnityEngine;

namespace EFT.UI.BattleTimer
{
	// Token: 0x02001FDB RID: 8155
	public class TransitTimerPanel : TimerPanel
	{
		// Token: 0x170029F0 RID: 10736
		// (get) Token: 0x0600FB88 RID: 64392 RVA: 0x00221F39 File Offset: 0x00220139
		public override bool DisplayTime
		{
			get
			{
				return !this.bool_1;
			}
		}

		// Token: 0x0600FB89 RID: 64393 RVA: 0x005FCB10 File Offset: 0x005FAD10
		public void method_0(TransitPoint point)
		{
			this._name.text = point.parameters.name.Localized(null);
			this._description.text = point.parameters.description.Localized(null);
			string text = point.parameters.conditions.Localized(null);
			if (string.IsNullOrWhiteSpace(text))
			{
				this._conditionPanel.SetActive(false);
				return;
			}
			this._condition.text = text;
		}

		// Token: 0x0600FB8A RID: 64394 RVA: 0x00221F44 File Offset: 0x00220144
		public void SetTimer(TransitPoint point, DateTime dateTime, StringBuilder stringBuilder, bool events)
		{
			this.bool_0 = events;
			this.bool_1 = false;
			this.method_0(point);
			base.Show(dateTime, stringBuilder);
		}

		// Token: 0x0600FB8B RID: 64395 RVA: 0x005FCB88 File Offset: 0x005FAD88
		public void SetLockedTimer(TransitPoint point, StringBuilder stringBuilder, bool events)
		{
			this.bool_0 = events;
			this.bool_1 = true;
			this.method_0(point);
			base.TimerText.text = "??:??:??";
			this._name.color = (events ? this._eventTextColor : this._lockedTextColor);
			base.Show(DateTime.UtcNow, stringBuilder);
		}

		// Token: 0x0600FB8C RID: 64396 RVA: 0x00221F64 File Offset: 0x00220164
		public void SetPausedTimer(TimeSpan timeSpan)
		{
			this.bool_1 = true;
			this.SetTimerText(timeSpan);
		}

		// Token: 0x0600FB8D RID: 64397 RVA: 0x005FCBE4 File Offset: 0x005FADE4
		public override void SetTimerText(TimeSpan timeSpan)
		{
			this._name.color = (this.bool_0 ? this._eventTextColor : ((timeSpan.TotalSeconds <= 0.0) ? this._defaultTextColor : this._lockedTextColor));
			base.SetTimerText(timeSpan);
		}

		// Token: 0x0400C187 RID: 49543
		[SerializeField]
		private TextMeshProUGUI _name;

		// Token: 0x0400C188 RID: 49544
		[SerializeField]
		private TextMeshProUGUI _description;

		// Token: 0x0400C189 RID: 49545
		[SerializeField]
		private TextMeshProUGUI _condition;

		// Token: 0x0400C18A RID: 49546
		[SerializeField]
		private GameObject _conditionPanel;

		// Token: 0x0400C18B RID: 49547
		[SerializeField]
		private Color _lockedTextColor;

		// Token: 0x0400C18C RID: 49548
		[SerializeField]
		private Color _defaultTextColor;

		// Token: 0x0400C18D RID: 49549
		[SerializeField]
		private Color _eventTextColor;

		// Token: 0x0400C18E RID: 49550
		private bool bool_0;

		// Token: 0x0400C18F RID: 49551
		private bool bool_1;
	}
}
