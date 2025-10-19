using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Comfort.Common;
using EFT.Hideout;
using UnityEngine;

// Token: 0x020013C7 RID: 5063
public class GClass2435 : GClass2434
{
	// Token: 0x0600A229 RID: 41513 RVA: 0x001E3C0E File Offset: 0x001E1E0E
	public override void InitDetails(AreaData data)
	{
		base.InitDetails(data);
		this.Gclass2448_1.Type = EDetailsType.Farming;
	}

	// Token: 0x170017EF RID: 6127
	// (get) Token: 0x0600A22A RID: 41514 RVA: 0x001E3C23 File Offset: 0x001E1E23
	// (set) Token: 0x0600A22B RID: 41515 RVA: 0x001E3C2B File Offset: 0x001E1E2B
	public override int InstalledSuppliesCount
	{
		get
		{
			return this.Int_1;
		}
		set
		{
			if (this.Int_1 == value)
			{
				return;
			}
			this.Int_1 = value;
			base.Single_0 = ((this.Int_1 == 0) ? 0f : (1f + (float)(this.Int_1 - 1) * this.Float_4));
		}
	}

	// Token: 0x0600A22C RID: 41516 RVA: 0x001E3C69 File Offset: 0x001E1E69
	public override void InitInfo(GClass2204 areaInfo)
	{
		this.Float_4 = Singleton<HideoutClass>.Instance.Settings.gpuBoostRate;
		base.InitInfo(areaInfo);
	}

	// Token: 0x0600A22D RID: 41517 RVA: 0x004E8284 File Offset: 0x004E6484
	public void InstallSupplies(bool installAll, Action onComplete)
	{
		if (Interlocked.CompareExchange(ref this.Int_2, 1, 0) == 1)
		{
			return;
		}
		int num = Mathf.Min(base.MaxSuppliesCount, base.AvailableItemsCount + this.InstalledSuppliesCount);
		if (this.InstalledSuppliesCount >= num)
		{
			this.Int_2 = 0;
			return;
		}
		int installedSuppliesCount = this.InstalledSuppliesCount;
		int num2 = installAll ? (num - this.InstalledSuppliesCount) : 1;
		Dictionary<int, GStruct299> dictionary = new Dictionary<int, GStruct299>();
		for (int i = 0; i < num2; i++)
		{
			dictionary[installedSuppliesCount + i] = new GStruct299
			{
				Item = base.Item_0[i],
				Count = 1
			};
		}
		Singleton<HideoutClass>.Instance.PutManyInAreaSlots(base.AreaType, dictionary, onComplete);
		this.InstalledSuppliesCount += num2;
		if (!base.ProducingItems.Any<KeyValuePair<string, GClass2438>>())
		{
			base.method_15();
		}
		base.AreaData_0.AttachVideoCard(num2);
		base.AreaData_0.Template.AreaBehaviour.PlaySound(EAreaActivityType.ItemInstall);
		this.Int_2 = 0;
	}

	// Token: 0x0600A22E RID: 41518 RVA: 0x004E8384 File Offset: 0x004E6584
	public void RemoveSupply(Action onComplete)
	{
		if (Interlocked.CompareExchange(ref this.Int_2, 1, 0) == 1)
		{
			return;
		}
		if (this.InstalledSuppliesCount <= 0)
		{
			this.Int_2 = 0;
			return;
		}
		if (!Singleton<HideoutClass>.Instance.TakeItemsFromAreaSlot(base.AreaType, this.InstalledSuppliesCount - 1, this.SlotItemTemplate.Value, onComplete))
		{
			this.Int_2 = 0;
			return;
		}
		base.AreaData_0.Template.AreaBehaviour.PlaySound(EAreaActivityType.ItemInstall);
		int installedSuppliesCount = this.InstalledSuppliesCount;
		this.InstalledSuppliesCount = installedSuppliesCount - 1;
		base.AreaData_0.DetachVideoCard();
		this.Int_2 = 0;
	}

	// Token: 0x04008429 RID: 33833
	[NonSerialized]
	public int Int_2;

	// Token: 0x0400842A RID: 33834
	[NonSerialized]
	public float Float_4 = 0.015f;
}
