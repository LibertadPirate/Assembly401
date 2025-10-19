using System;
using System.Collections.Generic;

// Token: 0x02001A6D RID: 6765
public class SpringDrivenCylinderItemClass : CylinderMagazineItemClass
{
	// Token: 0x0600CE2F RID: 52783 RVA: 0x001FFCF9 File Offset: 0x001FDEF9
	public SpringDrivenCylinderItemClass(string id, SpringDrivenCylinderTemplateClass template) : base(id, template)
	{
	}

	// Token: 0x0600CE30 RID: 52784 RVA: 0x001FFD03 File Offset: 0x001FDF03
	public override int CamoraIndexForDoubleActionFire()
	{
		return this.Int_0;
	}

	// Token: 0x0600CE31 RID: 52785 RVA: 0x001FFD0B File Offset: 0x001FDF0B
	public override void SetNotEmptyCamoraAsActive()
	{
		this.ResetCamoraIndex();
	}

	// Token: 0x0600CE32 RID: 52786 RVA: 0x001FFD13 File Offset: 0x001FDF13
	public override void IncrementCamoraIndex(bool rollToZeroCamora = false)
	{
		if (rollToZeroCamora)
		{
			this.Int_0 = 0;
			return;
		}
		if (this.Int_0 == base.Camoras.Length - 1)
		{
			return;
		}
		this.Int_0++;
	}

	// Token: 0x0600CE33 RID: 52787 RVA: 0x005602AC File Offset: 0x0055E4AC
	public override List<int> GetFreeCamorasIndexesFromCurrentActiveIndex(bool quickReload, bool singleAction)
	{
		this.ResetCamoraIndex();
		List<int> list = new List<int>();
		for (int i = 0; i < this.Slot_0.Length; i++)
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
		return list;
	}

	// Token: 0x0600CE34 RID: 52788 RVA: 0x001FFD41 File Offset: 0x001FDF41
	public override void ResetCamoraIndex()
	{
		this.Int_0 = 0;
	}

	// Token: 0x0600CE35 RID: 52789 RVA: 0x001FFD4A File Offset: 0x001FDF4A
	public override void DryFireIncrementCamoraIndex()
	{
	}

	// Token: 0x0600CE36 RID: 52790 RVA: 0x001FFD4C File Offset: 0x001FDF4C
	public override bool CanRollCylinderInsteadOfReload()
	{
		return base.CurrentCamoraIndex != 0 && this.Count != 0;
	}
}
