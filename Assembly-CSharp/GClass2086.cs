using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Animations;
using EFT.AssetsManager;

// Token: 0x02001115 RID: 4373
public class GClass2086 : GInterface504
{
	// Token: 0x170014B1 RID: 5297
	// (get) Token: 0x0600886A RID: 34922 RVA: 0x001D2D44 File Offset: 0x001D0F44
	public WeaponPrefab WeaponPrefab
	{
		get
		{
			return this.WeaponPrefab_0;
		}
	}

	// Token: 0x170014B2 RID: 5298
	// (get) Token: 0x0600886B RID: 34923 RVA: 0x001D2D4C File Offset: 0x001D0F4C
	// (set) Token: 0x0600886C RID: 34924 RVA: 0x001D2D54 File Offset: 0x001D0F54
	public ProceduralWeaponAnimation ProceduralWeaponAnimation { get; set; }

	// Token: 0x0600886D RID: 34925 RVA: 0x001D2D5D File Offset: 0x001D0F5D
	public virtual void OnCreatePoolObjectInit(WeaponPrefab weaponPrefab)
	{
		this.WeaponPrefab_0 = weaponPrefab;
	}

	// Token: 0x0600886E RID: 34926 RVA: 0x001D2D66 File Offset: 0x001D0F66
	public virtual void AfterGetFromPoolInit(ProceduralWeaponAnimation proceduralWeaponAnimation, GClass768 containerCollectionView, bool isYourPlayer)
	{
		this.ProceduralWeaponAnimation = proceduralWeaponAnimation;
		this.Gclass768_0 = containerCollectionView;
		this.Bool_0 = isYourPlayer;
	}

	// Token: 0x0600886F RID: 34927 RVA: 0x001D2D7D File Offset: 0x001D0F7D
	public virtual void SetPointOfView(EPointOfView pointOfView)
	{
		this.EpointOfView_0 = pointOfView;
	}

	// Token: 0x06008870 RID: 34928 RVA: 0x001D2D86 File Offset: 0x001D0F86
	public virtual void OnCreatePoolRoleModel(AssetPoolObject assetPoolObject)
	{
	}

	// Token: 0x06008871 RID: 34929 RVA: 0x001D2D88 File Offset: 0x001D0F88
	public virtual void OnCreatePoolObject(AssetPoolObject assetPoolObject)
	{
	}

	// Token: 0x06008872 RID: 34930 RVA: 0x001D2D8A File Offset: 0x001D0F8A
	public virtual void OnGetFromPool(AssetPoolObject assetPoolObject)
	{
	}

	// Token: 0x06008873 RID: 34931 RVA: 0x001D2D8C File Offset: 0x001D0F8C
	public virtual void OnReturnToPool(AssetPoolObject assetPoolObject)
	{
		this.ProceduralWeaponAnimation = null;
		GClass768 gclass768_ = this.Gclass768_0;
		if (gclass768_ != null)
		{
			gclass768_.Dispose();
		}
		this.Gclass768_0 = null;
	}

	// Token: 0x06008874 RID: 34932 RVA: 0x001D2DAD File Offset: 0x001D0FAD
	public virtual void InheritRoleModelData(GInterface504 roleModel)
	{
	}

	// Token: 0x170014B3 RID: 5299
	// (get) Token: 0x06008875 RID: 34933 RVA: 0x001D2DAF File Offset: 0x001D0FAF
	// (set) Token: 0x06008876 RID: 34934 RVA: 0x001D2DB7 File Offset: 0x001D0FB7
	public virtual bool enabled { get; set; }

	// Token: 0x06008877 RID: 34935 RVA: 0x001D2DC0 File Offset: 0x001D0FC0
	public virtual void OnWeaponInit()
	{
	}

	// Token: 0x04007199 RID: 29081
	[NonSerialized]
	public WeaponPrefab WeaponPrefab_0;

	// Token: 0x0400719A RID: 29082
	[NonSerialized]
	public EPointOfView EpointOfView_0;

	// Token: 0x0400719B RID: 29083
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400719C RID: 29084
	[CompilerGenerated]
	[NonSerialized]
	public ProceduralWeaponAnimation ProceduralWeaponAnimation_0;

	// Token: 0x0400719D RID: 29085
	[NonSerialized]
	public GClass768 Gclass768_0;

	// Token: 0x0400719E RID: 29086
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_1;
}
