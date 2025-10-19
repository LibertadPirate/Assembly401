using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x02001A2C RID: 6700
public class ThrowWeapItemClass : Item, IExplosiveItem
{
	// Token: 0x1700224F RID: 8783
	// (get) Token: 0x0600CBFC RID: 52220 RVA: 0x001FE97D File Offset: 0x001FCB7D
	public float GetExplDelay
	{
		get
		{
			return base.GetTemplate<ThrowWeapTemplateClass>().ExplDelay;
		}
	}

	// Token: 0x17002250 RID: 8784
	// (get) Token: 0x0600CBFD RID: 52221 RVA: 0x001FE98A File Offset: 0x001FCB8A
	public float GetStrength
	{
		get
		{
			return base.GetTemplate<ThrowWeapTemplateClass>().Strength;
		}
	}

	// Token: 0x17002251 RID: 8785
	// (get) Token: 0x0600CBFE RID: 52222 RVA: 0x001FE997 File Offset: 0x001FCB97
	public float EmitTime
	{
		get
		{
			return (float)base.GetTemplate<ThrowWeapTemplateClass>().EmitTime;
		}
	}

	// Token: 0x17002252 RID: 8786
	// (get) Token: 0x0600CBFF RID: 52223 RVA: 0x001FE9A5 File Offset: 0x001FCBA5
	public float MinTimeToContactExplode
	{
		get
		{
			return base.GetTemplate<ThrowWeapTemplateClass>().MinTimeToContactExplode;
		}
	}

	// Token: 0x17002253 RID: 8787
	// (get) Token: 0x0600CC00 RID: 52224 RVA: 0x001FE9B2 File Offset: 0x001FCBB2
	public ThrowWeapType ThrowType
	{
		get
		{
			return base.GetTemplate<ThrowWeapTemplateClass>().ThrowType;
		}
	}

	// Token: 0x17002254 RID: 8788
	// (get) Token: 0x0600CC01 RID: 52225 RVA: 0x001FE9BF File Offset: 0x001FCBBF
	public Vector3 Blindness
	{
		get
		{
			return base.GetTemplate<ThrowWeapTemplateClass>().Blindness;
		}
	}

	// Token: 0x17002255 RID: 8789
	// (get) Token: 0x0600CC02 RID: 52226 RVA: 0x001FE9CC File Offset: 0x001FCBCC
	public Vector3 Contusion
	{
		get
		{
			return base.GetTemplate<ThrowWeapTemplateClass>().Contusion;
		}
	}

	// Token: 0x17002256 RID: 8790
	// (get) Token: 0x0600CC03 RID: 52227 RVA: 0x001FE9D9 File Offset: 0x001FCBD9
	public Vector3 ArmorDistanceDistanceDamage
	{
		get
		{
			return base.GetTemplate<ThrowWeapTemplateClass>().ArmorDistanceDistanceDamage;
		}
	}

	// Token: 0x17002257 RID: 8791
	// (get) Token: 0x0600CC04 RID: 52228 RVA: 0x001FE9E6 File Offset: 0x001FCBE6
	public float MinExplosionDistance
	{
		get
		{
			return base.GetTemplate<ThrowWeapTemplateClass>().MinExplosionDistance;
		}
	}

	// Token: 0x17002258 RID: 8792
	// (get) Token: 0x0600CC05 RID: 52229 RVA: 0x001FE9F3 File Offset: 0x001FCBF3
	public float MaxExplosionDistance
	{
		get
		{
			return base.GetTemplate<ThrowWeapTemplateClass>().MaxExplosionDistance;
		}
	}

	// Token: 0x17002259 RID: 8793
	// (get) Token: 0x0600CC06 RID: 52230 RVA: 0x001FEA00 File Offset: 0x001FCC00
	public int FragmentsCount
	{
		get
		{
			return base.GetTemplate<ThrowWeapTemplateClass>().FragmentsCount;
		}
	}

	// Token: 0x1700225A RID: 8794
	// (get) Token: 0x0600CC07 RID: 52231 RVA: 0x001FEA0D File Offset: 0x001FCC0D
	public float MinFragmentDamage
	{
		get
		{
			return base.GetTemplate<ThrowWeapTemplateClass>().MinFragmentDamage;
		}
	}

	// Token: 0x1700225B RID: 8795
	// (get) Token: 0x0600CC08 RID: 52232 RVA: 0x001FEA1A File Offset: 0x001FCC1A
	public float MaxFragmentDamage
	{
		get
		{
			return base.GetTemplate<ThrowWeapTemplateClass>().MaxFragmentDamage;
		}
	}

	// Token: 0x1700225C RID: 8796
	// (get) Token: 0x0600CC09 RID: 52233 RVA: 0x001FEA27 File Offset: 0x001FCC27
	public string FragmentType
	{
		get
		{
			return base.GetTemplate<ThrowWeapTemplateClass>().FragmentType;
		}
	}

	// Token: 0x1700225D RID: 8797
	// (get) Token: 0x0600CC0A RID: 52234 RVA: 0x001FEA34 File Offset: 0x001FCC34
	public bool CanBeHiddenDuringThrow
	{
		get
		{
			return base.GetTemplate<ThrowWeapTemplateClass>().CanBeHiddenDuringThrow;
		}
	}

	// Token: 0x1700225E RID: 8798
	// (get) Token: 0x0600CC0B RID: 52235 RVA: 0x001FEA41 File Offset: 0x001FCC41
	public bool IsDummy
	{
		get
		{
			return this.MaxExplosionDistance < float.Epsilon && this.Blindness.y < float.Epsilon && this.Contusion.y < float.Epsilon;
		}
	}

	// Token: 0x1700225F RID: 8799
	// (get) Token: 0x0600CC0C RID: 52236 RVA: 0x001FEA76 File Offset: 0x001FCC76
	public string ExplosionEffectType
	{
		get
		{
			return base.GetTemplate<ThrowWeapTemplateClass>().ExplosionEffectType;
		}
	}

	// Token: 0x17002260 RID: 8800
	// (get) Token: 0x0600CC0D RID: 52237 RVA: 0x001FEA83 File Offset: 0x001FCC83
	public bool CanPlantOnGround
	{
		get
		{
			return base.GetTemplate<ThrowWeapTemplateClass>().CanPlantOnGround;
		}
	}

	// Token: 0x17002261 RID: 8801
	// (get) Token: 0x0600CC0E RID: 52238 RVA: 0x001FEA90 File Offset: 0x001FCC90
	public bool PlayFuzeSound
	{
		get
		{
			return base.GetTemplate<ThrowWeapTemplateClass>().PlayFuzeSound;
		}
	}

	// Token: 0x0600CC0F RID: 52239 RVA: 0x0055A55C File Offset: 0x0055875C
	public ThrowWeapItemClass(string id, ThrowWeapTemplateClass template) : base(id, template)
	{
		this.Attributes = new List<ItemAttributeClass>();
		ItemAttributeClass itemAttributeClass = new ItemAttributeClass(EItemAttributeId.ExplosionDelay);
		itemAttributeClass.Name = EItemAttributeId.ExplosionDelay.GetName();
		itemAttributeClass.Base = new Func<float>(this.method_5);
		itemAttributeClass.StringValue = new Func<string>(this.method_6);
		itemAttributeClass.DisplayType = new Func<EItemAttributeDisplayType>(ThrowWeapItemClass.Class2387.class2387_0.method_0);
		base.SafelyAddAttributeToList(itemAttributeClass);
		if (this.MinTimeToContactExplode > 0f)
		{
			ItemAttributeClass itemAttributeClass2 = new ItemAttributeClass(EItemAttributeId.PyrotechnicDelay);
			itemAttributeClass2.Name = EItemAttributeId.PyrotechnicDelay.GetName();
			itemAttributeClass2.Base = new Func<float>(this.method_7);
			itemAttributeClass2.StringValue = new Func<string>(this.method_8);
			itemAttributeClass2.DisplayType = new Func<EItemAttributeDisplayType>(ThrowWeapItemClass.Class2387.class2387_0.method_1);
			base.SafelyAddAttributeToList(itemAttributeClass2);
		}
		ItemAttributeClass itemAttributeClass3 = new ItemAttributeClass(EItemAttributeId.MaximumThrowDamage);
		itemAttributeClass3.Name = EItemAttributeId.MaximumThrowDamage.GetName();
		itemAttributeClass3.Base = new Func<float>(this.method_9);
		itemAttributeClass3.StringValue = new Func<string>(this.method_10);
		itemAttributeClass3.DisplayType = new Func<EItemAttributeDisplayType>(ThrowWeapItemClass.Class2387.class2387_0.method_2);
		base.SafelyAddAttributeToList(itemAttributeClass3);
		ItemAttributeClass itemAttributeClass4 = new ItemAttributeClass(EItemAttributeId.ExplosionDistance);
		itemAttributeClass4.Name = EItemAttributeId.ExplosionDistance.GetName();
		itemAttributeClass4.Base = new Func<float>(this.method_11);
		itemAttributeClass4.StringValue = new Func<string>(this.method_12);
		itemAttributeClass4.DisplayType = new Func<EItemAttributeDisplayType>(ThrowWeapItemClass.Class2387.class2387_0.method_3);
		base.SafelyAddAttributeToList(itemAttributeClass4);
		ItemAttributeClass itemAttributeClass5 = new ItemAttributeClass(EItemAttributeId.FragmentsCount);
		itemAttributeClass5.Name = EItemAttributeId.FragmentsCount.GetName();
		itemAttributeClass5.Base = new Func<float>(this.method_13);
		itemAttributeClass5.StringValue = new Func<string>(this.method_14);
		itemAttributeClass5.DisplayType = new Func<EItemAttributeDisplayType>(ThrowWeapItemClass.Class2387.class2387_0.method_4);
		base.SafelyAddAttributeToList(itemAttributeClass5);
	}

	// Token: 0x0600CC10 RID: 52240 RVA: 0x0055A794 File Offset: 0x00558994
	public AmmoItemClass CreateFragment()
	{
		if (!Singleton<ItemFactoryClass>.Instance.ItemTemplates.ContainsKey(this.FragmentType))
		{
			return null;
		}
		return (AmmoItemClass)Singleton<ItemFactoryClass>.Instance.CreateItem(MongoID.Generate(true), this.FragmentType, null);
	}

	// Token: 0x0600CC11 RID: 52241 RVA: 0x001FEA9D File Offset: 0x001FCC9D
	public Item GetItem()
	{
		return this;
	}

	// Token: 0x0600CC12 RID: 52242 RVA: 0x001FEAA0 File Offset: 0x001FCCA0
	[CompilerGenerated]
	public float method_5()
	{
		return this.GetExplDelay;
	}

	// Token: 0x0600CC13 RID: 52243 RVA: 0x001FEAA8 File Offset: 0x001FCCA8
	[CompilerGenerated]
	public string method_6()
	{
		return string.Format("{0} {1}", this.GetExplDelay, "sec".Localized(null));
	}

	// Token: 0x0600CC14 RID: 52244 RVA: 0x001FEACA File Offset: 0x001FCCCA
	[CompilerGenerated]
	public float method_7()
	{
		return this.MinTimeToContactExplode;
	}

	// Token: 0x0600CC15 RID: 52245 RVA: 0x001FEAD2 File Offset: 0x001FCCD2
	[CompilerGenerated]
	public string method_8()
	{
		return string.Format("{0} {1}", this.MinTimeToContactExplode, "sec".Localized(null));
	}

	// Token: 0x0600CC16 RID: 52246 RVA: 0x001FEAF4 File Offset: 0x001FCCF4
	[CompilerGenerated]
	public float method_9()
	{
		return this.GetStrength;
	}

	// Token: 0x0600CC17 RID: 52247 RVA: 0x0055A7E0 File Offset: 0x005589E0
	[CompilerGenerated]
	public string method_10()
	{
		return this.GetStrength.ToString();
	}

	// Token: 0x0600CC18 RID: 52248 RVA: 0x001FEAFC File Offset: 0x001FCCFC
	[CompilerGenerated]
	public float method_11()
	{
		return this.MinExplosionDistance;
	}

	// Token: 0x0600CC19 RID: 52249 RVA: 0x0055A7FC File Offset: 0x005589FC
	[CompilerGenerated]
	public string method_12()
	{
		return string.Concat(new string[]
		{
			this.MinExplosionDistance.ToString(),
			" - ",
			this.MaxExplosionDistance.ToString(),
			" ",
			"meters".Localized(null)
		});
	}

	// Token: 0x0600CC1A RID: 52250 RVA: 0x001FEB04 File Offset: 0x001FCD04
	[CompilerGenerated]
	public float method_13()
	{
		return (float)this.FragmentsCount;
	}

	// Token: 0x0600CC1B RID: 52251 RVA: 0x0055A854 File Offset: 0x00558A54
	[CompilerGenerated]
	public string method_14()
	{
		return this.FragmentsCount.ToString();
	}

	// Token: 0x0200315E RID: 12638
	[CompilerGenerated]
	[Serializable]
	public class Class2387
	{
		// Token: 0x060140B7 RID: 82103 RVA: 0x00251CB0 File Offset: 0x0024FEB0
		public EItemAttributeDisplayType method_0()
		{
			return EItemAttributeDisplayType.Compact;
		}

		// Token: 0x060140B8 RID: 82104 RVA: 0x00251CB3 File Offset: 0x0024FEB3
		public EItemAttributeDisplayType method_1()
		{
			return EItemAttributeDisplayType.Compact;
		}

		// Token: 0x060140B9 RID: 82105 RVA: 0x00251CB6 File Offset: 0x0024FEB6
		public EItemAttributeDisplayType method_2()
		{
			return EItemAttributeDisplayType.Compact;
		}

		// Token: 0x060140BA RID: 82106 RVA: 0x00251CB9 File Offset: 0x0024FEB9
		public EItemAttributeDisplayType method_3()
		{
			return EItemAttributeDisplayType.Compact;
		}

		// Token: 0x060140BB RID: 82107 RVA: 0x00251CBC File Offset: 0x0024FEBC
		public EItemAttributeDisplayType method_4()
		{
			return EItemAttributeDisplayType.Compact;
		}

		// Token: 0x04010AF7 RID: 68343
		public static readonly ThrowWeapItemClass.Class2387 class2387_0 = new ThrowWeapItemClass.Class2387();

		// Token: 0x04010AF8 RID: 68344
		public static Func<EItemAttributeDisplayType> func_0;

		// Token: 0x04010AF9 RID: 68345
		public static Func<EItemAttributeDisplayType> func_1;

		// Token: 0x04010AFA RID: 68346
		public static Func<EItemAttributeDisplayType> func_2;

		// Token: 0x04010AFB RID: 68347
		public static Func<EItemAttributeDisplayType> func_3;

		// Token: 0x04010AFC RID: 68348
		public static Func<EItemAttributeDisplayType> func_4;
	}
}
