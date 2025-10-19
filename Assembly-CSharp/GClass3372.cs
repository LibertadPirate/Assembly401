using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using JetBrains.Annotations;

// Token: 0x02001A5D RID: 6749
public abstract class GClass3372
{
	// Token: 0x0600CDD2 RID: 52690 RVA: 0x0055EBE0 File Offset: 0x0055CDE0
	public static IEnumerable<EFT.InventoryLogic.IContainer> GetPrioritizedContainersForLoot(this InventoryEquipment equipment, Item item)
	{
		Slot slot = equipment.GetSlot(EquipmentSlot.TacticalVest);
		Slot slot2 = equipment.GetSlot(EquipmentSlot.Backpack);
		Slot slot3 = equipment.GetSlot(EquipmentSlot.Pockets);
		Slot slot4 = equipment.GetSlot(EquipmentSlot.SecuredContainer);
		VestItemClass vestItemClass = slot.ContainedItem as VestItemClass;
		BackpackItemClass backpackItemClass = slot2.ContainedItem as BackpackItemClass;
		PocketsItemClass pocketsItemClass = slot3.ContainedItem as PocketsItemClass;
		MobContainerItemClass mobContainerItemClass = slot4.ContainedItem as MobContainerItemClass;
		IEnumerable<EFT.InventoryLogic.IContainer> enumerable;
		if (vestItemClass != null)
		{
			if ((enumerable = vestItemClass.Containers) != null)
			{
				goto IL_64;
			}
		}
		enumerable = Enumerable.Empty<EFT.InventoryLogic.IContainer>();
		IL_64:
		IEnumerable<EFT.InventoryLogic.IContainer> enumerable2 = enumerable;
		IEnumerable<EFT.InventoryLogic.IContainer> enumerable3;
		if (backpackItemClass != null)
		{
			if ((enumerable3 = backpackItemClass.Containers) != null)
			{
				goto IL_7B;
			}
		}
		enumerable3 = Enumerable.Empty<EFT.InventoryLogic.IContainer>();
		IL_7B:
		IEnumerable<EFT.InventoryLogic.IContainer> enumerable4 = enumerable3;
		IEnumerable<EFT.InventoryLogic.IContainer> enumerable5;
		if (pocketsItemClass != null)
		{
			if ((enumerable5 = pocketsItemClass.Containers) != null)
			{
				goto IL_94;
			}
		}
		enumerable5 = Enumerable.Empty<EFT.InventoryLogic.IContainer>();
		IL_94:
		IEnumerable<EFT.InventoryLogic.IContainer> enumerable6 = enumerable5;
		IEnumerable<EFT.InventoryLogic.IContainer> enumerable7;
		if (mobContainerItemClass != null)
		{
			if ((enumerable7 = mobContainerItemClass.Containers) != null)
			{
				goto IL_AD;
			}
		}
		enumerable7 = Enumerable.Empty<EFT.InventoryLogic.IContainer>();
		IL_AD:
		IEnumerable<EFT.InventoryLogic.IContainer> enumerable8 = enumerable7;
		if (item is AmmoItemClass || item is MagazineItemClass)
		{
			return enumerable2.Concat(enumerable6).Concat(enumerable4).Concat(enumerable8);
		}
		if (item is MoneyItemClass)
		{
			return enumerable8.Concat(enumerable4).Concat(enumerable2).Concat(enumerable6);
		}
		if (item is ThrowWeapItemClass)
		{
			return enumerable6.Concat(enumerable2).Concat(enumerable4).Concat(enumerable8);
		}
		return enumerable4.Concat(enumerable2).Concat(enumerable6).Concat(enumerable8);
	}

	// Token: 0x0600CDD3 RID: 52691 RVA: 0x001FF8EB File Offset: 0x001FDAEB
	public static IEnumerable<StashGridClass> GetPrioritizedGridsForLoot(this InventoryEquipment equipment, Item item)
	{
		return equipment.GetPrioritizedContainersForLoot(item).OfType<StashGridClass>();
	}

	// Token: 0x0600CDD4 RID: 52692 RVA: 0x0055ED1C File Offset: 0x0055CF1C
	public static IEnumerable<StashGridClass> GetPrioritizedGridsForUnloadedObject(this InventoryEquipment equipment, bool backpackIncluded = false)
	{
		Slot slot = equipment.GetSlot(EquipmentSlot.TacticalVest);
		Slot slot2 = equipment.GetSlot(EquipmentSlot.Pockets);
		Slot slot3 = equipment.GetSlot(EquipmentSlot.Backpack);
		VestItemClass vestItemClass = slot.ContainedItem as VestItemClass;
		PocketsItemClass pocketsItemClass = slot2.ContainedItem as PocketsItemClass;
		BackpackItemClass backpackItemClass = slot3.ContainedItem as BackpackItemClass;
		StashGridClass[] first = (vestItemClass != null) ? vestItemClass.Grids : new StashGridClass[0];
		StashGridClass[] second = (pocketsItemClass != null) ? pocketsItemClass.Grids : new StashGridClass[0];
		StashGridClass[] second2 = (backpackItemClass != null) ? backpackItemClass.Grids : new StashGridClass[0];
		if (!backpackIncluded)
		{
			return first.Concat(second);
		}
		return first.Concat(second).Concat(second2);
	}

	// Token: 0x0600CDD5 RID: 52693 RVA: 0x001FF8F9 File Offset: 0x001FDAF9
	public static IEnumerable<Slot> GetAllSlots(this InventoryEquipment equipment)
	{
		return InventoryEquipment.AllSlotNames.Select(new Func<EquipmentSlot, Slot>(equipment.GetSlot));
	}

	// Token: 0x0600CDD6 RID: 52694 RVA: 0x0055EDBC File Offset: 0x0055CFBC
	public static void GetSlotsByNameNonAlloc(this InventoryEquipment equipment, IEnumerable<EquipmentSlot> slotNames, [NotNull] IList<Slot> preallocatedList)
	{
		foreach (EquipmentSlot slotName in slotNames)
		{
			preallocatedList.Add(equipment.GetSlot(slotName));
		}
	}

	// Token: 0x0600CDD7 RID: 52695 RVA: 0x0055EE0C File Offset: 0x0055D00C
	public static IEnumerable<Slot> GetSlotsByName(this InventoryEquipment equipment, IEnumerable<EquipmentSlot> slotNames)
	{
		List<Slot> list = new List<Slot>();
		equipment.GetSlotsByNameNonAlloc(slotNames, list);
		return list;
	}

	// Token: 0x0600CDD8 RID: 52696 RVA: 0x001FF911 File Offset: 0x001FDB11
	public static IEnumerable<CompoundItem> GetCollections(this InventoryEquipment equipment, IEnumerable<EquipmentSlot> slotNames)
	{
		return equipment.GetSlotsByName(slotNames).Select(new Func<Slot, Item>(GClass3372.Class2409.class2409_0.method_0)).OfType<CompoundItem>();
	}

	// Token: 0x0600CDD9 RID: 52697 RVA: 0x0055EE28 File Offset: 0x0055D028
	public static bool IsItemEquipped(this InventoryEquipment equipment, Item item)
	{
		GClass3372.Class2410 @class = new GClass3372.Class2410();
		@class.item = item;
		return equipment.GetAllSlots().Any(new Func<Slot, bool>(@class.method_0));
	}

	// Token: 0x0200317B RID: 12667
	[CompilerGenerated]
	[Serializable]
	public class Class2409
	{
		// Token: 0x06014144 RID: 82244 RVA: 0x002522F5 File Offset: 0x002504F5
		public Item method_0(Slot x)
		{
			return x.ContainedItem;
		}

		// Token: 0x04010B96 RID: 68502
		public static readonly GClass3372.Class2409 class2409_0 = new GClass3372.Class2409();

		// Token: 0x04010B97 RID: 68503
		public static Func<Slot, Item> func_0;
	}

	// Token: 0x0200317C RID: 12668
	[CompilerGenerated]
	public class Class2410
	{
		// Token: 0x06014146 RID: 82246 RVA: 0x00252305 File Offset: 0x00250505
		public bool method_0(Slot slot)
		{
			return slot.ContainedItem == this.item;
		}

		// Token: 0x04010B98 RID: 68504
		public Item item;
	}
}
