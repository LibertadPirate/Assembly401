using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x02001C3B RID: 7227
public class GClass3628 : GClass3626
{
	// Token: 0x0600DB40 RID: 56128 RVA: 0x00582C6C File Offset: 0x00580E6C
	public GClass3628(GClass3666 template, GInterface460 context) : base(template, context, null)
	{
		List<GClass3629> list = new List<GClass3629>(template.Actions.Count);
		GClass3644 gclass = null;
		foreach (GClass3629 gclass2 in template.Actions)
		{
			GClass3644 gclass3 = gclass2 as GClass3644;
			if (gclass3 != null)
			{
				gclass = gclass3;
			}
			else
			{
				list.Add(gclass2);
			}
		}
		if (gclass == null)
		{
			Debug.LogError(string.Format("Cannot find {0} in {1}", "DialogSelectSubServiceAction", template));
			return;
		}
		if (gclass.ServiceType != ETraderServiceType.None)
		{
			ETraderServiceType serviceType = gclass.ServiceType;
			string text = gclass.SubServiceId;
			if (text.IsNullOrEmpty())
			{
				text = context.SelectedSubServiceId;
			}
			gclass = new GClass3644(serviceType, text);
		}
		list.Add(gclass);
		this.Actions = list.ToArray();
		BackendConfigSettingsClass.ServiceData serviceData;
		if (!context.ServicesData.TryGetValue(gclass.ServiceType, out serviceData))
		{
			Debug.LogError(string.Format("Cannot find {0} in {1}", gclass.ServiceType, context.ServicesData));
			return;
		}
		this.IconType = GClass3628.smethod_0(serviceData.ServiceType);
		string subServiceId = gclass.SubServiceId;
		this.TraderServicesClass = new TraderServicesClass(serviceData);
		this.InventoryController_0 = context.InventoryController;
		this.LineTextConstructor = this.method_0(subServiceId);
	}

	// Token: 0x170025DD RID: 9693
	// (get) Token: 0x0600DB41 RID: 56129 RVA: 0x00209095 File Offset: 0x00207295
	public override GClass3623 LineTextConstructor { get; }

	// Token: 0x170025DE RID: 9694
	// (get) Token: 0x0600DB42 RID: 56130 RVA: 0x0020909D File Offset: 0x0020729D
	public override GClass3666.EDialogLineIconType IconType { get; }

	// Token: 0x170025DF RID: 9695
	// (get) Token: 0x0600DB43 RID: 56131 RVA: 0x002090A5 File Offset: 0x002072A5
	public override IReadOnlyList<GClass3629> Actions { get; }

	// Token: 0x0600DB44 RID: 56132 RVA: 0x00582DC0 File Offset: 0x00580FC0
	public GClass3623 method_0(string selectedSubServiceId)
	{
		string str = string.Concat(new string[]
		{
			"Trading/Dialog/",
			this.TraderServicesClass.ServiceType.ToStringNoBox<ETraderServiceType>(),
			"/",
			selectedSubServiceId,
			"/Name"
		}).Localized(null);
		string str2 = string.Empty;
		if (this.TraderServicesClass.ServiceType == ETraderServiceType.PlayerTaxi)
		{
			if (this.TraderServicesClass.SubServices[selectedSubServiceId] == 0)
			{
				str2 = "Trading/Dialog/YouAreHere".Localized(null);
				this.IsActiveAndInteractive = false;
			}
			else
			{
				BTRControllerClass instance = BTRControllerClass.Instance;
				int number = 0;
				if (instance == null)
				{
					Debug.LogError("BtrController is null cannot get player taxi price");
				}
				else
				{
					number = instance.GetPlayerTaxiPriceForProfile(selectedSubServiceId, this.InventoryController_0.Profile.ProfileId);
				}
				str2 = number.FormatSeparate(" ") + GClass3130.GetCurrencyChar(ECurrencyType.RUB);
				this.IsActiveAndInteractive = true;
			}
		}
		return new GClass3623(str + " (" + str2 + ")", base.GInterface460_0, null, true);
	}

	// Token: 0x0600DB45 RID: 56133 RVA: 0x002090AD File Offset: 0x002072AD
	public static GClass3666.EDialogLineIconType smethod_0(ETraderServiceType serviceDataServiceType)
	{
		if (serviceDataServiceType == ETraderServiceType.PlayerTaxi)
		{
			return GClass3666.EDialogLineIconType.PlayerTaxiService;
		}
		return GClass3666.EDialogLineIconType.Suitcase;
	}

	// Token: 0x0400A77A RID: 42874
	[CompilerGenerated]
	[NonSerialized]
	public GClass3623 Gclass3623_1;

	// Token: 0x0400A77B RID: 42875
	[CompilerGenerated]
	[NonSerialized]
	public GClass3666.EDialogLineIconType EdialogLineIconType_0;

	// Token: 0x0400A77C RID: 42876
	[CompilerGenerated]
	[NonSerialized]
	public IReadOnlyList<GClass3629> IreadOnlyList_0;

	// Token: 0x0400A77D RID: 42877
	[NonSerialized]
	public InventoryController InventoryController_0;

	// Token: 0x0400A77E RID: 42878
	[NonSerialized]
	public TraderServicesClass TraderServicesClass;
}
