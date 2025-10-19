using System;
using EFT.AssetsManager;

// Token: 0x020020F1 RID: 8433
public interface GInterface504
{
	// Token: 0x060107D1 RID: 67537
	void OnCreatePoolRoleModel(AssetPoolObject assetPoolObject);

	// Token: 0x060107D2 RID: 67538
	void OnCreatePoolObject(AssetPoolObject assetPoolObject);

	// Token: 0x060107D3 RID: 67539
	void OnGetFromPool(AssetPoolObject assetPoolObject);

	// Token: 0x060107D4 RID: 67540
	void OnReturnToPool(AssetPoolObject assetPoolObject);

	// Token: 0x060107D5 RID: 67541
	void InheritRoleModelData(GInterface504 roleModel);

	// Token: 0x17002B9D RID: 11165
	// (get) Token: 0x060107D6 RID: 67542
	// (set) Token: 0x060107D7 RID: 67543
	bool enabled { get; set; }
}
