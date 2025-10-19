using System;

// Token: 0x02001656 RID: 5718
public interface GInterface301
{
	// Token: 0x17001CB9 RID: 7353
	// (get) Token: 0x0600B590 RID: 46480
	float MinVaultingHeight { get; }

	// Token: 0x17001CBA RID: 7354
	// (get) Token: 0x0600B591 RID: 46481
	float MaxVaultingHeight { get; }

	// Token: 0x17001CBB RID: 7355
	// (get) Token: 0x0600B592 RID: 46482
	float MinVaultingLength { get; }

	// Token: 0x17001CBC RID: 7356
	// (get) Token: 0x0600B593 RID: 46483
	float MaxVaultingLength { get; }

	// Token: 0x17001CBD RID: 7357
	// (get) Token: 0x0600B594 RID: 46484
	GInterface282 VaultState { get; }

	// Token: 0x17001CBE RID: 7358
	// (get) Token: 0x0600B595 RID: 46485
	GInterface282 ClimbState { get; }
}
