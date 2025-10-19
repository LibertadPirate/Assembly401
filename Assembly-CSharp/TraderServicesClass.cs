using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;

// Token: 0x020011E7 RID: 4583
[GAttribute29]
public class TraderServicesClass
{
	// Token: 0x06008FF1 RID: 36849 RVA: 0x001D859F File Offset: 0x001D679F
	public TraderServicesClass()
	{
	}

	// Token: 0x06008FF2 RID: 36850 RVA: 0x004ACD84 File Offset: 0x004AAF84
	public TraderServicesClass(ETraderServiceType serviceType, MongoID traderId, bool canAfford, bool wasPurchasedInThisRaid, Dictionary<MongoID, int> itemsToPay, MongoID[] uniqueItems, IEnumerable<SubService> subServices)
	{
		this.ServiceType = serviceType;
		this.TraderId = traderId;
		this.CanAfford = canAfford;
		this.WasPurchasedInThisRaid = wasPurchasedInThisRaid;
		this.ItemsToPay = itemsToPay;
		this.UniqueItems = uniqueItems;
		Dictionary<string, int> subServices2;
		if (subServices == null)
		{
			subServices2 = null;
		}
		else
		{
			subServices2 = subServices.ToDictionary(new Func<SubService, string>(TraderServicesClass.Class1445.class1445_0.method_0), new Func<SubService, int>(TraderServicesClass.Class1445.class1445_0.method_1));
		}
		this.SubServices = subServices2;
	}

	// Token: 0x06008FF3 RID: 36851 RVA: 0x004ACE24 File Offset: 0x004AB024
	public TraderServicesClass(BackendConfigSettingsClass.ServiceData serviceData)
	{
		this.ServiceType = serviceData.ServiceType;
		this.TraderId = serviceData.TraderId;
		this.ItemsToPay = serviceData.ServiceItemCost;
		this.UniqueItems = serviceData.UniqueItems;
		SubService[] subServices = serviceData.SubServices;
		Dictionary<string, int> subServices2;
		if (subServices == null)
		{
			subServices2 = null;
		}
		else
		{
			subServices2 = subServices.ToDictionary(new Func<SubService, string>(TraderServicesClass.Class1445.class1445_0.method_2), new Func<SubService, int>(TraderServicesClass.Class1445.class1445_0.method_3));
		}
		this.SubServices = subServices2;
	}

	// Token: 0x040078DB RID: 30939
	public MongoID TraderId;

	// Token: 0x040078DC RID: 30940
	public ETraderServiceType ServiceType;

	// Token: 0x040078DD RID: 30941
	public bool CanAfford;

	// Token: 0x040078DE RID: 30942
	public bool WasPurchasedInThisRaid;

	// Token: 0x040078DF RID: 30943
	public Dictionary<MongoID, int> ItemsToPay;

	// Token: 0x040078E0 RID: 30944
	public MongoID[] UniqueItems;

	// Token: 0x040078E1 RID: 30945
	public Dictionary<string, int> SubServices = new Dictionary<string, int>();

	// Token: 0x02002A63 RID: 10851
	[CompilerGenerated]
	[Serializable]
	public class Class1445
	{
		// Token: 0x060129EF RID: 76271 RVA: 0x00242A43 File Offset: 0x00240C43
		public string method_0(SubService subService)
		{
			return subService.Id;
		}

		// Token: 0x060129F0 RID: 76272 RVA: 0x00242A4B File Offset: 0x00240C4B
		public int method_1(SubService subService)
		{
			return subService.Price;
		}

		// Token: 0x060129F1 RID: 76273 RVA: 0x00242A53 File Offset: 0x00240C53
		public string method_2(SubService subService)
		{
			return subService.Id;
		}

		// Token: 0x060129F2 RID: 76274 RVA: 0x00242A5B File Offset: 0x00240C5B
		public int method_3(SubService subService)
		{
			return subService.Price;
		}

		// Token: 0x0400F0C6 RID: 61638
		public static readonly TraderServicesClass.Class1445 class1445_0 = new TraderServicesClass.Class1445();

		// Token: 0x0400F0C7 RID: 61639
		public static Func<SubService, string> func_0;

		// Token: 0x0400F0C8 RID: 61640
		public static Func<SubService, int> func_1;

		// Token: 0x0400F0C9 RID: 61641
		public static Func<SubService, string> func_2;

		// Token: 0x0400F0CA RID: 61642
		public static Func<SubService, int> func_3;
	}
}
