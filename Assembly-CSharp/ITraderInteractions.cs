using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.Customization;
using EFT.Trading;
using UnityEngine;

// Token: 0x02001512 RID: 5394
public interface ITraderInteractions
{
	// Token: 0x0600AB82 RID: 43906
	Task<Result<ECaptchaResult>> RequestCaptcha();

	// Token: 0x0600AB83 RID: 43907
	Task<Result<TraderAssortment>> GetTraderAssortment(string traderId);

	// Token: 0x0600AB84 RID: 43908
	Task<Result<SupplyData>> GetSupplyData(string traderId);

	// Token: 0x0600AB85 RID: 43909
	void ConfirmSell(string traderId, TradingItemReference[] items, int price, Callback onFinished);

	// Token: 0x0600AB86 RID: 43910
	Task<IResult> SellAllFromSavage(string playerId, string petId);

	// Token: 0x0600AB87 RID: 43911
	void BuyCustomizationWear(string offer, IEnumerable<GClass1433> items, Callback onFinished);

	// Token: 0x0600AB88 RID: 43912
	Task<IResult> ConfirmPurchase(string traderId, string itemId, int count, int schemeId, TradingItemReference[] items);

	// Token: 0x0600AB89 RID: 43913
	Task<Texture2D> LoadAvatar(string url);

	// Token: 0x17001A09 RID: 6665
	// (get) Token: 0x0600AB8A RID: 43914
	IEnumerable<TraderClass> Traders { get; }

	// Token: 0x17001A0A RID: 6666
	// (get) Token: 0x0600AB8B RID: 43915
	IEnumerable<TraderClass> DisplayableTraders { get; }

	// Token: 0x17001A0B RID: 6667
	// (get) Token: 0x0600AB8C RID: 43916
	IEnumerable<TraderClass> Insurers { get; }

	// Token: 0x17001A0C RID: 6668
	// (get) Token: 0x0600AB8D RID: 43917
	IEnumerable<TraderClass> Repairers { get; }

	// Token: 0x17001A0D RID: 6669
	// (get) Token: 0x0600AB8E RID: 43918
	InsuranceCompanyClass InsuranceCompany { get; }

	// Token: 0x17001A0E RID: 6670
	// (get) Token: 0x0600AB8F RID: 43919
	TraderClass Medic { get; }

	// Token: 0x0600AB90 RID: 43920
	TraderClass GetTrader(string traderId);

	// Token: 0x0600AB91 RID: 43921
	void GetOffers(string traderId, EPlayerSide side, Callback<CustomizationOffer[]> onFinished);

	// Token: 0x0600AB92 RID: 43922
	Task<IResult> RepairItemsByTrader(string traderId, RepairItem repairItem);

	// Token: 0x0600AB93 RID: 43923
	void InsureItems(string[] items, string traderId, Callback callback);

	// Token: 0x0600AB94 RID: 43924
	Task<IResult> ArenaManagerItemsTransfer(GClass2334[] items, string traderId, int transferTax);

	// Token: 0x0600AB95 RID: 43925
	void GetInsurancePrice(string[] traderId, string[] itemIds, Callback<Dictionary<string, Dictionary<string, int>>> callback);
}
