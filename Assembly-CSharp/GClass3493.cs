using System;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;

// Token: 0x02001B1C RID: 6940
public class GClass3493 : GClass3475<GClass3532>
{
	// Token: 0x0600D2D0 RID: 53968 RVA: 0x00203453 File Offset: 0x00201653
	public GClass3493(ushort id, TraderControllerClass inventoryController, GClass3532 simulatedResult) : base(id, inventoryController, simulatedResult)
	{
		this.ServiceData_0 = simulatedResult.ServiceData;
		this.String_0 = simulatedResult.SubServiceId;
		this.MongoID_1 = simulatedResult.QuestController.Profile.ProfileId;
	}

	// Token: 0x0600D2D1 RID: 53969 RVA: 0x00203491 File Offset: 0x00201691
	public override Task<IResult> ExecuteInternal()
	{
		return Task.FromResult<IResult>(base.method_6());
	}

	// Token: 0x0600D2D2 RID: 53970 RVA: 0x0020349E File Offset: 0x0020169E
	public override BaseDescriptorClass ToDescriptor()
	{
		return new GClass1999
		{
			Operation = this,
			ServiceType = this.ServiceData_0.ServiceType,
			SubServiceId = this.String_0
		};
	}

	// Token: 0x0600D2D3 RID: 53971 RVA: 0x002034C9 File Offset: 0x002016C9
	public override GClass3471 ToBaseInventoryCommand(string ownerId)
	{
		throw new GException23(this);
	}

	// Token: 0x0600D2D4 RID: 53972 RVA: 0x0056D510 File Offset: 0x0056B710
	public override void Dispose()
	{
		base.Dispose();
		if (base.Status != EOperationStatus.Succeeded)
		{
			return;
		}
		Player alivePlayerByProfileID = Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(this.MongoID_1);
		LocalPlayer localPlayer = alivePlayerByProfileID as LocalPlayer;
		if (localPlayer != null)
		{
			localPlayer.ProcessTraderServicePurchase(this.ServiceData_0.ServiceType);
		}
		switch (this.ServiceData_0.ServiceType)
		{
		case ETraderServiceType.ExUsecLoyalty:
			Singleton<BotEventHandler>.Instance.ApplyLighthouseKeeperFriendlyUsecs(alivePlayerByProfileID);
			return;
		case ETraderServiceType.ZryachiyAid:
			Singleton<BotEventHandler>.Instance.ApplyLighthouseKeeperFriendlyZryachiy(alivePlayerByProfileID);
			return;
		case ETraderServiceType.CultistsAid:
			break;
		case ETraderServiceType.BtrItemsDelivery:
			BTRControllerClass.Instance.TransferItemsController.MoveItemsFromTempStashToTransferStash(alivePlayerByProfileID);
			return;
		case ETraderServiceType.PlayerTaxi:
			BTRControllerClass.Instance.MoveToDestination(this.String_0, alivePlayerByProfileID.PlayerId);
			return;
		case ETraderServiceType.BtrBotCover:
			BTRControllerClass.Instance.BotCoverPurchase();
			return;
		case ETraderServiceType.TransitItemsDelivery:
			Singleton<GameWorld>.Instance.TransitController.TransferItemsController.MoveItemsFromTempStashToTransferStash(alivePlayerByProfileID);
			break;
		default:
			return;
		}
	}

	// Token: 0x0400A304 RID: 41732
	[NonSerialized]
	public BackendConfigSettingsClass.ServiceData ServiceData_0;

	// Token: 0x0400A305 RID: 41733
	[NonSerialized]
	public string String_0;

	// Token: 0x0400A306 RID: 41734
	[NonSerialized]
	public MongoID MongoID_1;
}
