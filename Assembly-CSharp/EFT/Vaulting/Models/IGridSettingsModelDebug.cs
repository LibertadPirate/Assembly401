using System;

namespace EFT.Vaulting.Models
{
	// Token: 0x02001639 RID: 5689
	public interface IGridSettingsModelDebug
	{
		// Token: 0x17001C23 RID: 7203
		// (get) Token: 0x0600B47D RID: 46205
		// (set) Token: 0x0600B47E RID: 46206
		float GridSizeX { get; set; }

		// Token: 0x17001C24 RID: 7204
		// (get) Token: 0x0600B47F RID: 46207
		// (set) Token: 0x0600B480 RID: 46208
		float GridSizeY { get; set; }

		// Token: 0x17001C25 RID: 7205
		// (get) Token: 0x0600B481 RID: 46209
		// (set) Token: 0x0600B482 RID: 46210
		float GridSizeZ { get; set; }

		// Token: 0x17001C26 RID: 7206
		// (get) Token: 0x0600B483 RID: 46211
		// (set) Token: 0x0600B484 RID: 46212
		float SteppingLengthX { get; set; }

		// Token: 0x17001C27 RID: 7207
		// (get) Token: 0x0600B485 RID: 46213
		// (set) Token: 0x0600B486 RID: 46214
		float SteppingLengthY { get; set; }

		// Token: 0x17001C28 RID: 7208
		// (get) Token: 0x0600B487 RID: 46215
		// (set) Token: 0x0600B488 RID: 46216
		float SteppingLengthZ { get; set; }

		// Token: 0x17001C29 RID: 7209
		// (get) Token: 0x0600B489 RID: 46217
		// (set) Token: 0x0600B48A RID: 46218
		float GridOffsetX { get; set; }

		// Token: 0x17001C2A RID: 7210
		// (get) Token: 0x0600B48B RID: 46219
		// (set) Token: 0x0600B48C RID: 46220
		float GridOffsetY { get; set; }

		// Token: 0x17001C2B RID: 7211
		// (get) Token: 0x0600B48D RID: 46221
		// (set) Token: 0x0600B48E RID: 46222
		float GridOffsetZ { get; set; }

		// Token: 0x17001C2C RID: 7212
		// (get) Token: 0x0600B48F RID: 46223
		// (set) Token: 0x0600B490 RID: 46224
		float OffsetFactor { get; set; }
	}
}
