using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace EFT.InventoryLogic
{
	// Token: 0x020018B7 RID: 6327
	public class ArmorHolderComponent : GClass3379
	{
		// Token: 0x17001F95 RID: 8085
		// (get) Token: 0x0600C5DC RID: 50652 RVA: 0x001FAAB2 File Offset: 0x001F8CB2
		public EArmorMaterial EArmorMaterial_0
		{
			get
			{
				return this.Ginterface383_0.ArmorMaterial;
			}
		}

		// Token: 0x17001F96 RID: 8086
		// (get) Token: 0x0600C5DD RID: 50653 RVA: 0x001FAABF File Offset: 0x001F8CBF
		public EArmorType EArmorType_0
		{
			get
			{
				return this.Ginterface383_0.ArmorType;
			}
		}

		// Token: 0x17001F97 RID: 8087
		// (get) Token: 0x0600C5DE RID: 50654 RVA: 0x001FAACC File Offset: 0x001F8CCC
		public IEnumerable<EBodyPartColliderType> IEnumerable_0
		{
			get
			{
				return this.CompoundItem_0.GetItemComponentsInChildren(true).SelectMany(new Func<CompositeArmorComponent, IEnumerable<EBodyPartColliderType>>(ArmorHolderComponent.Class2282.class2282_0.method_0)).Distinct<EBodyPartColliderType>();
			}
		}

		// Token: 0x17001F98 RID: 8088
		// (get) Token: 0x0600C5DF RID: 50655 RVA: 0x001FAB03 File Offset: 0x001F8D03
		public IEnumerable<EArmorPlateCollider> IEnumerable_1
		{
			get
			{
				return this.CompoundItem_0.GetItemComponentsInChildren(true).SelectMany(new Func<CompositeArmorComponent, IEnumerable<EArmorPlateCollider>>(ArmorHolderComponent.Class2282.class2282_0.method_1)).Distinct<EArmorPlateCollider>();
			}
		}

		// Token: 0x17001F99 RID: 8089
		// (get) Token: 0x0600C5E0 RID: 50656 RVA: 0x001FAB3A File Offset: 0x001F8D3A
		public IEnumerable<ArmorPlateItemClass> ArmorPlates
		{
			get
			{
				return this.method_1(ArmorHolderComponent.EArmorPlateFiltering.Both);
			}
		}

		// Token: 0x17001F9A RID: 8090
		// (get) Token: 0x0600C5E1 RID: 50657 RVA: 0x001FAB43 File Offset: 0x001F8D43
		public IEnumerable<ArmorPlateItemClass> LockedArmorPlates
		{
			get
			{
				return this.method_1(ArmorHolderComponent.EArmorPlateFiltering.Locked);
			}
		}

		// Token: 0x17001F9B RID: 8091
		// (get) Token: 0x0600C5E2 RID: 50658 RVA: 0x001FAB4C File Offset: 0x001F8D4C
		public IEnumerable<ArmorPlateItemClass> MoveAbleArmorPlates
		{
			get
			{
				return this.method_1(ArmorHolderComponent.EArmorPlateFiltering.MoveAble);
			}
		}

		// Token: 0x17001F9C RID: 8092
		// (get) Token: 0x0600C5E3 RID: 50659 RVA: 0x001FAB55 File Offset: 0x001F8D55
		public IEnumerable<GClass3125> ArmorSlots
		{
			get
			{
				return this.method_0(ArmorHolderComponent.EArmorPlateFiltering.Both);
			}
		}

		// Token: 0x17001F9D RID: 8093
		// (get) Token: 0x0600C5E4 RID: 50660 RVA: 0x001FAB5E File Offset: 0x001F8D5E
		public IEnumerable<GClass3125> LockedArmorSlots
		{
			get
			{
				return this.method_0(ArmorHolderComponent.EArmorPlateFiltering.Locked);
			}
		}

		// Token: 0x17001F9E RID: 8094
		// (get) Token: 0x0600C5E5 RID: 50661 RVA: 0x001FAB67 File Offset: 0x001F8D67
		public IEnumerable<GClass3125> MoveAbleArmorSlots
		{
			get
			{
				return this.method_0(ArmorHolderComponent.EArmorPlateFiltering.MoveAble);
			}
		}

		// Token: 0x0600C5E6 RID: 50662 RVA: 0x001FAB70 File Offset: 0x001F8D70
		public IEnumerable<GClass3125> method_0(ArmorHolderComponent.EArmorPlateFiltering filtering)
		{
			ArmorHolderComponent.Class2285 @class = new ArmorHolderComponent.Class2285(-2);
			@class.armorHolderComponent_0 = this;
			@class.earmorPlateFiltering_1 = filtering;
			return @class;
		}

		// Token: 0x0600C5E7 RID: 50663 RVA: 0x001FAB87 File Offset: 0x001F8D87
		public IEnumerable<ArmorPlateItemClass> method_1(ArmorHolderComponent.EArmorPlateFiltering filtering)
		{
			ArmorHolderComponent.Class2284 @class = new ArmorHolderComponent.Class2284(-2);
			@class.armorHolderComponent_0 = this;
			@class.earmorPlateFiltering_1 = filtering;
			return @class;
		}

		// Token: 0x0600C5E8 RID: 50664 RVA: 0x0054DB18 File Offset: 0x0054BD18
		public bool IsModSuitable(Item item)
		{
			foreach (Slot slot in this.CompoundItem_0.AllSlots)
			{
				if (!slot.Locked && slot.CanAccept(item))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600C5E9 RID: 50665 RVA: 0x0054DB7C File Offset: 0x0054BD7C
		public ArmorHolderComponent(CompoundItem item, GInterface383 template)
		{
			ArmorHolderComponent.Class2283 @class = new ArmorHolderComponent.Class2283();
			@class.item = item;
			base..ctor(@class.item);
			@class.armorHolderComponent_0 = this;
			this.CompoundItem_0 = @class.item;
			this.Ginterface383_0 = template;
			@class.item.AddOrReplaceAttribute(new ItemAttributeClass(EItemAttributeId.ArmorZone)
			{
				IsTextValueDisplayable = false,
				Name = EItemAttributeId.ArmorZone.GetName(),
				Base = new Func<float>(@class.method_0),
				StringValue = new Func<string>(@class.method_1),
				DisplayType = new Func<EItemAttributeDisplayType>(@class.method_2)
			}, false);
			if (this.CompoundItem_0 is HeadwearItemClass || this.CompoundItem_0 is FaceCoverItemClass)
			{
				Item item2 = @class.item;
				ItemAttributeClass itemAttributeClass = new ItemAttributeClass(EItemAttributeId.Ricochet);
				itemAttributeClass.Name = EItemAttributeId.Ricochet.GetName();
				itemAttributeClass.StringValue = new Func<string>(@class.method_3);
				itemAttributeClass.DisplayType = new Func<EItemAttributeDisplayType>(ArmorHolderComponent.Class2282.class2282_0.method_5);
				item2.AddOrReplaceAttribute(itemAttributeClass, false);
			}
			@class.item.AddOrReplaceAttribute(new ItemAttributeClass(EItemAttributeId.ArmorClass)
			{
				Name = EItemAttributeId.ArmorClass.GetName(),
				StringValue = new Func<string>(@class.method_4),
				MultiLineInfo = new Func<GClass3843>(@class.method_5),
				DisplayType = new Func<EItemAttributeDisplayType>(@class.method_6)
			}, false);
		}

		// Token: 0x04009BE2 RID: 39906
		[NonSerialized]
		public GInterface383 Ginterface383_0;

		// Token: 0x04009BE3 RID: 39907
		[NonSerialized]
		public CompoundItem CompoundItem_0;

		// Token: 0x020030D7 RID: 12503
		public enum EArmorPlateFiltering
		{
			// Token: 0x04010934 RID: 67892
			Both,
			// Token: 0x04010935 RID: 67893
			Locked,
			// Token: 0x04010936 RID: 67894
			MoveAble
		}

		// Token: 0x020030D8 RID: 12504
		[CompilerGenerated]
		[Serializable]
		public class Class2282
		{
			// Token: 0x06013DDC RID: 81372 RVA: 0x0024FB9E File Offset: 0x0024DD9E
			public IEnumerable<EBodyPartColliderType> method_0(CompositeArmorComponent x)
			{
				return x.ArmorColliders;
			}

			// Token: 0x06013DDD RID: 81373 RVA: 0x0024FBA6 File Offset: 0x0024DDA6
			public IEnumerable<EArmorPlateCollider> method_1(CompositeArmorComponent x)
			{
				return x.GetArmorPlateColliders();
			}

			// Token: 0x06013DDE RID: 81374 RVA: 0x0024FBAE File Offset: 0x0024DDAE
			public string method_2(EBodyPartColliderType zone)
			{
				return string.Format("Armor Zone {0}", zone).Localized(null);
			}

			// Token: 0x06013DDF RID: 81375 RVA: 0x0024FBC6 File Offset: 0x0024DDC6
			public string method_3(EArmorPlateCollider armorCollider)
			{
				return string.Format("Armor Zone {0}", armorCollider).Localized(null);
			}

			// Token: 0x06013DE0 RID: 81376 RVA: 0x0024FBDE File Offset: 0x0024DDDE
			public bool method_4(EBodyPartColliderType armorCollider)
			{
				return armorCollider.IsHeadCollider();
			}

			// Token: 0x06013DE1 RID: 81377 RVA: 0x0024FBE6 File Offset: 0x0024DDE6
			public EItemAttributeDisplayType method_5()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x04010937 RID: 67895
			public static readonly ArmorHolderComponent.Class2282 class2282_0 = new ArmorHolderComponent.Class2282();

			// Token: 0x04010938 RID: 67896
			public static Func<CompositeArmorComponent, IEnumerable<EBodyPartColliderType>> func_0;

			// Token: 0x04010939 RID: 67897
			public static Func<CompositeArmorComponent, IEnumerable<EArmorPlateCollider>> func_1;

			// Token: 0x0401093A RID: 67898
			public static Func<EBodyPartColliderType, string> func_2;

			// Token: 0x0401093B RID: 67899
			public static Func<EArmorPlateCollider, string> func_3;

			// Token: 0x0401093C RID: 67900
			public static Func<EBodyPartColliderType, bool> func_4;

			// Token: 0x0401093D RID: 67901
			public static Func<EItemAttributeDisplayType> func_5;
		}

		// Token: 0x020030D9 RID: 12505
		[CompilerGenerated]
		public class Class2283
		{
			// Token: 0x06013DE3 RID: 81379 RVA: 0x0024FBF1 File Offset: 0x0024DDF1
			public float method_0()
			{
				return (float)(this.armorHolderComponent_0.IEnumerable_0.Count<EBodyPartColliderType>() + this.armorHolderComponent_0.IEnumerable_1.Count<EArmorPlateCollider>());
			}

			// Token: 0x06013DE4 RID: 81380 RVA: 0x006DDBD8 File Offset: 0x006DBDD8
			public string method_1()
			{
				return string.Join("\n", this.armorHolderComponent_0.IEnumerable_0.Select(new Func<EBodyPartColliderType, string>(ArmorHolderComponent.Class2282.class2282_0.method_2)).Concat(this.armorHolderComponent_0.IEnumerable_1.Select(new Func<EArmorPlateCollider, string>(ArmorHolderComponent.Class2282.class2282_0.method_3))).Distinct<string>());
			}

			// Token: 0x06013DE5 RID: 81381 RVA: 0x0024FC15 File Offset: 0x0024DE15
			public EItemAttributeDisplayType method_2()
			{
				if (this.armorHolderComponent_0.IEnumerable_0.Count<EBodyPartColliderType>() + this.armorHolderComponent_0.IEnumerable_1.Count<EArmorPlateCollider>() <= 1)
				{
					return EItemAttributeDisplayType.Compact;
				}
				return EItemAttributeDisplayType.CompactWithTooltip;
			}

			// Token: 0x06013DE6 RID: 81382 RVA: 0x006DDC58 File Offset: 0x006DBE58
			public string method_3()
			{
				foreach (CompositeArmorComponent compositeArmorComponent in this.armorHolderComponent_0.CompoundItem_0.GetItemComponentsInChildren(true))
				{
					if (compositeArmorComponent.ArmorColliders.Any(new Func<EBodyPartColliderType, bool>(ArmorHolderComponent.Class2282.class2282_0.method_4)))
					{
						return ((compositeArmorComponent.Template.RicochetVals.y > 0.3f) ? "RHigh" : ((compositeArmorComponent.Template.RicochetVals.y > 0.15f) ? "RMed" : "RLow")).Localized(null);
					}
				}
				return string.Empty;
			}

			// Token: 0x06013DE7 RID: 81383 RVA: 0x006DDD28 File Offset: 0x006DBF28
			public string method_4()
			{
				CompositeArmorComponent compositeArmorComponent = this.item.GetItemComponentsInChildren(true).FirstOrDefault<CompositeArmorComponent>();
				if (compositeArmorComponent == null)
				{
					return 0.ToString();
				}
				return compositeArmorComponent.ArmorClass.ToString();
			}

			// Token: 0x06013DE8 RID: 81384 RVA: 0x0024FC3E File Offset: 0x0024DE3E
			public GClass3843 method_5()
			{
				return new GClass3843(this.item, false);
			}

			// Token: 0x06013DE9 RID: 81385 RVA: 0x0024FC4C File Offset: 0x0024DE4C
			public EItemAttributeDisplayType method_6()
			{
				if (this.item.GetItemComponentsInChildren(true).ToArray<CompositeArmorComponent>().Length <= 1)
				{
					return EItemAttributeDisplayType.Compact;
				}
				return EItemAttributeDisplayType.CompactWithTooltip;
			}

			// Token: 0x0401093E RID: 67902
			public ArmorHolderComponent armorHolderComponent_0;

			// Token: 0x0401093F RID: 67903
			public CompoundItem item;
		}
	}
}
