using System;

// Token: 0x02001C8E RID: 7310
public interface GInterface466
{
	// Token: 0x1700267C RID: 9852
	// (get) Token: 0x0600DD7E RID: 56702
	bool IsAdjustableOptic { get; }

	// Token: 0x1700267D RID: 9853
	// (get) Token: 0x0600DD7F RID: 56703
	float NearClipPlane { get; }

	// Token: 0x1700267E RID: 9854
	// (get) Token: 0x0600DD80 RID: 56704
	float FarClipPlane { get; }

	// Token: 0x1700267F RID: 9855
	// (get) Token: 0x0600DD81 RID: 56705
	bool OpticCullingMask { get; }

	// Token: 0x17002680 RID: 9856
	// (get) Token: 0x0600DD82 RID: 56706
	float OpticCullingMaskScale { get; }

	// Token: 0x17002681 RID: 9857
	// (get) Token: 0x0600DD83 RID: 56707
	bool CameraLodBiasController { get; }

	// Token: 0x17002682 RID: 9858
	// (get) Token: 0x0600DD84 RID: 56708
	float LodBiasFactor { get; }
}
