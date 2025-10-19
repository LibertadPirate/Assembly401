using System;
using EFT;
using EFT.Interactive;

// Token: 0x02001CB6 RID: 7350
public class GClass3701 : ExfiltrationRequirement
{
	// Token: 0x0600E0B1 RID: 57521 RVA: 0x0020D82F File Offset: 0x0020BA2F
	public override bool Met(Player player, ExfiltrationPoint point)
	{
		return point.Status == EExfiltrationStatus.Countdown || point.Status == EExfiltrationStatus.RegularMode;
	}
}
