using System;

namespace EFT.Vaulting
{
	// Token: 0x020015EA RID: 5610
	public interface IGridSettings
	{
		// Token: 0x17001B7C RID: 7036
		// (get) Token: 0x0600B1CE RID: 45518
		float GridSizeX { get; }

		// Token: 0x17001B7D RID: 7037
		// (get) Token: 0x0600B1CF RID: 45519
		float GridSizeY { get; }

		// Token: 0x17001B7E RID: 7038
		// (get) Token: 0x0600B1D0 RID: 45520
		float GridSizeZ { get; }

		// Token: 0x17001B7F RID: 7039
		// (get) Token: 0x0600B1D1 RID: 45521
		float SteppingLengthX { get; }

		// Token: 0x17001B80 RID: 7040
		// (get) Token: 0x0600B1D2 RID: 45522
		float SteppingLengthY { get; }

		// Token: 0x17001B81 RID: 7041
		// (get) Token: 0x0600B1D3 RID: 45523
		float SteppingLengthZ { get; }

		// Token: 0x17001B82 RID: 7042
		// (get) Token: 0x0600B1D4 RID: 45524
		float GridOffsetX { get; }

		// Token: 0x17001B83 RID: 7043
		// (get) Token: 0x0600B1D5 RID: 45525
		float GridOffsetY { get; }

		// Token: 0x17001B84 RID: 7044
		// (get) Token: 0x0600B1D6 RID: 45526
		float GridOffsetZ { get; }

		// Token: 0x17001B85 RID: 7045
		// (get) Token: 0x0600B1D7 RID: 45527
		float OffsetFactor { get; }
	}
}
