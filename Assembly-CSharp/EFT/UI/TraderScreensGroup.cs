using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.HealthSystem;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI.Screens;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI
{
	// Token: 0x02001F1B RID: 7963
	[UsedImplicitly]
	public class TraderScreensGroup : EftScreen<TraderScreensGroup.GClass3888, TraderScreensGroup>, IOnItemAdded, GInterface179, IOnItemRemoved, GInterface186
	{
		// Token: 0x17002932 RID: 10546
		// (get) Token: 0x0600F532 RID: 62770 RVA: 0x0021D155 File Offset: 0x0021B355
		// (set) Token: 0x0600F533 RID: 62771 RVA: 0x0021D15D File Offset: 0x0021B35D
		public TraderScreensGroup.ETraderMode ETraderMode_0
		{
			get
			{
				return this.etraderMode_0;
			}
			set
			{
				if (this.etraderMode_0 == value)
				{
					return;
				}
				this.etraderMode_0 = value;
				this.itemUiContext_0.CloseAllWindows();
			}
		}

		// Token: 0x17002933 RID: 10547
		// (get) Token: 0x0600F534 RID: 62772 RVA: 0x0021D17B File Offset: 0x0021B37B
		public InventoryController InventoryController_0
		{
			get
			{
				return this.gclass3888_0.StashController;
			}
		}

		// Token: 0x17002934 RID: 10548
		// (get) Token: 0x0600F535 RID: 62773 RVA: 0x0021D188 File Offset: 0x0021B388
		// (set) Token: 0x0600F536 RID: 62774 RVA: 0x0021D190 File Offset: 0x0021B390
		public TraderClass TraderClass { get; set; }

		// Token: 0x17002935 RID: 10549
		// (get) Token: 0x0600F537 RID: 62775 RVA: 0x0021D199 File Offset: 0x0021B399
		public IEnumerable<TraderClass> IEnumerable_0
		{
			get
			{
				return this.gclass3888_0.TradersList;
			}
		}

		// Token: 0x17002936 RID: 10550
		// (get) Token: 0x0600F538 RID: 62776 RVA: 0x0021D1A6 File Offset: 0x0021B3A6
		public Profile Profile_0
		{
			get
			{
				return this.gclass3888_0.Profile;
			}
		}

		// Token: 0x17002937 RID: 10551
		// (get) Token: 0x0600F539 RID: 62777 RVA: 0x0021D1B3 File Offset: 0x0021B3B3
		public AbstractQuestControllerClass AbstractQuestControllerClass
		{
			get
			{
				return this.gclass3888_0.QuestController;
			}
		}

		// Token: 0x17002938 RID: 10552
		// (get) Token: 0x0600F53A RID: 62778 RVA: 0x0021D1C0 File Offset: 0x0021B3C0
		public AbstractAchievementControllerClass AbstractAchievementControllerClass
		{
			get
			{
				return this.gclass3888_0.AchievementsController;
			}
		}

		// Token: 0x17002939 RID: 10553
		// (get) Token: 0x0600F53B RID: 62779 RVA: 0x0021D1CD File Offset: 0x0021B3CD
		public ISession ISession
		{
			get
			{
				return this.gclass3888_0.Session;
			}
		}

		// Token: 0x1700293A RID: 10554
		// (get) Token: 0x0600F53C RID: 62780 RVA: 0x0021D1DA File Offset: 0x0021B3DA
		public IHealthController IHealthController_0
		{
			get
			{
				return this.gclass3888_0.HealthController;
			}
		}

		// Token: 0x0600F53D RID: 62781 RVA: 0x005E742C File Offset: 0x005E562C
		[UsedImplicitly]
		public void Awake()
		{
			this._closeButton.OnClick.AddListener(new UnityAction(this.method_11));
			this.gclass3808_0 = new GClass3808(new Tab[]
			{
				this._tradingTab,
				this._tasksTab,
				this._servicesTab
			}, this._tradingTab, true);
			this._alpha.SetActive(false);
		}

		// Token: 0x0600F53E RID: 62782 RVA: 0x005E7494 File Offset: 0x005E5694
		public override void Show(TraderScreensGroup.GClass3888 controller)
		{
			TraderScreensGroup.Class3121 @class = new TraderScreensGroup.Class3121();
			@class.traderScreensGroup_0 = this;
			this.ShowGameObject(false);
			this.gclass3888_0 = controller;
			this.itemUiContext_0 = ItemUiContext.Instance;
			this.ETraderMode_0 = TraderScreensGroup.ETraderMode.Trade;
			if (controller.Trader != null)
			{
				this.TraderClass = controller.Trader;
			}
			if (this.TraderClass == null)
			{
				this.TraderClass = controller.TradersList.First<TraderClass>();
			}
			this.method_7();
			if (this._underlay != null)
			{
				this._underlay.SetActive(controller.UseUnderlay);
			}
			this.ISession.OnSessionError += this.method_8;
			@class.captchaHandler = this.itemUiContext_0.ShowCaptchaHandler();
			@class.captchaHandler.Activate();
			this.UI.AddDisposable(new Action(@class.method_0));
			this._tradingTab.Init(new GClass3807<TraderDealScreen>(this._traderDealScreen, new Action<TraderDealScreen>(@class.method_1), null));
			this._tasksTab.Init(new GClass3807<QuestsScreen>(this._questsScreen, new Action<QuestsScreen>(@class.method_3), null));
			this._servicesTab.Init(new GClass3807<ServicesScreen>(this._servicesScreen, new Action<ServicesScreen>(@class.method_4), null));
			this.InventoryController_0.RegisterView(this);
			this.method_4();
			this.method_6(this.TraderClass);
		}

		// Token: 0x0600F53F RID: 62783 RVA: 0x005E75F4 File Offset: 0x005E57F4
		public void method_3(TraderScreensGroup.ETraderMode mode)
		{
			this.gclass3808_0.TryHide();
			if (mode == TraderScreensGroup.ETraderMode.Trade)
			{
				this.gclass3808_0.Show(this._tradingTab, true);
			}
			if (mode == TraderScreensGroup.ETraderMode.Tasks)
			{
				this.gclass3808_0.Show(this._tasksTab, true);
			}
			if (mode == TraderScreensGroup.ETraderMode.Services)
			{
				this.gclass3808_0.Show(this._servicesTab, true);
			}
		}

		// Token: 0x0600F540 RID: 62784 RVA: 0x005E7650 File Offset: 0x005E5850
		public void method_4()
		{
			for (int i = 0; i < this.IEnumerable_0.Count<TraderClass>(); i++)
			{
				TraderScreensGroup.Class3123 @class = new TraderScreensGroup.Class3123();
				@class.traderScreensGroup_0 = this;
				@class.nextTrader = this.IEnumerable_0.ElementAt(i);
				TraderCard traderCard;
				if (this.list_1.Count < i)
				{
					traderCard = this.list_1[i];
				}
				else
				{
					traderCard = UnityEngine.Object.Instantiate<TraderCard>(this._traderCardPrefab, this._traderCardsContainer, false);
					this.list_1.Add(traderCard);
				}
				traderCard.Show(@class.nextTrader.Info, this.AbstractQuestControllerClass, this._traderTooltip);
				traderCard.SetCardState(this.TraderClass.Info);
				this.UI.SubscribeEvent(traderCard.OnClick, new Action(@class.method_0));
				this.UI.AddDisposable<TraderCard>(traderCard);
			}
		}

		// Token: 0x0600F541 RID: 62785 RVA: 0x005E772C File Offset: 0x005E592C
		public void method_5()
		{
			if (this.TraderClass == null)
			{
				return;
			}
			this.TraderClass.Info.OnStandingChanged -= this.method_10;
			this.TraderClass.Info.OnSalesSumChanged -= this.method_10;
			this.TraderClass.Info.OnLoyaltyChanged -= this.method_9;
		}

		// Token: 0x0600F542 RID: 62786 RVA: 0x005E7798 File Offset: 0x005E5998
		public void method_6(TraderClass nextSelected)
		{
			if (!nextSelected.Info.Available)
			{
				return;
			}
			this.method_5();
			this.TraderClass = nextSelected;
			this.method_7();
			TraderAssortmentControllerClass currentAssortment = this.TraderClass.CurrentAssortment;
			if (currentAssortment != null)
			{
				currentAssortment.ClearSellItems();
			}
			if (!this.TraderClass.AssortmentLoading && !this.TraderClass.AssortmentUpdateTimeout)
			{
				this.TraderClass.RefreshAssortment(true, false).HandleExceptions();
			}
			this._playerPanel.Set(this.Profile_0, this.TraderClass.Info);
			foreach (TraderCard traderCard in this.list_1)
			{
				if (traderCard.gameObject.activeSelf)
				{
					traderCard.SetCardState(nextSelected.Info);
				}
			}
			this.TraderClass.Info.OnStandingChanged += this.method_10;
			this.TraderClass.Info.OnSalesSumChanged += this.method_10;
			this.TraderClass.Info.OnLoyaltyChanged += this.method_9;
			bool flag = this._servicesScreen.CheckAvailableServices(this.TraderClass, this.ISession.SessionMode);
			CanvasGroup component = this._servicesTab.GetComponent<CanvasGroup>();
			if (component != null)
			{
				component.alpha = (flag ? 1f : 0.3f);
				this._servicesTab.Interactable = (component.interactable = flag);
			}
			if (this.ETraderMode_0 == TraderScreensGroup.ETraderMode.Services && !flag)
			{
				this.ETraderMode_0 = TraderScreensGroup.ETraderMode.Trade;
			}
			this.method_3(this.ETraderMode_0);
		}

		// Token: 0x0600F543 RID: 62787 RVA: 0x005E7950 File Offset: 0x005E5B50
		public void method_7()
		{
			this.itemUiContext_0.Configure(this.InventoryController_0, this.Profile_0, this.ISession, this.ISession.InsuranceCompany, this.TraderClass, null, new CompoundItem[]
			{
				this.InventoryController_0.Inventory.Stash
			}, EItemUiContextType.TraderScreen, ECursorResult.ShowCursor, null, null, null);
		}

		// Token: 0x0600F544 RID: 62788 RVA: 0x0021D1E7 File Offset: 0x0021B3E7
		public void method_8(EBackendErrorCode errorCode, string errorMessage)
		{
			if (errorCode == EBackendErrorCode.TraderDisabled)
			{
				this.TraderClass.Info.SetDisabled(true);
				CurrentScreenSingletonClass.Instance.TryReturnToRootScreen();
			}
		}

		// Token: 0x0600F545 RID: 62789 RVA: 0x0021D20D File Offset: 0x0021B40D
		public void OnRefreshItem(GEventArgs18 eventArgs)
		{
			if (eventArgs.Item is MoneyItemClass)
			{
				this._playerPanel.Set(this.Profile_0, this.TraderClass.Info);
			}
		}

		// Token: 0x0600F546 RID: 62790 RVA: 0x0021D238 File Offset: 0x0021B438
		public void OnItemAdded(GEventArgs2 eventArgs)
		{
			if (eventArgs.Item is MoneyItemClass)
			{
				this._playerPanel.Set(this.Profile_0, this.TraderClass.Info);
			}
		}

		// Token: 0x0600F547 RID: 62791 RVA: 0x0021D263 File Offset: 0x0021B463
		public void OnItemRemoved(GEventArgs3 eventArgs)
		{
			if (eventArgs.Item is MoneyItemClass)
			{
				this._playerPanel.Set(this.Profile_0, this.TraderClass.Info);
			}
		}

		// Token: 0x0600F548 RID: 62792 RVA: 0x0021D28E File Offset: 0x0021B48E
		public void method_9()
		{
			this.TraderClass.RefreshAssortment(false, true).HandleExceptions();
			this._playerPanel.Set(this.Profile_0, this.TraderClass.Info);
		}

		// Token: 0x0600F549 RID: 62793 RVA: 0x0021D2BE File Offset: 0x0021B4BE
		public void method_10()
		{
			this._playerPanel.UpdateStats(this.TraderClass.Info);
		}

		// Token: 0x0600F54A RID: 62794 RVA: 0x0021D2D6 File Offset: 0x0021B4D6
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (command.IsCommand(ECommand.Escape))
			{
				Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.MenuEscape);
				this.ScreenController.CloseScreen();
			}
			return InputNode.GetDefaultBlockResult(command);
		}

		// Token: 0x0600F54B RID: 62795 RVA: 0x0021D2FF File Offset: 0x0021B4FF
		public override void TranslateAxes(ref float[] axes)
		{
			axes = null;
		}

		// Token: 0x0600F54C RID: 62796 RVA: 0x0021D304 File Offset: 0x0021B504
		public override ECursorResult ShouldLockCursor()
		{
			return ECursorResult.ShowCursor;
		}

		// Token: 0x0600F54D RID: 62797 RVA: 0x005E79AC File Offset: 0x005E5BAC
		public override void Close()
		{
			this.method_5();
			this.TraderClass = null;
			this.gclass3808_0.TryHide();
			this.InventoryController_0.UnregisterView(this);
			this._traderDealScreen.FullClose();
			this._traderTooltip.Hide();
			base.Close();
		}

		// Token: 0x0600F54E RID: 62798 RVA: 0x0021D307 File Offset: 0x0021B507
		public override void OnDestroy()
		{
			CurrentScreenSingletonClass.Instance.ReleaseScreen<TraderScreensGroup.GClass3888, TraderScreensGroup>(EEftScreenType.Trader, this);
			base.OnDestroy();
		}

		// Token: 0x0600F550 RID: 62800 RVA: 0x0021D32F File Offset: 0x0021B52F
		[CompilerGenerated]
		public void method_11()
		{
			this.ScreenController.CloseScreen();
		}

		// Token: 0x0400BC08 RID: 48136
		[SerializeField]
		private DefaultUIButton _closeButton;

		// Token: 0x0400BC09 RID: 48137
		[SerializeField]
		private Tab _tradingTab;

		// Token: 0x0400BC0A RID: 48138
		[SerializeField]
		private Tab _tasksTab;

		// Token: 0x0400BC0B RID: 48139
		[SerializeField]
		private Tab _servicesTab;

		// Token: 0x0400BC0C RID: 48140
		[SerializeField]
		private TraderDealScreen _traderDealScreen;

		// Token: 0x0400BC0D RID: 48141
		[SerializeField]
		private QuestsScreen _questsScreen;

		// Token: 0x0400BC0E RID: 48142
		[SerializeField]
		private ServicesScreen _servicesScreen;

		// Token: 0x0400BC0F RID: 48143
		[SerializeField]
		private Transform _traderCardsContainer;

		// Token: 0x0400BC10 RID: 48144
		[SerializeField]
		private TradingPlayerPanel _playerPanel;

		// Token: 0x0400BC11 RID: 48145
		[SerializeField]
		private TraderCard _traderCardPrefab;

		// Token: 0x0400BC12 RID: 48146
		[SerializeField]
		private GameObject _alpha;

		// Token: 0x0400BC13 RID: 48147
		[SerializeField]
		private TraderTooltip _traderTooltip;

		// Token: 0x0400BC14 RID: 48148
		[SerializeField]
		private GameObject _underlay;

		// Token: 0x0400BC15 RID: 48149
		private ItemUiContext itemUiContext_0;

		// Token: 0x0400BC16 RID: 48150
		private GClass3808 gclass3808_0;

		// Token: 0x0400BC17 RID: 48151
		private TraderScreensGroup.GClass3888 gclass3888_0;

		// Token: 0x0400BC18 RID: 48152
		private readonly List<TraderCard> list_1 = new List<TraderCard>();

		// Token: 0x0400BC19 RID: 48153
		private ETradeMode etradeMode_0;

		// Token: 0x0400BC1A RID: 48154
		private TraderScreensGroup.ETraderMode etraderMode_0;

		// Token: 0x0400BC1B RID: 48155
		[CompilerGenerated]
		private TraderClass traderClass;

		// Token: 0x02003622 RID: 13858
		public enum ETraderMode
		{
			// Token: 0x04011C4D RID: 72781
			Trade,
			// Token: 0x04011C4E RID: 72782
			Tasks,
			// Token: 0x04011C4F RID: 72783
			Services
		}

		// Token: 0x02003623 RID: 13859
		public class GClass3889 : TraderScreensGroup.GClass3888
		{
			// Token: 0x06015078 RID: 86136 RVA: 0x007080FC File Offset: 0x007062FC
			public GClass3889(TraderClass trader, IEnumerable<TraderClass> tradersList, Profile profile, InventoryController stashController, IHealthController healthController, AbstractQuestControllerClass questController, AbstractAchievementControllerClass achievementsController, ISession session) : base(trader, tradersList, profile, stashController, healthController, questController, achievementsController, session)
			{
			}

			// Token: 0x17003463 RID: 13411
			// (get) Token: 0x06015079 RID: 86137 RVA: 0x0025C8C9 File Offset: 0x0025AAC9
			public override bool UseUnderlay
			{
				get
				{
					return true;
				}
			}
		}

		// Token: 0x02003624 RID: 13860
		public class GClass3888 : CurrentScreenSingletonClass.GClass3861<TraderScreensGroup.GClass3888, TraderScreensGroup>
		{
			// Token: 0x17003464 RID: 13412
			// (get) Token: 0x0601507A RID: 86138 RVA: 0x0025C8CC File Offset: 0x0025AACC
			public override EEftScreenType ScreenType
			{
				get
				{
					return EEftScreenType.Trader;
				}
			}

			// Token: 0x17003465 RID: 13413
			// (get) Token: 0x0601507B RID: 86139 RVA: 0x0025C8D0 File Offset: 0x0025AAD0
			// (set) Token: 0x0601507C RID: 86140 RVA: 0x0025C8D8 File Offset: 0x0025AAD8
			public TraderClass Trader { get; set; }

			// Token: 0x17003466 RID: 13414
			// (get) Token: 0x0601507D RID: 86141 RVA: 0x0025C8E1 File Offset: 0x0025AAE1
			public virtual bool UseUnderlay
			{
				get
				{
					return false;
				}
			}

			// Token: 0x0601507E RID: 86142 RVA: 0x0070811C File Offset: 0x0070631C
			public GClass3888([CanBeNull] TraderClass trader, IEnumerable<TraderClass> tradersList, Profile profile, InventoryController stashController, IHealthController healthController, AbstractQuestControllerClass questController, AbstractAchievementControllerClass achievementsController, ISession session)
			{
				this.Trader = trader;
				this.Profile = profile;
				this.TradersList = tradersList;
				this.StashController = stashController;
				this.HealthController = healthController;
				this.QuestController = questController;
				this.AchievementsController = achievementsController;
				this.Session = session;
			}

			// Token: 0x0601507F RID: 86143 RVA: 0x0025C8E4 File Offset: 0x0025AAE4
			public override void CloseAction(bool moveForward)
			{
				if (moveForward)
				{
					this.Trader = this.Gparam_0.TraderClass;
				}
				base.CloseAction(moveForward);
			}

			// Token: 0x04011C50 RID: 72784
			[CompilerGenerated]
			[NonSerialized]
			public TraderClass TraderClass;

			// Token: 0x04011C51 RID: 72785
			public readonly Profile Profile;

			// Token: 0x04011C52 RID: 72786
			public readonly InventoryController StashController;

			// Token: 0x04011C53 RID: 72787
			public readonly IHealthController HealthController;

			// Token: 0x04011C54 RID: 72788
			public readonly AbstractQuestControllerClass QuestController;

			// Token: 0x04011C55 RID: 72789
			public readonly AbstractAchievementControllerClass AchievementsController;

			// Token: 0x04011C56 RID: 72790
			public readonly ISession Session;

			// Token: 0x04011C57 RID: 72791
			public readonly IEnumerable<TraderClass> TradersList;
		}

		// Token: 0x02003625 RID: 13861
		[CompilerGenerated]
		public class Class3121
		{
			// Token: 0x06015081 RID: 86145 RVA: 0x0025C909 File Offset: 0x0025AB09
			public void method_0()
			{
				this.traderScreensGroup_0.ISession.OnSessionError -= this.traderScreensGroup_0.method_8;
				this.captchaHandler.Deactivate();
				this.captchaHandler.Close();
			}

			// Token: 0x06015082 RID: 86146 RVA: 0x0070816C File Offset: 0x0070636C
			public void method_1(TraderDealScreen dealScreen)
			{
				TraderScreensGroup.Class3122 @class = new TraderScreensGroup.Class3122();
				@class.class3121_0 = this;
				@class.dealScreen = dealScreen;
				this.traderScreensGroup_0.ETraderMode_0 = TraderScreensGroup.ETraderMode.Trade;
				@class.dealScreen.Show(this.traderScreensGroup_0.TraderClass, this.traderScreensGroup_0.Profile_0, this.traderScreensGroup_0.InventoryController_0, this.traderScreensGroup_0.etradeMode_0, this.traderScreensGroup_0.itemUiContext_0, this.traderScreensGroup_0.AbstractQuestControllerClass, this.traderScreensGroup_0.gclass3888_0.Session.Traders);
				@class.dealScreen.OnTradingModeChanged += this.method_2;
				this.traderScreensGroup_0.UI.AddDisposable(new Action(@class.method_0));
			}

			// Token: 0x06015083 RID: 86147 RVA: 0x0025C942 File Offset: 0x0025AB42
			public void method_2(ETradeMode mode)
			{
				this.traderScreensGroup_0.etradeMode_0 = mode;
			}

			// Token: 0x06015084 RID: 86148 RVA: 0x0025C950 File Offset: 0x0025AB50
			public void method_3(QuestsScreen questsScreen)
			{
				this.traderScreensGroup_0.ETraderMode_0 = TraderScreensGroup.ETraderMode.Tasks;
				questsScreen.Show(this.traderScreensGroup_0.ISession, this.traderScreensGroup_0.InventoryController_0, this.traderScreensGroup_0.AbstractQuestControllerClass, this.traderScreensGroup_0.TraderClass);
			}

			// Token: 0x06015085 RID: 86149 RVA: 0x00708230 File Offset: 0x00706430
			public void method_4(ServicesScreen servicesScreen)
			{
				this.traderScreensGroup_0.ETraderMode_0 = TraderScreensGroup.ETraderMode.Services;
				servicesScreen.Show(this.traderScreensGroup_0.TraderClass, this.traderScreensGroup_0.Profile_0, this.traderScreensGroup_0.InventoryController_0, this.traderScreensGroup_0.IHealthController_0, this.traderScreensGroup_0.AbstractQuestControllerClass.Quests, this.traderScreensGroup_0.AbstractAchievementControllerClass.AchievementsBook, this.traderScreensGroup_0.itemUiContext_0, this.traderScreensGroup_0.ISession);
			}

			// Token: 0x04011C58 RID: 72792
			public TraderScreensGroup traderScreensGroup_0;

			// Token: 0x04011C59 RID: 72793
			public CaptchaHandler captchaHandler;
		}

		// Token: 0x02003626 RID: 13862
		[CompilerGenerated]
		public class Class3122
		{
			// Token: 0x06015087 RID: 86151 RVA: 0x0025C998 File Offset: 0x0025AB98
			public void method_0()
			{
				this.dealScreen.OnTradingModeChanged -= this.class3121_0.method_2;
			}

			// Token: 0x04011C5A RID: 72794
			public TraderDealScreen dealScreen;

			// Token: 0x04011C5B RID: 72795
			public TraderScreensGroup.Class3121 class3121_0;
		}

		// Token: 0x02003627 RID: 13863
		[CompilerGenerated]
		public class Class3123
		{
			// Token: 0x06015089 RID: 86153 RVA: 0x0025C9BE File Offset: 0x0025ABBE
			public void method_0()
			{
				if (this.traderScreensGroup_0.TraderClass != this.nextTrader)
				{
					this.traderScreensGroup_0.method_6(this.nextTrader);
				}
			}

			// Token: 0x04011C5C RID: 72796
			public TraderClass nextTrader;

			// Token: 0x04011C5D RID: 72797
			public TraderScreensGroup traderScreensGroup_0;
		}
	}
}
