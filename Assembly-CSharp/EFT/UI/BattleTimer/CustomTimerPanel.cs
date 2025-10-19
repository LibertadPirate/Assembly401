using System;
using TMPro;
using UnityEngine;

namespace EFT.UI.BattleTimer
{
	// Token: 0x02001FD6 RID: 8150
	public class CustomTimerPanel : TimerPanel
	{
		// Token: 0x0600FB63 RID: 64355 RVA: 0x00221D3B File Offset: 0x0021FF3B
		public void SetTimerCaption(string text)
		{
			this._timerCaption.text = text;
		}

		// Token: 0x0400C152 RID: 49490
		[SerializeField]
		private TextMeshProUGUI _timerCaption;
	}
}
