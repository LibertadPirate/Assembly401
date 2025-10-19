using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT;
using EFT.InventoryLogic;

// Token: 0x02001948 RID: 6472
public class ArmorPlateItemClass : ArmoredEquipmentItemClass
{
	// Token: 0x0600C8F4 RID: 51444 RVA: 0x001FCA02 File Offset: 0x001FAC02
	public IEnumerable<ArmorHolderComponent> GetSuitableArmorHolders(CompoundItem[] collections)
	{
		ArmorPlateItemClass.Class2336 @class = new ArmorPlateItemClass.Class2336(-2);
		@class.ArmorPlateItemClass = this;
		@class.compoundItem_1 = collections;
		return @class;
	}

	// Token: 0x170020E3 RID: 8419
	// (get) Token: 0x0600C8F5 RID: 51445 RVA: 0x00554258 File Offset: 0x00552458
	public override ResourceKey Prefab
	{
		get
		{
			ArmorPlateTemplateClass armorPlateTemplateClass = this.Template as ArmorPlateTemplateClass;
			if (armorPlateTemplateClass == null)
			{
				return this.Template.Prefab;
			}
			float num = this.Armor.Repairable.Durability / (float)this.Armor.Repairable.TemplateDurability;
			if (num < 0.4f && armorPlateTemplateClass.Lower40Prefab != null && !string.IsNullOrEmpty(armorPlateTemplateClass.Lower40Prefab.path))
			{
				return armorPlateTemplateClass.Lower40Prefab;
			}
			if (num < 0.75f && armorPlateTemplateClass.Lower75Prefab != null && !string.IsNullOrEmpty(armorPlateTemplateClass.Lower75Prefab.path))
			{
				return armorPlateTemplateClass.Lower75Prefab;
			}
			return this.Template.Prefab;
		}
	}

	// Token: 0x0600C8F6 RID: 51446 RVA: 0x001FCA19 File Offset: 0x001FAC19
	public ArmorPlateItemClass(string id, ArmoredEquipmentTemplateClass template) : base(id, template)
	{
	}

	// Token: 0x170020E4 RID: 8420
	// (get) Token: 0x0600C8F7 RID: 51447 RVA: 0x001FCA23 File Offset: 0x001FAC23
	public override IEnumerable<EItemInfoButton> ItemInteractionButtons
	{
		get
		{
			ArmorPlateItemClass.Class2337 @class = new ArmorPlateItemClass.Class2337(-2);
			@class.ArmorPlateItemClass = this;
			return @class;
		}
	}

	// Token: 0x0600C8F9 RID: 51449 RVA: 0x001FCA41 File Offset: 0x001FAC41
	[CompilerGenerated]
	[DebuggerHidden]
	public IEnumerable<EItemInfoButton> method_13()
	{
		return base.ItemInteractionButtons;
	}

	// Token: 0x04009D78 RID: 40312
	[NonSerialized]
	public static List<Item> List_0 = new List<Item>(10);
}
