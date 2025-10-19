using System;

namespace EFT.Hideout
{
	// Token: 0x02001409 RID: 5129
	public enum EAreaStatus
	{
		// Token: 0x04008540 RID: 34112
		NotSet,
		// Token: 0x04008541 RID: 34113
		LockedToConstruct,
		// Token: 0x04008542 RID: 34114
		ReadyToConstruct,
		// Token: 0x04008543 RID: 34115
		Constructing,
		// Token: 0x04008544 RID: 34116
		ReadyToInstallConstruct,
		// Token: 0x04008545 RID: 34117
		LockedToUpgrade,
		// Token: 0x04008546 RID: 34118
		ReadyToUpgrade,
		// Token: 0x04008547 RID: 34119
		Upgrading,
		// Token: 0x04008548 RID: 34120
		ReadyToInstallUpgrade,
		// Token: 0x04008549 RID: 34121
		NoFutureUpgrades,
		// Token: 0x0400854A RID: 34122
		AutoUpgrading
	}
}
