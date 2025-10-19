using System;

// Token: 0x020004BC RID: 1212
[Flags]
public enum EWarnBehaviour
{
	// Token: 0x04001D53 RID: 7507
	Default = 1,
	// Token: 0x04001D54 RID: 7508
	Neutral = 2,
	// Token: 0x04001D55 RID: 7509
	Warn = 4,
	// Token: 0x04001D56 RID: 7510
	AlwaysEnemies = 8,
	// Token: 0x04001D57 RID: 7511
	AlwaysFriends = 16,
	// Token: 0x04001D58 RID: 7512
	ChancedEnemies = 32
}
