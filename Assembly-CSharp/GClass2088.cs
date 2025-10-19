using System;
using UnityEngine;

// Token: 0x02001120 RID: 4384
public abstract class GClass2088
{
	// Token: 0x060088AE RID: 34990 RVA: 0x001D307B File Offset: 0x001D127B
	public void Init(GameObject gameObject, MagazineItemClass magazine, bool isAnimated)
	{
		this.GameObject_0 = gameObject;
		this.MagazineItemClass = magazine;
		this.Bool_0 = isAnimated;
		this.CacheDataTransforms();
		this.InitializeVisualOnStart();
	}

	// Token: 0x060088AF RID: 34991 RVA: 0x001D309E File Offset: 0x001D129E
	public void OnReturnToPool()
	{
		this.ReturnVisualPartsToPool();
		this.Reset();
	}

	// Token: 0x060088B0 RID: 34992
	public abstract void Update();

	// Token: 0x060088B1 RID: 34993 RVA: 0x001D30AC File Offset: 0x001D12AC
	public virtual void Reset()
	{
		this.MagazineItemClass = null;
		this.GameObject_0 = null;
		this.Bool_0 = false;
	}

	// Token: 0x060088B2 RID: 34994
	public abstract void InitializeVisualOnStart();

	// Token: 0x060088B3 RID: 34995
	public abstract void ReturnVisualPartsToPool();

	// Token: 0x060088B4 RID: 34996
	public abstract void CacheDataTransforms();

	// Token: 0x060088B5 RID: 34997
	public abstract void RefreshVisualParts();

	// Token: 0x060088B6 RID: 34998 RVA: 0x001D30C3 File Offset: 0x001D12C3
	public GClass2088()
	{
	}

	// Token: 0x040071D2 RID: 29138
	[NonSerialized]
	public const string String_0 = "patron_";

	// Token: 0x040071D3 RID: 29139
	[NonSerialized]
	public MagazineItemClass MagazineItemClass;

	// Token: 0x040071D4 RID: 29140
	[NonSerialized]
	public GameObject GameObject_0;

	// Token: 0x040071D5 RID: 29141
	[NonSerialized]
	public bool Bool_0;
}
