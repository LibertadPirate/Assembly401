using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.Dialogs;
using EFT.Hideout;
using EFT.UI.Ragfair;
using JetBrains.Annotations;
using JsonType;

// Token: 0x02001263 RID: 4707
public interface ISession : IBackEndSession, GInterface19, ITraderInteractions, IChatInteractions, IPlayerAndPetProfile, GInterface221, IRepairInteractions, GInterface225<RaidSettings>, IQuestActions
{
	// Token: 0x14000235 RID: 565
	// (add) Token: 0x06009572 RID: 38258
	// (remove) Token: 0x06009573 RID: 38259
	event Action<int, string> InventoryErrorHappened;

	// Token: 0x14000236 RID: 566
	// (add) Token: 0x06009574 RID: 38260
	// (remove) Token: 0x06009575 RID: 38261
	event Action<IInventoryWarning> InventoryWarningHappened;

	// Token: 0x06009576 RID: 38262
	[CanBeNull]
	string GetPhpSessionId();

	// Token: 0x17001681 RID: 5761
	// (get) Token: 0x06009577 RID: 38263
	GInterface17 Cache { get; }

	// Token: 0x06009578 RID: 38264
	void RegisterCaptchaHandler(GInterface220 captchaHandler);

	// Token: 0x06009579 RID: 38265
	Task<GClass1435> SetMainProfile(Profile profile);

	// Token: 0x0600957A RID: 38266
	Task GetProfiles();

	// Token: 0x0600957B RID: 38267
	bool OfferAlreadyReported(long offerId);

	// Token: 0x0600957C RID: 38268
	void CheckLoginQueue(Callback<GClass1395> callback);

	// Token: 0x17001682 RID: 5762
	// (get) Token: 0x0600957D RID: 38269
	RagFairClass RagFair { get; }

	// Token: 0x17001683 RID: 5763
	// (get) Token: 0x0600957E RID: 38270
	WeaponBuildsStorageClass WeaponBuildsStorage { get; }

	// Token: 0x17001684 RID: 5764
	// (get) Token: 0x0600957F RID: 38271
	EquipmentBuildsStorageClass EquipmentBuildsStorage { get; }

	// Token: 0x17001685 RID: 5765
	// (get) Token: 0x06009580 RID: 38272
	MagazineBuildClass MagBuildsStorage { get; }

	// Token: 0x06009581 RID: 38273
	void RagfairAddOffer(bool sellInOnePiece, string[] items, GClass2335[] requirements, Callback callback);

	// Token: 0x06009582 RID: 38274
	void RagfairRemoveOffer(string offerId, Callback callback);

	// Token: 0x06009583 RID: 38275
	void RagfairRenewOffer(string offerId, bool priority, int renewalTime, Callback callback);

	// Token: 0x06009584 RID: 38276
	void RagfairPurchaseOffers(CustomizationClass commodities, Callback callback);

	// Token: 0x06009585 RID: 38277
	void RagfairGetPrices(Callback<Dictionary<string, float>> callback);

	// Token: 0x06009586 RID: 38278
	void RagfairReportOffer(long offerId, Callback callback);

	// Token: 0x06009587 RID: 38279
	Task<Result<CaptchaData>> GetCaptcha();

	// Token: 0x06009588 RID: 38280
	Task<Result<GClass2336>> ValidateCaptcha(IEnumerable<string> items, string captchaType);

	// Token: 0x06009589 RID: 38281
	Task<Result<OffersList>> GetOffers(int page, int limit, int sortType, bool direction, int currency, int priceFrom, int priceTo, int quantityFrom, int quantityTo, int conditionFrom, int conditionTo, bool oneHourExpiration, bool removeBartering, int offerOwnerType, bool onlyFunctional, string handbookId, string linkedSearchId, string neededSearchId, Dictionary<string, int> buildItems, int buildCount, bool updateOfferCount);

	// Token: 0x0600958A RID: 38282
	void GetMarketPrices(string templateId, Callback<ItemMarketPrices> callback);

	// Token: 0x0600958B RID: 38283
	void FindById(long id, Callback<Offer> callback);

	// Token: 0x17001686 RID: 5766
	// (get) Token: 0x0600958C RID: 38284
	float ProfilesUpdateTime { get; }

	// Token: 0x17001687 RID: 5767
	// (get) Token: 0x0600958D RID: 38285
	[CanBeNull]
	ProfileStatusClass ActivePetStatus { get; }

	// Token: 0x0600958E RID: 38286
	[CanBeNull]
	ProfileStatusClass GetProfileStatus(bool isPet);

	// Token: 0x0600958F RID: 38287
	Task<LocationSettingsClass> GetLevelSettings();

	// Token: 0x17001688 RID: 5768
	// (get) Token: 0x06009590 RID: 38288
	LocationSettingsClass LocationSettings { get; }

	// Token: 0x06009591 RID: 38289
	Task<WeatherRequestClass> WeatherRequest();

	// Token: 0x06009592 RID: 38290
	Task<LocationWeatherTime> GetWeatherAndTime();

	// Token: 0x17001689 RID: 5769
	// (get) Token: 0x06009593 RID: 38291
	ESeason Season { get; }

	// Token: 0x1700168A RID: 5770
	// (get) Token: 0x06009594 RID: 38292
	SeasonsSettingsClass SeasonsSettings { get; }

	// Token: 0x1700168B RID: 5771
	// (get) Token: 0x06009595 RID: 38293
	WeatherClass Weather { get; }

	// Token: 0x1700168C RID: 5772
	// (get) Token: 0x06009596 RID: 38294
	string LocationTime { get; }

	// Token: 0x1700168D RID: 5773
	// (get) Token: 0x06009597 RID: 38295
	float Acceleration { get; }

	// Token: 0x06009598 RID: 38296
	Task<IResult> FinishScavSession();

	// Token: 0x06009599 RID: 38297
	Task<IResult> SetVariableValue(List<GClass3649> variableData);

	// Token: 0x0600959A RID: 38298
	void RefreshPings(int sendPingResultInterval, int pingServersInterval, Callback<GameServerClass[]> callback = null);

	// Token: 0x0600959B RID: 38299
	GClass2204[] GetHideoutAreasInfo();

	// Token: 0x0600959C RID: 38300
	Task<GClass846> GetAreaTemplatesUnparsed();

	// Token: 0x0600959D RID: 38301
	Task<HideoutSettingsClass> GetHideoutSettings();

	// Token: 0x0600959E RID: 38302
	Task<GClass2443> GetProductionRecipes();

	// Token: 0x0600959F RID: 38303
	Task<IResult> HideoutProductionCancel(string recipeId);

	// Token: 0x060095A0 RID: 38304
	Task<IResult> HideoutProductionReset(string recipeId);

	// Token: 0x060095A1 RID: 38305
	void StartSingleProduction(string schemeId, IEnumerable<GClass1433> items, IEnumerable<GClass1433> tools);

	// Token: 0x060095A2 RID: 38306
	Task<IResult> StartScavCaseProduction(string schemeId, IEnumerable<GClass1433> items, IEnumerable<GClass1433> tools);

	// Token: 0x060095A3 RID: 38307
	void StartContinuousProduction(string schemeId);

	// Token: 0x060095A4 RID: 38308
	Task<IResult> StartCultistsProduction();

	// Token: 0x060095A5 RID: 38309
	void FinishCultistsProduction(string schemeId);

	// Token: 0x060095A6 RID: 38310
	Task<IResult> UpgradeZone(int areaType, IEnumerable<GStruct299> items);

	// Token: 0x060095A7 RID: 38311
	Task<IResult> CompleteUpgradeZone(int areaType);

	// Token: 0x060095A8 RID: 38312
	Dictionary<string, HideoutImprovementsDataClass> GetHideoutImprovements();

	// Token: 0x060095A9 RID: 38313
	void StartImprovement(string id, EAreaType areaType, IEnumerable<GClass1433> items);

	// Token: 0x060095AA RID: 38314
	void PutItemsInAreaSlots(EAreaType areaType, Dictionary<int, GStruct299> items, Action onComplete);

	// Token: 0x060095AB RID: 38315
	void ToggleArea(EAreaType areaType, bool enabled);

	// Token: 0x060095AC RID: 38316
	Task<IResult> TakeHideoutProduction(string recipeId);

	// Token: 0x060095AD RID: 38317
	void TakeItemsFromAreaSlots(EAreaType areaType, int[] slots, Callback callback);

	// Token: 0x060095AE RID: 38318
	Task<IResult> TakeItemsFromAreaSlotsAsync(EAreaType areaType, int[] slots);

	// Token: 0x060095AF RID: 38319
	void RestoreHealth(TreatmentDataClass treatmentData, List<GClass1433> cost, string traderId);

	// Token: 0x060095B0 RID: 38320
	Task<GClass2319> CheckVersion();

	// Token: 0x060095B1 RID: 38321
	Task<LocalSettings> LocalRaidStarted(LocalRaidSettings settings);

	// Token: 0x060095B2 RID: 38322
	Task LocalRaidEnded(LocalRaidSettings settings, RaidEndDescriptorClass results, FlatItemsDataClass[] lostInsuredItems, Dictionary<string, FlatItemsDataClass[]> transferItems);

	// Token: 0x060095B3 RID: 38323
	Task<IResult> Unpack(string targetItemId, string profileId);

	// Token: 0x060095B4 RID: 38324
	int GetHideoutShootingRangeScore();

	// Token: 0x060095B5 RID: 38325
	void SetHideoutShootingRangeScore(int value);

	// Token: 0x060095B6 RID: 38326
	void ConfigureLobbyRelatedParameters(GClass1706 config);

	// Token: 0x060095B7 RID: 38327
	Task<GClass1436> IssueWSToken();

	// Token: 0x060095B8 RID: 38328
	Task EstablishWSConnection();

	// Token: 0x060095B9 RID: 38329
	Task<RaidSettings> ReceiveCoopRaidSettings();

	// Token: 0x060095BA RID: 38330
	Task<QteData[]> GetAreasQte();

	// Token: 0x060095BB RID: 38331
	void WorkoutEnded(IEnumerable<bool> qtesResult, string qteId, string accountId, Callback callback);

	// Token: 0x060095BC RID: 38332
	void SetFavoriteItems(IEnumerable<MongoID> items, Callback callback = null);

	// Token: 0x060095BD RID: 38333
	Task<GClass2365> RequestSurvey();

	// Token: 0x060095BE RID: 38334
	void MarkSurveyAsViewed(int surveyId);

	// Token: 0x060095BF RID: 38335
	void SendSurveyResult(SurveyAnswersData answerData);

	// Token: 0x060095C0 RID: 38336
	Task<HideoutCustomizationOffersCollection> GetHideoutCustomizationOffers();

	// Token: 0x060095C1 RID: 38337
	void SetHideoutCustomizationItem(MongoID offerId, Callback callback = null);

	// Token: 0x060095C2 RID: 38338
	void SetHideoutMannequinPose(Dictionary<string, MongoID> poses, Callback callback = null);

	// Token: 0x060095C3 RID: 38339
	Task<IResult> ObtainPrestige(PrestigeObtainData[] prestigeObtainData);

	// Token: 0x060095C4 RID: 38340
	Task<Result<TraderDialogsDTO>> GetTraderDialogs(string traderId);
}
