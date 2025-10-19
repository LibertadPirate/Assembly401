using System;

// Token: 0x02001635 RID: 5685
public interface GInterface291
{
	// Token: 0x17001BFB RID: 7163
	// (get) Token: 0x0600B440 RID: 46144
	float MinVaultHeight { get; }

	// Token: 0x17001BFC RID: 7164
	// (get) Token: 0x0600B441 RID: 46145
	float MaxVaultHeight { get; }

	// Token: 0x17001BFD RID: 7165
	// (get) Token: 0x0600B442 RID: 46146
	float MinVaultLength { get; }

	// Token: 0x17001BFE RID: 7166
	// (get) Token: 0x0600B443 RID: 46147
	float MaxVaultLength { get; }

	// Token: 0x17001BFF RID: 7167
	// (get) Token: 0x0600B444 RID: 46148
	float MinClimbHeight { get; }

	// Token: 0x17001C00 RID: 7168
	// (get) Token: 0x0600B445 RID: 46149
	float MaxClimbHeight { get; }

	// Token: 0x17001C01 RID: 7169
	// (get) Token: 0x0600B446 RID: 46150
	float MinClimbLength { get; }

	// Token: 0x17001C02 RID: 7170
	// (get) Token: 0x0600B447 RID: 46151
	float MaxClimbLength { get; }

	// Token: 0x17001C03 RID: 7171
	// (get) Token: 0x0600B448 RID: 46152
	bool IsEnableAutoVault { get; }

	// Token: 0x17001C04 RID: 7172
	// (get) Token: 0x0600B449 RID: 46153
	bool IsEnableAutoClimb { get; }
}
