using System;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x020018C4 RID: 6340
public class ExplosiveItemComponentClass : ReadonlyItemComponent<GInterface386>, IExplosiveItem
{
	// Token: 0x0600C625 RID: 50725 RVA: 0x001FAD81 File Offset: 0x001F8F81
	public ExplosiveItemComponentClass(GInterface386 explosiveItemTemplate) : base(explosiveItemTemplate)
	{
	}

	// Token: 0x17001FBB RID: 8123
	// (get) Token: 0x0600C626 RID: 50726 RVA: 0x001FAD8A File Offset: 0x001F8F8A
	public Vector3 Blindness
	{
		get
		{
			return this.Template.Blindness;
		}
	}

	// Token: 0x17001FBC RID: 8124
	// (get) Token: 0x0600C627 RID: 50727 RVA: 0x001FAD97 File Offset: 0x001F8F97
	public Vector3 Contusion
	{
		get
		{
			return this.Template.Contusion;
		}
	}

	// Token: 0x17001FBD RID: 8125
	// (get) Token: 0x0600C628 RID: 50728 RVA: 0x001FADA4 File Offset: 0x001F8FA4
	public Vector3 ArmorDistanceDistanceDamage
	{
		get
		{
			return this.Template.ArmorDistanceDistanceDamage;
		}
	}

	// Token: 0x17001FBE RID: 8126
	// (get) Token: 0x0600C629 RID: 50729 RVA: 0x001FADB1 File Offset: 0x001F8FB1
	public float MinExplosionDistance
	{
		get
		{
			return this.Template.MinExplosionDistance;
		}
	}

	// Token: 0x17001FBF RID: 8127
	// (get) Token: 0x0600C62A RID: 50730 RVA: 0x001FADBE File Offset: 0x001F8FBE
	public float MaxExplosionDistance
	{
		get
		{
			return this.Template.MaxExplosionDistance;
		}
	}

	// Token: 0x17001FC0 RID: 8128
	// (get) Token: 0x0600C62B RID: 50731 RVA: 0x001FADCB File Offset: 0x001F8FCB
	public int FragmentsCount
	{
		get
		{
			return this.Template.FragmentsCount;
		}
	}

	// Token: 0x17001FC1 RID: 8129
	// (get) Token: 0x0600C62C RID: 50732 RVA: 0x001FADD8 File Offset: 0x001F8FD8
	public float GetStrength
	{
		get
		{
			return this.Template.ExplosionStrength;
		}
	}

	// Token: 0x0600C62D RID: 50733 RVA: 0x0054E724 File Offset: 0x0054C924
	public AmmoItemClass CreateFragment()
	{
		if (!Singleton<ItemFactoryClass>.Instance.ItemTemplates.ContainsKey(this.Template.FragmentType))
		{
			return null;
		}
		return (AmmoItemClass)Singleton<ItemFactoryClass>.Instance.CreateItem(MongoID.Generate(true), this.Template.FragmentType, null);
	}

	// Token: 0x17001FC2 RID: 8130
	// (get) Token: 0x0600C62E RID: 50734 RVA: 0x001FADE5 File Offset: 0x001F8FE5
	public bool IsDummy
	{
		get
		{
			return this.Template.GrenadeComponentIsDummy;
		}
	}
}
