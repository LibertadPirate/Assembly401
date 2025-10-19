using System;
using Comfort.Common;
using EFT;
using EFT.Interactive;

// Token: 0x02001CB0 RID: 7344
public class GClass3697 : ExfiltrationRequirement
{
	// Token: 0x0600E09A RID: 57498 RVA: 0x00597BFC File Offset: 0x00595DFC
	public override bool Met(Player player, ExfiltrationPoint point)
	{
		float num = Singleton<AbstractGame>.Instance.GameTimer.PastTimeSeconds() - (float)point.Settings.StartTime;
		return base.Met(player, point) && num > 0f;
	}

	// Token: 0x0600E09B RID: 57499 RVA: 0x0020D707 File Offset: 0x0020B907
	public override string GetLocalizedTip(string profileId)
	{
		return string.Empty;
	}
}
