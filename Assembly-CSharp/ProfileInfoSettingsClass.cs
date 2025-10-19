using System;
using EFT;

// Token: 0x02001186 RID: 4486
[GAttribute29]
public class ProfileInfoSettingsClass
{
	// Token: 0x06008DA1 RID: 36257 RVA: 0x001D6FBF File Offset: 0x001D51BF
	public void TryChangeRoleToAssaultGroup()
	{
		if (this.Role == WildSpawnType.assault)
		{
			this.Role = WildSpawnType.assaultGroup;
		}
	}

	// Token: 0x0400753A RID: 30010
	public WildSpawnType Role = WildSpawnType.assault;

	// Token: 0x0400753B RID: 30011
	public BotDifficulty BotDifficulty = BotDifficulty.normal;

	// Token: 0x0400753C RID: 30012
	public int Experience = -1;

	// Token: 0x0400753D RID: 30013
	public double StandingForKill;

	// Token: 0x0400753E RID: 30014
	public double AggressorBonus;

	// Token: 0x0400753F RID: 30015
	public bool UseSimpleAnimator;
}
