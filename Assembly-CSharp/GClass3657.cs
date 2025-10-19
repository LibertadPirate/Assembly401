using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Dialogs;
using Newtonsoft.Json;

// Token: 0x02001C5A RID: 7258
public class GClass3657 : GClass3651
{
	// Token: 0x0600DBD6 RID: 56278 RVA: 0x0020971C File Offset: 0x0020791C
	public GClass3657()
	{
	}

	// Token: 0x0600DBD7 RID: 56279 RVA: 0x00209724 File Offset: 0x00207924
	public GClass3657(ETraderServiceType serviceType)
	{
		this.ServiceType = serviceType;
	}

	// Token: 0x1700261B RID: 9755
	// (get) Token: 0x0600DBD8 RID: 56280 RVA: 0x00209733 File Offset: 0x00207933
	// (set) Token: 0x0600DBD9 RID: 56281 RVA: 0x0020973B File Offset: 0x0020793B
	[JsonProperty("serviceType")]
	public ETraderServiceType ServiceType { get; set; }

	// Token: 0x1700261C RID: 9756
	// (get) Token: 0x0600DBDA RID: 56282 RVA: 0x00209744 File Offset: 0x00207944
	public override EDialogConditionType Type
	{
		get
		{
			return EDialogConditionType.ServiceAvailable;
		}
	}

	// Token: 0x0600DBDB RID: 56283 RVA: 0x005832AC File Offset: 0x005814AC
	public override bool Test(GInterface460 context)
	{
		Dictionary<ETraderServiceType, BackendConfigSettingsClass.ServiceData> servicesData = context.ServicesData;
		if (servicesData.IsNullOrEmpty<KeyValuePair<ETraderServiceType, BackendConfigSettingsClass.ServiceData>>())
		{
			return false;
		}
		BackendConfigSettingsClass.ServiceData serviceData;
		if (!servicesData.TryGetValue(this.ServiceType, out serviceData))
		{
			return false;
		}
		Profile.TraderInfo trader = context.Trader;
		bool result;
		if (!(result = (trader.IsServiceAvailableForPurchase(serviceData.ServiceType) && !trader.IsServiceAlreadyPurchased(serviceData.ServiceType))))
		{
			ETraderServiceType serviceType = serviceData.ServiceType;
			if (serviceType == ETraderServiceType.ExUsecLoyalty || serviceType == ETraderServiceType.ZryachiyAid || serviceType == ETraderServiceType.CultistsAid)
			{
				if (!trader.IsServiceAvailable(serviceData.ServiceType))
				{
					return false;
				}
				result = true;
			}
		}
		return result;
	}

	// Token: 0x0400A7A8 RID: 42920
	[CompilerGenerated]
	[NonSerialized]
	public ETraderServiceType EtraderServiceType_0;
}
