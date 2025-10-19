using System;
using UnityEngine;

// Token: 0x0200163F RID: 5695
public interface GInterface294
{
	// Token: 0x17001C5B RID: 7259
	// (get) Token: 0x0600B4D9 RID: 46297
	// (set) Token: 0x0600B4DA RID: 46298
	float GridOffsetX { get; set; }

	// Token: 0x17001C5C RID: 7260
	// (get) Token: 0x0600B4DB RID: 46299
	// (set) Token: 0x0600B4DC RID: 46300
	float GridOffsetY { get; set; }

	// Token: 0x17001C5D RID: 7261
	// (get) Token: 0x0600B4DD RID: 46301
	// (set) Token: 0x0600B4DE RID: 46302
	float GridOffsetZ { get; set; }

	// Token: 0x17001C5E RID: 7262
	// (get) Token: 0x0600B4DF RID: 46303
	// (set) Token: 0x0600B4E0 RID: 46304
	float CurrentVelocity { get; set; }

	// Token: 0x17001C5F RID: 7263
	// (get) Token: 0x0600B4E1 RID: 46305
	// (set) Token: 0x0600B4E2 RID: 46306
	float OffsetFactor { get; set; }

	// Token: 0x17001C60 RID: 7264
	// (get) Token: 0x0600B4E3 RID: 46307
	// (set) Token: 0x0600B4E4 RID: 46308
	Vector3 ForwardProjection { get; set; }

	// Token: 0x17001C61 RID: 7265
	// (get) Token: 0x0600B4E5 RID: 46309
	// (set) Token: 0x0600B4E6 RID: 46310
	Vector3 PlayerRealForward { get; set; }
}
