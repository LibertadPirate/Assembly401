using System;
using EFT.InventoryLogic;

// Token: 0x020018F6 RID: 6390
public interface GInterface404 : IAdjustableOpticData
{
	// Token: 0x1700202A RID: 8234
	// (get) Token: 0x0600C6ED RID: 50925
	int ScopesCount { get; }

	// Token: 0x1700202B RID: 8235
	// (get) Token: 0x0600C6EE RID: 50926
	int[] ModesCount { get; }

	// Token: 0x1700202C RID: 8236
	// (get) Token: 0x0600C6EF RID: 50927
	float[][] Zooms { get; }

	// Token: 0x1700202D RID: 8237
	// (get) Token: 0x0600C6F0 RID: 50928
	float[][] AimSensitivity { get; }

	// Token: 0x1700202E RID: 8238
	// (get) Token: 0x0600C6F1 RID: 50929
	int[][] CalibrationDistances { get; }

	// Token: 0x1700202F RID: 8239
	// (get) Token: 0x0600C6F2 RID: 50930
	string CustomAimPlane { get; }
}
