using System;
using EFT;

// Token: 0x020004B6 RID: 1206
[Serializable]
public class AdditionalHostilitySettings
{
	// Token: 0x04001D26 RID: 7462
	public WildSpawnType BotRole;

	// Token: 0x04001D27 RID: 7463
	public WildSpawnType[] AlwaysEnemies = new WildSpawnType[0];

	// Token: 0x04001D28 RID: 7464
	public AdditionalHostilitySettings.ChancedEnemy[] ChancedEnemies = new AdditionalHostilitySettings.ChancedEnemy[0];

	// Token: 0x04001D29 RID: 7465
	public WildSpawnType[] Warn = new WildSpawnType[0];

	// Token: 0x04001D2A RID: 7466
	public WildSpawnType[] Neutral = new WildSpawnType[0];

	// Token: 0x04001D2B RID: 7467
	public WildSpawnType[] AlwaysFriends = new WildSpawnType[0];

	// Token: 0x04001D2C RID: 7468
	public EWarnBehaviour SavagePlayerBehaviour;

	// Token: 0x04001D2D RID: 7469
	public int SavageEnemyChance;

	// Token: 0x04001D2E RID: 7470
	public EWarnBehaviour BearPlayerBehaviour;

	// Token: 0x04001D2F RID: 7471
	public int BearEnemyChance;

	// Token: 0x04001D30 RID: 7472
	public EWarnBehaviour UsecPlayerBehaviour;

	// Token: 0x04001D31 RID: 7473
	public int UsecEnemyChance;

	// Token: 0x020022E8 RID: 8936
	[Serializable]
	public class ChancedEnemy
	{
		// Token: 0x0400D1FD RID: 53757
		public int EnemyChance;

		// Token: 0x0400D1FE RID: 53758
		public WildSpawnType Role;
	}
}
