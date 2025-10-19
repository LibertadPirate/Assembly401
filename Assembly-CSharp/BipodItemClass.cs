using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x02001970 RID: 6512
public class BipodItemClass : FunctionalModItemClass
{
	// Token: 0x170020F6 RID: 8438
	// (get) Token: 0x0600C934 RID: 51508 RVA: 0x001FCC9D File Offset: 0x001FAE9D
	public float BipodRecoilMultiplier
	{
		get
		{
			return base.GetTemplate<BipodTemplateClass>().BipodRecoilMultiplier;
		}
	}

	// Token: 0x170020F7 RID: 8439
	// (get) Token: 0x0600C935 RID: 51509 RVA: 0x001FCCAA File Offset: 0x001FAEAA
	public float BipodReturnHandSpeedMultiplier
	{
		get
		{
			return base.GetTemplate<BipodTemplateClass>().BipodReturnHandSpeedMultiplier;
		}
	}

	// Token: 0x170020F8 RID: 8440
	// (get) Token: 0x0600C936 RID: 51510 RVA: 0x001FCCB7 File Offset: 0x001FAEB7
	public float BipodCameraSnapMultiplier
	{
		get
		{
			return base.GetTemplate<BipodTemplateClass>().BipodCameraSnapMultiplier;
		}
	}

	// Token: 0x170020F9 RID: 8441
	// (get) Token: 0x0600C937 RID: 51511 RVA: 0x001FCCC4 File Offset: 0x001FAEC4
	public float BipodOutOfStaminaBreathMultiplier
	{
		get
		{
			return base.GetTemplate<BipodTemplateClass>().BipodOutOfStaminaBreathMultiplier;
		}
	}

	// Token: 0x170020FA RID: 8442
	// (get) Token: 0x0600C938 RID: 51512 RVA: 0x001FCCD1 File Offset: 0x001FAED1
	public Vector2 YawLimitProneBipod
	{
		get
		{
			return base.GetTemplate<BipodTemplateClass>().YawLimitProneBipod;
		}
	}

	// Token: 0x170020FB RID: 8443
	// (get) Token: 0x0600C939 RID: 51513 RVA: 0x001FCCDE File Offset: 0x001FAEDE
	public Vector2 PitchLimitProneBipod
	{
		get
		{
			return base.GetTemplate<BipodTemplateClass>().PitchLimitProneBipod;
		}
	}

	// Token: 0x0600C93A RID: 51514 RVA: 0x00554560 File Offset: 0x00552760
	public BipodItemClass(string id, BipodTemplateClass template) : base(id, template)
	{
		ItemAttributeClass itemAttributeClass = new ItemAttributeClass(EItemAttributeId.BipodRecoilMultiplier);
		itemAttributeClass.Name = EItemAttributeId.BipodRecoilMultiplier.GetName();
		itemAttributeClass.Base = new Func<float>(this.method_28);
		itemAttributeClass.LessIsGood = true;
		itemAttributeClass.StringValue = new Func<string>(this.method_29);
		itemAttributeClass.DisplayType = new Func<EItemAttributeDisplayType>(BipodItemClass.Class2340.class2340_0.method_0);
		itemAttributeClass.LabelVariations = EItemAttributeLabelVariations.Colored;
		base.SafelyAddAttributeToList(itemAttributeClass);
	}

	// Token: 0x0600C93B RID: 51515 RVA: 0x001FCCEB File Offset: 0x001FAEEB
	[CompilerGenerated]
	public float method_28()
	{
		return this.BipodRecoilMultiplier - 1f;
	}

	// Token: 0x0600C93C RID: 51516 RVA: 0x005545EC File Offset: 0x005527EC
	[CompilerGenerated]
	public string method_29()
	{
		return ((this.BipodRecoilMultiplier - 1f) * 100f).ToString() + "%";
	}

	// Token: 0x0200312B RID: 12587
	[CompilerGenerated]
	[Serializable]
	public class Class2340
	{
		// Token: 0x06013F10 RID: 81680 RVA: 0x00250A79 File Offset: 0x0024EC79
		public EItemAttributeDisplayType method_0()
		{
			return EItemAttributeDisplayType.Compact;
		}

		// Token: 0x04010A2C RID: 68140
		public static readonly BipodItemClass.Class2340 class2340_0 = new BipodItemClass.Class2340();

		// Token: 0x04010A2D RID: 68141
		public static Func<EItemAttributeDisplayType> func_0;
	}
}
