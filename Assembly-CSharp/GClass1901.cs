using System;
using EFT;
using UnityEngine;

// Token: 0x02001014 RID: 4116
public class GClass1901 : TransferItemsControllerAbstractClass
{
	// Token: 0x06007F79 RID: 32633 RVA: 0x001CCE93 File Offset: 0x001CB093
	public GClass1901(GameWorld gameWorld, BackendConfigSettingsClass.TransitSettingsClass settings, bool isOfflineGame) : base(gameWorld, isOfflineGame, ETraderServiceType.TransitItemsDelivery)
	{
		this.TransitSettingsClass = settings;
	}

	// Token: 0x06007F7A RID: 32634 RVA: 0x001CCEA5 File Offset: 0x001CB0A5
	public override Vector3 GetGridSize(Profile profile)
	{
		return profile.FenceInfo.FenceLoyalty.TransitGridSize;
	}

	// Token: 0x06007F7B RID: 32635 RVA: 0x001CCEB7 File Offset: 0x001CB0B7
	public override int GetGridItemsPrice(StashItemClass stashContainer)
	{
		return base.method_2(stashContainer, ETraderServiceType.TransitItemsDelivery, (float)this.TransitSettingsClass.DeliveryPrice, this.TransitSettingsClass.ModDeliveryCost);
	}

	// Token: 0x06007F7C RID: 32636 RVA: 0x004745F4 File Offset: 0x004727F4
	public override double GetDeliveryPriceForProfile(string profileId)
	{
		StashItemClass stashContainer;
		if (base.method_1(profileId, out stashContainer))
		{
			return (double)base.method_2(stashContainer, ETraderServiceType.TransitItemsDelivery, (float)this.TransitSettingsClass.DeliveryPrice, this.TransitSettingsClass.ModDeliveryCost);
		}
		return 0.0;
	}

	// Token: 0x06007F7D RID: 32637 RVA: 0x00474638 File Offset: 0x00472838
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
			float num2 = this.TransitSettingsClass.UsecPriceMod;
			goto IL_87;
		}
		case EPlayerSide.Bear:
		{
			float num2 = this.TransitSettingsClass.BearPriceMod;
			goto IL_87;
		}
		case EPlayerSide.Savage:
		{
			float num2 = this.TransitSettingsClass.ScavPriceMod;
			goto IL_87;
		}
		}
		throw new ArgumentOutOfRangeException();
		IL_87:
		int level = alivePlayerByProfileID.Profile.Skills.Charisma.Level;
		float coefficientDiscountCharisma = this.TransitSettingsClass.CoefficientDiscountCharisma;
		if (serviceType == ETraderServiceType.TransitItemsDelivery)
		{
			float priceModDelivery = alivePlayerByProfileID.Profile.FenceInfo.FenceLoyalty.PriceModDelivery;
			float num2;
			int b = (int)((float)basePrice * num2 * (1f - (float)level * coefficientDiscountCharisma) - priceModDelivery);
			num = Mathf.Max(this.TransitSettingsClass.DeliveryMinPrice, b);
		}
		return Mathf.CeilToInt((float)num * (flag ? markOfUnknownItemClass.TradersDiscount : 1f));
	}

	// Token: 0x04006BD7 RID: 27607
	[NonSerialized]
	public BackendConfigSettingsClass.TransitSettingsClass TransitSettingsClass;
}
