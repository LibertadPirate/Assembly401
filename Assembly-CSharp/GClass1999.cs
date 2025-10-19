using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT;

// Token: 0x02001B1E RID: 6942
public class GClass1999 : BaseDescriptorClass
{
	// Token: 0x0600D2DA RID: 53978 RVA: 0x0056D5F0 File Offset: 0x0056B7F0
	public override GStruct152<BaseInventoryOperationClass> ToInventoryOperation(IPlayer player)
	{
		Player player2 = player as Player;
		if (player2 == null)
		{
			throw new Exception(string.Concat(new string[]
			{
				"PurchaseTraderServiceOperation requires real players. Current player: ",
				player.GetType().Name,
				", ProfileId: ",
				player.ProfileId,
				", Name: ",
				player.Profile.Nickname
			}));
		}
		foreach (KeyValuePair<ETraderServiceType, BackendConfigSettingsClass.ServiceData> keyValuePair in Singleton<BackendConfigSettingsClass>.Instance.ServicesData)
		{
			ETraderServiceType etraderServiceType;
			BackendConfigSettingsClass.ServiceData serviceData;
			keyValuePair.Deconstruct(out etraderServiceType, out serviceData);
			ETraderServiceType etraderServiceType2 = etraderServiceType;
			BackendConfigSettingsClass.ServiceData serviceData2 = serviceData;
			if (etraderServiceType2 == this.ServiceType)
			{
				GStruct154<GClass3532> gstruct = InteractionsHandlerClass.PurchaseTraderService(serviceData2, this.SubServiceId, player2.AbstractQuestControllerClass, player2.InventoryController, true);
				if (gstruct.Failed)
				{
					return gstruct.Error;
				}
				return new GClass3493(base.OperationId, player2.InventoryController, gstruct.Value);
			}
		}
		return new GClass1522(string.Format("Can't find service {0}", this.ServiceType));
	}

	// Token: 0x0600D2DB RID: 53979 RVA: 0x00203535 File Offset: 0x00201735
	public override string ToString()
	{
		return string.Format("{0}, ServiceType {1}, SubServiceId {2}", base.ToString(), this.ServiceType, this.SubServiceId);
	}

	// Token: 0x0400A30C RID: 41740
	public ETraderServiceType ServiceType;

	// Token: 0x0400A30D RID: 41741
	[GAttribute30]
	public string SubServiceId;
}
