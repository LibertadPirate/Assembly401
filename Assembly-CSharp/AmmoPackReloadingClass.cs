using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using JetBrains.Annotations;

// Token: 0x020018AF RID: 6319
public class AmmoPackReloadingClass
{
	// Token: 0x0600C5AA RID: 50602 RVA: 0x0054CE7C File Offset: 0x0054B07C
	public override string ToString()
	{
		string text = string.Format("_ammoPack.Size: {0}, stacks count {1}\n", this.Gclass826_0.Size, this.AmmoCount);
		for (int i = 0; i < this.Gclass826_0.Size; i++)
		{
			text += string.Format("{0}:[{1}:{2}\n", i, this.Gclass826_0[i], this.Gclass826_0[i].StackObjectsCount);
		}
		return text;
	}

	// Token: 0x0600C5AB RID: 50603 RVA: 0x001FA940 File Offset: 0x001F8B40
	public AmmoPackReloadingClass(IList<AmmoItemClass> foundAmmo)
	{
		this.Gclass826_0 = new GClass826<AmmoItemClass>(foundAmmo);
	}

	// Token: 0x17001F7D RID: 8061
	// (get) Token: 0x0600C5AC RID: 50604 RVA: 0x0054CF00 File Offset: 0x0054B100
	public int AmmoCount
	{
		get
		{
			int num = 0;
			for (int i = 0; i < this.Gclass826_0.Size; i++)
			{
				num += this.Gclass826_0[i].StackObjectsCount;
			}
			return num;
		}
	}

	// Token: 0x0600C5AD RID: 50605 RVA: 0x0054CF3C File Offset: 0x0054B13C
	public void LockItems()
	{
		for (int i = 0; i < this.Gclass826_0.Size; i++)
		{
			AmmoItemClass ammoItemClass = this.Gclass826_0[i];
			ammoItemClass.Owner.RaiseRemoveEvent(new GEventArgs3(ammoItemClass, ammoItemClass.Parent, CommandStatus.Begin, ammoItemClass.Owner));
		}
	}

	// Token: 0x0600C5AE RID: 50606 RVA: 0x0054CF8C File Offset: 0x0054B18C
	public void UnlockItems()
	{
		for (int i = 0; i < this.Gclass826_0.Size; i++)
		{
			AmmoItemClass ammoItemClass = this.Gclass826_0[i];
			ammoItemClass.Owner.RaiseRemoveEvent(new GEventArgs3(ammoItemClass, ammoItemClass.Parent, CommandStatus.Failed, ammoItemClass.Owner));
		}
	}

	// Token: 0x0600C5AF RID: 50607 RVA: 0x0054CFDC File Offset: 0x0054B1DC
	[NotNull]
	public string[] GetReloadingAmmoIds()
	{
		string[] array = new string[this.Gclass826_0.Size];
		for (int i = 0; i < this.Gclass826_0.Size; i++)
		{
			array[i] = this.Gclass826_0[i].Id;
		}
		return array;
	}

	// Token: 0x0600C5B0 RID: 50608 RVA: 0x0054D028 File Offset: 0x0054B228
	public GStruct154<GInterface424> LoadAmmo(IIdGenerator idGenerator, TraderControllerClass itemController, ItemAddress to)
	{
		if (this.AmmoCount <= 0)
		{
			return new GClass1522("Cannot load from empty ammo pack");
		}
		GStruct154<GInterface424> gstruct = InteractionsHandlerClass.ApplySingleItemToAddress(this.Gclass826_0.Peek(), idGenerator, itemController, to);
		if (gstruct.Succeeded && (gstruct.Value is GClass3411 || gstruct.Value is GClass3417))
		{
			this.Gclass826_0.Dequeue();
		}
		return gstruct;
	}

	// Token: 0x0600C5B1 RID: 50609 RVA: 0x0054D094 File Offset: 0x0054B294
	[CanBeNull]
	public AmmoItemClass GetAmmoToReload(int index)
	{
		AmmoItemClass result = null;
		int num = 0;
		for (int i = 0; i < this.Gclass826_0.Size; i++)
		{
			AmmoItemClass ammoItemClass = this.Gclass826_0[i];
			num += ammoItemClass.StackObjectsCount;
			if (num > index)
			{
				result = ammoItemClass;
				return result;
			}
		}
		return result;
	}

	// Token: 0x04009BCC RID: 39884
	[NonSerialized]
	public GClass826<AmmoItemClass> Gclass826_0;
}
