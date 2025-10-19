using System;
using EFT.UI;
using UnityEngine;

// Token: 0x0200080A RID: 2058
public class ShortStatsPanel : MonoBehaviour
{
	// Token: 0x06004384 RID: 17284 RVA: 0x0037967C File Offset: 0x0037787C
	public void SetStats(float raids, float kills, float leaveRate, float survivalRate, float killsDeathRate, string onlineTime)
	{
		this._raids.SetFormatValues(new object[]
		{
			raids
		});
		this._kills.SetFormatValues(new object[]
		{
			kills
		});
		this._leaveRate.SetFormatValues(new object[]
		{
			leaveRate
		});
		this._survivalRate.SetFormatValues(new object[]
		{
			survivalRate
		});
		this._killsDeathRate.SetFormatValues(new object[]
		{
			killsDeathRate
		});
		this._onlineTime.SetFormatValues(new object[]
		{
			onlineTime
		});
	}

	// Token: 0x0400372D RID: 14125
	[SerializeField]
	private LocalizedText _raids;

	// Token: 0x0400372E RID: 14126
	[SerializeField]
	private LocalizedText _kills;

	// Token: 0x0400372F RID: 14127
	[SerializeField]
	private LocalizedText _leaveRate;

	// Token: 0x04003730 RID: 14128
	[SerializeField]
	private LocalizedText _survivalRate;

	// Token: 0x04003731 RID: 14129
	[SerializeField]
	private LocalizedText _killsDeathRate;

	// Token: 0x04003732 RID: 14130
	[SerializeField]
	private LocalizedText _onlineTime;
}
