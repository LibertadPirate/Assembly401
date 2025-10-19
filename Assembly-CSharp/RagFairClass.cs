using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.HandBook;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.Ragfair;
using JetBrains.Annotations;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x02002078 RID: 8312
public class RagFairClass
{
	// Token: 0x17002AB9 RID: 10937
	// (get) Token: 0x060102BA RID: 66234 RVA: 0x00227DE7 File Offset: 0x00225FE7
	// (set) Token: 0x060102BB RID: 66235 RVA: 0x00227DEE File Offset: 0x00225FEE
	public static RagfairSettingsClass Settings { get; set; } = new RagfairSettingsClass();

	// Token: 0x17002ABA RID: 10938
	// (get) Token: 0x060102BC RID: 66236 RVA: 0x00227DF6 File Offset: 0x00225FF6
	// (set) Token: 0x060102BD RID: 66237 RVA: 0x00227DFD File Offset: 0x00225FFD
	public static IconLoaderClass IconsLoader { get; set; }

	// Token: 0x14000442 RID: 1090
	// (add) Token: 0x060102BE RID: 66238 RVA: 0x00617D60 File Offset: 0x00615F60
	// (remove) Token: 0x060102BF RID: 66239 RVA: 0x00617D98 File Offset: 0x00615F98
	public event Action<Offer, bool> OnOfferSelected
	{
		[CompilerGenerated]
		add
		{
			Action<Offer, bool> action = this.action_0;
			Action<Offer, bool> action2;
			do
			{
				action2 = action;
				Action<Offer, bool> value2 = (Action<Offer, bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<Offer, bool>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Offer, bool> action = this.action_0;
			Action<Offer, bool> action2;
			do
			{
				action2 = action;
				Action<Offer, bool> value2 = (Action<Offer, bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<Offer, bool>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000443 RID: 1091
	// (add) Token: 0x060102C0 RID: 66240 RVA: 0x00617DD0 File Offset: 0x00615FD0
	// (remove) Token: 0x060102C1 RID: 66241 RVA: 0x00617E08 File Offset: 0x00616008
	public event Action OnSelectedOffersCleared
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_1;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_1;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000444 RID: 1092
	// (add) Token: 0x060102C2 RID: 66242 RVA: 0x00617E40 File Offset: 0x00616040
	// (remove) Token: 0x060102C3 RID: 66243 RVA: 0x00617E78 File Offset: 0x00616078
	public event Action OnMoneySpend
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_2;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_2;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000445 RID: 1093
	// (add) Token: 0x060102C4 RID: 66244 RVA: 0x00617EB0 File Offset: 0x006160B0
	// (remove) Token: 0x060102C5 RID: 66245 RVA: 0x00617EE8 File Offset: 0x006160E8
	public event Action<RagFairClass.ESetFilterSource, bool, bool> OnFilterRuleChanged
	{
		[CompilerGenerated]
		add
		{
			Action<RagFairClass.ESetFilterSource, bool, bool> action = this.action_3;
			Action<RagFairClass.ESetFilterSource, bool, bool> action2;
			do
			{
				action2 = action;
				Action<RagFairClass.ESetFilterSource, bool, bool> value2 = (Action<RagFairClass.ESetFilterSource, bool, bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<RagFairClass.ESetFilterSource, bool, bool>>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<RagFairClass.ESetFilterSource, bool, bool> action = this.action_3;
			Action<RagFairClass.ESetFilterSource, bool, bool> action2;
			do
			{
				action2 = action;
				Action<RagFairClass.ESetFilterSource, bool, bool> value2 = (Action<RagFairClass.ESetFilterSource, bool, bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<RagFairClass.ESetFilterSource, bool, bool>>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000446 RID: 1094
	// (add) Token: 0x060102C6 RID: 66246 RVA: 0x00617F20 File Offset: 0x00616120
	// (remove) Token: 0x060102C7 RID: 66247 RVA: 0x00617F58 File Offset: 0x00616158
	public event Action<IEnumerable<string>, bool> OnOfferProcessing
	{
		[CompilerGenerated]
		add
		{
			Action<IEnumerable<string>, bool> action = this.action_4;
			Action<IEnumerable<string>, bool> action2;
			do
			{
				action2 = action;
				Action<IEnumerable<string>, bool> value2 = (Action<IEnumerable<string>, bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<IEnumerable<string>, bool>>(ref this.action_4, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IEnumerable<string>, bool> action = this.action_4;
			Action<IEnumerable<string>, bool> action2;
			do
			{
				action2 = action;
				Action<IEnumerable<string>, bool> value2 = (Action<IEnumerable<string>, bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<IEnumerable<string>, bool>>(ref this.action_4, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000447 RID: 1095
	// (add) Token: 0x060102C8 RID: 66248 RVA: 0x00617F90 File Offset: 0x00616190
	// (remove) Token: 0x060102C9 RID: 66249 RVA: 0x00617FC8 File Offset: 0x006161C8
	public event Action<Offer, int, string> OnYourOfferSold
	{
		[CompilerGenerated]
		add
		{
			Action<Offer, int, string> action = this.action_5;
			Action<Offer, int, string> action2;
			do
			{
				action2 = action;
				Action<Offer, int, string> value2 = (Action<Offer, int, string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<Offer, int, string>>(ref this.action_5, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Offer, int, string> action = this.action_5;
			Action<Offer, int, string> action2;
			do
			{
				action2 = action;
				Action<Offer, int, string> value2 = (Action<Offer, int, string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<Offer, int, string>>(ref this.action_5, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000448 RID: 1096
	// (add) Token: 0x060102CA RID: 66250 RVA: 0x00618000 File Offset: 0x00616200
	// (remove) Token: 0x060102CB RID: 66251 RVA: 0x00618038 File Offset: 0x00616238
	public event Action<bool> OnGettingOffersProcessing
	{
		[CompilerGenerated]
		add
		{
			Action<bool> action = this.action_6;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.action_6, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<bool> action = this.action_6;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.action_6, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000449 RID: 1097
	// (add) Token: 0x060102CC RID: 66252 RVA: 0x00618070 File Offset: 0x00616270
	// (remove) Token: 0x060102CD RID: 66253 RVA: 0x006180A8 File Offset: 0x006162A8
	public event Action<GClass3943> OnRagfairSearch
	{
		[CompilerGenerated]
		add
		{
			Action<GClass3943> action = this.action_7;
			Action<GClass3943> action2;
			do
			{
				action2 = action;
				Action<GClass3943> value2 = (Action<GClass3943>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<GClass3943>>(ref this.action_7, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<GClass3943> action = this.action_7;
			Action<GClass3943> action2;
			do
			{
				action2 = action;
				Action<GClass3943> value2 = (Action<GClass3943>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<GClass3943>>(ref this.action_7, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400044A RID: 1098
	// (add) Token: 0x060102CE RID: 66254 RVA: 0x006180E0 File Offset: 0x006162E0
	// (remove) Token: 0x060102CF RID: 66255 RVA: 0x00618118 File Offset: 0x00616318
	public event Action<Offer, object, bool> OnFindById
	{
		[CompilerGenerated]
		add
		{
			Action<Offer, object, bool> action = this.action_8;
			Action<Offer, object, bool> action2;
			do
			{
				action2 = action;
				Action<Offer, object, bool> value2 = (Action<Offer, object, bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<Offer, object, bool>>(ref this.action_8, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Offer, object, bool> action = this.action_8;
			Action<Offer, object, bool> action2;
			do
			{
				action2 = action;
				Action<Offer, object, bool> value2 = (Action<Offer, object, bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<Offer, object, bool>>(ref this.action_8, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400044B RID: 1099
	// (add) Token: 0x060102D0 RID: 66256 RVA: 0x00618150 File Offset: 0x00616350
	// (remove) Token: 0x060102D1 RID: 66257 RVA: 0x00618188 File Offset: 0x00616388
	public event Action<float, bool> OnRatingUpdated
	{
		[CompilerGenerated]
		add
		{
			Action<float, bool> action = this.action_9;
			Action<float, bool> action2;
			do
			{
				action2 = action;
				Action<float, bool> value2 = (Action<float, bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<float, bool>>(ref this.action_9, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<float, bool> action = this.action_9;
			Action<float, bool> action2;
			do
			{
				action2 = action;
				Action<float, bool> value2 = (Action<float, bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<float, bool>>(ref this.action_9, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400044C RID: 1100
	// (add) Token: 0x060102D2 RID: 66258 RVA: 0x006181C0 File Offset: 0x006163C0
	// (remove) Token: 0x060102D3 RID: 66259 RVA: 0x006181F8 File Offset: 0x006163F8
	public event Action<Dictionary<string, float>> OnNodePriceUpdated
	{
		[CompilerGenerated]
		add
		{
			Action<Dictionary<string, float>> action = this.action_10;
			Action<Dictionary<string, float>> action2;
			do
			{
				action2 = action;
				Action<Dictionary<string, float>> value2 = (Action<Dictionary<string, float>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<Dictionary<string, float>>>(ref this.action_10, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Dictionary<string, float>> action = this.action_10;
			Action<Dictionary<string, float>> action2;
			do
			{
				action2 = action;
				Action<Dictionary<string, float>> value2 = (Action<Dictionary<string, float>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<Dictionary<string, float>>>(ref this.action_10, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400044D RID: 1101
	// (add) Token: 0x060102D4 RID: 66260 RVA: 0x00618230 File Offset: 0x00616430
	// (remove) Token: 0x060102D5 RID: 66261 RVA: 0x00618268 File Offset: 0x00616468
	public event Action<string> OnOfferRemoved
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = this.action_11;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<string>>(ref this.action_11, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = this.action_11;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<string>>(ref this.action_11, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x17002ABB RID: 10939
	// (get) Token: 0x060102D6 RID: 66262 RVA: 0x00227E05 File Offset: 0x00226005
	// (set) Token: 0x060102D7 RID: 66263 RVA: 0x00227E0D File Offset: 0x0022600D
	public RagFairClass.ERagFairStatus Status { get; set; } = RagFairClass.ERagFairStatus.Disabled;

	// Token: 0x17002ABC RID: 10940
	// (get) Token: 0x060102D8 RID: 66264 RVA: 0x00227E16 File Offset: 0x00226016
	// (set) Token: 0x060102D9 RID: 66265 RVA: 0x00227E1E File Offset: 0x0022601E
	public int OffersPerPageCount { get; set; }

	// Token: 0x17002ABD RID: 10941
	// (get) Token: 0x060102DA RID: 66266 RVA: 0x00227E27 File Offset: 0x00226027
	public bool IsBuildFilterActive
	{
		get
		{
			return this.CancellableFilters.IsActive(EFilterType.BuildItems);
		}
	}

	// Token: 0x17002ABE RID: 10942
	// (get) Token: 0x060102DB RID: 66267 RVA: 0x00227E35 File Offset: 0x00226035
	// (set) Token: 0x060102DC RID: 66268 RVA: 0x00227E3D File Offset: 0x0022603D
	public bool IsRatingGrowing { get; set; }

	// Token: 0x17002ABF RID: 10943
	// (get) Token: 0x060102DD RID: 66269 RVA: 0x00227E46 File Offset: 0x00226046
	public bool Available
	{
		get
		{
			return this.Status == RagFairClass.ERagFairStatus.Available;
		}
	}

	// Token: 0x17002AC0 RID: 10944
	// (get) Token: 0x060102DE RID: 66270 RVA: 0x00227E51 File Offset: 0x00226051
	public bool Disabled
	{
		get
		{
			return this.Status == RagFairClass.ERagFairStatus.Disabled;
		}
	}

	// Token: 0x17002AC1 RID: 10945
	// (get) Token: 0x060102DF RID: 66271 RVA: 0x00227E5C File Offset: 0x0022605C
	// (set) Token: 0x060102E0 RID: 66272 RVA: 0x00227E64 File Offset: 0x00226064
	public List<Offer> WeaponBuilds { get; set; }

	// Token: 0x17002AC2 RID: 10946
	// (get) Token: 0x060102E1 RID: 66273 RVA: 0x00227E6D File Offset: 0x0022606D
	// (set) Token: 0x060102E2 RID: 66274 RVA: 0x00227E75 File Offset: 0x00226075
	public GClass1625 Wishlist { get; set; }

	// Token: 0x17002AC3 RID: 10947
	// (get) Token: 0x060102E3 RID: 66275 RVA: 0x00227E7E File Offset: 0x0022607E
	// (set) Token: 0x060102E4 RID: 66276 RVA: 0x00227E86 File Offset: 0x00226086
	public FilterRule FilterRule { get; set; }

	// Token: 0x17002AC4 RID: 10948
	// (get) Token: 0x060102E5 RID: 66277 RVA: 0x00227E8F File Offset: 0x0022608F
	// (set) Token: 0x060102E6 RID: 66278 RVA: 0x00227E97 File Offset: 0x00226097
	public bool GettingOffers { get; set; }

	// Token: 0x17002AC5 RID: 10949
	// (get) Token: 0x060102E7 RID: 66279 RVA: 0x00227EA0 File Offset: 0x002260A0
	// (set) Token: 0x060102E8 RID: 66280 RVA: 0x00227EA8 File Offset: 0x002260A8
	public List<Offer> List_0 { get; set; }

	// Token: 0x17002AC6 RID: 10950
	// (get) Token: 0x060102E9 RID: 66281 RVA: 0x00227EB1 File Offset: 0x002260B1
	public int MyOffersCount
	{
		get
		{
			return this.List_0.Count;
		}
	}

	// Token: 0x17002AC7 RID: 10951
	// (get) Token: 0x060102EA RID: 66282 RVA: 0x00227EBE File Offset: 0x002260BE
	public int MaxOffersCount
	{
		get
		{
			return this.GetMaxOffersCount(this.MyRating);
		}
	}

	// Token: 0x17002AC8 RID: 10952
	// (get) Token: 0x060102EB RID: 66283 RVA: 0x00227ECC File Offset: 0x002260CC
	public ITraderInteractions TradingSession
	{
		get
		{
			return this.ISession;
		}
	}

	// Token: 0x17002AC9 RID: 10953
	// (get) Token: 0x060102EC RID: 66284 RVA: 0x006182A0 File Offset: 0x006164A0
	public string CategoryName
	{
		get
		{
			if (this.CancellableFilters.IsActive(EFilterType.FilterSearch))
			{
				return this.FilterRule.FilterSearchId + " Name";
			}
			if (this.CancellableFilters.IsActive(EFilterType.LinkedSearch))
			{
				return this.FilterRule.LinkedSearchId + " Name";
			}
			if (this.CancellableFilters.IsActive(EFilterType.NeededSearch))
			{
				return this.FilterRule.NeededSearchId + " Name";
			}
			if (!this.HandbookClass.Categories.Any(new Func<HandbookData, bool>(this.method_28)))
			{
				return this.FilterRule.HandbookId + " Name";
			}
			return this.FilterRule.HandbookId ?? "";
		}
	}

	// Token: 0x17002ACA RID: 10954
	// (get) Token: 0x060102ED RID: 66285 RVA: 0x00227ED4 File Offset: 0x002260D4
	// (set) Token: 0x060102EE RID: 66286 RVA: 0x00227EDC File Offset: 0x002260DC
	public float MyRating
	{
		get
		{
			return this.Float_0;
		}
		set
		{
			if (Math.Abs(this.Float_0 - value) < Mathf.Epsilon)
			{
				return;
			}
			this.Float_0 = value;
			Action<float, bool> action = this.action_9;
			if (action == null)
			{
				return;
			}
			action(this.Float_0, this.IsRatingGrowing);
		}
	}

	// Token: 0x060102EF RID: 66287 RVA: 0x00618368 File Offset: 0x00616568
	public RagFairClass(ISession session)
	{
		this.ISession = session;
		Singleton<SharedGameSettingsClass>.Instance.Game.Settings.RagfairLinesCount.Bind(new Action<int>(this.method_29));
		RagFairClass.IconsLoader = new IconLoaderClass(session);
		this.FilterRule = this.DefaultFilterRule;
		this.Dictionary_1 = new Dictionary<EViewListType, FilterRule>
		{
			{
				EViewListType.AllOffers,
				this.DefaultFilterRule
			},
			{
				EViewListType.WeaponBuild,
				this.FilterRule_0
			},
			{
				EViewListType.WishList,
				this.WishListFilterRule
			},
			{
				EViewListType.MyOffers,
				this.FilterRule_1
			}
		};
		if (MonoBehaviourSingleton<PreloaderUI>.Instantiated)
		{
			MonoBehaviourSingleton<PreloaderUI>.Instance.MenuTaskBar.InitRagfair(this);
		}
	}

	// Token: 0x060102F0 RID: 66288 RVA: 0x006187B4 File Offset: 0x006169B4
	public static bool CanUseForBarterExchange(Item item, out string error)
	{
		error = string.Empty;
		if (item is MoneyItemClass)
		{
			return true;
		}
		if (RagFairClass.Settings.isOnlyFoundInRaidAllowed && !item.MarkedAsSpawnedInSession)
		{
			error = "ragfair/Not raid barter item notification".Localized(null);
			return false;
		}
		if (item.PinLockState == EItemPinLockState.Locked)
		{
			error = new InteractionsHandlerClass.GClass1606(item).GetLocalizedDescription();
			return false;
		}
		if (item.IsNotEmpty())
		{
			error = "ragfair/container_must_be_empty_notification".Localized(null);
			return false;
		}
		return true;
	}

	// Token: 0x060102F1 RID: 66289 RVA: 0x00227F16 File Offset: 0x00226116
	public string GetFormattedStatusDescription()
	{
		return this.method_0(true);
	}

	// Token: 0x060102F2 RID: 66290 RVA: 0x00227F1F File Offset: 0x0022611F
	public string GetRawStatusDescription()
	{
		return this.method_0(false);
	}

	// Token: 0x060102F3 RID: 66291 RVA: 0x00618828 File Offset: 0x00616A28
	public string method_0(bool formatted)
	{
		switch (this.Status)
		{
		case RagFairClass.ERagFairStatus.Available:
			return string.Empty;
		case RagFairClass.ERagFairStatus.Disabled:
			return "ragfair/Flea market is not available now".Localized(null);
		case RagFairClass.ERagFairStatus.LevelCapped:
			return string.Format("ragfair/Unlocked at character LVL {0}".Localized(null), RagFairClass.Settings.minUserLevel);
		case RagFairClass.ERagFairStatus.Banned:
		{
			ISession isession = this.ISession;
			VOIPBanDataClass voipbanDataClass;
			if (isession != null)
			{
				Profile profile = isession.Profile;
				if (profile != null)
				{
					InfoClass info = profile.Info;
					if (info != null)
					{
						voipbanDataClass = info.GetBan(EBanType.RagFair);
						goto IL_80;
					}
				}
			}
			voipbanDataClass = null;
			IL_80:
			VOIPBanDataClass voipbanDataClass2 = voipbanDataClass;
			if (voipbanDataClass2 == null)
			{
				return string.Empty;
			}
			string str = "ragfair/You are temporarily banned from flea market".Localized(null);
			string str2 = (voipbanDataClass2.BanUntil - EFTDateTimeClass.UtcNow).RagfairDateFormatLong();
			return str + (formatted ? (" <color=#990000><b>" + str2 + "</b></color>") : (" <b>" + str2 + "</b>"));
		}
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	// Token: 0x060102F4 RID: 66292 RVA: 0x0061890C File Offset: 0x00616B0C
	public static bool CanBeSelectedAtRagfair(Item item, TraderControllerClass itemController, out string error)
	{
		error = string.Empty;
		if (!itemController.Examined(item))
		{
			error = "ragfair/Item is not examined".Localized(null);
			return false;
		}
		if (!item.CanSellOnRagfair)
		{
			CompoundItem compoundItem = item as CompoundItem;
			Item item2;
			if (compoundItem != null && compoundItem.TryGetLastForbiddenItem(out item2))
			{
				error = string.Format("ragfair/Unable to sell the item that contains {0}".Localized(null), item2.Name.Localized(null));
				return false;
			}
			error = "ragfair/This item cannot be placed at ragfair".Localized(null);
			return false;
		}
		else
		{
			if (item.IsNotEmpty())
			{
				error = "ragfair/You cannot place non-empty container at ragfair".Localized(null);
				return false;
			}
			if (RagFairClass.Settings.isOnlyFoundInRaidAllowed && !item.CanSellOnRagfairRaidRelated)
			{
				error = "ragfair/Not raid item notification".Localized(null);
				return false;
			}
			GStruct154<GClass3410> gstruct = InteractionsHandlerClass.Remove(item, itemController, true);
			if (gstruct.Failed)
			{
				GClass1540 gclass = gstruct.Error as GClass1540;
				error = ((gclass != null) ? gclass.GetLocalizedDescription() : gstruct.Error.ToString());
				return false;
			}
			return true;
		}
	}

	// Token: 0x060102F5 RID: 66293 RVA: 0x006189F8 File Offset: 0x00616BF8
	public void UpdateSettings(RagfairSettingsClass settings, Profile profile)
	{
		RagFairClass.Settings = settings;
		this.Profile_0 = profile;
		this.HandbookClass = Singleton<HandbookClass>.Instance;
		this.CancellationTokenSource_0 = new CancellationTokenSource();
		this.Gclass2067_0 = profile.WishlistManager;
		this.Offers = new GClass1632(new GClass1625(this.HandbookClass.CreateNodesTree(false)));
		this.MyOffersFiltered = new GClass1632(new GClass1625(this.HandbookClass.CreateNodesTree(false)));
		this.WeaponBuildsFiltered = new GClass1632(new GClass1625(this.HandbookClass.CreateNodesTree(false)));
		this.WeaponBuilds = new List<Offer>();
		this.MyOffersFiltered.AddRange(profile.RagfairInfo.Offers);
		this.method_1();
		this.method_4(EViewListType.AllOffers);
		this.List_0 = new List<Offer>();
		List<RagfairSettingsClass.GClass1793> list = new List<RagfairSettingsClass.GClass1793>();
		RagfairSettingsClass.GClass1793[] maxActiveOfferCount = RagFairClass.Settings.maxActiveOfferCount;
		float num = maxActiveOfferCount.Min(new Func<RagfairSettingsClass.GClass1793, float>(RagFairClass.Class3407.class3407_0.method_0));
		float num2 = maxActiveOfferCount.Max(new Func<RagfairSettingsClass.GClass1793, float>(RagFairClass.Class3407.class3407_0.method_1));
		foreach (RagfairSettingsClass.GClass1793 gclass in maxActiveOfferCount)
		{
			float from = gclass.from;
			float to = gclass.to;
			int count = gclass.count;
			int countForSpecialEditions = gclass.countForSpecialEditions;
			if (gclass.from <= num)
			{
				from = -2.1474836E+09f;
			}
			if (gclass.to >= num2)
			{
				to = 2.1474836E+09f;
			}
			list.Add(new RagfairSettingsClass.GClass1793(from, to, count, countForSpecialEditions));
		}
		RagFairClass.Settings.maxActiveOfferCount = list.ToArray();
		Singleton<NotificationManagerClass>.Instance.OnNotificationReceived += this.method_30;
		Offer offer = profile.RagfairInfo.Offers.LastOrDefault<Offer>();
		EntityNodeClass entityNodeClass = (offer == null) ? null : this.HandbookClass[offer.Item.TemplateId];
		this.LastSelectedIds.Clear();
		IReadOnlyDictionary<MongoID, EWishlistGroup> wishlist = this.Gclass2067_0.GetWishlist();
		this.LastSelectedIds.Add(EViewListType.AllOffers, Singleton<BackendConfigSettingsClass>.Instance.Handbook.defaultCategory);
		this.LastSelectedIds.Add(EViewListType.WishList, (wishlist.Count > 0) ? wishlist.Last<KeyValuePair<MongoID, EWishlistGroup>>().Key : string.Empty);
		this.LastSelectedIds.Add(EViewListType.MyOffers, (entityNodeClass != null) ? entityNodeClass.TopParent.Data.Id : string.Empty);
		this.LastSelectedIds.Add(EViewListType.WeaponBuild, string.Empty);
		RagFairClass.smethod_0(this.MyOffersFiltered.Nodes, new Dictionary<string, int>());
		RagFairClass.smethod_0(this.WeaponBuildsFiltered.Nodes, new Dictionary<string, int>());
		this.ISession.Profile.Info.OnLevelChanged += this.method_31;
		this.ISession.Profile.Info.OnBanChanged += this.method_32;
		this.UpdateWishlist();
	}

	// Token: 0x060102F6 RID: 66294 RVA: 0x00618CF4 File Offset: 0x00616EF4
	public void UpdateWishlist()
	{
		RagFairClass.Class3409 @class = new RagFairClass.Class3409();
		@class.RagFairClass = this;
		@class.wishlist = this.Gclass2067_0.GetWishlist();
		Dictionary<string, EntityNodeClass> nodes = this.HandbookClass.StructuredItems.Values.Flatten(new Func<EntityNodeClass, IEnumerable<EntityNodeClass>>(RagFairClass.Class3407.class3407_0.method_2)).Where(new Func<EntityNodeClass, bool>(@class.method_0)).Select(new Func<EntityNodeClass, EntityNodeClass>(RagFairClass.Class3407.class3407_0.method_3)).ToDictionary(new Func<EntityNodeClass, string>(RagFairClass.Class3407.class3407_0.method_4), new Func<EntityNodeClass, EntityNodeClass>(RagFairClass.Class3407.class3407_0.method_5));
		this.Wishlist = new GClass1625(nodes);
	}

	// Token: 0x060102F7 RID: 66295 RVA: 0x00618DD8 File Offset: 0x00616FD8
	public void method_1()
	{
		RagFairClass.ERagFairStatus eragFairStatus = RagFairClass.Settings.enabled ? RagFairClass.ERagFairStatus.Available : RagFairClass.ERagFairStatus.Disabled;
		ISession isession = this.ISession;
		InfoClass infoClass;
		if (isession == null)
		{
			infoClass = null;
		}
		else
		{
			Profile profile = isession.Profile;
			infoClass = ((profile != null) ? profile.Info : null);
		}
		InfoClass infoClass2 = infoClass;
		if (((infoClass2 != null) ? infoClass2.Level : 0) < RagFairClass.Settings.minUserLevel)
		{
			eragFairStatus = RagFairClass.ERagFairStatus.LevelCapped;
		}
		else if (((infoClass2 != null) ? infoClass2.GetBan(EBanType.RagFair) : null) != null)
		{
			eragFairStatus = RagFairClass.ERagFairStatus.Banned;
		}
		if (this.Status == eragFairStatus)
		{
			return;
		}
		this.Status = eragFairStatus;
		OnEventClass<RagFairClass.ERagFairStatus> onStatusChanged = this.OnStatusChanged;
		if (onStatusChanged == null)
		{
			return;
		}
		onStatusChanged.Invoke(this.Status);
	}

	// Token: 0x060102F8 RID: 66296 RVA: 0x00227F28 File Offset: 0x00226128
	public string method_2(EViewListType viewListType)
	{
		return string.Format("{0}_{1}", "DefaultFilterRule", viewListType);
	}

	// Token: 0x060102F9 RID: 66297 RVA: 0x00618E6C File Offset: 0x0061706C
	public FilterRule method_3(EViewListType viewListType)
	{
		string key = this.method_2(viewListType);
		if (!PlayerPrefs.HasKey(key))
		{
			return this.Dictionary_1[viewListType];
		}
		return PlayerPrefs.GetString(key).ParseJsonTo(Array.Empty<JsonConverter>());
	}

	// Token: 0x060102FA RID: 66298 RVA: 0x00618EA8 File Offset: 0x006170A8
	public void method_4(EViewListType viewListType)
	{
		FilterRule rule = this.method_3(viewListType);
		rule.OfferId = 0L;
		rule.ClearBuildFilter();
		this.AddSearchesInRule(rule, false);
		this.ForceNextUpdate = true;
	}

	// Token: 0x060102FB RID: 66299 RVA: 0x00618EE4 File Offset: 0x006170E4
	public void AddSearchesInRule(FilterRule rule, bool setRule)
	{
		RagFairClass.Struct1234 @struct;
		@struct.ragfairSearches = new List<GClass3943>();
		RagFairClass.smethod_1(EFilterType.Currency, rule.CurrencyType, 0, ref @struct);
		RagFairClass.smethod_1(EFilterType.PriceFrom, rule.PriceFrom, 0, ref @struct);
		RagFairClass.smethod_1(EFilterType.PriceTo, rule.PriceTo, 0, ref @struct);
		RagFairClass.smethod_1(EFilterType.QuantityFrom, rule.QuantityFrom, 0, ref @struct);
		RagFairClass.smethod_1(EFilterType.QuantityTo, rule.QuantityTo, 0, ref @struct);
		RagFairClass.smethod_1(EFilterType.ConditionFrom, rule.ConditionFrom, 0, ref @struct);
		RagFairClass.smethod_1(EFilterType.ConditionTo, rule.ConditionTo, 100, ref @struct);
		RagFairClass.smethod_1(EFilterType.OneHourExpiration, rule.OneHourExpiration ? 1 : 0, 0, ref @struct);
		RagFairClass.smethod_1(EFilterType.RemoveBartering, rule.RemoveBartering ? 1 : 0, 0, ref @struct);
		if (this.Available)
		{
			RagFairClass.smethod_1(EFilterType.OfferOwnerType, rule.OfferOwnerType, 0, ref @struct);
		}
		else
		{
			RagFairClass.smethod_2(EFilterType.OfferOwnerType, 0, ref @struct);
		}
		RagFairClass.smethod_1(EFilterType.OnlyFunctional, rule.OnlyFunctional ? 1 : 0, 0, ref @struct);
		if (rule.BuildCount > 0)
		{
			@struct.ragfairSearches.Add(new GClass3943(EFilterType.BuildItems, rule.BuildSearch, true));
		}
		FilterRule newRule;
		this.method_24(rule.ViewListType, @struct.ragfairSearches.ToArray(), setRule, out newRule);
		this.ForceSetFilterRule(newRule);
	}

	// Token: 0x060102FC RID: 66300 RVA: 0x00227F3F File Offset: 0x0022613F
	public void SetMyRating(float rating, bool isGrowing)
	{
		this.MyRating = rating;
		this.IsRatingGrowing = isGrowing;
	}

	// Token: 0x060102FD RID: 66301 RVA: 0x00227F4F File Offset: 0x0022614F
	public void OfferSold(Offer offer, int count, string handbookId)
	{
		if (this.IsSelected(offer))
		{
			this.SwitchOfferSelection(offer);
		}
		Action<Offer, int, string> action = this.action_5;
		if (action == null)
		{
			return;
		}
		action(offer, count, handbookId);
	}

	// Token: 0x060102FE RID: 66302 RVA: 0x00619014 File Offset: 0x00617214
	public Task<Result<GStruct451>> GetOffers(bool updateCategories, FilterRule filterRule)
	{
		RagFairClass.Struct1236 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<Result<GStruct451>>.Create();
		@struct.RagFairClass = this;
		@struct.updateCategories = updateCategories;
		@struct.filterRule = filterRule;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<RagFairClass.Struct1236>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x060102FF RID: 66303 RVA: 0x00619068 File Offset: 0x00617268
	public ValueTuple<int, string> method_5(OffersList result, Dictionary<string, int> buildItems, bool updateCategories, bool updateOffersCount)
	{
		if (updateOffersCount)
		{
			this.Offers.Clear();
		}
		this.method_27(result.offers);
		IEnumerable<Offer> source;
		if (this.FilterRule.ViewListType != EViewListType.WishList)
		{
			IEnumerable<Offer> offers = result.offers;
			source = offers;
		}
		else
		{
			source = result.offers.Where(new Func<Offer, bool>(this.method_10));
		}
		List<Offer> list = source.ToList<Offer>();
		if (buildItems != null && buildItems.Count > 0)
		{
			using (Dictionary<string, int>.Enumerator enumerator = buildItems.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					RagFairClass.Class3410 @class = new RagFairClass.Class3410();
					KeyValuePair<string, int> keyValuePair = enumerator.Current;
					string templateId;
					int num;
					keyValuePair.Deconstruct(out templateId, out num);
					@class.templateId = templateId;
					if (!list.Any(new Func<Offer, bool>(@class.method_0)))
					{
						list.Add(Offer.CreateUnavailableOffer(@class.templateId));
					}
				}
			}
		}
		Dictionary<string, int> categories = result.categories;
		this.Class3406_0[this.FilterRule] = new RagFairClass.Class3404(list, categories);
		this.String_1 = result.selectedCategory;
		this.method_7(list, updateCategories, updateOffersCount, categories);
		this.ForceNextUpdate = false;
		return new ValueTuple<int, string>(result.offersCount, result.selectedCategory);
	}

	// Token: 0x06010300 RID: 66304 RVA: 0x006191A0 File Offset: 0x006173A0
	public void method_6(Result<OffersList> result)
	{
		int errorCode = result.ErrorCode;
		Debug.LogError("Error code: " + errorCode.ToString());
		if (errorCode != 214)
		{
			if (errorCode != 1507)
			{
				if (errorCode == 1511)
				{
					RagFairClass.Settings.enabled = false;
				}
			}
			else
			{
				foreach (Offer offer in result.Value.offers)
				{
					this.RemoveOfferFromList(offer.Id);
				}
			}
			string id;
			MonoBehaviourSingleton<PreloaderUI>.Instance.ShowErrorScreen("Error", this.Dictionary_0.TryGetValue((EBackendErrorCode)errorCode, out id) ? id.Localized(null) : errorCode.ToString(), null);
			return;
		}
	}

	// Token: 0x06010301 RID: 66305 RVA: 0x00619250 File Offset: 0x00617450
	public void method_7(ICollection<Offer> newOffers, bool updateCategories, bool updateOffersCount, Dictionary<string, int> newCategories)
	{
		if (this.IsBuildFilterActive)
		{
			this.WeaponBuilds.Clear();
			this.WeaponBuilds.AddRange(newOffers);
			this.WeaponBuildsFiltered.AddRange(newOffers);
			this.List_0_1.Clear();
			Action action = this.action_1;
			if (action != null)
			{
				action();
			}
			foreach (Offer offer in newOffers)
			{
				if (!offer.CanBeBought)
				{
					this.method_12(offer);
				}
				else
				{
					this.method_11(offer);
				}
			}
		}
		this.Offers.AddRange(newOffers);
		if (!updateCategories)
		{
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			foreach (Offer offer2 in newOffers)
			{
				EntityNodeClass entityNodeClass = this.HandbookClass[offer2.Item.TemplateId];
				if (entityNodeClass != null)
				{
					string id = entityNodeClass.Data.Id;
					int num;
					dictionary.TryGetValue(id, out num);
					dictionary[id] = num + 1;
				}
			}
			if (this.IsBuildFilterActive)
			{
				this.method_13(this.WeaponBuildsFiltered, dictionary);
			}
			this.method_13(this.Offers, dictionary);
			return;
		}
		if (!updateOffersCount)
		{
			return;
		}
		if (this.IsBuildFilterActive)
		{
			this.method_13(this.WeaponBuildsFiltered, newCategories);
		}
		this.method_13(this.Offers, newCategories);
	}

	// Token: 0x06010302 RID: 66306 RVA: 0x00227F74 File Offset: 0x00226174
	public void UpdateMyOffers(Offer[] newOffers)
	{
		if (newOffers.IsNullOrEmpty<Offer>())
		{
			return;
		}
		this.method_27(newOffers);
		this.method_16(newOffers);
		this.MyOffersFiltered.AddRange(newOffers);
		this.List_0.AddRange(newOffers);
		this.OnFilteredOffersCountChanged.Invoke(EViewListType.MyOffers);
	}

	// Token: 0x06010303 RID: 66307 RVA: 0x006193C8 File Offset: 0x006175C8
	public void UpdateMyOffersProfileIcon()
	{
		foreach (Offer offer in this.List_0)
		{
			offer.User.SelectedMemberType = this.ISession.Profile.Info.SelectedMemberCategory;
		}
	}

	// Token: 0x06010304 RID: 66308 RVA: 0x00227FB1 File Offset: 0x002261B1
	public void FilterMyOffers()
	{
		this.method_8(EViewListType.MyOffers, this.MyOffersFiltered, this.List_0);
	}

	// Token: 0x06010305 RID: 66309 RVA: 0x00227FC6 File Offset: 0x002261C6
	public void FilterWeaponBuildOffers()
	{
		this.method_8(EViewListType.WeaponBuild, this.WeaponBuildsFiltered, this.WeaponBuilds);
	}

	// Token: 0x06010306 RID: 66310 RVA: 0x00619434 File Offset: 0x00617634
	public void method_8(EViewListType type, GClass1632 filteredList, List<Offer> cachedNodes)
	{
		filteredList.Clear();
		this.GettingOffers = true;
		Action<bool> action = this.action_6;
		if (action != null)
		{
			action(false);
		}
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		string text = this.FilterRule.HandbookId;
		List<Offer> list = new List<Offer>();
		List<Offer> list2 = new List<Offer>();
		bool flag = type == EViewListType.WeaponBuild;
		foreach (Offer offer in cachedNodes)
		{
			MongoID templateId = offer.Item.TemplateId;
			EntityNodeClass entityNodeClass = this.HandbookClass[templateId];
			if (entityNodeClass != null)
			{
				if (this.method_10(offer))
				{
					list2.Add(offer);
				}
				else
				{
					if (!flag)
					{
						continue;
					}
					list2.Add(Offer.CreateUnavailableOffer(templateId));
				}
				if (string.IsNullOrEmpty(text))
				{
					text = entityNodeClass.TopParent.Data.Id;
				}
				if (!flag && !entityNodeClass.EmbeddedNodeContains(text))
				{
					if (this.IsSelected(offer))
					{
						this.SwitchOfferSelection(offer);
					}
				}
				else
				{
					list.Add(offer);
				}
			}
		}
		filteredList.AddRange(this.method_9(list.OrderBy(new Func<Offer, bool>(RagFairClass.Class3407.class3407_0.method_6))));
		if (!flag)
		{
			foreach (Offer offer2 in list2)
			{
				MongoID templateId2 = offer2.Item.TemplateId;
				EntityNodeClass entityNodeClass2 = this.HandbookClass[templateId2];
				if (entityNodeClass2 != null)
				{
					string id = entityNodeClass2.Data.Id;
					int num;
					dictionary.TryGetValue(id, out num);
					dictionary[id] = num + 1;
				}
			}
		}
		RagFairClass.smethod_0(filteredList.Nodes, dictionary);
		this.OnFilteredOffersCountChanged.Invoke(type);
		this.GettingOffers = false;
		Action<bool> action2 = this.action_6;
		if (action2 == null)
		{
			return;
		}
		action2(true);
	}

	// Token: 0x06010307 RID: 66311 RVA: 0x00619644 File Offset: 0x00617844
	public IEnumerable<Offer> method_9(IOrderedEnumerable<Offer> offers)
	{
		switch (this.FilterRule.SortType)
		{
		case ESortType.Id:
			if (!this.FilterRule.SortDirection)
			{
				return offers.ThenByDescending(new Func<Offer, string>(RagFairClass.Class3407.class3407_0.method_8));
			}
			return offers.ThenBy(new Func<Offer, string>(RagFairClass.Class3407.class3407_0.method_7));
		case ESortType.Barter:
			if (!this.FilterRule.SortDirection)
			{
				return offers.ThenByDescending(new Func<Offer, bool>(RagFairClass.Class3407.class3407_0.method_10));
			}
			return offers.ThenBy(new Func<Offer, bool>(RagFairClass.Class3407.class3407_0.method_9));
		case ESortType.Rating:
			return offers;
		case ESortType.OfferItem:
			if (!this.FilterRule.SortDirection)
			{
				return offers.ThenByDescending(new Func<Offer, string>(RagFairClass.Class3407.class3407_0.method_13)).ThenBy(new Func<Offer, int>(RagFairClass.Class3407.class3407_0.method_14));
			}
			return offers.ThenBy(new Func<Offer, string>(RagFairClass.Class3407.class3407_0.method_11)).ThenByDescending(new Func<Offer, int>(RagFairClass.Class3407.class3407_0.method_12));
		case ESortType.Price:
			if (!this.FilterRule.SortDirection)
			{
				return offers.ThenBy(new Func<Offer, int>(RagFairClass.Class3407.class3407_0.method_16));
			}
			return offers.ThenByDescending(new Func<Offer, int>(RagFairClass.Class3407.class3407_0.method_15));
		case ESortType.ExpirationDate:
			if (!this.FilterRule.SortDirection)
			{
				return offers.ThenBy(new Func<Offer, DateTime>(RagFairClass.Class3407.class3407_0.method_18));
			}
			return offers.ThenByDescending(new Func<Offer, DateTime>(RagFairClass.Class3407.class3407_0.method_17));
		}
		throw new ArgumentOutOfRangeException();
	}

	// Token: 0x06010308 RID: 66312 RVA: 0x00619890 File Offset: 0x00617A90
	public bool method_10(Offer offer)
	{
		if (this.CancellableFilters.Count <= 0)
		{
			return true;
		}
		if (this.CancellableFilters.IsActive(EFilterType.OfferId) && this.FilterRule.OfferId > 0L && offer.IntId != this.FilterRule.OfferId)
		{
			return false;
		}
		Item item = offer.Item;
		ItemTemplate template = item.Template;
		if (this.CancellableFilters.IsActive(EFilterType.FilterSearch) && item.TemplateId != this.FilterRule.FilterSearchId)
		{
			return false;
		}
		if (this.CancellableFilters.IsActive(EFilterType.NeededSearch) && !string.IsNullOrEmpty(this.FilterRule.NeededSearchId))
		{
			bool result;
			try
			{
				if (!offer.Requirements.All(new Func<IExchangeRequirement, bool>(this.method_33)))
				{
					goto IL_E0;
				}
				result = false;
			}
			catch (ArgumentNullException arg)
			{
				Debug.LogError(string.Format("Check offer #{0} immediately, seems like it contains null requirement. {1}", offer.Id, arg));
				throw;
			}
			return result;
		}
		IL_E0:
		if (this.CancellableFilters.IsActive(EFilterType.LinkedSearch) && !string.IsNullOrEmpty(this.FilterRule.LinkedSearchId))
		{
			GClass1408 itemTemplates = Singleton<ItemFactoryClass>.Instance.ItemTemplates;
			ItemTemplate itemTemplate;
			if (!itemTemplates.TryGetValue(this.FilterRule.LinkedSearchId, out itemTemplate))
			{
				return false;
			}
			bool flag = false;
			ModTemplate modTemplate = itemTemplate as ModTemplate;
			if (modTemplate != null)
			{
				HashSet<ItemTemplate> hashSet = new HashSet<ItemTemplate>();
				foreach (ItemTemplate itemTemplate2 in itemTemplates.Values)
				{
					if (itemTemplate2.CompatibleItems.Contains(modTemplate))
					{
						hashSet.Add(itemTemplate2);
					}
				}
				flag = (template != modTemplate && hashSet.Contains(template));
			}
			bool flag2 = true;
			CompoundItemTemplateClass compoundItemTemplateClass = itemTemplate as CompoundItemTemplateClass;
			if (compoundItemTemplateClass != null)
			{
				IReadOnlyList<ItemTemplate> compatibleItems = compoundItemTemplateClass.CompatibleItems;
				if (template == compoundItemTemplateClass || !compatibleItems.Contains(template))
				{
					flag2 = false;
				}
			}
			if (!flag && !flag2)
			{
				return false;
			}
		}
		if (this.CancellableFilters.IsActive(EFilterType.Currency) && this.FilterRule.CurrencyType > 0 && (!offer.OnlyMoney || this.FilterRule.CurrencyType - 1 != (int)offer.MoneyType))
		{
			return false;
		}
		if (this.CancellableFilters.IsActive(EFilterType.PriceFrom) && offer.SummaryCost < this.FilterRule.PriceFrom)
		{
			return false;
		}
		if (this.CancellableFilters.IsActive(EFilterType.PriceTo) && offer.SummaryCost > this.FilterRule.PriceTo)
		{
			return false;
		}
		if (this.CancellableFilters.IsActive(EFilterType.QuantityFrom) && offer.CurrentItemCount < this.FilterRule.QuantityFrom)
		{
			return false;
		}
		if (this.CancellableFilters.IsActive(EFilterType.QuantityTo) && offer.CurrentItemCount > this.FilterRule.QuantityTo)
		{
			return false;
		}
		if (this.CancellableFilters.IsActive(EFilterType.ConditionFrom) || this.CancellableFilters.IsActive(EFilterType.ConditionTo))
		{
			float num = 0f;
			RepairableComponent repairableComponent;
			if (item.TryGetItemComponent<RepairableComponent>(out repairableComponent))
			{
				num = repairableComponent.Durability / (float)repairableComponent.TemplateDurability * 100f;
			}
			MedKitComponent medKitComponent;
			if (item.TryGetItemComponent<MedKitComponent>(out medKitComponent))
			{
				num = medKitComponent.HpResource / (float)medKitComponent.MaxHpResource * 100f;
			}
			FoodDrinkComponent foodDrinkComponent;
			if (item.TryGetItemComponent<FoodDrinkComponent>(out foodDrinkComponent))
			{
				num = foodDrinkComponent.RelativeValue * 100f;
			}
			if (this.CancellableFilters.IsActive(EFilterType.ConditionFrom))
			{
				if (num < (float)this.FilterRule.ConditionFrom)
				{
					return false;
				}
			}
			else if (num > (float)this.FilterRule.ConditionTo)
			{
				return false;
			}
		}
		if (this.CancellableFilters.IsActive(EFilterType.OneHourExpiration) && offer.EndTime - EFTDateTimeClass.UtcNow > TimeSpan.FromHours(1.0))
		{
			return false;
		}
		if (this.CancellableFilters.IsActive(EFilterType.RemoveBartering) && !offer.OnlyMoney)
		{
			return false;
		}
		if (!this.CancellableFilters.IsActive(EFilterType.OnlyFunctional))
		{
			return true;
		}
		CompoundItem compoundItem = item as CompoundItem;
		return compoundItem == null || !compoundItem.MissingVitalParts.Any<Slot>();
	}

	// Token: 0x06010309 RID: 66313 RVA: 0x00227FDB File Offset: 0x002261DB
	public void method_11(Offer offer)
	{
		if (this.IsSelected(offer))
		{
			return;
		}
		if (!this.IsBuildFilterActive)
		{
			return;
		}
		offer.SelectToPurchase();
		this.List_0_1.Add(offer);
		Action<Offer, bool> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(offer, true);
	}

	// Token: 0x0601030A RID: 66314 RVA: 0x00228014 File Offset: 0x00226214
	public void method_12(Offer offer)
	{
		if (!this.IsSelected(offer))
		{
			return;
		}
		if (!this.IsBuildFilterActive)
		{
			return;
		}
		offer.DeselectFromPurchase();
		this.List_0_1.Remove(offer);
		Action<Offer, bool> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(offer, false);
	}

	// Token: 0x0601030B RID: 66315 RVA: 0x0022804E File Offset: 0x0022624E
	public void SwitchOfferSelection(Offer offer)
	{
		if (this.IsSelected(offer))
		{
			this.method_12(offer);
			return;
		}
		this.method_11(offer);
	}

	// Token: 0x0601030C RID: 66316 RVA: 0x00228068 File Offset: 0x00226268
	public bool IsSelected(Offer offer)
	{
		return this.List_0_1.Contains(offer);
	}

	// Token: 0x0601030D RID: 66317 RVA: 0x00228076 File Offset: 0x00226276
	public void ClearCachedInfo()
	{
		this.Class3406_0.Clear();
	}

	// Token: 0x0601030E RID: 66318 RVA: 0x00228083 File Offset: 0x00226283
	public void method_13(GClass1632 offers, Dictionary<string, int> categories)
	{
		RagFairClass.smethod_0(offers.Nodes, categories);
		RagFairClass.smethod_0(this.Wishlist, categories);
	}

	// Token: 0x0601030F RID: 66319 RVA: 0x00619C90 File Offset: 0x00617E90
	public static void smethod_0(GClass1625 nodes, Dictionary<string, int> categories)
	{
		EntityNodeClass[] array = nodes.Values.Flatten(new Func<EntityNodeClass, IEnumerable<EntityNodeClass>>(RagFairClass.Class3407.class3407_0.method_19)).ToArray<EntityNodeClass>();
		foreach (EntityNodeClass entityNodeClass in array)
		{
			int num;
			if (categories.TryGetValue(entityNodeClass.Data.Id, out num))
			{
				if (num > 0)
				{
					entityNodeClass.Count = 0;
				}
				entityNodeClass.ChangeChildrenCount(num, false);
			}
			else
			{
				entityNodeClass.Count = 0;
			}
		}
		EntityNodeClass[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i].CountUpdatedCall();
		}
	}

	// Token: 0x06010310 RID: 66320 RVA: 0x0022809D File Offset: 0x0022629D
	public void AddMyOffers(Offer[] offers)
	{
		if (this.ISession.Profile == null)
		{
			return;
		}
		this.method_15();
		this.List_0.Clear();
		this.List_0.AddRange(offers);
		this.method_16(offers);
	}

	// Token: 0x06010311 RID: 66321 RVA: 0x002280D1 File Offset: 0x002262D1
	public void method_14()
	{
		this.method_16(this.List_0);
	}

	// Token: 0x06010312 RID: 66322 RVA: 0x002280DF File Offset: 0x002262DF
	public void method_15()
	{
		CancellationTokenSource cancellationTokenSource_ = this.CancellationTokenSource_0;
		if (cancellationTokenSource_ != null)
		{
			cancellationTokenSource_.Cancel();
		}
		this.CancellationTokenSource_0 = null;
	}

	// Token: 0x06010313 RID: 66323 RVA: 0x00619D2C File Offset: 0x00617F2C
	public void method_16(IEnumerable<Offer> offers)
	{
		this.method_15();
		this.CancellationTokenSource_0 = new CancellationTokenSource();
		foreach (Offer offer in offers)
		{
			this.method_17(offer).HandleExceptions();
			if (!(offer.EndTime <= EFTDateTimeClass.UtcNow.Add(TimeSpan.FromHours(1.0))))
			{
				this.method_18(offer).HandleExceptions();
			}
		}
	}

	// Token: 0x06010314 RID: 66324 RVA: 0x00619DC0 File Offset: 0x00617FC0
	public Task method_17(Offer offer)
	{
		RagFairClass.Struct1238 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.RagFairClass = this;
		@struct.offer = offer;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<RagFairClass.Struct1238>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06010315 RID: 66325 RVA: 0x00619E0C File Offset: 0x0061800C
	public Task method_18(Offer timeOffer)
	{
		RagFairClass.Struct1237 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.RagFairClass = this;
		@struct.timeOffer = timeOffer;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<RagFairClass.Struct1237>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06010316 RID: 66326 RVA: 0x00619E58 File Offset: 0x00618058
	public Task<bool> method_19(float timeSeconds)
	{
		RagFairClass.Struct1235 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
		@struct.RagFairClass = this;
		@struct.timeSeconds = timeSeconds;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<RagFairClass.Struct1235>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06010317 RID: 66327 RVA: 0x00619EA4 File Offset: 0x006180A4
	public void GetMarketPrices(string templateId, Action<ItemMarketPrices> prices)
	{
		RagFairClass.Class3411 @class = new RagFairClass.Class3411();
		@class.prices = prices;
		this.ISession.GetMarketPrices(templateId, new Callback<ItemMarketPrices>(@class.method_0));
	}

	// Token: 0x06010318 RID: 66328 RVA: 0x00619ED8 File Offset: 0x006180D8
	public Task<IResult> Purchase(CustomizationClass purchases)
	{
		RagFairClass.Class3412 @class = new RagFairClass.Class3412();
		@class.RagFairClass = this;
		@class.offerIds = purchases.Select(new Func<GClass2362, string>(RagFairClass.Class3407.class3407_0.method_20)).ToArray<string>();
		this.method_21(@class.offerIds, false);
		@class.taskSource = new TaskCompletionSource<IResult>();
		this.ISession.RagfairPurchaseOffers(purchases, new Callback(@class.method_0));
		return @class.taskSource.Task;
	}

	// Token: 0x06010319 RID: 66329 RVA: 0x00619F60 File Offset: 0x00618160
	public void AddOffer(bool sellInOnePiece, string[] items, GClass2335[] requirements, Action callback)
	{
		RagFairClass.Class3413 @class = new RagFairClass.Class3413();
		@class.RagFairClass = this;
		@class.callback = callback;
		this.ISession.RagfairAddOffer(sellInOnePiece, items, requirements, new Callback(@class.method_0));
	}

	// Token: 0x0601031A RID: 66330 RVA: 0x00619F9C File Offset: 0x0061819C
	public void RemoveOfferFromList(string offerId)
	{
		RagFairClass.Class3414 @class = new RagFairClass.Class3414();
		@class.offerId = offerId;
		Action<string> action = this.action_11;
		if (action != null)
		{
			action(@class.offerId);
		}
		Offer offer = this.List_0.FirstOrDefault(new Func<Offer, bool>(@class.method_0));
		if (offer != null)
		{
			this.List_0.Remove(offer);
			this.MyOffersFiltered.Remove(offer);
			this.OnFilteredOffersCountChanged.Invoke(EViewListType.MyOffers);
		}
		Offer offer2 = this.WeaponBuilds.FirstOrDefault(new Func<Offer, bool>(@class.method_1));
		if (offer2 != null)
		{
			this.WeaponBuilds.Remove(offer2);
			this.WeaponBuildsFiltered.Remove(offer2);
			this.OnFilteredOffersCountChanged.Invoke(EViewListType.WeaponBuild);
		}
		Offer offer3 = this.Offers.FirstOrDefault(new Func<Offer, bool>(@class.method_2));
		if (offer3 != null)
		{
			this.Offers.Remove(offer3);
		}
		this.Wishlist.Remove(@class.offerId);
		this.Class3406_0.Remove(@class.offerId);
	}

	// Token: 0x0601031B RID: 66331 RVA: 0x0061A09C File Offset: 0x0061829C
	public void RemoveOffer(Offer offer)
	{
		RagFairClass.Class3415 @class = new RagFairClass.Class3415();
		@class.RagFairClass = this;
		@class.offer = offer;
		this.method_20(@class.offer.Id, false);
		this.ISession.RagfairRemoveOffer(@class.offer.Id, new Callback(@class.method_0));
	}

	// Token: 0x0601031C RID: 66332 RVA: 0x0061A0F4 File Offset: 0x006182F4
	public void RenewOffer(Offer offer, bool priority, int renewTime)
	{
		RagFairClass.Class3416 @class = new RagFairClass.Class3416();
		@class.RagFairClass = this;
		@class.offer = offer;
		@class.oldEndTime = @class.offer.EndTime;
		@class.offer.EndTime = @class.oldEndTime.AddHours((double)renewTime);
		this.method_20(@class.offer.Id, false);
		this.method_14();
		this.ISession.RagfairRenewOffer(@class.offer.Id, priority, renewTime, new Callback(@class.method_0));
	}

	// Token: 0x0601031D RID: 66333 RVA: 0x002280F9 File Offset: 0x002262F9
	public void ReportOffer([NotNull] Offer offer, Callback callback)
	{
		if (offer.MemberType != EMemberCategory.Trader)
		{
			this.ISession.RagfairReportOffer(offer.IntId, callback);
		}
	}

	// Token: 0x0601031E RID: 66334 RVA: 0x00228116 File Offset: 0x00226316
	public void method_20(string offerId, bool value)
	{
		Action<IEnumerable<string>, bool> action = this.action_4;
		if (action == null)
		{
			return;
		}
		action(new string[]
		{
			offerId
		}, value);
	}

	// Token: 0x0601031F RID: 66335 RVA: 0x00228133 File Offset: 0x00226333
	public void method_21(IEnumerable<string> offerIds, bool value)
	{
		Action<IEnumerable<string>, bool> action = this.action_4;
		if (action == null)
		{
			return;
		}
		action(offerIds, value);
	}

	// Token: 0x06010320 RID: 66336 RVA: 0x0061A17C File Offset: 0x0061837C
	public void AddToWishList(string id)
	{
		EntityNodeClass entityNodeClass = this.HandbookClass.StructuredItems[id];
		if (entityNodeClass == null)
		{
			return;
		}
		EntityNodeClass value = entityNodeClass.CreateDummy(false);
		if (this.Wishlist.ContainsKey(id))
		{
			return;
		}
		this.Wishlist.Add(id, value);
		this.method_22();
		this.ForceNextUpdate = true;
	}

	// Token: 0x06010321 RID: 66337 RVA: 0x00228147 File Offset: 0x00226347
	public void RemoveFromWishList(string id)
	{
		this.Wishlist.Remove(id);
		this.method_22();
		this.ForceNextUpdate = true;
	}

	// Token: 0x06010322 RID: 66338 RVA: 0x0061A1D0 File Offset: 0x006183D0
	public void method_22()
	{
		List<FilterRule> list = this.Class3406_0.Keys.Where(new Func<FilterRule, bool>(RagFairClass.Class3407.class3407_0.method_21)).ToList<FilterRule>();
		for (int i = list.Count - 1; i >= 0; i--)
		{
			this.Class3406_0.Remove(list[i]);
		}
		this.LastSelectedIds[EViewListType.WishList] = (this.Wishlist.Any<KeyValuePair<string, EntityNodeClass>>() ? this.Wishlist.Last<KeyValuePair<string, EntityNodeClass>>().Key : string.Empty);
	}

	// Token: 0x06010323 RID: 66339 RVA: 0x0061A26C File Offset: 0x0061846C
	public void SetFilterRule(FilterRule rule, bool clear, bool updateCategories = true, RagFairClass.ESetFilterSource source = RagFairClass.ESetFilterSource.FilterWindow)
	{
		updateCategories &= string.IsNullOrEmpty(rule.FilterSearchId);
		if (rule.ViewListType != EViewListType.MyOffers && !this.ForceNextUpdate && this.FilterRule.Equals(rule) && !string.IsNullOrEmpty(rule.HandbookId) && string.IsNullOrEmpty(rule.FilterSearchId) && string.IsNullOrEmpty(rule.LinkedSearchId) && string.IsNullOrEmpty(rule.NeededSearchId) && rule.BuildItems.Count <= 0)
		{
			GClass854.LogRagfair("<color=red>filter rules are equal!</color>");
			return;
		}
		if (rule.Page > 0 && (this.CancellableFilters.IsActive(EFilterType.NeededSearch) || this.CancellableFilters.IsActive(EFilterType.LinkedSearch)))
		{
			rule.HandbookId = this.String_1;
		}
		if (!string.IsNullOrEmpty(rule.HandbookId) || !string.IsNullOrEmpty(rule.FilterSearchId) || !string.IsNullOrEmpty(rule.LinkedSearchId) || !string.IsNullOrEmpty(rule.NeededSearchId) || rule.OfferId > 0L)
		{
			this.LastSelectedIds[rule.ViewListType] = rule.HandbookId;
		}
		this.FilterRule_2 = this.FilterRule;
		this.ForceSetFilterRule(rule);
		Action<RagFairClass.ESetFilterSource, bool, bool> action = this.action_3;
		if (action == null)
		{
			return;
		}
		action(source, clear, updateCategories);
	}

	// Token: 0x06010324 RID: 66340 RVA: 0x0061A3BC File Offset: 0x006185BC
	public void method_23(EFilterType type, string name)
	{
		RagFairClass.Class3417 @class = new RagFairClass.Class3417();
		@class.RagFairClass = this;
		@class.type = type;
		GClass3940 gclass = new GClass3940(name, @class.type, new Action<GClass3940, bool>(@class.method_0));
		GClass3940 gclass2 = this.CancellableFilters.AllFilters.FirstOrDefault(new Func<GClass3940, bool>(@class.method_1));
		if (gclass2 == null)
		{
			EFilterType[] array = gclass.Type.RemoveOnAddTypes();
			for (int i = 0; i < array.Length; i++)
			{
				RagFairClass.Class3418 class2 = new RagFairClass.Class3418();
				class2.item = array[i];
				gclass2 = this.CancellableFilters.AllFilters.FirstOrDefault(new Func<GClass3940, bool>(class2.method_0));
				if (gclass2 != null)
				{
					this.RemoveCancellableFilter(gclass2, false);
				}
			}
		}
		else
		{
			this.RemoveCancellableFilter(gclass2, false);
		}
		this.CancellableFilters.AddFilter(gclass);
	}

	// Token: 0x06010325 RID: 66341 RVA: 0x0061A488 File Offset: 0x00618688
	public void RemoveCancellableFilter(GClass3940 filter, bool sendCallback)
	{
		EFilterType type = filter.Type;
		if (type == EFilterType.OfferId && sendCallback)
		{
			this.AddSearchesInRule(this.FilterRule, false);
		}
		EFilterType[] array = type.RemoveOnCancelTypes();
		if (array.Length != 0)
		{
			foreach (GClass3940 filter2 in array.Select(new Func<EFilterType, GClass3940>(this.method_34)).Where(new Func<GClass3940, bool>(RagFairClass.Class3407.class3407_0.method_22)))
			{
				this.CancellableFilters.RemoveFilter(filter2, false);
			}
		}
		this.CancellableFilters.RemoveFilter(filter, sendCallback);
	}

	// Token: 0x06010326 RID: 66342 RVA: 0x0061A540 File Offset: 0x00618740
	public void ApplyRule(EViewListType listType)
	{
		FilterRule rule;
		if (!this.Dictionary_2.TryGetValue(listType, out rule))
		{
			rule = this.method_3(listType);
		}
		this.AddSearchesInRule(rule, false);
	}

	// Token: 0x06010327 RID: 66343 RVA: 0x00228163 File Offset: 0x00226363
	public void ForceSetFilterRule(FilterRule newRule)
	{
		if (newRule.BuildItems == null)
		{
			newRule.BuildItems = new Dictionary<string, int>();
		}
		this.FilterRule = newRule;
	}

	// Token: 0x06010328 RID: 66344 RVA: 0x0061A570 File Offset: 0x00618770
	public void SaveRuleAsDefault()
	{
		FilterRule filterRule = this.FilterRule;
		filterRule.FilterSearchId = string.Empty;
		filterRule.NeededSearchId = string.Empty;
		filterRule.LinkedSearchId = string.Empty;
		filterRule.ClearBuildFilter();
		PlayerPrefs.SetString(this.method_2(filterRule.ViewListType), filterRule.ToJson(Array.Empty<JsonConverter>()));
	}

	// Token: 0x06010329 RID: 66345 RVA: 0x00228180 File Offset: 0x00226380
	public void ClearSavedFilters()
	{
		this.Dictionary_2.Clear();
	}

	// Token: 0x0601032A RID: 66346 RVA: 0x0022818D File Offset: 0x0022638D
	public void ExternalRagfairSearch([CanBeNull] GClass3943 search)
	{
		Action<GClass3943> action = this.action_7;
		if (action == null)
		{
			return;
		}
		action(search);
	}

	// Token: 0x0601032B RID: 66347 RVA: 0x0061A5CC File Offset: 0x006187CC
	public void SetSearch(GClass3943 search, bool sendBackendData)
	{
		EFilterType type = search.Type;
		EViewListType viewListType;
		if (type != EFilterType.BuildItems)
		{
			if (type - EFilterType.FilterSearch > 2)
			{
				viewListType = EViewListType.AllOffers;
			}
			else
			{
				viewListType = EViewListType.AllOffers;
				this.method_4(EViewListType.AllOffers);
			}
		}
		else
		{
			viewListType = EViewListType.WeaponBuild;
			this.method_4(EViewListType.WeaponBuild);
		}
		FilterRule filterRule;
		this.method_24(viewListType, new GClass3943[]
		{
			search
		}, sendBackendData, out filterRule);
	}

	// Token: 0x0601032C RID: 66348 RVA: 0x0061A618 File Offset: 0x00618818
	public void method_24(EViewListType viewListType, GClass3943[] searches, bool sendBackendData, out FilterRule newRule)
	{
		newRule = this.FilterRule;
		if (this.HandbookClass == null)
		{
			return;
		}
		if (searches.Length == 0)
		{
			return;
		}
		this.ClearCachedInfo();
		this.ForceNextUpdate = true;
		List<GClass3943> list = searches.Where(new Func<GClass3943, bool>(RagFairClass.Class3407.class3407_0.method_23)).ToList<GClass3943>();
		List<GClass3943> list2 = searches.Where(new Func<GClass3943, bool>(RagFairClass.Class3407.class3407_0.method_24)).ToList<GClass3943>();
		Dictionary<EFilterType, string> dictionary = new Dictionary<EFilterType, string>();
		newRule.Page = 0;
		newRule.OfferId = 0L;
		foreach (GClass3943 gclass in list)
		{
			RagFairClass.Class3420 @class = new RagFairClass.Class3420();
			@class.RagFairClass = this;
			@class.value = gclass.Value;
			string stringValue = gclass.StringValue;
			EFilterType type = gclass.Type;
			dictionary.Add(type, gclass.DisplayName());
			string str = "<color=green>Set</color> search with type [";
			string str2 = type.ToString();
			string str3 = "], value: ";
			object value = @class.value;
			GClass854.LogRagfair(str + str2 + str3 + ((value != null) ? value.ToString() : null));
			switch (type)
			{
			case EFilterType.OfferId:
			{
				RagFairClass.Class3421 class2 = new RagFairClass.Class3421();
				class2.class3420_0 = @class;
				class2.longId = 0L;
				string text = class2.class3420_0.value as string;
				if (text != null)
				{
					if (!long.TryParse(text, out class2.longId))
					{
						class2.longId = -1L;
					}
				}
				else if (class2.class3420_0.value is long)
				{
					long longId = (long)class2.class3420_0.value;
					class2.longId = longId;
				}
				if (class2.longId > 0L && !this.GettingOffers)
				{
					newRule.OfferId = class2.longId;
					newRule.ViewListType = EViewListType.AllOffers;
					this.ForceSetFilterRule(newRule);
					newRule.HandbookId = string.Empty;
					newRule.FilterSearchId = string.Empty;
					newRule.LinkedSearchId = string.Empty;
					newRule.NeededSearchId = string.Empty;
					newRule.ClearBuildFilter();
					class2.ruleToApply = this.FilterRule;
					this.ClearOffers();
					this.method_13(this.Offers, new Dictionary<string, int>());
					this.GettingOffers = true;
					Action<bool> action = this.action_6;
					if (action != null)
					{
						action(false);
					}
					this.ISession.FindById(class2.longId, new Callback<Offer>(class2.method_0));
				}
				else
				{
					newRule = this.FilterRule;
					newRule.OfferId = 0L;
					Action<Offer, object, bool> action2 = this.action_8;
					if (action2 == null)
					{
						return;
					}
					action2(null, class2.class3420_0.value, this.FilterRule.OfferId <= 0L);
					return;
				}
				break;
			}
			case EFilterType.BuildItems:
			{
				BuildItemSearchValue buildItemSearchValue = (BuildItemSearchValue)@class.value;
				newRule.HandbookId = "5b5f71a686f77447ed5636ab";
				newRule.BuildItems = buildItemSearchValue.BuildItems;
				newRule.BuildCount = buildItemSearchValue.BuildCount;
				newRule.BuildName = buildItemSearchValue.BuildName;
				newRule.FilterSearchId = string.Empty;
				newRule.LinkedSearchId = string.Empty;
				newRule.NeededSearchId = string.Empty;
				newRule.OfferId = 0L;
				break;
			}
			case EFilterType.FilterSearch:
			{
				EntityNodeClass entityNodeClass = this.HandbookClass[stringValue];
				if (entityNodeClass != null)
				{
					string id = entityNodeClass.Data.Id;
					newRule.HandbookId = id;
					newRule.FilterSearchId = id;
					newRule.LinkedSearchId = string.Empty;
					newRule.NeededSearchId = string.Empty;
					newRule.OfferId = 0L;
					newRule.ClearBuildFilter();
					newRule.ViewListType = EViewListType.AllOffers;
				}
				break;
			}
			case EFilterType.NeededSearch:
			{
				EntityNodeClass entityNodeClass2 = this.HandbookClass[stringValue];
				if (entityNodeClass2 != null)
				{
					newRule.HandbookId = string.Empty;
					newRule.FilterSearchId = string.Empty;
					newRule.NeededSearchId = entityNodeClass2.Data.Id;
					newRule.LinkedSearchId = string.Empty;
					newRule.OfferId = 0L;
					newRule.ClearBuildFilter();
					newRule.ViewListType = EViewListType.AllOffers;
				}
				break;
			}
			case EFilterType.LinkedSearch:
			{
				EntityNodeClass entityNodeClass3 = this.HandbookClass[stringValue];
				if (entityNodeClass3 != null)
				{
					newRule.HandbookId = string.Empty;
					newRule.FilterSearchId = string.Empty;
					newRule.LinkedSearchId = entityNodeClass3.Data.Id;
					newRule.NeededSearchId = string.Empty;
					newRule.OfferId = 0L;
					newRule.ClearBuildFilter();
					newRule.ViewListType = EViewListType.AllOffers;
				}
				break;
			}
			case EFilterType.Currency:
				newRule.CurrencyType = (int)@class.value;
				break;
			case EFilterType.PriceFrom:
				newRule.PriceFrom = (int)@class.value;
				break;
			case EFilterType.PriceTo:
				newRule.PriceTo = (int)@class.value;
				break;
			case EFilterType.QuantityFrom:
				newRule.QuantityFrom = (int)@class.value;
				break;
			case EFilterType.QuantityTo:
				newRule.QuantityTo = (int)@class.value;
				break;
			case EFilterType.ConditionFrom:
				newRule.ConditionFrom = (int)@class.value;
				break;
			case EFilterType.ConditionTo:
				newRule.ConditionTo = (int)@class.value;
				break;
			case EFilterType.OneHourExpiration:
				newRule.OneHourExpiration = ((int)@class.value > 0);
				break;
			case EFilterType.RemoveBartering:
				newRule.RemoveBartering = ((int)@class.value > 0);
				break;
			case EFilterType.OfferOwnerType:
				newRule.OfferOwnerType = (int)(this.Available ? @class.value : EOfferOwnerType.AnyOwnerType);
				break;
			case EFilterType.OnlyFunctional:
				newRule.OnlyFunctional = ((int)@class.value > 0);
				break;
			default:
				throw new ArgumentOutOfRangeException();
			}
		}
		foreach (KeyValuePair<EFilterType, string> keyValuePair in dictionary)
		{
			EFilterType efilterType;
			string text2;
			keyValuePair.Deconstruct(out efilterType, out text2);
			EFilterType type2 = efilterType;
			string name = text2;
			this.method_23(type2, name);
		}
		using (List<GClass3943>.Enumerator enumerator = list2.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				RagFairClass.Class3422 class3 = new RagFairClass.Class3422();
				class3.filter = enumerator.Current;
				GClass3940 gclass2 = this.CancellableFilters.FirstOrDefault(new Func<GClass3940, bool>(class3.method_0));
				if (gclass2 != null)
				{
					this.RemoveCancellableFilter(gclass2, false);
				}
				newRule = this.method_26(class3.filter.Type, newRule, false, false);
			}
		}
		newRule.ViewListType = viewListType;
		this.method_25(newRule);
		if (sendBackendData)
		{
			this.SetFilterRule(newRule, true, true, RagFairClass.ESetFilterSource.FilterWindow);
			return;
		}
		this.ForceSetFilterRule(newRule);
	}

	// Token: 0x0601032D RID: 66349 RVA: 0x0061ADA0 File Offset: 0x00618FA0
	public void method_25(FilterRule rule)
	{
		EViewListType viewListType = rule.ViewListType;
		switch (viewListType)
		{
		case EViewListType.AllOffers:
		case EViewListType.WishList:
		case EViewListType.MyOffers:
		case EViewListType.WeaponBuild:
			this.Dictionary_2[viewListType] = rule;
			return;
		default:
			throw new ArgumentOutOfRangeException("ViewListType", viewListType, null);
		}
	}

	// Token: 0x0601032E RID: 66350 RVA: 0x0061ADF4 File Offset: 0x00618FF4
	public FilterRule method_26(EFilterType filterType, FilterRule resetRule, bool sendCallback, bool displayChange = true)
	{
		if (displayChange)
		{
			GClass854.LogRagfair("<color=Red>Remove</color> search with type [" + filterType.ToString() + "]");
		}
		this.ForceNextUpdate = true;
		resetRule.Page = 0;
		EFilterType[] source = filterType.RemoveOnAddTypes();
		if (source.Contains(EFilterType.FilterSearch))
		{
			resetRule.FilterSearchId = string.Empty;
		}
		if (source.Contains(EFilterType.LinkedSearch))
		{
			resetRule.LinkedSearchId = string.Empty;
		}
		if (source.Contains(EFilterType.NeededSearch))
		{
			resetRule.NeededSearchId = string.Empty;
		}
		if (source.Contains(EFilterType.BuildItems))
		{
			resetRule.ClearBuildFilter();
		}
		switch (filterType)
		{
		case EFilterType.OfferId:
		case EFilterType.NeededSearch:
		case EFilterType.LinkedSearch:
		{
			if (filterType == EFilterType.OfferId)
			{
				Action<Offer, object, bool> action = this.action_8;
				if (action != null)
				{
					action(null, string.Empty, true);
				}
				resetRule.OfferId = 0L;
				resetRule.HandbookId = string.Empty;
				if (!sendCallback)
				{
					return resetRule;
				}
			}
			GClass1625 gclass = null;
			switch (resetRule.ViewListType)
			{
			case EViewListType.WishList:
				if (string.IsNullOrEmpty(this.LastSelectedIds[resetRule.ViewListType]))
				{
					gclass = this.Wishlist;
				}
				break;
			case EViewListType.MyOffers:
				gclass = this.MyOffersFiltered.Nodes;
				break;
			case EViewListType.WeaponBuild:
				gclass = this.WeaponBuildsFiltered.Nodes;
				break;
			}
			if (gclass != null)
			{
				string text;
				EntityNodeClass entityNodeClass;
				gclass.OrderBy(new Func<KeyValuePair<string, EntityNodeClass>, int>(RagFairClass.Class3407.class3407_0.method_25)).ThenBy(new Func<KeyValuePair<string, EntityNodeClass>, string>(RagFairClass.Class3407.class3407_0.method_26)).LastOrDefault(new Func<KeyValuePair<string, EntityNodeClass>, bool>(RagFairClass.Class3407.class3407_0.method_27)).Deconstruct(out text, out entityNodeClass);
				string handbookId = text;
				if (entityNodeClass != null)
				{
					resetRule.HandbookId = handbookId;
					if (sendCallback)
					{
						this.SetFilterRule(resetRule, true, true, RagFairClass.ESetFilterSource.FilterWindow);
					}
					EViewListType viewListType = resetRule.ViewListType;
					if (viewListType != EViewListType.MyOffers)
					{
						if (viewListType == EViewListType.WeaponBuild)
						{
							this.method_8(EViewListType.WeaponBuild, this.WeaponBuildsFiltered, this.WeaponBuilds);
						}
					}
					else
					{
						this.method_8(EViewListType.MyOffers, this.MyOffersFiltered, this.List_0);
					}
					return resetRule;
				}
			}
			resetRule.HandbookId = this.LastSelectedIds[resetRule.ViewListType];
			if (sendCallback)
			{
				this.SetFilterRule(resetRule, true, true, RagFairClass.ESetFilterSource.FilterWindow);
			}
			return resetRule;
		}
		case EFilterType.BuildItems:
		{
			resetRule.ClearBuildFilter();
			resetRule.ViewListType = EViewListType.AllOffers;
			List<Offer> weaponBuilds = this.WeaponBuilds;
			if (weaponBuilds != null)
			{
				weaponBuilds.Clear();
			}
			GClass1632 weaponBuildsFiltered = this.WeaponBuildsFiltered;
			if (weaponBuildsFiltered != null)
			{
				weaponBuildsFiltered.Clear();
			}
			if (sendCallback)
			{
				this.SetFilterRule(resetRule, true, true, RagFairClass.ESetFilterSource.FilterWindow);
			}
			return resetRule;
		}
		case EFilterType.FilterSearch:
			resetRule.HandbookId = this.LastSelectedIds[resetRule.ViewListType];
			if (sendCallback)
			{
				this.SetFilterRule(resetRule, true, true, RagFairClass.ESetFilterSource.FilterWindow);
			}
			return resetRule;
		case EFilterType.Currency:
			resetRule.CurrencyType = 0;
			resetRule.PriceFrom = 0;
			resetRule.PriceTo = 0;
			break;
		case EFilterType.PriceFrom:
			resetRule.PriceFrom = 0;
			break;
		case EFilterType.PriceTo:
			resetRule.PriceTo = 0;
			break;
		case EFilterType.QuantityFrom:
			resetRule.QuantityFrom = 0;
			break;
		case EFilterType.QuantityTo:
			resetRule.QuantityTo = 0;
			break;
		case EFilterType.ConditionFrom:
			resetRule.ConditionFrom = 0;
			break;
		case EFilterType.ConditionTo:
			resetRule.ConditionTo = 100;
			break;
		case EFilterType.OneHourExpiration:
			resetRule.OneHourExpiration = false;
			break;
		case EFilterType.RemoveBartering:
			resetRule.RemoveBartering = false;
			break;
		case EFilterType.OfferOwnerType:
			resetRule.OfferOwnerType = 0;
			break;
		case EFilterType.OnlyFunctional:
			resetRule.OnlyFunctional = false;
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
		if (sendCallback)
		{
			this.SetFilterRule(resetRule, true, true, RagFairClass.ESetFilterSource.FilterWindow);
			this.method_25(resetRule);
		}
		return resetRule;
	}

	// Token: 0x0601032F RID: 66351 RVA: 0x002281A0 File Offset: 0x002263A0
	public void RefreshItemPrices()
	{
		this.ISession.RagfairGetPrices(new Callback<Dictionary<string, float>>(this.method_35));
	}

	// Token: 0x06010330 RID: 66352 RVA: 0x002281B9 File Offset: 0x002263B9
	public void ClearOffers()
	{
		this.Offers.Clear();
		this.WeaponBuilds.Clear();
		this.WeaponBuildsFiltered.Clear();
		this.List_0_1.Clear();
	}

	// Token: 0x06010331 RID: 66353 RVA: 0x0061B16C File Offset: 0x0061936C
	public bool CanUseForBarterExchange(Item item)
	{
		string text;
		return RagFairClass.CanUseForBarterExchange(item, out text);
	}

	// Token: 0x06010332 RID: 66354 RVA: 0x0061B184 File Offset: 0x00619384
	public int GetMaxOffersCount(float rating)
	{
		RagFairClass.Class3423 @class = new RagFairClass.Class3423();
		@class.rating = rating;
		RagfairSettingsClass.GClass1793 gclass = RagFairClass.Settings.maxActiveOfferCount.FirstOrDefault(new Func<RagfairSettingsClass.GClass1793, bool>(@class.method_0));
		if (gclass == null)
		{
			Debug.LogError("Offer is null somehow. Rating: " + @class.rating.ToString());
			return 1;
		}
		if ((this.Profile_0.Info.MemberCategory & EMemberCategory.Unheard) != EMemberCategory.Default)
		{
			return gclass.countForSpecialEditions;
		}
		return gclass.count;
	}

	// Token: 0x06010333 RID: 66355 RVA: 0x002281E7 File Offset: 0x002263E7
	public bool OfferAlreadyReported(long offerId)
	{
		return this.ISession.OfferAlreadyReported(offerId);
	}

	// Token: 0x06010334 RID: 66356 RVA: 0x002281F5 File Offset: 0x002263F5
	public static bool IsAddOffersTemporaryDisabled()
	{
		return EFTDateTimeClass.UniversalDateTimeFromUnixTime(RagFairClass.Settings.RagfairTurnOnTimestamp) > EFTDateTimeClass.UtcNow;
	}

	// Token: 0x06010335 RID: 66357 RVA: 0x0061B200 File Offset: 0x00619400
	public static string GetAddOffersTempDisabledText()
	{
		string arg = (EFTDateTimeClass.UniversalDateTimeFromUnixTime(RagFairClass.Settings.RagfairTurnOnTimestamp) - EFTDateTimeClass.UtcNow).RagfairDateFormatShort();
		return string.Format("Ragfair/AddOffersTemporaryDisabled{0}".Localized(null), arg);
	}

	// Token: 0x06010336 RID: 66358 RVA: 0x0061B240 File Offset: 0x00619440
	public void method_27(IEnumerable<Offer> offers)
	{
		BackendConfigSettingsClass.TradingGlobalSettings tradingSettings = Singleton<BackendConfigSettingsClass>.Instance.TradingSettings;
		float num = 1f;
		BackendConfigSettingsClass.TradingGlobalSettings.BuyRestrictionMaxBonusConfig buyRestrictionMaxBonusConfig;
		if (tradingSettings.BuyRestrictionMaxBonus.TryGetValue(this.ISession.Profile.Info.GameVersion, out buyRestrictionMaxBonusConfig))
		{
			num = buyRestrictionMaxBonusConfig.multiplier;
		}
		foreach (Offer offer in offers)
		{
			offer.BuyRestrictionMax = (int)((float)offer.BuyRestrictionMax * num);
		}
	}

	// Token: 0x06010338 RID: 66360 RVA: 0x0061B2CC File Offset: 0x006194CC
	[CompilerGenerated]
	public bool method_28(HandbookData category)
	{
		return category.Id == this.FilterRule.HandbookId;
	}

	// Token: 0x06010339 RID: 66361 RVA: 0x0022821C File Offset: 0x0022641C
	[CompilerGenerated]
	public void method_29(int x)
	{
		this.OffersPerPageCount = x;
	}

	// Token: 0x0601033A RID: 66362 RVA: 0x0061B2F4 File Offset: 0x006194F4
	[CompilerGenerated]
	public void method_30(NotificationAbstractClass arg)
	{
		RagFairClass.Class3408 @class = new RagFairClass.Class3408();
		@class.<offerSold>5__2 = (arg as GClass2533);
		if (@class.<offerSold>5__2 == null)
		{
			GClass2532 gclass = arg as GClass2532;
			if (gclass != null)
			{
				this.IsRatingGrowing = gclass.IsRatingGrowing;
				this.MyRating = gclass.Rating;
				return;
			}
			GClass2537 gclass2 = arg as GClass2537;
			if (gclass2 != null)
			{
				this.ISession.Profile.Info.AddBan(gclass2.BanType, gclass2.DateTime);
				GClass3752.RequestGlobalRedraw();
				this.method_15();
				this.List_0.Clear();
				return;
			}
			GClass2538 gclass3 = arg as GClass2538;
			if (gclass3 == null)
			{
				return;
			}
			this.ISession.Profile.Info.RemoveBan(gclass3.BanType);
			GClass3752.RequestGlobalRedraw();
		}
		else
		{
			Offer offer = this.List_0.FirstOrDefault(new Func<Offer, bool>(@class.method_0));
			if (offer != null)
			{
				int num = offer.Quantity - @class.<offerSold>5__2.Count;
				if (num <= 0 && offer.MemberType != EMemberCategory.Trader)
				{
					this.RemoveOfferFromList(@class.<offerSold>5__2.OfferId);
				}
				else
				{
					offer.Quantity = num;
				}
				this.OfferSold(offer, @class.<offerSold>5__2.Count, @class.<offerSold>5__2.HandbookId);
				return;
			}
		}
	}

	// Token: 0x0601033B RID: 66363 RVA: 0x00228225 File Offset: 0x00226425
	[CompilerGenerated]
	public void method_31(int _, int __)
	{
		this.method_1();
	}

	// Token: 0x0601033C RID: 66364 RVA: 0x0022822D File Offset: 0x0022642D
	[CompilerGenerated]
	public void method_32(EBanType banType)
	{
		if (banType == EBanType.RagFair)
		{
			this.method_1();
		}
	}

	// Token: 0x0601033D RID: 66365 RVA: 0x00228239 File Offset: 0x00226439
	[CompilerGenerated]
	public static void smethod_1(EFilterType type, int value, int defaultValue, ref RagFairClass.Struct1234 struct1234_0)
	{
		struct1234_0.ragfairSearches.Add(new GClass3943(type, value, defaultValue != value));
	}

	// Token: 0x0601033E RID: 66366 RVA: 0x00228259 File Offset: 0x00226459
	[CompilerGenerated]
	public static void smethod_2(EFilterType type, int value, ref RagFairClass.Struct1234 struct1234_0)
	{
		struct1234_0.ragfairSearches.Add(new GClass3943(type, value, false));
	}

	// Token: 0x0601033F RID: 66367 RVA: 0x00228273 File Offset: 0x00226473
	[CompilerGenerated]
	public bool method_33(IExchangeRequirement x)
	{
		return x.TemplateId != this.FilterRule.NeededSearchId;
	}

	// Token: 0x06010340 RID: 66368 RVA: 0x0061B430 File Offset: 0x00619630
	[CompilerGenerated]
	public GClass3940 method_34(EFilterType item)
	{
		RagFairClass.Class3419 @class = new RagFairClass.Class3419();
		@class.item = item;
		return this.CancellableFilters.AllFilters.FirstOrDefault(new Func<GClass3940, bool>(@class.method_0));
	}

	// Token: 0x06010341 RID: 66369 RVA: 0x0061B468 File Offset: 0x00619668
	[CompilerGenerated]
	public void method_35(Result<Dictionary<string, float>> prices)
	{
		if (!prices.Succeed)
		{
			Debug.LogError("Failed at getting prices");
			return;
		}
		foreach (KeyValuePair<string, float> keyValuePair in prices.Value)
		{
			EntityNodeClass entityNodeClass = this.HandbookClass[keyValuePair.Key];
			if (entityNodeClass != null)
			{
				entityNodeClass.Data.Price = keyValuePair.Value;
			}
		}
		Action<Dictionary<string, float>> action = this.action_10;
		if (action == null)
		{
			return;
		}
		action(prices.Value);
	}

	// Token: 0x0400C6BE RID: 50878
	[NonSerialized]
	public const string String_0 = "DefaultFilterRule";

	// Token: 0x0400C6BF RID: 50879
	public const string NOT_ENOUGH_MONEY_HEADER = "ragfair/Not enough money";

	// Token: 0x0400C6C0 RID: 50880
	[CompilerGenerated]
	[NonSerialized]
	public static RagfairSettingsClass RagfairSettingsClass;

	// Token: 0x0400C6C1 RID: 50881
	[CompilerGenerated]
	[NonSerialized]
	public static IconLoaderClass IconLoaderClass;

	// Token: 0x0400C6C2 RID: 50882
	[CompilerGenerated]
	private Action<Offer, bool> action_0;

	// Token: 0x0400C6C3 RID: 50883
	[CompilerGenerated]
	private Action action_1;

	// Token: 0x0400C6C4 RID: 50884
	[CompilerGenerated]
	private Action action_2;

	// Token: 0x0400C6C5 RID: 50885
	[CompilerGenerated]
	private Action<RagFairClass.ESetFilterSource, bool, bool> action_3;

	// Token: 0x0400C6C6 RID: 50886
	[CompilerGenerated]
	private Action<IEnumerable<string>, bool> action_4;

	// Token: 0x0400C6C7 RID: 50887
	[CompilerGenerated]
	private Action<Offer, int, string> action_5;

	// Token: 0x0400C6C8 RID: 50888
	[CompilerGenerated]
	private Action<bool> action_6;

	// Token: 0x0400C6C9 RID: 50889
	[CompilerGenerated]
	private Action<GClass3943> action_7;

	// Token: 0x0400C6CA RID: 50890
	[CompilerGenerated]
	private Action<Offer, object, bool> action_8;

	// Token: 0x0400C6CB RID: 50891
	[CompilerGenerated]
	private Action<float, bool> action_9;

	// Token: 0x0400C6CC RID: 50892
	[CompilerGenerated]
	private Action<Dictionary<string, float>> action_10;

	// Token: 0x0400C6CD RID: 50893
	[CompilerGenerated]
	private Action<string> action_11;

	// Token: 0x0400C6CE RID: 50894
	public readonly GClass3942 CancellableFilters = new GClass3942();

	// Token: 0x0400C6CF RID: 50895
	[NonSerialized]
	public Dictionary<EBackendErrorCode, string> Dictionary_0 = new Dictionary<EBackendErrorCode, string>
	{
		{
			EBackendErrorCode.BannedErrorCode,
			"You are banned"
		}
	};

	// Token: 0x0400C6D0 RID: 50896
	public readonly FilterRule DefaultFilterRule = new FilterRule
	{
		ViewListType = EViewListType.AllOffers,
		Page = 0,
		CurrencyType = 0,
		SortType = ESortType.Price,
		SortDirection = false,
		PriceFrom = 0,
		PriceTo = 0,
		QuantityFrom = 0,
		QuantityTo = 0,
		ConditionFrom = 0,
		ConditionTo = 100,
		OneHourExpiration = false,
		RemoveBartering = true,
		OfferOwnerType = 0,
		OnlyFunctional = true,
		HandbookId = string.Empty,
		FilterSearchId = string.Empty,
		LinkedSearchId = string.Empty,
		NeededSearchId = string.Empty,
		BuildItems = new Dictionary<string, int>(),
		BuildCount = 0
	};

	// Token: 0x0400C6D1 RID: 50897
	[NonSerialized]
	public FilterRule FilterRule_0 = new FilterRule
	{
		ViewListType = EViewListType.WeaponBuild,
		Page = 0,
		CurrencyType = 0,
		SortType = ESortType.Price,
		SortDirection = false,
		PriceFrom = 0,
		PriceTo = 0,
		QuantityFrom = 0,
		QuantityTo = 0,
		ConditionFrom = 0,
		ConditionTo = 100,
		OneHourExpiration = false,
		RemoveBartering = true,
		OfferOwnerType = 1,
		OnlyFunctional = true,
		HandbookId = string.Empty,
		FilterSearchId = string.Empty,
		LinkedSearchId = string.Empty,
		NeededSearchId = string.Empty,
		BuildItems = new Dictionary<string, int>(),
		BuildCount = 0
	};

	// Token: 0x0400C6D2 RID: 50898
	public readonly FilterRule WishListFilterRule = new FilterRule
	{
		ViewListType = EViewListType.WishList,
		Page = 0,
		CurrencyType = 0,
		SortType = ESortType.Price,
		SortDirection = false,
		PriceFrom = 0,
		PriceTo = 0,
		QuantityFrom = 0,
		QuantityTo = 0,
		ConditionFrom = 0,
		ConditionTo = 100,
		OneHourExpiration = false,
		RemoveBartering = false,
		OfferOwnerType = 0,
		OnlyFunctional = false,
		HandbookId = string.Empty,
		FilterSearchId = string.Empty,
		LinkedSearchId = string.Empty,
		NeededSearchId = string.Empty,
		BuildItems = new Dictionary<string, int>(),
		BuildCount = 0
	};

	// Token: 0x0400C6D3 RID: 50899
	[NonSerialized]
	public FilterRule FilterRule_1 = new FilterRule
	{
		ViewListType = EViewListType.MyOffers,
		Page = 0,
		CurrencyType = 0,
		SortType = ESortType.Price,
		SortDirection = false,
		PriceFrom = 0,
		PriceTo = 0,
		QuantityFrom = 0,
		QuantityTo = 0,
		ConditionFrom = 0,
		ConditionTo = 100,
		OneHourExpiration = false,
		RemoveBartering = false,
		OfferOwnerType = 0,
		OnlyFunctional = false,
		HandbookId = string.Empty,
		FilterSearchId = string.Empty,
		LinkedSearchId = string.Empty,
		NeededSearchId = string.Empty,
		BuildItems = new Dictionary<string, int>(),
		BuildCount = 0
	};

	// Token: 0x0400C6D4 RID: 50900
	[NonSerialized]
	public readonly OnEventClass<EViewListType> OnFilteredOffersCountChanged = new OnEventClass<EViewListType>();

	// Token: 0x0400C6D5 RID: 50901
	[NonSerialized]
	public readonly OnEventClass<RagFairClass.ERagFairStatus> OnStatusChanged = new OnEventClass<RagFairClass.ERagFairStatus>();

	// Token: 0x0400C6D6 RID: 50902
	[NonSerialized]
	public List<Offer> List_0_1 = new List<Offer>();

	// Token: 0x0400C6D7 RID: 50903
	[NonSerialized]
	public RagFairClass.Class3406 Class3406_0 = new RagFairClass.Class3406();

	// Token: 0x0400C6D8 RID: 50904
	[NonSerialized]
	public ISession ISession;

	// Token: 0x0400C6D9 RID: 50905
	[NonSerialized]
	public Dictionary<EViewListType, FilterRule> Dictionary_1;

	// Token: 0x0400C6DA RID: 50906
	[NonSerialized]
	public Dictionary<EViewListType, FilterRule> Dictionary_2 = GClass866<EViewListType>.GetDictWith<FilterRule>();

	// Token: 0x0400C6DB RID: 50907
	public GClass1632 Offers;

	// Token: 0x0400C6DC RID: 50908
	public GClass1632 MyOffersFiltered;

	// Token: 0x0400C6DD RID: 50909
	public GClass1632 WeaponBuildsFiltered;

	// Token: 0x0400C6DE RID: 50910
	public readonly Dictionary<EViewListType, string> LastSelectedIds = GClass866<EViewListType>.GetDictWith<string>();

	// Token: 0x0400C6DF RID: 50911
	public bool ForceNextUpdate;

	// Token: 0x0400C6E0 RID: 50912
	[NonSerialized]
	public Profile Profile_0;

	// Token: 0x0400C6E1 RID: 50913
	[NonSerialized]
	public HandbookClass HandbookClass;

	// Token: 0x0400C6E2 RID: 50914
	[NonSerialized]
	public FilterRule FilterRule_2;

	// Token: 0x0400C6E3 RID: 50915
	[NonSerialized]
	public string String_1;

	// Token: 0x0400C6E4 RID: 50916
	[NonSerialized]
	public GClass2067 Gclass2067_0;

	// Token: 0x0400C6E5 RID: 50917
	[NonSerialized]
	public CancellationTokenSource CancellationTokenSource_0;

	// Token: 0x0400C6E6 RID: 50918
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400C6E7 RID: 50919
	[CompilerGenerated]
	[NonSerialized]
	public RagFairClass.ERagFairStatus EragFairStatus_0;

	// Token: 0x0400C6E8 RID: 50920
	[CompilerGenerated]
	[NonSerialized]
	public int Int_1;

	// Token: 0x0400C6E9 RID: 50921
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400C6EA RID: 50922
	[CompilerGenerated]
	[NonSerialized]
	public List<Offer> List_1;

	// Token: 0x0400C6EB RID: 50923
	[CompilerGenerated]
	[NonSerialized]
	public GClass1625 Gclass1625_0;

	// Token: 0x0400C6EC RID: 50924
	[CompilerGenerated]
	[NonSerialized]
	public FilterRule FilterRule_3;

	// Token: 0x0400C6ED RID: 50925
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x0400C6EE RID: 50926
	[CompilerGenerated]
	[NonSerialized]
	public List<Offer> List_2;

	// Token: 0x0400C6EF RID: 50927
	[NonSerialized]
	public float Float_0;

	// Token: 0x020037BC RID: 14268
	public enum ERagFairStatus
	{
		// Token: 0x0401218F RID: 74127
		Available,
		// Token: 0x04012190 RID: 74128
		Disabled,
		// Token: 0x04012191 RID: 74129
		LevelCapped,
		// Token: 0x04012192 RID: 74130
		Banned
	}

	// Token: 0x020037BD RID: 14269
	public enum EUpdatePagesStatus
	{
		// Token: 0x04012194 RID: 74132
		Default,
		// Token: 0x04012195 RID: 74133
		DoNotUpdate = -1,
		// Token: 0x04012196 RID: 74134
		DoNotUpdateCached = -2
	}

	// Token: 0x020037BE RID: 14270
	public enum ESetFilterSource
	{
		// Token: 0x04012198 RID: 74136
		FilterWindow,
		// Token: 0x04012199 RID: 74137
		IdSelected
	}

	// Token: 0x020037BF RID: 14271
	public class Class3404
	{
		// Token: 0x170034FB RID: 13563
		// (get) Token: 0x060155BE RID: 87486 RVA: 0x0026054B File Offset: 0x0025E74B
		public List<Offer> OffersList { get; }

		// Token: 0x060155BF RID: 87487 RVA: 0x00260553 File Offset: 0x0025E753
		public Class3404(List<Offer> offers, Dictionary<string, int> categories)
		{
			this.OffersList = offers;
			this.Categories = categories;
		}

		// Token: 0x060155C0 RID: 87488 RVA: 0x00713878 File Offset: 0x00711A78
		public void TryRemove(string offerId)
		{
			RagFairClass.Class3404.Class3405 @class = new RagFairClass.Class3404.Class3405();
			@class.offerId = offerId;
			Offer offer = this.OffersList.FirstOrDefault(new Func<Offer, bool>(@class.method_0));
			if (offer != null)
			{
				this.OffersList.Remove(offer);
			}
		}

		// Token: 0x0401219A RID: 74138
		public readonly Dictionary<string, int> Categories;

		// Token: 0x0401219B RID: 74139
		[CompilerGenerated]
		[NonSerialized]
		public List<Offer> List_0;

		// Token: 0x02003AED RID: 15085
		[CompilerGenerated]
		public class Class3405
		{
			// Token: 0x06016224 RID: 90660 RVA: 0x00269EDA File Offset: 0x002680DA
			public bool method_0(Offer x)
			{
				return x.Id == this.offerId;
			}

			// Token: 0x04012D01 RID: 77057
			public string offerId;
		}
	}

	// Token: 0x020037C0 RID: 14272
	public class Class3406 : Dictionary<FilterRule, RagFairClass.Class3404>
	{
		// Token: 0x060155C1 RID: 87489 RVA: 0x007138BC File Offset: 0x00711ABC
		public void Remove(string offerId)
		{
			foreach (RagFairClass.Class3404 @class in base.Values)
			{
				@class.TryRemove(offerId);
			}
		}
	}

	// Token: 0x020037C1 RID: 14273
	[CompilerGenerated]
	[Serializable]
	public class Class3407
	{
		// Token: 0x060155C5 RID: 87493 RVA: 0x00260585 File Offset: 0x0025E785
		public float method_0(RagfairSettingsClass.GClass1793 x)
		{
			return x.from;
		}

		// Token: 0x060155C6 RID: 87494 RVA: 0x0026058D File Offset: 0x0025E78D
		public float method_1(RagfairSettingsClass.GClass1793 x)
		{
			return x.to;
		}

		// Token: 0x060155C7 RID: 87495 RVA: 0x00260595 File Offset: 0x0025E795
		public IEnumerable<EntityNodeClass> method_2(EntityNodeClass x)
		{
			return x.Children;
		}

		// Token: 0x060155C8 RID: 87496 RVA: 0x0026059D File Offset: 0x0025E79D
		public EntityNodeClass method_3(EntityNodeClass x)
		{
			return x.CreateDummy(false);
		}

		// Token: 0x060155C9 RID: 87497 RVA: 0x002605A6 File Offset: 0x0025E7A6
		public string method_4(EntityNodeClass x)
		{
			return x.Data.Id;
		}

		// Token: 0x060155CA RID: 87498 RVA: 0x002605B3 File Offset: 0x0025E7B3
		public EntityNodeClass method_5(EntityNodeClass x)
		{
			return x;
		}

		// Token: 0x060155CB RID: 87499 RVA: 0x002605B6 File Offset: 0x0025E7B6
		public bool method_6(Offer x)
		{
			return x.NotAvailable;
		}

		// Token: 0x060155CC RID: 87500 RVA: 0x002605BE File Offset: 0x0025E7BE
		public string method_7(Offer x)
		{
			return x.Id;
		}

		// Token: 0x060155CD RID: 87501 RVA: 0x002605C6 File Offset: 0x0025E7C6
		public string method_8(Offer x)
		{
			return x.Id;
		}

		// Token: 0x060155CE RID: 87502 RVA: 0x002605CE File Offset: 0x0025E7CE
		public bool method_9(Offer x)
		{
			return x.OnlyMoney;
		}

		// Token: 0x060155CF RID: 87503 RVA: 0x002605D6 File Offset: 0x0025E7D6
		public bool method_10(Offer x)
		{
			return x.OnlyMoney;
		}

		// Token: 0x060155D0 RID: 87504 RVA: 0x002605DE File Offset: 0x0025E7DE
		public string method_11(Offer x)
		{
			return x.Item.Name.Localized(null);
		}

		// Token: 0x060155D1 RID: 87505 RVA: 0x002605F1 File Offset: 0x0025E7F1
		public int method_12(Offer x)
		{
			return x.Quantity;
		}

		// Token: 0x060155D2 RID: 87506 RVA: 0x002605F9 File Offset: 0x0025E7F9
		public string method_13(Offer x)
		{
			return x.Item.Name.Localized(null);
		}

		// Token: 0x060155D3 RID: 87507 RVA: 0x0026060C File Offset: 0x0025E80C
		public int method_14(Offer x)
		{
			return x.Quantity;
		}

		// Token: 0x060155D4 RID: 87508 RVA: 0x00260614 File Offset: 0x0025E814
		public int method_15(Offer x)
		{
			return x.RequirementsCost;
		}

		// Token: 0x060155D5 RID: 87509 RVA: 0x0026061C File Offset: 0x0025E81C
		public int method_16(Offer x)
		{
			return x.RequirementsCost;
		}

		// Token: 0x060155D6 RID: 87510 RVA: 0x00260624 File Offset: 0x0025E824
		public DateTime method_17(Offer x)
		{
			return x.EndTime;
		}

		// Token: 0x060155D7 RID: 87511 RVA: 0x0026062C File Offset: 0x0025E82C
		public DateTime method_18(Offer x)
		{
			return x.EndTime;
		}

		// Token: 0x060155D8 RID: 87512 RVA: 0x00260634 File Offset: 0x0025E834
		public IEnumerable<EntityNodeClass> method_19(EntityNodeClass x)
		{
			return x.Children;
		}

		// Token: 0x060155D9 RID: 87513 RVA: 0x0026063C File Offset: 0x0025E83C
		public string method_20(GClass2362 x)
		{
			return x.Exchangeable.Id;
		}

		// Token: 0x060155DA RID: 87514 RVA: 0x00260649 File Offset: 0x0025E849
		public bool method_21(FilterRule key)
		{
			return key.ViewListType == EViewListType.WishList;
		}

		// Token: 0x060155DB RID: 87515 RVA: 0x00260654 File Offset: 0x0025E854
		public bool method_22(GClass3940 foundFilter)
		{
			return foundFilter != null;
		}

		// Token: 0x060155DC RID: 87516 RVA: 0x0026065A File Offset: 0x0025E85A
		public bool method_23(GClass3943 search)
		{
			return search.Add;
		}

		// Token: 0x060155DD RID: 87517 RVA: 0x00260662 File Offset: 0x0025E862
		public bool method_24(GClass3943 search)
		{
			return !search.Add;
		}

		// Token: 0x060155DE RID: 87518 RVA: 0x0026066D File Offset: 0x0025E86D
		public int method_25(KeyValuePair<string, EntityNodeClass> x)
		{
			return x.Value.Data.Order;
		}

		// Token: 0x060155DF RID: 87519 RVA: 0x00260680 File Offset: 0x0025E880
		public string method_26(KeyValuePair<string, EntityNodeClass> x)
		{
			return x.Value.Data.Name;
		}

		// Token: 0x060155E0 RID: 87520 RVA: 0x00260693 File Offset: 0x0025E893
		public bool method_27(KeyValuePair<string, EntityNodeClass> x)
		{
			return x.Value.Count > 0;
		}

		// Token: 0x0401219C RID: 74140
		public static readonly RagFairClass.Class3407 class3407_0 = new RagFairClass.Class3407();

		// Token: 0x0401219D RID: 74141
		public static Func<RagfairSettingsClass.GClass1793, float> func_0;

		// Token: 0x0401219E RID: 74142
		public static Func<RagfairSettingsClass.GClass1793, float> func_1;

		// Token: 0x0401219F RID: 74143
		public static Func<EntityNodeClass, IEnumerable<EntityNodeClass>> func_2;

		// Token: 0x040121A0 RID: 74144
		public static Func<EntityNodeClass, EntityNodeClass> func_3;

		// Token: 0x040121A1 RID: 74145
		public static Func<EntityNodeClass, string> func_4;

		// Token: 0x040121A2 RID: 74146
		public static Func<EntityNodeClass, EntityNodeClass> func_5;

		// Token: 0x040121A3 RID: 74147
		public static Func<Offer, bool> func_6;

		// Token: 0x040121A4 RID: 74148
		public static Func<Offer, string> func_7;

		// Token: 0x040121A5 RID: 74149
		public static Func<Offer, string> func_8;

		// Token: 0x040121A6 RID: 74150
		public static Func<Offer, bool> func_9;

		// Token: 0x040121A7 RID: 74151
		public static Func<Offer, bool> func_10;

		// Token: 0x040121A8 RID: 74152
		public static Func<Offer, string> func_11;

		// Token: 0x040121A9 RID: 74153
		public static Func<Offer, int> func_12;

		// Token: 0x040121AA RID: 74154
		public static Func<Offer, string> func_13;

		// Token: 0x040121AB RID: 74155
		public static Func<Offer, int> func_14;

		// Token: 0x040121AC RID: 74156
		public static Func<Offer, int> func_15;

		// Token: 0x040121AD RID: 74157
		public static Func<Offer, int> func_16;

		// Token: 0x040121AE RID: 74158
		public static Func<Offer, DateTime> func_17;

		// Token: 0x040121AF RID: 74159
		public static Func<Offer, DateTime> func_18;

		// Token: 0x040121B0 RID: 74160
		public static Func<EntityNodeClass, IEnumerable<EntityNodeClass>> func_19;

		// Token: 0x040121B1 RID: 74161
		public static Func<GClass2362, string> func_20;

		// Token: 0x040121B2 RID: 74162
		public static Func<FilterRule, bool> func_21;

		// Token: 0x040121B3 RID: 74163
		public static Func<GClass3940, bool> func_22;

		// Token: 0x040121B4 RID: 74164
		public static Func<GClass3943, bool> func_23;

		// Token: 0x040121B5 RID: 74165
		public static Func<GClass3943, bool> func_24;

		// Token: 0x040121B6 RID: 74166
		public static Func<KeyValuePair<string, EntityNodeClass>, int> func_25;

		// Token: 0x040121B7 RID: 74167
		public static Func<KeyValuePair<string, EntityNodeClass>, string> func_26;

		// Token: 0x040121B8 RID: 74168
		public static Func<KeyValuePair<string, EntityNodeClass>, bool> func_27;
	}

	// Token: 0x020037C2 RID: 14274
	[CompilerGenerated]
	public class Class3408
	{
		// Token: 0x060155E2 RID: 87522 RVA: 0x002606AC File Offset: 0x0025E8AC
		public bool method_0(Offer x)
		{
			return x.Id == this.<offerSold>5__2.OfferId;
		}

		// Token: 0x040121B9 RID: 74169
		public GClass2533 <offerSold>5__2;
	}

	// Token: 0x020037C3 RID: 14275
	[CompilerGenerated]
	public class Class3409
	{
		// Token: 0x060155E4 RID: 87524 RVA: 0x00713910 File Offset: 0x00711B10
		public bool method_0(EntityNodeClass y)
		{
			return this.wishlist.ContainsKey(y.Data.Id) && this.RagFairClass.ISession.Profile.Examined(y.Data.Item);
		}

		// Token: 0x040121BA RID: 74170
		public IReadOnlyDictionary<MongoID, EWishlistGroup> wishlist;

		// Token: 0x040121BB RID: 74171
		public RagFairClass RagFairClass;
	}

	// Token: 0x020037C4 RID: 14276
	[CompilerGenerated]
	[StructLayout(LayoutKind.Auto)]
	public struct Struct1234
	{
		// Token: 0x040121BC RID: 74172
		public List<GClass3943> ragfairSearches;
	}

	// Token: 0x020037C5 RID: 14277
	[CompilerGenerated]
	public class Class3410
	{
		// Token: 0x060155E6 RID: 87526 RVA: 0x002606D4 File Offset: 0x0025E8D4
		public bool method_0(Offer x)
		{
			return x.Item.TemplateId == this.templateId;
		}

		// Token: 0x040121BD RID: 74173
		public string templateId;
	}

	// Token: 0x020037C6 RID: 14278
	[CompilerGenerated]
	public class Class3411
	{
		// Token: 0x060155E8 RID: 87528 RVA: 0x002606F9 File Offset: 0x0025E8F9
		public void method_0(Result<ItemMarketPrices> result)
		{
			if (result.Succeed)
			{
				this.prices(result.Value);
			}
		}

		// Token: 0x040121BE RID: 74174
		public Action<ItemMarketPrices> prices;
	}

	// Token: 0x020037C7 RID: 14279
	[CompilerGenerated]
	public class Class3412
	{
		// Token: 0x060155EA RID: 87530 RVA: 0x0026071E File Offset: 0x0025E91E
		public void method_0(IResult result)
		{
			this.RagFairClass.method_21(this.offerIds, true);
			Action action_ = this.RagFairClass.action_2;
			if (action_ != null)
			{
				action_();
			}
			this.taskSource.SetResult(result);
		}

		// Token: 0x040121BF RID: 74175
		public RagFairClass RagFairClass;

		// Token: 0x040121C0 RID: 74176
		public string[] offerIds;

		// Token: 0x040121C1 RID: 74177
		public TaskCompletionSource<IResult> taskSource;
	}

	// Token: 0x020037C8 RID: 14280
	[CompilerGenerated]
	public class Class3413
	{
		// Token: 0x060155EC RID: 87532 RVA: 0x0026075C File Offset: 0x0025E95C
		public void method_0(IResult result)
		{
			Action action_ = this.RagFairClass.action_2;
			if (action_ != null)
			{
				action_();
			}
			Action action = this.callback;
			if (action != null)
			{
				action();
			}
			if (result.Succeed)
			{
				this.RagFairClass.FilterMyOffers();
			}
		}

		// Token: 0x040121C2 RID: 74178
		public RagFairClass RagFairClass;

		// Token: 0x040121C3 RID: 74179
		public Action callback;
	}

	// Token: 0x020037C9 RID: 14281
	[CompilerGenerated]
	public class Class3414
	{
		// Token: 0x060155EE RID: 87534 RVA: 0x002607A0 File Offset: 0x0025E9A0
		public bool method_0(Offer x)
		{
			return x.Id == this.offerId;
		}

		// Token: 0x060155EF RID: 87535 RVA: 0x002607B3 File Offset: 0x0025E9B3
		public bool method_1(Offer x)
		{
			return x.Id == this.offerId;
		}

		// Token: 0x060155F0 RID: 87536 RVA: 0x002607C6 File Offset: 0x0025E9C6
		public bool method_2(Offer x)
		{
			return x.Id == this.offerId;
		}

		// Token: 0x040121C4 RID: 74180
		public string offerId;
	}

	// Token: 0x020037CA RID: 14282
	[CompilerGenerated]
	public class Class3415
	{
		// Token: 0x060155F2 RID: 87538 RVA: 0x002607E1 File Offset: 0x0025E9E1
		public void method_0(IResult result)
		{
			this.RagFairClass.method_20(this.offer.Id, true);
			Action action_ = this.RagFairClass.action_2;
			if (action_ != null)
			{
				action_();
			}
			this.RagFairClass.method_14();
		}

		// Token: 0x040121C5 RID: 74181
		public RagFairClass RagFairClass;

		// Token: 0x040121C6 RID: 74182
		public Offer offer;
	}

	// Token: 0x020037CB RID: 14283
	[CompilerGenerated]
	public class Class3416
	{
		// Token: 0x060155F4 RID: 87540 RVA: 0x0071395C File Offset: 0x00711B5C
		public void method_0(IResult result)
		{
			if (result.Succeed)
			{
				Action action_ = this.RagFairClass.action_2;
				if (action_ != null)
				{
					action_();
				}
			}
			else
			{
				this.offer.EndTime = this.oldEndTime;
				this.RagFairClass.method_14();
			}
			this.RagFairClass.method_20(this.offer.Id, true);
		}

		// Token: 0x040121C7 RID: 74183
		public RagFairClass RagFairClass;

		// Token: 0x040121C8 RID: 74184
		public Offer offer;

		// Token: 0x040121C9 RID: 74185
		public DateTime oldEndTime;
	}

	// Token: 0x020037CC RID: 14284
	[CompilerGenerated]
	public class Class3417
	{
		// Token: 0x060155F6 RID: 87542 RVA: 0x007139BC File Offset: 0x00711BBC
		public void method_0(GClass3940 filter, bool sendCallback)
		{
			FilterRule newRule = this.RagFairClass.method_26(filter.Type, this.RagFairClass.FilterRule, sendCallback, true);
			if (!sendCallback)
			{
				this.RagFairClass.ForceSetFilterRule(newRule);
			}
		}

		// Token: 0x060155F7 RID: 87543 RVA: 0x0026082B File Offset: 0x0025EA2B
		public bool method_1(GClass3940 x)
		{
			return x.Type == this.type;
		}

		// Token: 0x040121CA RID: 74186
		public RagFairClass RagFairClass;

		// Token: 0x040121CB RID: 74187
		public EFilterType type;
	}

	// Token: 0x020037CD RID: 14285
	[CompilerGenerated]
	public class Class3418
	{
		// Token: 0x060155F9 RID: 87545 RVA: 0x00260843 File Offset: 0x0025EA43
		public bool method_0(GClass3940 x)
		{
			return x.Type == this.item;
		}

		// Token: 0x040121CC RID: 74188
		public EFilterType item;
	}

	// Token: 0x020037CE RID: 14286
	[CompilerGenerated]
	public class Class3419
	{
		// Token: 0x060155FB RID: 87547 RVA: 0x0026085B File Offset: 0x0025EA5B
		public bool method_0(GClass3940 x)
		{
			return x.Type == this.item;
		}

		// Token: 0x040121CD RID: 74189
		public EFilterType item;
	}

	// Token: 0x020037CF RID: 14287
	[CompilerGenerated]
	public class Class3420
	{
		// Token: 0x060155FD RID: 87549 RVA: 0x007139F8 File Offset: 0x00711BF8
		public void method_0(Offer offer)
		{
			if (offer != null)
			{
				this.RagFairClass.ClearOffers();
				this.RagFairClass.Offers.Add(offer);
			}
			Action<Offer, object, bool> action_ = this.RagFairClass.action_8;
			if (action_ == null)
			{
				return;
			}
			action_(offer, this.value, false);
		}

		// Token: 0x040121CE RID: 74190
		public object value;

		// Token: 0x040121CF RID: 74191
		public RagFairClass RagFairClass;
	}

	// Token: 0x020037D0 RID: 14288
	[CompilerGenerated]
	public class Class3421
	{
		// Token: 0x060155FF RID: 87551 RVA: 0x00713A44 File Offset: 0x00711C44
		public void method_0(Result<Offer> result)
		{
			this.class3420_0.RagFairClass.GettingOffers = false;
			Action<bool> action_ = this.class3420_0.RagFairClass.action_6;
			if (action_ != null)
			{
				action_(true);
			}
			if (result.Succeed)
			{
				EntityNodeClass entityNodeClass = this.class3420_0.RagFairClass.HandbookClass[result.Value.Item.TemplateId];
				if (entityNodeClass != null)
				{
					string id = entityNodeClass.Data.Id;
					this.ruleToApply.HandbookId = id;
					this.ruleToApply.OfferId = this.longId;
					this.ruleToApply.ClearBuildFilter();
					this.class3420_0.RagFairClass.ForceSetFilterRule(this.ruleToApply);
					this.class3420_0.RagFairClass.method_13(this.class3420_0.RagFairClass.Offers, new Dictionary<string, int>
					{
						{
							id,
							1
						}
					});
				}
				this.class3420_0.method_0(result.Value);
				return;
			}
			this.ruleToApply.HandbookId = string.Empty;
			this.ruleToApply.OfferId = this.longId;
			this.ruleToApply.ClearBuildFilter();
			this.class3420_0.RagFairClass.ForceSetFilterRule(this.ruleToApply);
			this.class3420_0.method_0(null);
		}

		// Token: 0x040121D0 RID: 74192
		public long longId;

		// Token: 0x040121D1 RID: 74193
		public FilterRule ruleToApply;

		// Token: 0x040121D2 RID: 74194
		public RagFairClass.Class3420 class3420_0;
	}

	// Token: 0x020037D1 RID: 14289
	[CompilerGenerated]
	public class Class3422
	{
		// Token: 0x06015601 RID: 87553 RVA: 0x00260883 File Offset: 0x0025EA83
		public bool method_0(GClass3940 x)
		{
			return this.filter.Type == x.Type;
		}

		// Token: 0x040121D3 RID: 74195
		public GClass3943 filter;
	}

	// Token: 0x020037D2 RID: 14290
	[CompilerGenerated]
	public class Class3423
	{
		// Token: 0x06015603 RID: 87555 RVA: 0x002608A0 File Offset: 0x0025EAA0
		public bool method_0(RagfairSettingsClass.GClass1793 x)
		{
			return this.rating >= x.from && this.rating < x.to;
		}

		// Token: 0x040121D4 RID: 74196
		public float rating;
	}
}
