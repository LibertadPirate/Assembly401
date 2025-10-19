using System;
using EFT;
using UnityEngine;

// Token: 0x02001012 RID: 4114
public class BTRTransferItemsControllerClass : TransferItemsControllerAbstractClass
{
	// Token: 0x06007F62 RID: 32610 RVA: 0x001CCDF9 File Offset: 0x001CAFF9
	public BTRTransferItemsControllerClass(GameWorld gameWorld, BackendConfigSettingsClass.BTRGlobalSettings settings, bool isOfflineGame) : base(gameWorld, isOfflineGame, ETraderServiceType.BtrItemsDelivery)
	{
		this.BtrglobalSettings_0 = settings;
	}

	// Token: 0x06007F63 RID: 32611 RVA: 0x001CCE0B File Offset: 0x001CB00B
	public override Vector3 GetGridSize(Profile profile)
	{
		return profile.FenceInfo.FenceLoyalty.DeliveryGridSize;
	}

	// Token: 0x06007F64 RID: 32612 RVA: 0x001CCE1D File Offset: 0x001CB01D
	public override int GetGridItemsPrice(StashItemClass stashContainer)
	{
		return base.method_2(stashContainer, ETraderServiceType.BtrItemsDelivery, (float)this.BtrglobalSettings_0.DeliveryPrice, this.BtrglobalSettings_0.ModDeliveryCost);
	}

	// Token: 0x06007F65 RID: 32613 RVA: 0x00473DC4 File Offset: 0x00471FC4
	public override double GetDeliveryPriceForProfile(string profileId)
	{
		StashItemClass stashContainer;
		if (base.method_1(profileId, out stashContainer))
		{
			return (double)base.method_2(stashContainer, ETraderServiceType.BtrItemsDelivery, (float)this.BtrglobalSettings_0.DeliveryPrice, this.BtrglobalSettings_0.ModDeliveryCost);
		}
		return 0.0;
	}

	// Token: 0x06007F66 RID: 32614 RVA: 0x00473E08 File Offset: 0x00472008
	public override int CalculateServicePrice(string profileId, ETraderServiceType serviceType, int basePrice)
	{
		Player alivePlayerByProfileID = this.GameWorld_0.GetAlivePlayerByProfileID(profileId);
		MarkOfUnknownItemClass markOfUnknownItemClass;
		bool flag = alivePlayerByProfileID.HasMarkOfUnknown(out markOfUnknownItemClass);
		int num = 0;
		if (alivePlayerByProfileID == null)
		{
			Debug.LogError("Trying to calculate service price for null player with id " + profileId);
			return num;
		}
		switch (alivePlayerByProfileID.Side)
		{
		case EPlayerSide.Usec:
		{
			float num2 = this.BtrglobalSettings_0.UsecPriceMod;
			goto IL_87;
		}
		case EPlayerSide.Bear:
		{
			float num2 = this.BtrglobalSettings_0.BearPriceMod;
			goto IL_87;
		}
		case EPlayerSide.Savage:
		{
			float num2 = this.BtrglobalSettings_0.ScavPriceMod;
			goto IL_87;
		}
		}
		throw new ArgumentOutOfRangeException();
		IL_87:
		int level = alivePlayerByProfileID.Profile.Skills.Charisma.Level;
		float coefficientDiscountCharisma = this.BtrglobalSettings_0.CoefficientDiscountCharisma;
		switch (serviceType)
		{
		case ETraderServiceType.BtrItemsDelivery:
		{
			float priceModDelivery = alivePlayerByProfileID.Profile.FenceInfo.FenceLoyalty.PriceModDelivery;
			float num2;
			int b = (int)((float)basePrice * num2 * (1f - (float)level * coefficientDiscountCharisma) - priceModDelivery);
			num = Mathf.Max(this.BtrglobalSettings_0.DeliveryMinPrice, b);
			break;
		}
		case ETraderServiceType.PlayerTaxi:
		{
			float priceModTaxi = alivePlayerByProfileID.Profile.FenceInfo.FenceLoyalty.PriceModTaxi;
			float num2;
			int b2 = (int)((float)basePrice * num2 * (1f - (float)level * coefficientDiscountCharisma) - priceModTaxi);
			num = Mathf.Max(this.BtrglobalSettings_0.TaxiMinPrice, b2);
			break;
		}
		case ETraderServiceType.BtrBotCover:
		{
			float priceModCleanUp = alivePlayerByProfileID.Profile.FenceInfo.FenceLoyalty.PriceModCleanUp;
			float num2;
			int b3 = (int)((float)basePrice * num2 * (1f - (float)level * coefficientDiscountCharisma) - priceModCleanUp);
			num = Mathf.Max(this.BtrglobalSettings_0.BotCoverMinPrice, b3);
			break;
		}
		}
		return Mathf.CeilToInt((float)num * (flag ? markOfUnknownItemClass.TradersDiscount : 1f));
	}

	// Token: 0x04006BCE RID: 27598
	[NonSerialized]
	public BackendConfigSettingsClass.BTRGlobalSettings BtrglobalSettings_0;
}
