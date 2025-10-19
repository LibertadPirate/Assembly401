using System;
using EFT;
using EFT.Ballistics;
using EFT.InventoryLogic;

// Token: 0x02000798 RID: 1944
public abstract class GClass922
{
	// Token: 0x060040C4 RID: 16580 RVA: 0x0036DDF8 File Offset: 0x0036BFF8
	public static EClippingCustoms CalculateRules(InventoryEquipment equipment)
	{
		EClippingCustoms eclippingCustoms = (EClippingCustoms)0;
		foreach (EquipmentSlot equipmentSlot in PlayerBody.SlotNames)
		{
			Slot slot = equipment.GetSlot(equipmentSlot);
			if (slot.ContainedItem != null)
			{
				if (equipmentSlot == EquipmentSlot.FaceCover)
				{
					GClass922.smethod_1(ref eclippingCustoms, slot.ContainedItem);
				}
				else if (equipmentSlot == EquipmentSlot.Eyewear)
				{
					GClass922.smethod_0(ref eclippingCustoms);
				}
				else if (equipmentSlot == EquipmentSlot.Headwear)
				{
					GClass922.smethod_2(ref eclippingCustoms, slot.ContainedItem);
				}
				else if (equipmentSlot == EquipmentSlot.Earpiece)
				{
					eclippingCustoms |= EClippingCustoms.Hat;
				}
			}
		}
		return eclippingCustoms;
	}

	// Token: 0x060040C5 RID: 16581 RVA: 0x001A2BB3 File Offset: 0x001A0DB3
	public static void smethod_0(ref EClippingCustoms clippingCustoms)
	{
		clippingCustoms |= (EClippingCustoms.FaceCover | EClippingCustoms.Hat);
	}

	// Token: 0x060040C6 RID: 16582 RVA: 0x0036DE74 File Offset: 0x0036C074
	public static void smethod_1(ref EClippingCustoms clippingCustoms, Item containedItem)
	{
		clippingCustoms |= EClippingCustoms.Hat;
		clippingCustoms |= EClippingCustoms.Helmet;
		FaceCoverItemClass faceCoverItemClass = containedItem as FaceCoverItemClass;
		if (faceCoverItemClass == null)
		{
			return;
		}
		FaceCoverTemplateClass faceCoverTemplateClass = faceCoverItemClass.Template as FaceCoverTemplateClass;
		if (faceCoverTemplateClass == null)
		{
			return;
		}
		if (faceCoverTemplateClass.IsHalfMask)
		{
			return;
		}
		clippingCustoms |= EClippingCustoms.Visor;
	}

	// Token: 0x060040C7 RID: 16583 RVA: 0x001A2BBB File Offset: 0x001A0DBB
	public static void smethod_2(ref EClippingCustoms clippingCustoms, Item item)
	{
		if (GClass922.smethod_3(item))
		{
			return;
		}
		clippingCustoms |= EClippingCustoms.Headphones;
	}

	// Token: 0x060040C8 RID: 16584 RVA: 0x0036DEB8 File Offset: 0x0036C0B8
	public static bool smethod_3(Item item)
	{
		HeadwearItemClass headwearItemClass = item as HeadwearItemClass;
		if (headwearItemClass == null)
		{
			return false;
		}
		HeadwearTemplateClass headwearTemplateClass = headwearItemClass.Template as HeadwearTemplateClass;
		return headwearTemplateClass != null && headwearTemplateClass.MaterialType == MaterialType.Helmet;
	}
}
