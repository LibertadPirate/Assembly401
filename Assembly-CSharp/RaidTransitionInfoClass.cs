using System;
using EFT;

// Token: 0x02000D60 RID: 3424
public class RaidTransitionInfoClass
{
	// Token: 0x06006917 RID: 26903 RVA: 0x001BDFED File Offset: 0x001BC1ED
	public override string ToString()
	{
		if (!this.transitionType.HasFlagNoBox(ELocationTransition.Common))
		{
			return "";
		}
		return string.Format("raidId-{0} transitCount-{1}", this.transitionRaidId, this.transitionCount);
	}

	// Token: 0x04005CC0 RID: 23744
	public ELocationTransition transitionType;

	// Token: 0x04005CC1 RID: 23745
	public string transitionRaidId;

	// Token: 0x04005CC2 RID: 23746
	public int transitionCount;

	// Token: 0x04005CC3 RID: 23747
	public string[] visitedLocations;
}
