using System;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;

// Token: 0x02000813 RID: 2067
[UsedImplicitly]
public class TimerText : MonoBehaviour
{
	// Token: 0x06004394 RID: 17300 RVA: 0x001A493F File Offset: 0x001A2B3F
	public void Show(DateTime startTime)
	{
		base.gameObject.SetActive(true);
		this.dateTime_0 = startTime;
	}

	// Token: 0x06004395 RID: 17301 RVA: 0x00379AC8 File Offset: 0x00377CC8
	[UsedImplicitly]
	public void Update()
	{
		TimeSpan timeSpan = EFTDateTimeClass.UtcNow - this.dateTime_0;
		this._text.text = string.Format("{0:0}:{1:00}", (int)timeSpan.TotalMinutes, timeSpan.Seconds);
	}

	// Token: 0x06004396 RID: 17302 RVA: 0x001A4954 File Offset: 0x001A2B54
	public void Hide()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x0400376A RID: 14186
	[SerializeField]
	private TMP_Text _text;

	// Token: 0x0400376B RID: 14187
	private DateTime dateTime_0;
}
