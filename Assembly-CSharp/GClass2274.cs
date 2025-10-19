using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x020011EB RID: 4587
public class GClass2274
{
	// Token: 0x06008FFC RID: 36860 RVA: 0x004AD0BC File Offset: 0x004AB2BC
	public GClass2274(ETraderServiceType serviceType)
	{
		this.ServiceType = serviceType;
		BackendConfigSettingsClass.ServiceData serviceData;
		if (!Singleton<BackendConfigSettingsClass>.Instance.ServicesData.TryGetValue(serviceType, out serviceData))
		{
			Debug.LogError(string.Format("Trader service type {0} was not found in TraderServerSettings!", this.ServiceType));
			return;
		}
		this.Dictionary_0 = new Dictionary<string, GStruct280>();
		foreach (KeyValuePair<string, int> keyValuePair in serviceData.ServiceItemCost)
		{
			string text;
			int num;
			keyValuePair.Deconstruct(out text, out num);
			string key = text;
			int itemsToPay = num;
			this.Dictionary_0.Add(key, new GStruct280(itemsToPay));
		}
	}

	// Token: 0x06008FFD RID: 36861 RVA: 0x004AD174 File Offset: 0x004AB374
	public void CountItem(Item item)
	{
		GStruct280 gstruct;
		if (this.Dictionary_0.TryGetValue(item.TemplateId, out gstruct))
		{
			gstruct.Add(item.StackObjectsCount);
		}
	}

	// Token: 0x06008FFE RID: 36862 RVA: 0x001D8612 File Offset: 0x001D6812
	public bool CanAfford()
	{
		return this.Dictionary_0.Values.All(new Func<GStruct280, bool>(GClass2274.Class1447.class1447_0.method_0));
	}

	// Token: 0x040078E7 RID: 30951
	public readonly ETraderServiceType ServiceType;

	// Token: 0x040078E8 RID: 30952
	[NonSerialized]
	public Dictionary<string, GStruct280> Dictionary_0;

	// Token: 0x02002A66 RID: 10854
	[CompilerGenerated]
	[Serializable]
	public class Class1447
	{
		// Token: 0x06012A00 RID: 76288 RVA: 0x00242AD8 File Offset: 0x00240CD8
		public bool method_0(GStruct280 itemCount)
		{
			return itemCount.HasEnough();
		}

		// Token: 0x0400F0DD RID: 61661
		public static readonly GClass2274.Class1447 class1447_0 = new GClass2274.Class1447();

		// Token: 0x0400F0DE RID: 61662
		public static Func<GStruct280, bool> func_0;
	}
}
