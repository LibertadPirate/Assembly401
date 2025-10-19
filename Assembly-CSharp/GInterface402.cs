using System;

// Token: 0x020018EE RID: 6382
public interface GInterface402
{
	// Token: 0x17002017 RID: 8215
	// (get) Token: 0x0600C6CF RID: 50895
	int Durability { get; }

	// Token: 0x17002018 RID: 8216
	// (get) Token: 0x0600C6D0 RID: 50896
	int MaxDurability { get; }

	// Token: 0x17002019 RID: 8217
	// (get) Token: 0x0600C6D1 RID: 50897
	float MinRepairDegradation { get; }

	// Token: 0x1700201A RID: 8218
	// (get) Token: 0x0600C6D2 RID: 50898
	float MaxRepairDegradation { get; }

	// Token: 0x1700201B RID: 8219
	// (get) Token: 0x0600C6D3 RID: 50899
	float MinRepairKitDegradation { get; }

	// Token: 0x1700201C RID: 8220
	// (get) Token: 0x0600C6D4 RID: 50900
	float MaxRepairKitDegradation { get; }
}
