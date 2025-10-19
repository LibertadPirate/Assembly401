using System;

namespace EFT.Vaulting.Models
{
	// Token: 0x0200163D RID: 5693
	public interface IVaultingRestrictionsModelDebug
	{
		// Token: 0x17001C47 RID: 7239
		// (get) Token: 0x0600B4B5 RID: 46261
		// (set) Token: 0x0600B4B6 RID: 46262
		float MinDistantToVault { get; set; }

		// Token: 0x17001C48 RID: 7240
		// (get) Token: 0x0600B4B7 RID: 46263
		// (set) Token: 0x0600B4B8 RID: 46264
		float MinVaultHeight { get; set; }

		// Token: 0x17001C49 RID: 7241
		// (get) Token: 0x0600B4B9 RID: 46265
		// (set) Token: 0x0600B4BA RID: 46266
		float MaxVaultHeight { get; set; }

		// Token: 0x17001C4A RID: 7242
		// (get) Token: 0x0600B4BB RID: 46267
		// (set) Token: 0x0600B4BC RID: 46268
		float MinVaultLength { get; set; }

		// Token: 0x17001C4B RID: 7243
		// (get) Token: 0x0600B4BD RID: 46269
		// (set) Token: 0x0600B4BE RID: 46270
		float MaxVaultLength { get; set; }

		// Token: 0x17001C4C RID: 7244
		// (get) Token: 0x0600B4BF RID: 46271
		// (set) Token: 0x0600B4C0 RID: 46272
		float MinClimbHeight { get; set; }

		// Token: 0x17001C4D RID: 7245
		// (get) Token: 0x0600B4C1 RID: 46273
		// (set) Token: 0x0600B4C2 RID: 46274
		float MaxClimbHeight { get; set; }

		// Token: 0x17001C4E RID: 7246
		// (get) Token: 0x0600B4C3 RID: 46275
		// (set) Token: 0x0600B4C4 RID: 46276
		float MinClimbLength { get; set; }

		// Token: 0x17001C4F RID: 7247
		// (get) Token: 0x0600B4C5 RID: 46277
		// (set) Token: 0x0600B4C6 RID: 46278
		float MaxClimbLength { get; set; }

		// Token: 0x17001C50 RID: 7248
		// (get) Token: 0x0600B4C7 RID: 46279
		float MaxVaultingHeight { get; }

		// Token: 0x17001C51 RID: 7249
		// (get) Token: 0x0600B4C8 RID: 46280
		float MaxVaultingLength { get; }

		// Token: 0x17001C52 RID: 7250
		// (get) Token: 0x0600B4C9 RID: 46281
		float MinVaultingHeight { get; }

		// Token: 0x17001C53 RID: 7251
		// (get) Token: 0x0600B4CA RID: 46282
		float MinVaultingLength { get; }
	}
}
