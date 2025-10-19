using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.Communications;
using EFT.Counters;
using EFT.Dialogs;
using EFT.Hideout;
using EFT.UI.Ragfair;
using JsonType;
using UnityEngine;

// Token: 0x02001259 RID: 4697
public class Class308 : ProfileEndpointFactoryAbstractClass, ISession, IBackEndSession, GInterface19, ITraderInteractions, IChatInteractions, IPlayerAndPetProfile, GInterface221, IRepairInteractions, GInterface225<RaidSettings>, IQuestActions
{
	// Token: 0x17001663 RID: 5731
	// (get) Token: 0x060094A7 RID: 38055 RVA: 0x001DB595 File Offset: 0x001D9795
	// (set) Token: 0x060094A8 RID: 38056 RVA: 0x001DB59D File Offset: 0x001D979D
	public RepairControllerClass RepairController { get; set; }

	// Token: 0x17001664 RID: 5732
	// (get) Token: 0x060094A9 RID: 38057 RVA: 0x001DB5A6 File Offset: 0x001D97A6
	// (set) Token: 0x060094AA RID: 38058 RVA: 0x001DB5AE File Offset: 0x001D97AE
	public LocationSettingsClass LocationSettings { get; set; }

	// Token: 0x17001665 RID: 5733
	// (get) Token: 0x060094AB RID: 38059 RVA: 0x001DB5B7 File Offset: 0x001D97B7
	// (set) Token: 0x060094AC RID: 38060 RVA: 0x001DB5BF File Offset: 0x001D97BF
	public float ProfilesUpdateTime { get; set; }

	// Token: 0x17001666 RID: 5734
	// (get) Token: 0x060094AD RID: 38061 RVA: 0x001DB5C8 File Offset: 0x001D97C8
	// (set) Token: 0x060094AE RID: 38062 RVA: 0x001DB5D0 File Offset: 0x001D97D0
	public ESeason Season { get; set; }

	// Token: 0x17001667 RID: 5735
	// (get) Token: 0x060094AF RID: 38063 RVA: 0x001DB5D9 File Offset: 0x001D97D9
	// (set) Token: 0x060094B0 RID: 38064 RVA: 0x001DB5E1 File Offset: 0x001D97E1
	public SeasonsSettingsClass SeasonsSettings { get; set; }

	// Token: 0x17001668 RID: 5736
	// (get) Token: 0x060094B1 RID: 38065 RVA: 0x001DB5EA File Offset: 0x001D97EA
	// (set) Token: 0x060094B2 RID: 38066 RVA: 0x001DB5F2 File Offset: 0x001D97F2
	public WeatherClass Weather { get; set; }

	// Token: 0x17001669 RID: 5737
	// (get) Token: 0x060094B3 RID: 38067 RVA: 0x001DB5FB File Offset: 0x001D97FB
	// (set) Token: 0x060094B4 RID: 38068 RVA: 0x001DB603 File Offset: 0x001D9803
	public string LocationTime { get; set; }

	// Token: 0x1700166A RID: 5738
	// (get) Token: 0x060094B5 RID: 38069 RVA: 0x001DB60C File Offset: 0x001D980C
	// (set) Token: 0x060094B6 RID: 38070 RVA: 0x001DB614 File Offset: 0x001D9814
	public float Acceleration { get; set; }

	// Token: 0x1700166B RID: 5739
	// (get) Token: 0x060094B7 RID: 38071 RVA: 0x001DB61D File Offset: 0x001D981D
	public RagFairClass RagFair { get; }

	// Token: 0x1700166C RID: 5740
	// (get) Token: 0x060094B8 RID: 38072 RVA: 0x001DB625 File Offset: 0x001D9825
	// (set) Token: 0x060094B9 RID: 38073 RVA: 0x001DB62D File Offset: 0x001D982D
	public WeaponBuildsStorageClass WeaponBuildsStorage { get; set; }

	// Token: 0x1700166D RID: 5741
	// (get) Token: 0x060094BA RID: 38074 RVA: 0x001DB636 File Offset: 0x001D9836
	// (set) Token: 0x060094BB RID: 38075 RVA: 0x001DB63E File Offset: 0x001D983E
	public EquipmentBuildsStorageClass EquipmentBuildsStorage { get; set; }

	// Token: 0x1700166E RID: 5742
	// (get) Token: 0x060094BC RID: 38076 RVA: 0x001DB647 File Offset: 0x001D9847
	// (set) Token: 0x060094BD RID: 38077 RVA: 0x001DB64F File Offset: 0x001D984F
	public MagazineBuildClass MagBuildsStorage { get; set; }

	// Token: 0x1700166F RID: 5743
	// (get) Token: 0x060094BE RID: 38078 RVA: 0x004BC064 File Offset: 0x004BA264
	public DateTime GetCurrentLocationTime
	{
		get
		{
			TimeSpan timeSpan = EFTDateTimeClass.Now - this.DateTime_0;
			return DateTime.Today + TimeSpan.Parse(this.LocationTime) + TimeSpan.FromTicks((long)((float)timeSpan.Ticks * this.Acceleration));
		}
	}

	// Token: 0x060094BF RID: 38079 RVA: 0x004BC0B4 File Offset: 0x004BA2B4
	public Class308(DataHandlerClass httpTransport, Class321 wsTransport, GClass1392 backendUrls, LoginResponseClass loginData, Class310 cache, ESessionMode sessionMode) : base(httpTransport, wsTransport, loginData, sessionMode, cache)
	{
		this.Gclass1392_0 = new GClass1392
		{
			Main = backendUrls.Main.smethod_1(),
			Messaging = backendUrls.Messaging.smethod_1(),
			Trading = backendUrls.Trading.smethod_1(),
			RagFair = backendUrls.RagFair.smethod_1(),
			Lobby = backendUrls.Lobby.smethod_1()
		};
		this.Class398_0 = new Class308.Class398();
		this.RagFair = new RagFairClass(this);
	}

	// Token: 0x060094C0 RID: 38080 RVA: 0x004BC154 File Offset: 0x004BA354
	public string GetPhpSessionId()
	{
		string text = base.String_1;
		if (text != null && text.StartsWith("PHPSESSID"))
		{
			text = text.Substring(10);
		}
		return text;
	}

	// Token: 0x060094C1 RID: 38081 RVA: 0x004BC184 File Offset: 0x004BA384
	public Task GetProfiles()
	{
		Class308.Struct504 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.class308_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<Class308.Struct504>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060094C2 RID: 38082 RVA: 0x004BC1C8 File Offset: 0x004BA3C8
	public void method_36()
	{
		foreach (TraderClass traderClass in this.List_1)
		{
			traderClass.Dispose();
		}
		this.List_1.Clear();
		if (base.Profile == null)
		{
			return;
		}
		foreach (KeyValuePair<MongoID, Profile.TraderInfo> keyValuePair in base.Profile.TradersInfo)
		{
			MongoID mongoID;
			Profile.TraderInfo traderInfo;
			keyValuePair.Deconstruct(out mongoID, out traderInfo);
			Profile.TraderInfo traderInfo2 = traderInfo;
			this.List_1.Add(new TraderClass(this, traderInfo2));
		}
	}

	// Token: 0x060094C3 RID: 38083 RVA: 0x001DB658 File Offset: 0x001D9858
	public void method_37()
	{
		if (base.Profile == null)
		{
			return;
		}
		this.RepairController = new RepairControllerClass(base.Profile, this);
	}

	// Token: 0x060094C4 RID: 38084 RVA: 0x001DB675 File Offset: 0x001D9875
	public bool OfferAlreadyReported(long offerId)
	{
		return this.HashSet_1.Contains(offerId);
	}

	// Token: 0x060094C5 RID: 38085 RVA: 0x001DB683 File Offset: 0x001D9883
	public void RagfairAddOffer(bool sellInOnePiece, string[] items, GClass2335[] requirements, Callback callback)
	{
		base.SendOperationRightNow(new Class47<string, bool, string[], GClass2335[]>("RagFairAddOffer", sellInOnePiece, items, requirements), callback);
	}

	// Token: 0x060094C6 RID: 38086 RVA: 0x001DB69A File Offset: 0x001D989A
	public void RagfairRemoveOffer(string offerId, Callback callback)
	{
		base.SendOperationRightNow(new Class48<string, string>("RagFairRemoveOffer", offerId), callback);
	}

	// Token: 0x060094C7 RID: 38087 RVA: 0x001DB6AE File Offset: 0x001D98AE
	public void RagfairRenewOffer(string offerId, bool priority, int renewalTime, Callback callback)
	{
		base.SendOperationRightNow(new Class49<string, string, bool, int>("RagFairRenewOffer", offerId, priority, renewalTime), callback);
	}

	// Token: 0x060094C8 RID: 38088 RVA: 0x001DB6C5 File Offset: 0x001D98C5
	public void RagfairPurchaseOffers(CustomizationClass commodities, Callback callback)
	{
		base.SendOperationRightNow(new Class50<string, IEnumerable<Class51<string, int, IEnumerable<Class9<string, int>>>>>("RagFairBuyOffer", commodities.Select(new Func<GClass2362, Class51<string, int, IEnumerable<Class9<string, int>>>>(Class308.Class1577.class1577_0.method_3))), callback);
	}

	// Token: 0x060094C9 RID: 38089 RVA: 0x004BC290 File Offset: 0x004BA490
	public void RagfairGetPrices(Callback<Dictionary<string, float>> callback)
	{
		base.method_5<Dictionary<string, float>>(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Main + "/client/items/prices",
			ParseInBackground = true,
			Retries = new byte?(LegacyParamsStruct.DefaultRetries)
		}, callback);
	}

	// Token: 0x060094CA RID: 38090 RVA: 0x004BC2E4 File Offset: 0x004BA4E4
	public Task<Result<CaptchaData>> GetCaptcha()
	{
		Class308.Class1591 @class = new Class308.Class1591();
		@class.taskSource = new TaskCompletionSource<Result<CaptchaData>>();
		base.method_5<CaptchaData>(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Main + "/client/captcha/get",
			ParseInBackground = true,
			Retries = new byte?(LegacyParamsStruct.DefaultRetries),
			Params = new Class52<string>(LocaleManagerClass.LocaleManagerClass.String_0)
		}, new Callback<CaptchaData>(@class.method_0));
		return @class.taskSource.Task;
	}

	// Token: 0x060094CB RID: 38091 RVA: 0x004BC374 File Offset: 0x004BA574
	public Task<Result<GClass2336>> ValidateCaptcha(IEnumerable<string> items, string captchaType)
	{
		Class308.Class1592 @class = new Class308.Class1592();
		@class.taskSource = new TaskCompletionSource<Result<GClass2336>>();
		base.method_5<GClass2336>(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Main + "/client/captcha/validate",
			ParseInBackground = true,
			Retries = LegacyParamsStruct.NoRetries,
			Params = new Class53<IEnumerable<string>, string, string>(items, captchaType, LocaleManagerClass.LocaleManagerClass.String_0)
		}, new Callback<GClass2336>(@class.method_0));
		return @class.taskSource.Task;
	}

	// Token: 0x060094CC RID: 38092 RVA: 0x004BC404 File Offset: 0x004BA604
	public void RagfairReportOffer(long offerId, Callback callback)
	{
		Class308.Class1593 @class = new Class308.Class1593();
		@class.class308_0 = this;
		@class.offerId = offerId;
		@class.callback = callback;
		this.HashSet_1.Add(@class.offerId);
		base.SendReport(EReportType.RagfairOffer, @class.offerId.ToString(), new Callback(@class.method_0));
	}

	// Token: 0x060094CD RID: 38093 RVA: 0x004BC460 File Offset: 0x004BA660
	public Task<Result<OffersList>> GetOffers(int page, int limit, int sortType, bool direction, int currency, int priceFrom, int priceTo, int quantityFrom, int quantityTo, int conditionFrom, int conditionTo, bool oneHourExpiration, bool removeBartering, int offerOwnerType, bool onlyFunctional, string handbookId, string linkedSearchId, string neededSearchId, Dictionary<string, int> buildItems, int buildCount, bool updateOfferCount)
	{
		Class308.Class1594 @class = new Class308.Class1594();
		@class.completionSource = new TaskCompletionSource<Result<OffersList>>();
		base.method_5<OffersList>(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.RagFair + "/client/ragfair/find",
			ParseInBackground = true,
			Params = new Class54<int, int, int, int, int, int, int, int, int, int, int, bool, bool, int, bool, bool, string, string, string, Dictionary<string, int>, int, int, int>(page, limit, sortType, direction ? 1 : 0, currency, priceFrom, priceTo, quantityFrom, quantityTo, conditionFrom, conditionTo, oneHourExpiration, removeBartering, offerOwnerType, onlyFunctional, updateOfferCount, handbookId, linkedSearchId, neededSearchId, buildItems, buildCount, 18, 11),
			Retries = new byte?(1)
		}, new Callback<OffersList>(@class.method_0));
		return @class.completionSource.Task;
	}

	// Token: 0x060094CE RID: 38094 RVA: 0x004BC514 File Offset: 0x004BA714
	public void GetMarketPrices(string templateId, Callback<ItemMarketPrices> callback)
	{
		base.method_5<ItemMarketPrices>(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.RagFair + "/client/ragfair/itemMarketPrice",
			ParseInBackground = true,
			Params = new Class55<string>(templateId),
			Retries = new byte?(LegacyParamsStruct.DefaultRetries)
		}, callback);
	}

	// Token: 0x060094CF RID: 38095 RVA: 0x004BC574 File Offset: 0x004BA774
	public void FindById(long id, Callback<Offer> callback)
	{
		base.method_5<Offer>(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.RagFair + "/client/ragfair/offer/findbyid",
			ParseInBackground = true,
			Params = new Class56<long>(id),
			Retries = new byte?(LegacyParamsStruct.DefaultRetries)
		}, callback);
	}

	// Token: 0x060094D0 RID: 38096 RVA: 0x001DB6FD File Offset: 0x001D98FD
	public new void ReadEncyclopedia(string[] ids, Callback callback)
	{
		base.method_13(new Class45<string, string[]>("ReadEncyclopedia", ids), callback);
	}

	// Token: 0x060094D1 RID: 38097 RVA: 0x004BC5D4 File Offset: 0x004BA7D4
	public Task<IResult> RepairItemsByRepairKit(RepairItem[] repairKitsInfo, string targetItemId)
	{
		TaskCompletionSource<IResult> taskCompletionSource = new TaskCompletionSource<IResult>();
		base.SendOperationRightNow(new Class57<string, RepairItem[], string>("Repair", repairKitsInfo, targetItemId), new Callback(taskCompletionSource.SetResult));
		return taskCompletionSource.Task;
	}

	// Token: 0x060094D2 RID: 38098 RVA: 0x004BC60C File Offset: 0x004BA80C
	public override Task<bool> RedeemProfileRewards(GStruct87[] rewards)
	{
		Class308.Class1595 @class = new Class308.Class1595();
		@class.source = new TaskCompletionSource<bool>();
		base.SendOperationRightNow(new Class58<string, GStruct87[]>("RedeemProfileReward", rewards), new Callback(@class.method_0));
		return @class.source.Task;
	}

	// Token: 0x060094D3 RID: 38099 RVA: 0x004BC654 File Offset: 0x004BA854
	public Task<GClass1435> SetMainProfile(Profile profile)
	{
		Class308.Class1596 @class = new Class308.Class1596();
		@class.class308_0 = this;
		@class.profile = profile;
		@class.completionSource = new TaskCompletionSource<GClass1435>();
		base.method_5<GClass1435>(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Main + "/client/game/profile/select",
			ParseInBackground = true,
			Params = new Class36<string>(@class.profile.Id),
			Retries = new byte?(LegacyParamsStruct.DefaultRetries),
			HandlingMode = ERequestHandlingMode.AbortOnFail
		}, new Callback<GClass1435>(@class.method_0));
		return @class.completionSource.Task;
	}

	// Token: 0x060094D4 RID: 38100 RVA: 0x004BC6FC File Offset: 0x004BA8FC
	public override Task<T> GetGlobalConfig<T>()
	{
		Class308.Struct499<T> @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<T>.Create();
		@struct.class308_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<Class308.Struct499<T>>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060094D5 RID: 38101 RVA: 0x004BC740 File Offset: 0x004BA940
	public void method_38(GClass1791 prestigeSettings)
	{
		foreach (GClass2661 gclass in prestigeSettings.Templates)
		{
			gclass.GetAndAssignIcon(this, null, false, default(CancellationToken)).HandleExceptions();
			gclass.GetAndAssignImage(this, null, false, default(CancellationToken)).HandleExceptions();
			foreach (GClass4050 gclass2 in gclass.Rewards)
			{
				gclass2.GetAndAssignIcon(this, null, false, default(CancellationToken));
				gclass2.GetAndAssignImage(this, null, false, default(CancellationToken));
			}
		}
	}

	// Token: 0x060094D6 RID: 38102 RVA: 0x004BC810 File Offset: 0x004BAA10
	public Task method_39()
	{
		Class308.Struct495 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.class308_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<Class308.Struct495>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060094D7 RID: 38103 RVA: 0x004BC854 File Offset: 0x004BAA54
	public Task<LocationSettingsClass> GetLevelSettings()
	{
		Class308.Struct502 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<LocationSettingsClass>.Create();
		@struct.class308_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<Class308.Struct502>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060094D8 RID: 38104 RVA: 0x004BC898 File Offset: 0x004BAA98
	public Task<WeatherRequestClass> WeatherRequest()
	{
		Class308.Struct519 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<WeatherRequestClass>.Create();
		@struct.class308_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<Class308.Struct519>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060094D9 RID: 38105 RVA: 0x004BC8DC File Offset: 0x004BAADC
	public Task<LocationWeatherTime> GetWeatherAndTime()
	{
		Class308.Class1597 @class = new Class308.Class1597();
		@class.class308_0 = this;
		@class.completionSource = new TaskCompletionSource<LocationWeatherTime>();
		base.method_5<LocationWeatherTime>(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Main + "/client/weather",
			ParseInBackground = true,
			Retries = new byte?(LegacyParamsStruct.DefaultRetries),
			HandlingMode = ERequestHandlingMode.AbortOnFail
		}, new Callback<LocationWeatherTime>(@class.method_0));
		return @class.completionSource.Task;
	}

	// Token: 0x060094DA RID: 38106 RVA: 0x004BC968 File Offset: 0x004BAB68
	public new Task<IResult> Logout()
	{
		Class308.Class1598 @class = new Class308.Class1598();
		@class.taskSource = new TaskCompletionSource<IResult>();
		base.method_6(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Main + "/client/game/logout",
			Retries = new byte?(LegacyParamsStruct.DefaultRetries),
			HandlingMode = ERequestHandlingMode.AbortOnFail
		}, new Callback(@class.method_0)).HandleExceptions();
		return @class.taskSource.Task;
	}

	// Token: 0x060094DB RID: 38107 RVA: 0x004BC9E8 File Offset: 0x004BABE8
	public Task<List<RawQuestClass>> RequestQuestsTemplates(bool withCompleted)
	{
		return base.method_3<List<RawQuestClass>>(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Main + "/client/quest/list",
			ParseInBackground = true,
			Params = new Class59<bool>(withCompleted),
			Retries = new byte?(LegacyParamsStruct.DefaultRetries)
		});
	}

	// Token: 0x060094DC RID: 38108 RVA: 0x004BCA48 File Offset: 0x004BAC48
	public Task<DailyQuestClass[]> GetDailyQuests()
	{
		return base.method_3<DailyQuestClass[]>(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Main + "/client/repeatalbeQuests/activityPeriods",
			ParseInBackground = true,
			Retries = new byte?(LegacyParamsStruct.DefaultRetries),
			HandlingMode = ERequestHandlingMode.AbortOnFail
		});
	}

	// Token: 0x060094DD RID: 38109 RVA: 0x004BCAA4 File Offset: 0x004BACA4
	public Task<IResult> QuestChange(string qid)
	{
		TaskCompletionSource<IResult> taskCompletionSource = new TaskCompletionSource<IResult>();
		Class60<string, string> operation = new Class60<string, string>("RepeatableQuestChange", qid);
		base.SendOperationRightNow(operation, new Callback(taskCompletionSource.SetResult));
		return taskCompletionSource.Task;
	}

	// Token: 0x060094DE RID: 38110 RVA: 0x004BCADC File Offset: 0x004BACDC
	public Task<IResult> QuestAccept(string qid, bool isRepeatable)
	{
		object operation = isRepeatable ? new Class61<string, string, string>("QuestAccept", qid, "repeatable") : new Class60<string, string>("QuestAccept", qid);
		TaskCompletionSource<IResult> taskCompletionSource = new TaskCompletionSource<IResult>();
		base.SendOperationRightNow(operation, new Callback(taskCompletionSource.SetResult));
		return taskCompletionSource.Task;
	}

	// Token: 0x060094DF RID: 38111 RVA: 0x004BCB2C File Offset: 0x004BAD2C
	public Task<IResult> QuestComplete(string qid, bool removeExcessItems, bool isRepeatable)
	{
		TaskCompletionSource<IResult> taskCompletionSource = new TaskCompletionSource<IResult>();
		object operation = isRepeatable ? new Class62<string, string, bool, string>("QuestComplete", qid, removeExcessItems, "repeatable") : new Class63<string, string, bool>("QuestComplete", qid, removeExcessItems);
		base.SendOperationRightNow(operation, new Callback(taskCompletionSource.SetResult));
		return taskCompletionSource.Task;
	}

	// Token: 0x060094E0 RID: 38112 RVA: 0x004BCB7C File Offset: 0x004BAD7C
	public Task<IResult> AchievementComplete(string qid, bool removeExcessItems)
	{
		TaskCompletionSource<IResult> taskCompletionSource = new TaskCompletionSource<IResult>();
		Class63<string, string, bool> operation = new Class63<string, string, bool>("AchievementComplete", qid, removeExcessItems);
		base.SendOperationRightNow(operation, new Callback(taskCompletionSource.SetResult));
		return taskCompletionSource.Task;
	}

	// Token: 0x060094E1 RID: 38113 RVA: 0x001DB711 File Offset: 0x001D9911
	public override void QuestFail(string qid, Callback callback)
	{
		base.SendOperationRightNow(new Class60<string, string>("QuestFail", qid), callback);
	}

	// Token: 0x060094E2 RID: 38114 RVA: 0x001DB725 File Offset: 0x001D9925
	public override string GetSessionId(bool isPet)
	{
		if (isPet && base.ActivePetStatus != null)
		{
			return base.ActivePetStatus.shortId;
		}
		if (base.ActiveProfileStatus != null)
		{
			return base.ActiveProfileStatus.shortId;
		}
		return string.Empty;
	}

	// Token: 0x060094E3 RID: 38115 RVA: 0x001DB757 File Offset: 0x001D9957
	public override Profile GetProfileBySide(ESideType side)
	{
		if (side == ESideType.Pmc)
		{
			return base.Profile;
		}
		if (side != ESideType.Savage)
		{
			throw new Exception("Wrong side type");
		}
		return base.ProfileOfPet;
	}

	// Token: 0x060094E4 RID: 38116 RVA: 0x004BCBB8 File Offset: 0x004BADB8
	public Task<IResult> QuestHandover(string qid, string conditionId, GClass1433[] items)
	{
		TaskCompletionSource<IResult> taskCompletionSource = new TaskCompletionSource<IResult>();
		base.SendOperationRightNow(new Class64<string, string, string, GClass1433[]>("QuestHandover", qid, conditionId, items), new Callback(taskCompletionSource.SetResult));
		return taskCompletionSource.Task;
	}

	// Token: 0x060094E5 RID: 38117 RVA: 0x004BCBF0 File Offset: 0x004BADF0
	public override Task<IResult> RequestBuilds()
	{
		Class308.Struct513 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<IResult>.Create();
		@struct.class308_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<Class308.Struct513>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060094E6 RID: 38118 RVA: 0x004BCC34 File Offset: 0x004BAE34
	public override Task<IResult> SaveMagBuild(MagazineBuildPresetClass preset)
	{
		Class308.Struct517 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<IResult>.Create();
		@struct.class308_0 = this;
		@struct.preset = preset;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<Class308.Struct517>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060094E7 RID: 38119 RVA: 0x004BCC80 File Offset: 0x004BAE80
	public override Task<IResult> SaveWeaponBuild(MongoID id, string name, string root, FlatItemsDataClass[] items)
	{
		Class308.Struct518 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<IResult>.Create();
		@struct.class308_0 = this;
		@struct.id = id;
		@struct.name = name;
		@struct.root = root;
		@struct.items = items;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<Class308.Struct518>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060094E8 RID: 38120 RVA: 0x004BCCE4 File Offset: 0x004BAEE4
	public override Task<IResult> SaveEquipmentBuild(MongoID id, string name, string root, FlatItemsDataClass[] items)
	{
		Class308.Struct516 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<IResult>.Create();
		@struct.class308_0 = this;
		@struct.id = id;
		@struct.name = name;
		@struct.root = root;
		@struct.items = items;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<Class308.Struct516>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060094E9 RID: 38121 RVA: 0x004BCD48 File Offset: 0x004BAF48
	public override Task<IResult> RemoveBuild(MongoID id)
	{
		Class308.Struct510 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<IResult>.Create();
		@struct.class308_0 = this;
		@struct.id = id;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<Class308.Struct510>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060094EA RID: 38122 RVA: 0x004BCD94 File Offset: 0x004BAF94
	public Task<IResult> FinishScavSession()
	{
		Class308.Class1599 @class = new Class308.Class1599();
		@class.taskSource = new TaskCompletionSource<IResult>();
		base.method_6(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Main + "/client/game/profile/savage/regenerate",
			Retries = LegacyParamsStruct.NoRetries
		}, new Callback(@class.method_0)).HandleExceptions();
		return @class.taskSource.Task;
	}

	// Token: 0x060094EB RID: 38123 RVA: 0x004BCE08 File Offset: 0x004BB008
	public Task<IResult> SetVariableValue(List<GClass3649> variableData)
	{
		TaskCompletionSource<IResult> taskCompletionSource = new TaskCompletionSource<IResult>();
		Class66<string, List<GClass3649>> operation = new Class66<string, List<GClass3649>>("SetVariableValue", variableData);
		base.SendOperationRightNow(operation, new Callback(taskCompletionSource.SetResult));
		return taskCompletionSource.Task;
	}

	// Token: 0x060094EC RID: 38124 RVA: 0x001DB778 File Offset: 0x001D9978
	public void CheckLoginQueue(Callback<GClass1395> callback)
	{
		StaticManager.BeginCoroutine(this.method_40(callback));
	}

	// Token: 0x060094ED RID: 38125 RVA: 0x001DB787 File Offset: 0x001D9987
	public IEnumerator method_40(Callback<GClass1395> callback)
	{
		Class308.Class1600 @class = new Class308.Class1600(0);
		@class.class308_0 = this;
		@class.callback = callback;
		return @class;
	}

	// Token: 0x060094EE RID: 38126 RVA: 0x004BCE40 File Offset: 0x004BB040
	public void RefreshPings(int sendPingResultInterval, int pingServersInterval, Callback<GameServerClass[]> callback = null)
	{
		Class308.Class1579 @class = new Class308.Class1579();
		@class.class308_0 = this;
		@class.sendPingResultInterval = sendPingResultInterval;
		@class.pingServersInterval = pingServersInterval;
		@class.callback = callback;
		if (@class.callback == null)
		{
			@class.callback = new Callback<GameServerClass[]>(Class308.Class1577.class1577_0.method_9);
		}
		base.method_5<GClass1379[]>(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Main + "/client/server/list",
			ParseInBackground = true,
			Retries = new byte?(LegacyParamsStruct.DefaultRetries)
		}, new Callback<GClass1379[]>(@class.method_0));
	}

	// Token: 0x060094EF RID: 38127 RVA: 0x001DB79D File Offset: 0x001D999D
	public IEnumerator method_41(int sendPingResultInterval, int pingServersInterval, Callback<GameServerClass[]> callback)
	{
		Class308.Class1601 @class = new Class308.Class1601(0);
		@class.class308_0 = this;
		@class.sendPingResultInterval = sendPingResultInterval;
		@class.pingServersInterval = pingServersInterval;
		@class.callback = callback;
		return @class;
	}

	// Token: 0x060094F0 RID: 38128 RVA: 0x001DB7C1 File Offset: 0x001D99C1
	public IEnumerator method_42(int sendPingResultInterval, int pingServersInterval)
	{
		int num = Interlocked.Increment(ref Class308.Int_2);
		while (num < base.GameServers.Length && !base.Destroyed)
		{
			GameServerClass server = base.GameServers[num];
			yield return StaticManager.Instance.StartCoroutine(this.method_43(server, pingServersInterval, sendPingResultInterval));
			num = Interlocked.Increment(ref Class308.Int_2);
		}
		yield break;
	}

	// Token: 0x060094F1 RID: 38129 RVA: 0x001DB7DE File Offset: 0x001D99DE
	public IEnumerator method_43(GameServerClass server, int timeout, int sendPingResultInterval)
	{
		Ping ping = new Ping(server.Address);
		DateTime utcNow = EFTDateTimeClass.UtcNow;
		TimeSpan t = TimeSpan.FromSeconds((double)timeout);
		while (!base.Destroyed && !ping.isDone && EFTDateTimeClass.UtcNow - utcNow < t)
		{
			yield return null;
		}
		if (base.Destroyed)
		{
			yield break;
		}
		if (ping.time >= 0)
		{
			server.Ping = ping.time;
			this.Class398_0.LogInfo("Ping Address: {0}, time: {1}", new object[]
			{
				server.Address,
				ping.time
			});
			if (sendPingResultInterval > 0)
			{
				this.method_44(sendPingResultInterval).HandleExceptions();
			}
		}
		else
		{
			this.Class398_0.LogWarn("Can't ping address: {0}", new object[]
			{
				server.Address
			});
		}
		ping.DestroyPing();
		yield break;
	}

	// Token: 0x060094F2 RID: 38130 RVA: 0x004BCEF0 File Offset: 0x004BB0F0
	public Task method_44(int sendPingResultInterval)
	{
		Class308.Struct515 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.class308_0 = this;
		@struct.sendPingResultInterval = sendPingResultInterval;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<Class308.Struct515>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060094F3 RID: 38131 RVA: 0x001DB802 File Offset: 0x001D9A02
	public GClass2204[] GetHideoutAreasInfo()
	{
		return base.Profile.Hideout.Areas;
	}

	// Token: 0x060094F4 RID: 38132 RVA: 0x004BCF3C File Offset: 0x004BB13C
	public Task<GClass846> GetAreaTemplatesUnparsed()
	{
		Class308.Struct497 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<GClass846>.Create();
		@struct.class308_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<Class308.Struct497>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060094F5 RID: 38133 RVA: 0x004BCF80 File Offset: 0x004BB180
	public Task<HideoutSettingsClass> GetHideoutSettings()
	{
		Class308.Struct501 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<HideoutSettingsClass>.Create();
		@struct.class308_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<Class308.Struct501>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060094F6 RID: 38134 RVA: 0x004BCFC4 File Offset: 0x004BB1C4
	public Task<GClass2443> GetProductionRecipes()
	{
		Class308.Struct503 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<GClass2443>.Create();
		@struct.class308_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<Class308.Struct503>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060094F7 RID: 38135 RVA: 0x004BD008 File Offset: 0x004BB208
	public Task<HideoutCustomizationOffersCollection> GetHideoutCustomizationOffers()
	{
		Class308.Struct500 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<HideoutCustomizationOffersCollection>.Create();
		@struct.class308_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<Class308.Struct500>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060094F8 RID: 38136 RVA: 0x004BD04C File Offset: 0x004BB24C
	public Task<QteData[]> GetAreasQte()
	{
		Class308.Struct498 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<QteData[]>.Create();
		@struct.class308_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<Class308.Struct498>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060094F9 RID: 38137 RVA: 0x001DB814 File Offset: 0x001D9A14
	public int GetHideoutShootingRangeScore()
	{
		return base.Profile.EftStats.OverallCounters.GetInt(new object[]
		{
			CounterTag.ShootingRangePoints
		});
	}

	// Token: 0x060094FA RID: 38138 RVA: 0x004BD090 File Offset: 0x004BB290
	public void SetHideoutShootingRangeScore(int value)
	{
		Class308.Class1580 @class = new Class308.Class1580();
		@class.value = value;
		base.SendOperationRightNow(new Class68<string, int>("RecordShootingRangePoints", @class.value), new Callback(@class.method_0));
	}

	// Token: 0x060094FB RID: 38139 RVA: 0x004BD0CC File Offset: 0x004BB2CC
	public void StartSingleProduction(string schemeId, IEnumerable<GClass1433> items, IEnumerable<GClass1433> tools)
	{
		Class308.Class1581 @class = new Class308.Class1581();
		@class.schemeId = schemeId;
		HideoutClass.Class404.Instance.LogInfo("Ready to send StartProduction | scheme {0}", new object[]
		{
			@class.schemeId
		});
		base.SendOperationRightNow(new Class69<string, string, IEnumerable<GClass1433>, IEnumerable<GClass1433>, int>("HideoutSingleProductionStart", @class.schemeId, items, tools, EFTDateTimeClass.UtcNowUnixInt), new Callback(@class.method_0));
	}

	// Token: 0x060094FC RID: 38140 RVA: 0x004BD130 File Offset: 0x004BB330
	public Task<IResult> HideoutProductionCancel(string recipeId)
	{
		Class308.Class1582 @class = new Class308.Class1582();
		@class.source = new TaskCompletionSource<IResult>();
		base.SendOperationRightNow(new Class70<string, string, int>("HideoutCancelProductionCommand", recipeId, EFTDateTimeClass.UtcNowUnixInt), new Callback(@class.method_0));
		return @class.source.Task;
	}

	// Token: 0x060094FD RID: 38141 RVA: 0x004BD17C File Offset: 0x004BB37C
	public Task<IResult> HideoutProductionReset(string recipeId)
	{
		TaskCompletionSource<IResult> taskCompletionSource = new TaskCompletionSource<IResult>();
		base.SendOperationRightNow(new Class70<string, string, int>("HideoutResetProductionsCommand", recipeId, EFTDateTimeClass.UtcNowUnixInt), new Callback(taskCompletionSource.SetResult));
		return taskCompletionSource.Task;
	}

	// Token: 0x060094FE RID: 38142 RVA: 0x004BD1B8 File Offset: 0x004BB3B8
	public Task<IResult> StartScavCaseProduction(string schemeId, IEnumerable<GClass1433> items, IEnumerable<GClass1433> tools)
	{
		TaskCompletionSource<IResult> taskCompletionSource = new TaskCompletionSource<IResult>();
		base.SendOperationRightNow(new Class69<string, string, IEnumerable<GClass1433>, IEnumerable<GClass1433>, int>("HideoutScavCaseProductionStart", schemeId, items, tools, EFTDateTimeClass.UtcNowUnixInt), new Callback(taskCompletionSource.SetResult));
		return taskCompletionSource.Task;
	}

	// Token: 0x060094FF RID: 38143 RVA: 0x001DB83B File Offset: 0x001D9A3B
	public void StartContinuousProduction(string schemeId)
	{
		base.SendOperationRightNow(new Class70<string, string, int>("HideoutContinuousProductionStart", schemeId, EFTDateTimeClass.UtcNowUnixInt), new Callback(Class308.Class1577.class1577_0.method_11));
	}

	// Token: 0x06009500 RID: 38144 RVA: 0x004BD1F8 File Offset: 0x004BB3F8
	public Task<IResult> StartCultistsProduction()
	{
		TaskCompletionSource<IResult> taskCompletionSource = new TaskCompletionSource<IResult>();
		base.SendOperationRightNow(new Class71<string, int>("HideoutCircleOfCultistProductionStart", EFTDateTimeClass.UtcNowUnixInt), new Callback(taskCompletionSource.SetResult));
		return taskCompletionSource.Task;
	}

	// Token: 0x06009501 RID: 38145 RVA: 0x001DB872 File Offset: 0x001D9A72
	public void FinishCultistsProduction(string schemeId)
	{
		base.SendOperationRightNow(new Class70<string, string, int>("HideoutDeleteProductionCommand", schemeId, EFTDateTimeClass.UtcNowUnixInt), new Callback(Class308.Class1577.class1577_0.method_12));
	}

	// Token: 0x06009502 RID: 38146 RVA: 0x004BD234 File Offset: 0x004BB434
	public Task<IResult> UpgradeZone(int areaType, IEnumerable<GStruct299> items)
	{
		TaskCompletionSource<IResult> taskCompletionSource = new TaskCompletionSource<IResult>();
		base.SendOperationRightNow(new Class72<string, int, IEnumerable<GStruct299>, int>("HideoutUpgrade", areaType, items, EFTDateTimeClass.UtcNowUnixInt), new Callback(taskCompletionSource.SetResult));
		return taskCompletionSource.Task;
	}

	// Token: 0x06009503 RID: 38147 RVA: 0x004BD270 File Offset: 0x004BB470
	public Task<IResult> CompleteUpgradeZone(int areaType)
	{
		TaskCompletionSource<IResult> taskCompletionSource = new TaskCompletionSource<IResult>();
		base.SendOperationRightNow(new Class73<string, int, int>("HideoutUpgradeComplete", areaType, EFTDateTimeClass.UtcNowUnixInt), new Callback(taskCompletionSource.SetResult));
		return taskCompletionSource.Task;
	}

	// Token: 0x06009504 RID: 38148 RVA: 0x001DB8A9 File Offset: 0x001D9AA9
	public Dictionary<string, HideoutImprovementsDataClass> GetHideoutImprovements()
	{
		return base.Profile.Hideout.Improvements;
	}

	// Token: 0x06009505 RID: 38149 RVA: 0x004BD2AC File Offset: 0x004BB4AC
	public void StartImprovement(string id, EAreaType areaType, IEnumerable<GClass1433> items)
	{
		Class308.Class1583 @class = new Class308.Class1583();
		@class.id = id;
		HideoutClass.Class404.Instance.LogInfo("Ready to send StartImprovement | improvement {0}", new object[]
		{
			@class.id
		});
		base.SendOperationRightNow(new Class74<string, string, int, IEnumerable<GClass1433>, int>("HideoutImproveArea", @class.id, (int)areaType, items, EFTDateTimeClass.UtcNowUnixInt), new Callback(@class.method_0));
	}

	// Token: 0x06009506 RID: 38150 RVA: 0x004BD310 File Offset: 0x004BB510
	public void PutItemsInAreaSlots(EAreaType areaType, Dictionary<int, GStruct299> items, Action onComplete)
	{
		Class308.Class1584 @class = new Class308.Class1584();
		@class.onComplete = onComplete;
		base.SendOperationRightNow(new Class72<string, int, Dictionary<int, GStruct299>, int>("HideoutPutItemsInAreaSlots", (int)areaType, items, EFTDateTimeClass.UtcNowUnixInt), new Callback(@class.method_0));
	}

	// Token: 0x06009507 RID: 38151 RVA: 0x001DB8BB File Offset: 0x001D9ABB
	public void ToggleArea(EAreaType areaType, bool enabled)
	{
		base.SendOperationRightNow(new Class75<string, int, bool, int>("HideoutToggleArea", (int)areaType, enabled, EFTDateTimeClass.UtcNowUnixInt), new Callback(Class308.Class1577.class1577_0.method_13));
	}

	// Token: 0x06009508 RID: 38152 RVA: 0x004BD350 File Offset: 0x004BB550
	public Task<IResult> TakeHideoutProduction(string recipeId)
	{
		Class308.Class1585 @class = new Class308.Class1585();
		@class.source = new TaskCompletionSource<IResult>();
		base.SendOperationRightNow(new Class70<string, string, int>("HideoutTakeProduction", recipeId, EFTDateTimeClass.UtcNowUnixInt), new Callback(@class.method_0));
		return @class.source.Task;
	}

	// Token: 0x06009509 RID: 38153 RVA: 0x001DB8F3 File Offset: 0x001D9AF3
	public void TakeItemsFromAreaSlots(EAreaType areaType, int[] slots, Callback callback)
	{
		base.SendOperationRightNow(new Class76<string, int, int[], int>("HideoutTakeItemsFromAreaSlots", (int)areaType, slots, EFTDateTimeClass.UtcNowUnixInt), callback);
	}

	// Token: 0x0600950A RID: 38154 RVA: 0x004BD39C File Offset: 0x004BB59C
	public Task<IResult> TakeItemsFromAreaSlotsAsync(EAreaType areaType, int[] slots)
	{
		Class308.Class1586 @class = new Class308.Class1586();
		@class.source = new TaskCompletionSource<IResult>();
		base.SendOperationRightNow(new Class76<string, int, int[], int>("HideoutTakeItemsFromAreaSlots", (int)areaType, slots, EFTDateTimeClass.UtcNowUnixInt), new Callback(@class.method_0));
		return @class.source.Task;
	}

	// Token: 0x0600950B RID: 38155 RVA: 0x001DB90D File Offset: 0x001D9B0D
	public void RestoreHealth(TreatmentDataClass treatmentData, List<GClass1433> cost, string traderId)
	{
		base.method_13(new Class77<string, string, List<GClass1433>, TreatmentDataClass, int>("RestoreHealth", traderId, cost, treatmentData, EFTDateTimeClass.UtcNowUnixInt), new Callback(Class308.Class1577.class1577_0.method_14));
	}

	// Token: 0x0600950C RID: 38156 RVA: 0x004BD3E8 File Offset: 0x004BB5E8
	public Task<GClass2319> CheckVersion()
	{
		Class308.Struct493 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<GClass2319>.Create();
		@struct.class308_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<Class308.Struct493>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600950D RID: 38157 RVA: 0x004BD42C File Offset: 0x004BB62C
	public Task<IResult> SendRaidSettings(RaidSettings settings)
	{
		TaskCompletionSource<IResult> taskCompletionSource = new TaskCompletionSource<IResult>();
		settings.UpdateOnlinePveRaidStates();
		base.method_6(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Main + "/client/raid/configuration",
			ParseInBackground = true,
			Retries = new byte?(LegacyParamsStruct.DefaultRetries),
			HandlingMode = ERequestHandlingMode.Ignore,
			Params = settings
		}, new Callback(taskCompletionSource.SetResult)).HandleExceptions();
		return taskCompletionSource.Task;
	}

	// Token: 0x0600950E RID: 38158 RVA: 0x004BD4B0 File Offset: 0x004BB6B0
	public void GetGroupStatus(Callback<GClass1415<RaidSettings>> callback)
	{
		Class308.Class1587 @class = new Class308.Class1587();
		@class.callback = callback;
		base.method_5<GClass1415<RaidSettings>>(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Main + "/client/match/group/current",
			Retries = LegacyParamsStruct.NoRetries
		}, new Callback<GClass1415<RaidSettings>>(@class.method_0));
	}

	// Token: 0x0600950F RID: 38159 RVA: 0x004BD510 File Offset: 0x004BB710
	public Task<RaidSettings> ReceiveCoopRaidSettings()
	{
		return base.method_3<RaidSettings>(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Main + "/client/raid/configuration-by-profile",
			Retries = new byte?(LegacyParamsStruct.DefaultRetries),
			HandlingMode = ERequestHandlingMode.AbortOnFail,
			ParseInBackground = false
		});
	}

	// Token: 0x06009510 RID: 38160 RVA: 0x004BD56C File Offset: 0x004BB76C
	public Task<LocalSettings> LocalRaidStarted(LocalRaidSettings settings)
	{
		Class308.Struct508 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<LocalSettings>.Create();
		@struct.class308_0 = this;
		@struct.settings = settings;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<Class308.Struct508>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009511 RID: 38161 RVA: 0x004BD5B8 File Offset: 0x004BB7B8
	public Task LocalRaidEnded(LocalRaidSettings settings, RaidEndDescriptorClass results, FlatItemsDataClass[] lostInsuredItems, Dictionary<string, FlatItemsDataClass[]> transferItems)
	{
		Class308.Struct507 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.class308_0 = this;
		@struct.settings = settings;
		@struct.results = results;
		@struct.lostInsuredItems = lostInsuredItems;
		@struct.transferItems = transferItems;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<Class308.Struct507>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009512 RID: 38162 RVA: 0x001DB946 File Offset: 0x001D9B46
	public void ConfigureLobbyRelatedParameters(GClass1706 config)
	{
		if (config.ShouldEstablishLobbyConnection)
		{
			base.method_8(config.RequestsMadeThroughLobby);
			this.Bool_0 = true;
			return;
		}
		this.Bool_0 = false;
	}

	// Token: 0x06009513 RID: 38163 RVA: 0x004BD61C File Offset: 0x004BB81C
	public Task<GClass1436> IssueWSToken()
	{
		Class308.Struct506 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<GClass1436>.Create();
		@struct.class308_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<Class308.Struct506>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009514 RID: 38164 RVA: 0x004BD660 File Offset: 0x004BB860
	public Task EstablishWSConnection()
	{
		Class308.Struct496 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.class308_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<Class308.Struct496>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009515 RID: 38165 RVA: 0x001DB96B File Offset: 0x001D9B6B
	public void WorkoutEnded(IEnumerable<bool> results, string id, string aid, Callback callback)
	{
		base.method_13(new Class80<string, IEnumerable<bool>, string, string, int>("HideoutQuickTimeEvent", results, id, aid, EFTDateTimeClass.UtcNowUnixInt), callback);
	}

	// Token: 0x06009516 RID: 38166 RVA: 0x004BD6A4 File Offset: 0x004BB8A4
	public Task<IEnumerable<GClass4061>> RequestAchievementsTemplates(bool withCompleted)
	{
		Class308.Struct512 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<IEnumerable<GClass4061>>.Create();
		@struct.class308_0 = this;
		@struct.withCompleted = withCompleted;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<Class308.Struct512>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009517 RID: 38167 RVA: 0x004BD6F0 File Offset: 0x004BB8F0
	public Task<Dictionary<MongoID, float>> RequestAchievementsGlobalProgress()
	{
		Class308.Struct511 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<Dictionary<MongoID, float>>.Create();
		@struct.class308_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<Class308.Struct511>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009518 RID: 38168 RVA: 0x004BD734 File Offset: 0x004BB934
	public Task<GClass2365> RequestSurvey()
	{
		Class308.Struct514 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<GClass2365>.Create();
		@struct.class308_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<Class308.Struct514>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009519 RID: 38169 RVA: 0x004BD778 File Offset: 0x004BB978
	public Task<IResult> ObtainPrestige(PrestigeObtainData[] prestigeObtainData)
	{
		Class308.Struct509 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<IResult>.Create();
		@struct.class308_0 = this;
		@struct.prestigeObtainData = prestigeObtainData;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<Class308.Struct509>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600951A RID: 38170 RVA: 0x004BD7C4 File Offset: 0x004BB9C4
	public Task<Result<TraderDialogsDTO>> GetTraderDialogs(string traderId = null)
	{
		Class308.Struct505 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<Result<TraderDialogsDTO>>.Create();
		@struct.class308_0 = this;
		@struct.traderId = traderId;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<Class308.Struct505>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600951B RID: 38171 RVA: 0x004BD810 File Offset: 0x004BBA10
	public void MarkSurveyAsViewed(int surveyId)
	{
		Class308.Class1589 @class = new Class308.Class1589();
		@class.completionSource = new TaskCompletionSource<IResult>();
		base.method_6(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Main + "/client/survey/view",
			Retries = LegacyParamsStruct.NoRetries,
			Params = new Class82<int>(surveyId)
		}, new Callback(@class.method_0)).HandleExceptions();
	}

	// Token: 0x0600951C RID: 38172 RVA: 0x004BD884 File Offset: 0x004BBA84
	public void SendSurveyResult(SurveyAnswersData answerData)
	{
		Class308.Class1590 @class = new Class308.Class1590();
		@class.completionSource = new TaskCompletionSource<IResult>();
		base.method_6(new LegacyParamsStruct
		{
			Url = this.Gclass1392_0.Main + "/client/survey/opinion",
			Retries = LegacyParamsStruct.NoRetries,
			Params = answerData
		}, new Callback(@class.method_0)).HandleExceptions();
	}

	// Token: 0x0600951D RID: 38173 RVA: 0x001DB987 File Offset: 0x001D9B87
	public void SetFavoriteItems(IEnumerable<MongoID> items, Callback callback = null)
	{
		base.method_13(new Class83<string, IEnumerable<MongoID>, int>("SetFavoriteItems", items, EFTDateTimeClass.UtcNowUnixInt), callback);
	}

	// Token: 0x0600951E RID: 38174 RVA: 0x001DB9A0 File Offset: 0x001D9BA0
	public void SetHideoutCustomizationItem(MongoID offerId, Callback callback = null)
	{
		base.method_13(new Class84<string, MongoID, int>("HideoutCustomizationApply", offerId, EFTDateTimeClass.UtcNowUnixInt), callback);
	}

	// Token: 0x0600951F RID: 38175 RVA: 0x001DB9B9 File Offset: 0x001D9BB9
	public void SetHideoutMannequinPose(Dictionary<string, MongoID> poses, Callback callback = null)
	{
		base.method_13(new Class85<string, Dictionary<string, MongoID>, int>("HideoutCustomizationSetMannequinPose", poses, EFTDateTimeClass.UtcNowUnixInt), callback);
	}

	// Token: 0x06009520 RID: 38176 RVA: 0x004BD8F8 File Offset: 0x004BBAF8
	public Task<IResult> Unpack(string targetItemId, string profileId)
	{
		TaskCompletionSource<IResult> taskCompletionSource = new TaskCompletionSource<IResult>();
		base.SendOperationRightNow(new Class86<string, string, UnpackInfo[]>("OpenRandomLootContainer", targetItemId, new UnpackInfo[]
		{
			new UnpackInfo(profileId)
		}), new Callback(taskCompletionSource.SetResult));
		return taskCompletionSource.Task;
	}

	// Token: 0x06009521 RID: 38177 RVA: 0x004BD940 File Offset: 0x004BBB40
	public override Task Destroy()
	{
		Class308.Struct494 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.class308_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<Class308.Struct494>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06009522 RID: 38178 RVA: 0x001DB9D2 File Offset: 0x001D9BD2
	[CompilerGenerated]
	[DebuggerHidden]
	public Task method_45()
	{
		return base.Destroy();
	}

	// Token: 0x04007BA6 RID: 31654
	[NonSerialized]
	public Class308.Class398 Class398_0;

	// Token: 0x04007BA7 RID: 31655
	[NonSerialized]
	public HashSet<long> HashSet_1 = new HashSet<long>();

	// Token: 0x04007BA8 RID: 31656
	[NonSerialized]
	public static int Int_2;

	// Token: 0x04007BA9 RID: 31657
	[NonSerialized]
	public string String_9;

	// Token: 0x04007BAA RID: 31658
	[CompilerGenerated]
	[NonSerialized]
	public RepairControllerClass RepairControllerClass;

	// Token: 0x04007BAB RID: 31659
	[CompilerGenerated]
	[NonSerialized]
	public LocationSettingsClass LocationSettingsClass;

	// Token: 0x04007BAC RID: 31660
	[CompilerGenerated]
	[NonSerialized]
	public float Float_1;

	// Token: 0x04007BAD RID: 31661
	[CompilerGenerated]
	[NonSerialized]
	public ESeason Eseason_0;

	// Token: 0x04007BAE RID: 31662
	[CompilerGenerated]
	[NonSerialized]
	public SeasonsSettingsClass SeasonsSettingsClass;

	// Token: 0x04007BAF RID: 31663
	[CompilerGenerated]
	[NonSerialized]
	public WeatherClass WeatherClass;

	// Token: 0x04007BB0 RID: 31664
	[CompilerGenerated]
	[NonSerialized]
	public string String_10;

	// Token: 0x04007BB1 RID: 31665
	[CompilerGenerated]
	[NonSerialized]
	public float Float_2;

	// Token: 0x04007BB2 RID: 31666
	[CompilerGenerated]
	[NonSerialized]
	public RagFairClass RagFairClass;

	// Token: 0x04007BB3 RID: 31667
	[CompilerGenerated]
	[NonSerialized]
	public WeaponBuildsStorageClass WeaponBuildsStorageClass;

	// Token: 0x04007BB4 RID: 31668
	[CompilerGenerated]
	[NonSerialized]
	public EquipmentBuildsStorageClass EquipmentBuildsStorageClass;

	// Token: 0x04007BB5 RID: 31669
	[CompilerGenerated]
	[NonSerialized]
	public MagazineBuildClass MagazineBuildClass;

	// Token: 0x02002B75 RID: 11125
	public class Class398 : LoggerClass
	{
		// Token: 0x06012DAA RID: 77226 RVA: 0x00244F2B File Offset: 0x0024312B
		public Class398() : base("ping", LoggerMode.Add, false)
		{
		}
	}

	// Token: 0x02002B76 RID: 11126
	[CompilerGenerated]
	[Serializable]
	public class Class1577
	{
		// Token: 0x06012DAD RID: 77229 RVA: 0x00244F4E File Offset: 0x0024314E
		public Profile method_0(CompleteProfileDescriptorClass descriptor)
		{
			return new Profile(descriptor);
		}

		// Token: 0x06012DAE RID: 77230 RVA: 0x00244F56 File Offset: 0x00243156
		public bool method_1(Profile value)
		{
			return value.Info.Side.CheckSide(EPlayerSideMask.Pmc);
		}

		// Token: 0x06012DAF RID: 77231 RVA: 0x00244F69 File Offset: 0x00243169
		public bool method_2(Profile value)
		{
			return value.Info.Side.CheckSide(EPlayerSideMask.Savage);
		}

		// Token: 0x06012DB0 RID: 77232 RVA: 0x006A3264 File Offset: 0x006A1464
		public Class51<string, int, IEnumerable<Class9<string, int>>> method_3(GClass2362 x)
		{
			return new Class51<string, int, IEnumerable<Class9<string, int>>>(x.Exchangeable.Id, x.Count, x.Items.Select(new Func<GClass2358, Class9<string, int>>(Class308.Class1577.class1577_0.method_4)));
		}

		// Token: 0x06012DB1 RID: 77233 RVA: 0x00244F7C File Offset: 0x0024317C
		public Class9<string, int> method_4(GClass2358 item)
		{
			return new Class9<string, int>(item.Id, item.ExistingCount);
		}

		// Token: 0x06012DB2 RID: 77234 RVA: 0x00244F8F File Offset: 0x0024318F
		public MongoID method_5(WeaponBuildClass x)
		{
			return x.Id;
		}

		// Token: 0x06012DB3 RID: 77235 RVA: 0x00244F97 File Offset: 0x00243197
		public WeaponBuildClass method_6(WeaponBuildClass x)
		{
			return x;
		}

		// Token: 0x06012DB4 RID: 77236 RVA: 0x00244F9A File Offset: 0x0024319A
		public MongoID method_7(GClass3953 x)
		{
			return x.Id;
		}

		// Token: 0x06012DB5 RID: 77237 RVA: 0x00244FA2 File Offset: 0x002431A2
		public GClass3953 method_8(GClass3953 x)
		{
			return x;
		}

		// Token: 0x06012DB6 RID: 77238 RVA: 0x00244FA5 File Offset: 0x002431A5
		public void method_9(Result<GameServerClass[]> result)
		{
		}

		// Token: 0x06012DB7 RID: 77239 RVA: 0x00244FA7 File Offset: 0x002431A7
		public GameServerClass method_10(GClass1379 server)
		{
			return new GameServerClass
			{
				Address = server.Address,
				Port = server.Port,
				Ping = -1
			};
		}

		// Token: 0x06012DB8 RID: 77240 RVA: 0x00244FCD File Offset: 0x002431CD
		public void method_11(IResult result)
		{
		}

		// Token: 0x06012DB9 RID: 77241 RVA: 0x00244FCF File Offset: 0x002431CF
		public void method_12(IResult result)
		{
		}

		// Token: 0x06012DBA RID: 77242 RVA: 0x00244FD1 File Offset: 0x002431D1
		public void method_13(IResult result)
		{
		}

		// Token: 0x06012DBB RID: 77243 RVA: 0x00244FD3 File Offset: 0x002431D3
		public void method_14(IResult result)
		{
		}

		// Token: 0x06012DBC RID: 77244 RVA: 0x00244FD5 File Offset: 0x002431D5
		public ETraderServiceType method_15(KeyValuePair<ETraderServiceType, BackendConfigSettingsClass.ServiceData> serviceKvp)
		{
			return serviceKvp.Key;
		}

		// Token: 0x06012DBD RID: 77245 RVA: 0x00244FDE File Offset: 0x002431DE
		public BackendConfigSettingsClass.ServiceData method_16(KeyValuePair<ETraderServiceType, BackendConfigSettingsClass.ServiceData> serviceKvp)
		{
			return serviceKvp.Value;
		}

		// Token: 0x0400F62F RID: 63023
		public static readonly Class308.Class1577 class1577_0 = new Class308.Class1577();

		// Token: 0x0400F630 RID: 63024
		public static Func<CompleteProfileDescriptorClass, Profile> func_0;

		// Token: 0x0400F631 RID: 63025
		public static Func<Profile, bool> func_1;

		// Token: 0x0400F632 RID: 63026
		public static Func<Profile, bool> func_2;

		// Token: 0x0400F633 RID: 63027
		public static Func<GClass2358, Class9<string, int>> func_3;

		// Token: 0x0400F634 RID: 63028
		public static Func<GClass2362, Class51<string, int, IEnumerable<Class9<string, int>>>> func_4;

		// Token: 0x0400F635 RID: 63029
		public static Func<WeaponBuildClass, MongoID> func_5;

		// Token: 0x0400F636 RID: 63030
		public static Func<WeaponBuildClass, WeaponBuildClass> func_6;

		// Token: 0x0400F637 RID: 63031
		public static Func<GClass3953, MongoID> func_7;

		// Token: 0x0400F638 RID: 63032
		public static Func<GClass3953, GClass3953> func_8;

		// Token: 0x0400F639 RID: 63033
		public static Callback<GameServerClass[]> callback_0;

		// Token: 0x0400F63A RID: 63034
		public static Func<GClass1379, GameServerClass> func_9;

		// Token: 0x0400F63B RID: 63035
		public static Callback callback_1;

		// Token: 0x0400F63C RID: 63036
		public static Callback callback_2;

		// Token: 0x0400F63D RID: 63037
		public static Callback callback_3;

		// Token: 0x0400F63E RID: 63038
		public static Callback callback_4;

		// Token: 0x0400F63F RID: 63039
		public static Func<KeyValuePair<ETraderServiceType, BackendConfigSettingsClass.ServiceData>, ETraderServiceType> func_10;

		// Token: 0x0400F640 RID: 63040
		public static Func<KeyValuePair<ETraderServiceType, BackendConfigSettingsClass.ServiceData>, BackendConfigSettingsClass.ServiceData> func_11;
	}

	// Token: 0x02002B77 RID: 11127
	[CompilerGenerated]
	public class Class1578
	{
		// Token: 0x06012DBF RID: 77247 RVA: 0x00244FEF File Offset: 0x002431EF
		public void method_0(Result<GClass1395> result)
		{
			if (result.Succeed)
			{
				if (result.Value.status == 2)
				{
					this.skipped = true;
				}
			}
			else
			{
				this.skipped = true;
			}
			this.callback(result);
		}

		// Token: 0x0400F641 RID: 63041
		public bool skipped;

		// Token: 0x0400F642 RID: 63042
		public Callback<GClass1395> callback;
	}

	// Token: 0x02002B78 RID: 11128
	[CompilerGenerated]
	public class Class1579
	{
		// Token: 0x06012DC1 RID: 77249 RVA: 0x006A32B4 File Offset: 0x006A14B4
		public void method_0(Result<GClass1379[]> result)
		{
			if (result.Succeed)
			{
				this.class308_0.GameServers = result.Value.Select(new Func<GClass1379, GameServerClass>(Class308.Class1577.class1577_0.method_10)).ToArray<GameServerClass>();
				this.class308_0.Class398_0.LogInfo("GameServers.Length: {0}", new object[]
				{
					this.class308_0.GameServers.Length
				});
				StaticManager.Instance.StartCoroutine(this.class308_0.method_41(this.sendPingResultInterval, this.pingServersInterval, this.callback));
				return;
			}
			this.callback(new Result<GameServerClass[]>
			{
				Error = result.Error
			});
		}

		// Token: 0x0400F643 RID: 63043
		public Class308 class308_0;

		// Token: 0x0400F644 RID: 63044
		public int sendPingResultInterval;

		// Token: 0x0400F645 RID: 63045
		public int pingServersInterval;

		// Token: 0x0400F646 RID: 63046
		public Callback<GameServerClass[]> callback;
	}

	// Token: 0x02002B79 RID: 11129
	[CompilerGenerated]
	public class Class1580
	{
		// Token: 0x06012DC3 RID: 77251 RVA: 0x00245035 File Offset: 0x00243235
		public void method_0(IResult result)
		{
			HideoutClass.Class404.Instance.LogInfo("Record shooting range points | succeed {0} | value {1}", new object[]
			{
				result.Succeed,
				this.value
			});
		}

		// Token: 0x0400F647 RID: 63047
		public int value;
	}

	// Token: 0x02002B7A RID: 11130
	[CompilerGenerated]
	public class Class1581
	{
		// Token: 0x06012DC5 RID: 77253 RVA: 0x00245070 File Offset: 0x00243270
		public void method_0(IResult result)
		{
			HideoutClass.Class404.Instance.LogInfo("Got result for StartProduction | succeed {0} | scheme {1}", new object[]
			{
				result.Succeed,
				this.schemeId
			});
		}

		// Token: 0x0400F648 RID: 63048
		public string schemeId;
	}

	// Token: 0x02002B7B RID: 11131
	[CompilerGenerated]
	public class Class1582
	{
		// Token: 0x06012DC7 RID: 77255 RVA: 0x002450A6 File Offset: 0x002432A6
		public void method_0(IResult result)
		{
			this.source.SetResult(result);
		}

		// Token: 0x0400F649 RID: 63049
		public TaskCompletionSource<IResult> source;
	}

	// Token: 0x02002B7C RID: 11132
	[CompilerGenerated]
	public class Class1583
	{
		// Token: 0x06012DC9 RID: 77257 RVA: 0x002450BC File Offset: 0x002432BC
		public void method_0(IResult result)
		{
			HideoutClass.Class404.Instance.LogInfo("Got result for StartImprovement | succeed {0} | improvement {1}", new object[]
			{
				result.Succeed,
				this.id
			});
		}

		// Token: 0x0400F64A RID: 63050
		public string id;
	}

	// Token: 0x02002B7D RID: 11133
	[CompilerGenerated]
	public class Class1584
	{
		// Token: 0x06012DCB RID: 77259 RVA: 0x002450F2 File Offset: 0x002432F2
		public void method_0(IResult result)
		{
			Action action = this.onComplete;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x0400F64B RID: 63051
		public Action onComplete;
	}

	// Token: 0x02002B7E RID: 11134
	[CompilerGenerated]
	public class Class1585
	{
		// Token: 0x06012DCD RID: 77261 RVA: 0x0024510C File Offset: 0x0024330C
		public void method_0(IResult result)
		{
			this.source.SetResult(result);
		}

		// Token: 0x0400F64C RID: 63052
		public TaskCompletionSource<IResult> source;
	}

	// Token: 0x02002B7F RID: 11135
	[CompilerGenerated]
	public class Class1586
	{
		// Token: 0x06012DCF RID: 77263 RVA: 0x00245122 File Offset: 0x00243322
		public void method_0(IResult result)
		{
			this.source.SetResult(result);
		}

		// Token: 0x0400F64D RID: 63053
		public TaskCompletionSource<IResult> source;
	}

	// Token: 0x02002B80 RID: 11136
	[CompilerGenerated]
	public class Class1587
	{
		// Token: 0x06012DD1 RID: 77265 RVA: 0x00245138 File Offset: 0x00243338
		public void method_0(Result<GClass1415<RaidSettings>> result)
		{
			if (result.ErrorCode != 0)
			{
				NotificationManagerClass.DisplayWarningNotification(result.Error, ENotificationDurationType.Default);
			}
			this.callback(result);
		}

		// Token: 0x0400F64E RID: 63054
		public Callback<GClass1415<RaidSettings>> callback;
	}

	// Token: 0x02002B81 RID: 11137
	[CompilerGenerated]
	public class Class1588
	{
		// Token: 0x06012DD3 RID: 77267 RVA: 0x00245164 File Offset: 0x00243364
		public void method_0(IResult result)
		{
			this.completionSource.SetResult(result);
		}

		// Token: 0x0400F64F RID: 63055
		public TaskCompletionSource<IResult> completionSource;
	}

	// Token: 0x02002B82 RID: 11138
	[CompilerGenerated]
	public class Class1589
	{
		// Token: 0x06012DD5 RID: 77269 RVA: 0x0024517A File Offset: 0x0024337A
		public void method_0(IResult result)
		{
			this.completionSource.SetResult(result);
		}

		// Token: 0x0400F650 RID: 63056
		public TaskCompletionSource<IResult> completionSource;
	}

	// Token: 0x02002B83 RID: 11139
	[CompilerGenerated]
	public class Class1590
	{
		// Token: 0x06012DD7 RID: 77271 RVA: 0x00245190 File Offset: 0x00243390
		public void method_0(IResult result)
		{
			this.completionSource.SetResult(result);
		}

		// Token: 0x0400F651 RID: 63057
		public TaskCompletionSource<IResult> completionSource;
	}

	// Token: 0x02002B84 RID: 11140
	[CompilerGenerated]
	public class Class1591
	{
		// Token: 0x06012DD9 RID: 77273 RVA: 0x002451A6 File Offset: 0x002433A6
		public void method_0(Result<CaptchaData> result)
		{
			this.taskSource.SetResult(result);
		}

		// Token: 0x0400F652 RID: 63058
		public TaskCompletionSource<Result<CaptchaData>> taskSource;
	}

	// Token: 0x02002B85 RID: 11141
	[CompilerGenerated]
	public class Class1592
	{
		// Token: 0x06012DDB RID: 77275 RVA: 0x002451BC File Offset: 0x002433BC
		public void method_0(Result<GClass2336> result)
		{
			this.taskSource.SetResult(result);
		}

		// Token: 0x0400F653 RID: 63059
		public TaskCompletionSource<Result<GClass2336>> taskSource;
	}

	// Token: 0x02002B86 RID: 11142
	[CompilerGenerated]
	public class Class1593
	{
		// Token: 0x06012DDD RID: 77277 RVA: 0x002451D2 File Offset: 0x002433D2
		public void method_0(IResult result)
		{
			if (result.Failed)
			{
				this.class308_0.HashSet_1.Remove(this.offerId);
			}
			Callback callback = this.callback;
			if (callback == null)
			{
				return;
			}
			callback(result);
		}

		// Token: 0x0400F654 RID: 63060
		public Class308 class308_0;

		// Token: 0x0400F655 RID: 63061
		public long offerId;

		// Token: 0x0400F656 RID: 63062
		public Callback callback;
	}

	// Token: 0x02002B87 RID: 11143
	[CompilerGenerated]
	public class Class1594
	{
		// Token: 0x06012DDF RID: 77279 RVA: 0x0024520C File Offset: 0x0024340C
		public void method_0(Result<OffersList> result)
		{
			this.completionSource.SetFromRequestResult(result);
		}

		// Token: 0x0400F657 RID: 63063
		public TaskCompletionSource<Result<OffersList>> completionSource;
	}

	// Token: 0x02002B88 RID: 11144
	[CompilerGenerated]
	public class Class1595
	{
		// Token: 0x06012DE1 RID: 77281 RVA: 0x00245227 File Offset: 0x00243427
		public void method_0(IResult result)
		{
			this.source.SetResult(result.Succeed);
		}

		// Token: 0x0400F658 RID: 63064
		public TaskCompletionSource<bool> source;
	}

	// Token: 0x02002B89 RID: 11145
	[CompilerGenerated]
	public class Class1596
	{
		// Token: 0x06012DE3 RID: 77283 RVA: 0x00245242 File Offset: 0x00243442
		public void method_0(Result<GClass1435> result)
		{
			if (result.Succeed)
			{
				this.class308_0.Profile = this.profile;
				this.class308_0.method_36();
				this.class308_0.method_37();
			}
			this.completionSource.SetFromRequestResult(result);
		}

		// Token: 0x0400F659 RID: 63065
		public Class308 class308_0;

		// Token: 0x0400F65A RID: 63066
		public Profile profile;

		// Token: 0x0400F65B RID: 63067
		public TaskCompletionSource<GClass1435> completionSource;
	}

	// Token: 0x02002B8A RID: 11146
	[CompilerGenerated]
	public class Class1597
	{
		// Token: 0x06012DE5 RID: 77285 RVA: 0x006A3384 File Offset: 0x006A1584
		public void method_0(Result<LocationWeatherTime> result)
		{
			this.completionSource.SetFromRequestResult(result);
			if (!result.Succeed)
			{
				return;
			}
			LocationWeatherTime value = result.Value;
			this.class308_0.Season = value.Season;
			this.class308_0.SeasonsSettings = value.SeasonsSettings;
			if (this.class308_0.SeasonsSettings == null)
			{
				UnityEngine.Debug.Log("SeasonsSettings request not implemented");
				this.class308_0.SeasonsSettings = SeasonsSettingsClass.Default;
			}
			this.class308_0.Weather = value.Weather;
			this.class308_0.LocationTime = value.Time;
			this.class308_0.Acceleration = value.Acceleration;
			this.class308_0.DateTime_0 = EFTDateTimeClass.Now;
		}

		// Token: 0x0400F65C RID: 63068
		public TaskCompletionSource<LocationWeatherTime> completionSource;

		// Token: 0x0400F65D RID: 63069
		public Class308 class308_0;
	}

	// Token: 0x02002B8B RID: 11147
	[CompilerGenerated]
	public class Class1598
	{
		// Token: 0x06012DE7 RID: 77287 RVA: 0x00245290 File Offset: 0x00243490
		public void method_0(IResult result)
		{
			this.taskSource.SetResult(result);
		}

		// Token: 0x0400F65E RID: 63070
		public TaskCompletionSource<IResult> taskSource;
	}

	// Token: 0x02002B8C RID: 11148
	[CompilerGenerated]
	public class Class1599
	{
		// Token: 0x06012DE9 RID: 77289 RVA: 0x002452A6 File Offset: 0x002434A6
		public void method_0(IResult result)
		{
			this.taskSource.SetResult(result);
		}

		// Token: 0x0400F65F RID: 63071
		public TaskCompletionSource<IResult> taskSource;
	}
}
