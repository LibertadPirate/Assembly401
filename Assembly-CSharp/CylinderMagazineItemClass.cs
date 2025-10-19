using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using JetBrains.Annotations;

// Token: 0x02001A67 RID: 6759
public class CylinderMagazineItemClass : MagazineItemClass
{
	// Token: 0x1700230A RID: 8970
	// (get) Token: 0x0600CE07 RID: 52743 RVA: 0x001FFB6E File Offset: 0x001FDD6E
	public int CurrentCamoraIndex
	{
		get
		{
			return this.Int_0;
		}
	}

	// Token: 0x1700230B RID: 8971
	// (get) Token: 0x0600CE08 RID: 52744 RVA: 0x001FFB76 File Offset: 0x001FDD76
	public Slot[] Camoras
	{
		get
		{
			return this.Slot_0;
		}
	}

	// Token: 0x0600CE09 RID: 52745 RVA: 0x001FFB7E File Offset: 0x001FDD7E
	public CylinderMagazineItemClass(string id, CylinderMagazineTemplateClass template) : base(id, template)
	{
		this.Slot_0 = this.Slots.Where(new Func<Slot, bool>(CylinderMagazineItemClass.Class2419.class2419_0.method_0)).ToArray<Slot>();
	}

	// Token: 0x1700230C RID: 8972
	// (get) Token: 0x0600CE0A RID: 52746 RVA: 0x001FFBBD File Offset: 0x001FDDBD
	public override int Count
	{
		get
		{
			return this.method_42();
		}
	}

	// Token: 0x1700230D RID: 8973
	// (get) Token: 0x0600CE0B RID: 52747 RVA: 0x001FFBC5 File Offset: 0x001FDDC5
	public override int MaxCount
	{
		get
		{
			return this.Slot_0.Length;
		}
	}

	// Token: 0x0600CE0C RID: 52748 RVA: 0x0055FED4 File Offset: 0x0055E0D4
	public override Item FirstRealAmmo()
	{
		foreach (Slot slot in this.Slot_0)
		{
			if (slot.ContainedItem != null)
			{
				return slot.ContainedItem;
			}
		}
		return null;
	}

	// Token: 0x1700230E RID: 8974
	// (get) Token: 0x0600CE0D RID: 52749 RVA: 0x001FFBCF File Offset: 0x001FDDCF
	public override IEnumerable<EFT.InventoryLogic.IContainer> Containers
	{
		get
		{
			CylinderMagazineItemClass.Class2420 @class = new CylinderMagazineItemClass.Class2420(-2);
			@class.CylinderMagazineItemClass = this;
			return @class;
		}
	}

	// Token: 0x0600CE0E RID: 52750 RVA: 0x0055FF0C File Offset: 0x0055E10C
	public override EFT.InventoryLogic.IContainer GetContainer(string containerId)
	{
		for (int i = 0; i < this.Slot_0.Length; i++)
		{
			if (this.Slot_0[i].ID == containerId)
			{
				return this.Slot_0[i];
			}
		}
		return base.GetContainer(containerId);
	}

	// Token: 0x0600CE0F RID: 52751 RVA: 0x001FFBDF File Offset: 0x001FDDDF
	public override bool TryFindItem(string itemId, out Item item)
	{
		return base.method_5(itemId, out item) || this.Slot_0.TryFindItem(itemId, out item) || base.Cartridges.TryFindItem(itemId, out item) || base.TryFindItem(itemId, out item);
	}

	// Token: 0x0600CE10 RID: 52752 RVA: 0x0055FF54 File Offset: 0x0055E154
	public Slot GetCamoraForFire(bool singleFireMode)
	{
		int camoraFireOrLoadStartIndex = this.GetCamoraFireOrLoadStartIndex(singleFireMode);
		return this.Slot_0[camoraFireOrLoadStartIndex];
	}

	// Token: 0x0600CE11 RID: 52753 RVA: 0x0055FF74 File Offset: 0x0055E174
	public override GStruct153 Apply([NotNull] TraderControllerClass itemController, [NotNull] Item item, int count, bool simulate)
	{
		if (!(item is AmmoItemClass))
		{
			return new GClass1557(item, this);
		}
		GStruct153 result = base.method_30(itemController, item, count, simulate);
		if (result.Succeeded)
		{
			return result;
		}
		return result.Error;
	}

	// Token: 0x0600CE12 RID: 52754 RVA: 0x001FFC13 File Offset: 0x001FDE13
	public override GStruct153 ApplyWithoutRestrictions([NotNull] TraderControllerClass itemController, [NotNull] AmmoItemClass ammo, int count, bool simulate)
	{
		return new MagazineItemClass.GClass1588(this, ammo);
	}

	// Token: 0x0600CE13 RID: 52755 RVA: 0x001FFC21 File Offset: 0x001FDE21
	public AmmoItemClass GetAmmoByCamoraIndex(int camoraIndex)
	{
		return this.Camoras[camoraIndex].ContainedItem as AmmoItemClass;
	}

	// Token: 0x0600CE14 RID: 52756 RVA: 0x0055FFBC File Offset: 0x0055E1BC
	public AmmoItemClass GetFirstAmmo(bool singleFireMode)
	{
		int camoraFireOrLoadStartIndex = this.GetCamoraFireOrLoadStartIndex(singleFireMode);
		return this.Slot_0[camoraFireOrLoadStartIndex].ContainedItem as AmmoItemClass;
	}

	// Token: 0x0600CE15 RID: 52757 RVA: 0x001FFC35 File Offset: 0x001FDE35
	public int GetCamoraFireOrLoadStartIndex(bool singleFireMode)
	{
		if (!singleFireMode)
		{
			return this.CamoraIndexForDoubleActionFire();
		}
		return this.Int_0;
	}

	// Token: 0x0600CE16 RID: 52758 RVA: 0x001FFC47 File Offset: 0x001FDE47
	public virtual int CamoraIndexForDoubleActionFire()
	{
		if (this.Int_0 != this.Slot_0.Length - 1)
		{
			return this.Int_0 + 1;
		}
		return 0;
	}

	// Token: 0x0600CE17 RID: 52759 RVA: 0x0055FFE4 File Offset: 0x0055E1E4
	public List<int> GetCamorasIndexesList()
	{
		List<int> list = new List<int>();
		for (int i = 0; i < this.Slot_0.Length; i++)
		{
			list.Add(i);
		}
		return list;
	}

	// Token: 0x0600CE18 RID: 52760 RVA: 0x001FFC65 File Offset: 0x001FDE65
	public virtual void ResetCamoraIndex()
	{
	}

	// Token: 0x0600CE19 RID: 52761 RVA: 0x00560014 File Offset: 0x0055E214
	public virtual List<int> GetFreeCamorasIndexesFromCurrentActiveIndex(bool quickReload, bool singleAction)
	{
		List<int> list = new List<int>();
		int camoraFireOrLoadStartIndex = this.GetCamoraFireOrLoadStartIndex(singleAction);
		for (int i = camoraFireOrLoadStartIndex; i < this.Slot_0.Length; i++)
		{
			bool flag;
			if (this.Slot_0[i].ContainedItem != null)
			{
				AmmoItemClass ammoItemClass = this.Slot_0[i].ContainedItem as AmmoItemClass;
				flag = (ammoItemClass != null && ammoItemClass.IsUsed);
			}
			else
			{
				flag = true;
			}
			if (flag || quickReload)
			{
				list.Add(i);
			}
		}
		for (int j = 0; j < camoraFireOrLoadStartIndex; j++)
		{
			bool flag2;
			if (this.Slot_0[j].ContainedItem != null)
			{
				AmmoItemClass ammoItemClass2 = this.Slot_0[j].ContainedItem as AmmoItemClass;
				flag2 = (ammoItemClass2 != null && ammoItemClass2.IsUsed);
			}
			else
			{
				flag2 = true;
			}
			if (flag2 || quickReload)
			{
				list.Add(j);
			}
		}
		return list;
	}

	// Token: 0x0600CE1A RID: 52762 RVA: 0x005600D4 File Offset: 0x0055E2D4
	public GStruct154<GInterface424> RemoveAmmoInCamora(Item item, TraderControllerClass itemController)
	{
		if (this.Count <= 0)
		{
			return new GClass1522("Nothing to remove");
		}
		int stackObjectsCount = item.StackObjectsCount;
		if (stackObjectsCount == 1)
		{
			return InteractionsHandlerClass.Remove(item, itemController, false).Cast<GClass3410, GInterface424>();
		}
		if (stackObjectsCount > 1)
		{
			return InteractionsHandlerClass.SplitToNowhere(item, 1, itemController, itemController, false).Cast<GClass3422, GInterface424>();
		}
		return new GClass1522("Nothing to pop");
	}

	// Token: 0x0600CE1B RID: 52763 RVA: 0x001FFC67 File Offset: 0x001FDE67
	public void SetCurrentCamoraIndex(int camoraIndex)
	{
		this.Int_0 = camoraIndex;
	}

	// Token: 0x0600CE1C RID: 52764 RVA: 0x00560138 File Offset: 0x0055E338
	public virtual void SetNotEmptyCamoraAsActive()
	{
		AmmoItemClass ammoItemClass = this.Slot_0[this.Int_0].ContainedItem as AmmoItemClass;
		if (ammoItemClass != null && !ammoItemClass.IsUsed)
		{
			return;
		}
		for (int i = this.Int_0; i < this.Slot_0.Length; i++)
		{
			AmmoItemClass ammoItemClass2 = this.Slot_0[i].ContainedItem as AmmoItemClass;
			if (ammoItemClass2 != null && !ammoItemClass2.IsUsed)
			{
				this.Int_0 = i;
				return;
			}
		}
		for (int j = 0; j < this.Int_0; j++)
		{
			AmmoItemClass ammoItemClass3 = this.Slot_0[j].ContainedItem as AmmoItemClass;
			if (ammoItemClass3 != null && !ammoItemClass3.IsUsed)
			{
				this.Int_0 = j;
				return;
			}
		}
	}

	// Token: 0x0600CE1D RID: 52765 RVA: 0x001FFC70 File Offset: 0x001FDE70
	public virtual void IncrementCamoraIndex(bool rollToZeroCamora = false)
	{
		if (this.Int_0 == this.Camoras.Length - 1)
		{
			this.Int_0 = 0;
			return;
		}
		this.Int_0++;
	}

	// Token: 0x0600CE1E RID: 52766 RVA: 0x001FFC9A File Offset: 0x001FDE9A
	public virtual void DryFireIncrementCamoraIndex()
	{
		this.IncrementCamoraIndex(false);
	}

	// Token: 0x0600CE1F RID: 52767 RVA: 0x005601E4 File Offset: 0x0055E3E4
	public override bool Compare(Item item)
	{
		if (!base.Compare(item))
		{
			return false;
		}
		CylinderMagazineItemClass cylinderMagazineItemClass = item as CylinderMagazineItemClass;
		return cylinderMagazineItemClass != null && this.MaxCount == cylinderMagazineItemClass.MaxCount && base.Cartridges.Count == cylinderMagazineItemClass.Cartridges.Count && this.CurrentCamoraIndex == cylinderMagazineItemClass.CurrentCamoraIndex && this.Camoras.Length == cylinderMagazineItemClass.Camoras.Length;
	}

	// Token: 0x0600CE20 RID: 52768 RVA: 0x00560258 File Offset: 0x0055E458
	public int method_42()
	{
		int num = 0;
		for (int i = 0; i < this.Slot_0.Length; i++)
		{
			if (this.Slot_0[i].ContainedItem != null)
			{
				AmmoItemClass ammoItemClass = this.Slot_0[i].ContainedItem as AmmoItemClass;
				if (ammoItemClass != null && !ammoItemClass.IsUsed)
				{
					num++;
				}
			}
		}
		return num;
	}

	// Token: 0x0600CE21 RID: 52769 RVA: 0x001FFCA3 File Offset: 0x001FDEA3
	public Slot GetActiveCamoraSlot(bool inRaid)
	{
		if (inRaid)
		{
			return this.Slot_0[this.Int_0];
		}
		return this.Slot_0[0];
	}

	// Token: 0x0600CE22 RID: 52770 RVA: 0x001FFCBE File Offset: 0x001FDEBE
	public virtual bool CanRollCylinderInsteadOfReload()
	{
		return false;
	}

	// Token: 0x0600CE23 RID: 52771 RVA: 0x001FFCC1 File Offset: 0x001FDEC1
	[CompilerGenerated]
	[DebuggerHidden]
	public IEnumerable<EFT.InventoryLogic.IContainer> method_43()
	{
		return base.Containers;
	}

	// Token: 0x0400A0D3 RID: 41171
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400A0D4 RID: 41172
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400A0D5 RID: 41173
	[NonSerialized]
	public Slot[] Slot_0;

	// Token: 0x02003186 RID: 12678
	[CompilerGenerated]
	[Serializable]
	public class Class2419
	{
		// Token: 0x06014170 RID: 82288 RVA: 0x00252471 File Offset: 0x00250671
		public bool method_0(Slot x)
		{
			return x.Name.StartsWith("camora_");
		}

		// Token: 0x04010BBB RID: 68539
		public static readonly CylinderMagazineItemClass.Class2419 class2419_0 = new CylinderMagazineItemClass.Class2419();

		// Token: 0x04010BBC RID: 68540
		public static Func<Slot, bool> func_0;
	}
}
