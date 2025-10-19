using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x02001C3A RID: 7226
public class GClass3627 : GClass3626
{
	// Token: 0x0600DB39 RID: 56121 RVA: 0x00582844 File Offset: 0x00580A44
	public GClass3627(GClass3666 template, GInterface460 context) : base(template, context, null)
	{
		this.InventoryController_0 = context.InventoryController;
		List<GClass3629> list = new List<GClass3629>(template.Actions.Count<GClass3629>());
		GClass3631 gclass = null;
		foreach (GClass3629 gclass2 in template.Actions)
		{
			GClass3631 gclass3 = gclass2 as GClass3631;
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
			Debug.LogError(string.Format("Cannot find {0} in {1}", "DialogPurchaseServiceAction", template));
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
			gclass = new GClass3631(serviceType, text);
		}
		list.Add(gclass);
		this.Actions = list.ToArray();
		BackendConfigSettingsClass.ServiceData serviceData;
		if (!context.ServicesData.TryGetValue(gclass.ServiceType, out serviceData))
		{
			Debug.LogError(string.Format("Cannot find {0} in {1}", gclass.ServiceType, context.ServicesData));
		}
		this.TraderServicesClass = new TraderServicesClass(serviceData);
		this.String_0 = context.SelectedSubServiceId;
		this.LineTextConstructor = this.method_0();
		this.IsActiveAndInteractive = this.method_2();
	}

	// Token: 0x170025DB RID: 9691
	// (get) Token: 0x0600DB3A RID: 56122 RVA: 0x00209085 File Offset: 0x00207285
	public override IReadOnlyList<GClass3629> Actions { get; }

	// Token: 0x170025DC RID: 9692
	// (get) Token: 0x0600DB3B RID: 56123 RVA: 0x0020908D File Offset: 0x0020728D
	public override GClass3623 LineTextConstructor { get; }

	// Token: 0x0600DB3C RID: 56124 RVA: 0x00582990 File Offset: 0x00580B90
	public GClass3623 method_0()
	{
		GameWorld instance = Singleton<GameWorld>.Instance;
		BTRControllerClass btrcontrollerClass = (instance != null) ? instance.BtrController : null;
		if (btrcontrollerClass != null)
		{
			ETraderServiceType serviceType = this.TraderServicesClass.ServiceType;
			if (serviceType == ETraderServiceType.PlayerTaxi || serviceType == ETraderServiceType.BtrBotCover)
			{
				this.TraderServicesClass.ItemsToPay.Clear();
				int value = 0;
				serviceType = this.TraderServicesClass.ServiceType;
				if (serviceType != ETraderServiceType.PlayerTaxi)
				{
					if (serviceType == ETraderServiceType.BtrBotCover)
					{
						value = btrcontrollerClass.GetBotCoverPriceForProfile(this.InventoryController_0.Profile.ProfileId);
					}
				}
				else
				{
					value = btrcontrollerClass.GetPlayerTaxiPriceForProfile(this.String_0, this.InventoryController_0.Profile.ProfileId);
				}
				this.TraderServicesClass.ItemsToPay.Add(GClass3130.ROUBLE_ID, value);
			}
		}
		Dictionary<MongoID, int> itemsToPay = this.TraderServicesClass.ItemsToPay;
		if (itemsToPay != null && itemsToPay.Count != 0)
		{
			GClass3623 format = new GClass3623(GClass3627.ItemsToPayToString(itemsToPay, this.method_1()), base.GInterface460_0, null, true);
			return new GClass3623(base.Template.DescriptionLocalized, base.GInterface460_0, null, true).Format(format);
		}
		return new GClass3623(base.Template.DescriptionLocalized, base.GInterface460_0, null, true);
	}

	// Token: 0x0600DB3D RID: 56125 RVA: 0x00582AAC File Offset: 0x00580CAC
	public float method_1()
	{
		ETraderServiceType serviceType = this.TraderServicesClass.ServiceType;
		if (serviceType != ETraderServiceType.CultistsAid && serviceType != ETraderServiceType.ExUsecLoyalty)
		{
			if (serviceType != ETraderServiceType.ZryachiyAid)
			{
				return 1f;
			}
		}
		MarkOfUnknownItemClass markOfUnknownItemClass = this.InventoryController_0.Inventory.GetPlayerItems(EPlayerItems.Equipment).FirstOrDefault(new Func<Item, bool>(GClass3627.Class2631.class2631_0.method_0)) as MarkOfUnknownItemClass;
		if (markOfUnknownItemClass == null)
		{
			return 1f;
		}
		return markOfUnknownItemClass.TradersDiscount;
	}

	// Token: 0x0600DB3E RID: 56126 RVA: 0x00582B24 File Offset: 0x00580D24
	public static string ItemsToPayToString(Dictionary<MongoID, int> itemsToPay, float discount = 1f)
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<MongoID, int> keyValuePair in itemsToPay)
		{
			MongoID mongoID;
			int num;
			keyValuePair.Deconstruct(out mongoID, out num);
			MongoID mongoID2 = mongoID;
			int num2 = num;
			string text = mongoID2.LocalizedShortName();
			string str = GClass3130.IsCurrencyId(mongoID2) ? Mathf.CeilToInt((float)num2 * discount).FormatSeparate(" ") : num2.FormatSeparate(" ");
			if (num2 > 1)
			{
				text = text + " (" + str + ")";
			}
			list.Add(text);
		}
		return string.Join(", ", list);
	}

	// Token: 0x0600DB3F RID: 56127 RVA: 0x00582BE0 File Offset: 0x00580DE0
	public bool method_2()
	{
		string selectedSubServiceId = base.GInterface460_0.SelectedSubServiceId;
		AbstractQuestControllerClass questController = base.GInterface460_0.QuestController;
		InventoryController inventoryController = base.GInterface460_0.InventoryController;
		BackendConfigSettingsClass.ServiceData serviceData = Singleton<BackendConfigSettingsClass>.Instance.ServicesData[this.TraderServicesClass.ServiceType];
		if (serviceData == null)
		{
			Debug.LogError("Can't find service data for " + this.TraderServicesClass.ServiceType.ToString());
			return false;
		}
		return InteractionsHandlerClass.PurchaseTraderService(serviceData, selectedSubServiceId, questController, inventoryController, true).Succeeded;
	}

	// Token: 0x0400A775 RID: 42869
	[CompilerGenerated]
	[NonSerialized]
	public IReadOnlyList<GClass3629> IreadOnlyList_0;

	// Token: 0x0400A776 RID: 42870
	[NonSerialized]
	public TraderServicesClass TraderServicesClass;

	// Token: 0x0400A777 RID: 42871
	[NonSerialized]
	public InventoryController InventoryController_0;

	// Token: 0x0400A778 RID: 42872
	[NonSerialized]
	public string String_0;

	// Token: 0x0400A779 RID: 42873
	[CompilerGenerated]
	[NonSerialized]
	public GClass3623 Gclass3623_1;

	// Token: 0x02003304 RID: 13060
	[CompilerGenerated]
	[Serializable]
	public class Class2631
	{
		// Token: 0x060146D6 RID: 83670 RVA: 0x00255F60 File Offset: 0x00254160
		public bool method_0(Item x)
		{
			return x is MarkOfUnknownItemClass;
		}

		// Token: 0x0401110F RID: 69903
		public static readonly GClass3627.Class2631 class2631_0 = new GClass3627.Class2631();

		// Token: 0x04011110 RID: 69904
		public static Func<Item, bool> func_0;
	}
}
