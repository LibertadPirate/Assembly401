using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using UnityEngine;

namespace EFT.InventoryLogic
{
	// Token: 0x020018EF RID: 6383
	public class RepairableComponent : GClass3379, IRelativeComponent, IItemComponent
	{
		// Token: 0x1700201D RID: 8221
		// (get) Token: 0x0600C6D5 RID: 50901 RVA: 0x001FB372 File Offset: 0x001F9572
		public int TemplateDurability
		{
			get
			{
				return this.Ginterface402_0.MaxDurability;
			}
		}

		// Token: 0x1700201E RID: 8222
		// (get) Token: 0x0600C6D6 RID: 50902 RVA: 0x0054F7A4 File Offset: 0x0054D9A4
		public Vector2 RepairDegradation
		{
			get
			{
				ArmorComponent itemComponent = this.Item.GetItemComponent<ArmorComponent>();
				if (itemComponent != null)
				{
					BackendConfigSettingsClass.GClass1731 gclass = Singleton<BackendConfigSettingsClass>.Instance.ArmorMaterials[itemComponent.Template.ArmorMaterial];
					return new Vector2(gclass.MinRepairDegradation, gclass.MaxRepairDegradation);
				}
				return new Vector2(this.Ginterface402_0.MinRepairDegradation, this.Ginterface402_0.MaxRepairDegradation);
			}
		}

		// Token: 0x1700201F RID: 8223
		// (get) Token: 0x0600C6D7 RID: 50903 RVA: 0x0054F808 File Offset: 0x0054DA08
		public Vector2 RepairKitDegradation
		{
			get
			{
				ArmorComponent itemComponent = this.Item.GetItemComponent<ArmorComponent>();
				if (itemComponent != null)
				{
					BackendConfigSettingsClass.GClass1731 gclass = Singleton<BackendConfigSettingsClass>.Instance.ArmorMaterials[itemComponent.Template.ArmorMaterial];
					return new Vector2(gclass.MinRepairKitDegradation, gclass.MaxRepairKitDegradation);
				}
				return new Vector2(this.Ginterface402_0.MinRepairKitDegradation, this.Ginterface402_0.MaxRepairKitDegradation);
			}
		}

		// Token: 0x17002020 RID: 8224
		// (get) Token: 0x0600C6D8 RID: 50904 RVA: 0x001FB37F File Offset: 0x001F957F
		public float RelativeValue
		{
			get
			{
				return this.Durability / this.MaxDurability;
			}
		}

		// Token: 0x0600C6D9 RID: 50905 RVA: 0x0054F86C File Offset: 0x0054DA6C
		public RepairableComponent(Item item, GInterface402 template) : base(item)
		{
			RepairableComponent.Class2305 @class = new RepairableComponent.Class2305();
			@class.repairableComponent_0 = this;
			this.Ginterface402_0 = template;
			this.Durability = (float)template.Durability;
			this.MaxDurability = (float)template.MaxDurability;
			RepairableComponent.Class2305 class2 = @class;
			GClass3378 gclass = new GClass3378(EItemAttributeId.MaxDurability);
			gclass.Name = EItemAttributeId.MaxDurability.GetName();
			gclass.Base = new Func<float>(this.method_0);
			gclass.DisplayType = new Func<EItemAttributeDisplayType>(RepairableComponent.Class2304.class2304_0.method_0);
			gclass.Range = new Vector2(0f, (float)this.TemplateDurability);
			class2.maxDurabilityAttribute = gclass;
			List<ItemAttributeClass> attributes = item.Attributes;
			GClass3378 gclass2 = new GClass3378(EItemAttributeId.Durability);
			gclass2.Name = EItemAttributeId.Durability.GetName();
			gclass2.Base = new Func<float>(this.method_1);
			gclass2.Delta = new Func<float>(@class.method_0);
			gclass2.DisplayType = new Func<EItemAttributeDisplayType>(RepairableComponent.Class2304.class2304_0.method_1);
			gclass2.Range = new Vector2(0f, (float)this.TemplateDurability);
			attributes.Add(gclass2);
			item.Attributes.Add(@class.maxDurabilityAttribute);
		}

		// Token: 0x0600C6DA RID: 50906 RVA: 0x001FB38E File Offset: 0x001F958E
		[CompilerGenerated]
		public float method_0()
		{
			return this.MaxDurability;
		}

		// Token: 0x0600C6DB RID: 50907 RVA: 0x001FB396 File Offset: 0x001F9596
		[CompilerGenerated]
		public float method_1()
		{
			return this.Durability;
		}

		// Token: 0x04009C54 RID: 40020
		[GAttribute25]
		public float MaxDurability;

		// Token: 0x04009C55 RID: 40021
		[GAttribute25]
		public float Durability;

		// Token: 0x04009C56 RID: 40022
		[NonSerialized]
		public GInterface402 Ginterface402_0;

		// Token: 0x020030F0 RID: 12528
		[CompilerGenerated]
		[Serializable]
		public class Class2304
		{
			// Token: 0x06013E45 RID: 81477 RVA: 0x0024FFF5 File Offset: 0x0024E1F5
			public EItemAttributeDisplayType method_0()
			{
				return EItemAttributeDisplayType.Special;
			}

			// Token: 0x06013E46 RID: 81478 RVA: 0x0024FFF8 File Offset: 0x0024E1F8
			public EItemAttributeDisplayType method_1()
			{
				return EItemAttributeDisplayType.Special;
			}

			// Token: 0x0401098D RID: 67981
			public static readonly RepairableComponent.Class2304 class2304_0 = new RepairableComponent.Class2304();

			// Token: 0x0401098E RID: 67982
			public static Func<EItemAttributeDisplayType> func_0;

			// Token: 0x0401098F RID: 67983
			public static Func<EItemAttributeDisplayType> func_1;
		}

		// Token: 0x020030F1 RID: 12529
		[CompilerGenerated]
		public class Class2305
		{
			// Token: 0x06013E48 RID: 81480 RVA: 0x00250003 File Offset: 0x0024E203
			public float method_0()
			{
				return this.maxDurabilityAttribute.Base() - this.repairableComponent_0.Durability;
			}

			// Token: 0x04010990 RID: 67984
			public GClass3378 maxDurabilityAttribute;

			// Token: 0x04010991 RID: 67985
			public RepairableComponent repairableComponent_0;
		}
	}
}
