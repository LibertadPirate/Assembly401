using System;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.HealthSystem;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI.Ragfair;
using EFT.UI.Screens;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI
{
	// Token: 0x02001F20 RID: 7968
	public class TradingScreen : EftScreen<TradingScreen.GClass3890, TradingScreen>
	{
		// Token: 0x0600F56A RID: 62826 RVA: 0x005E8460 File Offset: 0x005E6660
		public override void Show(TradingScreen.GClass3890 controller)
		{
			this.Show(controller.Session, controller.HealthController, controller.InventoryController, controller.QuestController, controller.AchievementsController, controller.Session.Profile, controller.RagfairSearch, controller.Tab);
		}

		// Token: 0x0600F56B RID: 62827 RVA: 0x005E84A8 File Offset: 0x005E66A8
		public void Awake()
		{
			CurrentScreenSingletonClass.Instance.RegisterScreen<TraderScreensGroup.GClass3888, TraderScreensGroup>(EEftScreenType.Trader, this.TraderScreensGroup);
			this._children.Add(this._merchantsList);
			this._children.Add(this._ragfairScreen);
			this._exitButton.OnClick.AddListener(new UnityAction(this.method_11));
			if (this.gclass3817_0 == null)
			{
				this.gclass3817_0 = new GClass3817(this._merchantsList, this._merchantsToggle.SpawnedObject, new Action(this.method_4));
			}
			if (this.gclass3817_1 == null)
			{
				this.gclass3817_1 = new GClass3817(this._ragfairScreen, this._ragfairToggle.SpawnedObject, new Action(this.method_3));
			}
			this._merchantsToggle.SpawnedObject.onValueChanged.AddListener(new UnityAction<bool>(this.method_12));
			this._ragfairToggle.SpawnedObject.onValueChanged.AddListener(new UnityAction<bool>(this.method_13));
		}

		// Token: 0x0600F56C RID: 62828 RVA: 0x005E85A8 File Offset: 0x005E67A8
		public void method_3()
		{
			CompoundItem[] lootItems = new CompoundItem[]
			{
				this.inventoryController_0.Inventory.Stash
			};
			this._ragfairScreen.Show(this.profile_0, this.inventoryController_0, lootItems, this.ihealthController_0, this.iSession, this.gclass3943_0);
		}

		// Token: 0x0600F56D RID: 62829 RVA: 0x005E85FC File Offset: 0x005E67FC
		public void method_4()
		{
			this._merchantsList.Show(this.iSession.Traders.Where(new Func<TraderClass, bool>(TradingScreen.Class3124.class3124_0.method_0)), this.abstractQuestControllerClass, this.abstractAchievementControllerClass, this.inventoryController_0, this.ihealthController_0, this.iSession, this.profile_0);
		}

		// Token: 0x0600F56E RID: 62830 RVA: 0x005E8668 File Offset: 0x005E6868
		public void Show(ISession session, IHealthController healthController, InventoryController inventoryController, AbstractQuestControllerClass questController, AbstractAchievementControllerClass achievementsController, Profile profile, GClass3943 ragfairSearch, TradingScreen.ETradingScreenTab tab)
		{
			this.iSession = session;
			this.ihealthController_0 = healthController;
			this.inventoryController_0 = inventoryController;
			this.abstractQuestControllerClass = questController;
			this.abstractAchievementControllerClass = achievementsController;
			this.profile_0 = profile;
			this.gclass3943_0 = ragfairSearch;
			bool flag;
			if ((flag = (tab == TradingScreen.ETradingScreenTab.FleaMarket)) && this.gclass3817_1 == null)
			{
				this.gclass3817_1 = new GClass3817(this._ragfairScreen, this._ragfairToggle.SpawnedObject, new Action(this.method_3));
			}
			this._ragfairToggle.ToggleSilently(flag);
			this._merchantsToggle.ToggleSilently(!flag);
			this.ragFairClass = this.iSession.RagFair;
			this.ShowGameObject(false);
			this._loader.SetActive(false);
			this.method_9(tab).Show();
			this.ragFairClass.CancellableFilters.ItemAdded += this.method_7;
			this.ragFairClass.CancellableFilters.ItemRemoved += this.method_8;
			this.UI.AddDisposable(this.ragFairClass.OnStatusChanged.Bind(new Action<RagFairClass.ERagFairStatus>(this.method_14), this.ragFairClass.Status));
		}

		// Token: 0x0600F56F RID: 62831 RVA: 0x005E879C File Offset: 0x005E699C
		public void method_5()
		{
			bool active;
			if (!(active = !this.ragFairClass.Disabled))
			{
				this._tooltipArea.SetMessageText(new Func<string>(this.ragFairClass.GetFormattedStatusDescription));
				this._ragfairToggle.ToggleSilently(false);
			}
			this._ragfairToggle.SetActive(active);
			this._ragfairLockIcon.SetActive(false);
		}

		// Token: 0x0600F570 RID: 62832 RVA: 0x005E87FC File Offset: 0x005E69FC
		[CanBeNull]
		public TraderPanel method_6(string traderId)
		{
			TradingScreen.Class3125 @class = new TradingScreen.Class3125();
			@class.traderId = traderId;
			return base.GetComponentsInChildren<TraderPanel>().FirstOrDefault(new Func<TraderPanel, bool>(@class.method_0));
		}

		// Token: 0x0600F571 RID: 62833 RVA: 0x0021D440 File Offset: 0x0021B640
		public void method_7(GClass3940 filter)
		{
			this.gclass3943_0 = null;
		}

		// Token: 0x0600F572 RID: 62834 RVA: 0x0021D449 File Offset: 0x0021B649
		public void method_8(GClass3940 filter)
		{
			if (this.gclass3943_0 == null)
			{
				return;
			}
			if (this.gclass3943_0.Type == filter.Type)
			{
				this.gclass3943_0 = null;
			}
		}

		// Token: 0x0600F573 RID: 62835 RVA: 0x0021D46E File Offset: 0x0021B66E
		public GClass3817 method_9(TradingScreen.ETradingScreenTab tabType)
		{
			if (tabType == TradingScreen.ETradingScreenTab.Merchants)
			{
				return this.gclass3817_0;
			}
			if (tabType == TradingScreen.ETradingScreenTab.FleaMarket)
			{
				return this.gclass3817_1;
			}
			return null;
		}

		// Token: 0x0600F574 RID: 62836 RVA: 0x005E8830 File Offset: 0x005E6A30
		public void method_10(TradingScreen.ETradingScreenTab tabType)
		{
			if (tabType == TradingScreen.ETradingScreenTab.Merchants)
			{
				new TradingScreen.GClass3891(this.ScreenController.Session, this.ScreenController.HealthController, this.ScreenController.InventoryController, this.ScreenController.QuestController, this.ScreenController.AchievementsController).ShowScreen(EScreenState.Queued);
				return;
			}
			if (tabType != TradingScreen.ETradingScreenTab.FleaMarket)
			{
				return;
			}
			new TradingScreen.GClass3892(this.ScreenController.Session, this.ScreenController.HealthController, this.ScreenController.InventoryController, this.ScreenController.QuestController, this.ScreenController.AchievementsController, this.ScreenController.RagfairSearch).ShowScreen(EScreenState.Queued);
		}

		// Token: 0x0600F575 RID: 62837 RVA: 0x0021D487 File Offset: 0x0021B687
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (command.IsCommand(ECommand.Escape))
			{
				Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.MenuEscape);
				this.ScreenController.CloseScreen();
				return InputNode.ETranslateResult.BlockAll;
			}
			return InputNode.GetDefaultBlockResult(command);
		}

		// Token: 0x0600F576 RID: 62838 RVA: 0x0021D4B2 File Offset: 0x0021B6B2
		public override void TranslateAxes(ref float[] axes)
		{
			axes = null;
		}

		// Token: 0x0600F577 RID: 62839 RVA: 0x0021D4B7 File Offset: 0x0021B6B7
		public override ECursorResult ShouldLockCursor()
		{
			return ECursorResult.ShowCursor;
		}

		// Token: 0x0600F578 RID: 62840 RVA: 0x005E88D8 File Offset: 0x005E6AD8
		public override void Close()
		{
			if (this._merchantsList.gameObject.activeSelf)
			{
				this._merchantsList.Close();
			}
			if (this._ragfairScreen.gameObject.activeSelf)
			{
				this._ragfairScreen.Close();
			}
			if (this.ragFairClass != null)
			{
				this.ragFairClass.CancellableFilters.ItemAdded -= this.method_7;
				this.ragFairClass.CancellableFilters.ItemRemoved -= this.method_8;
			}
			base.Close();
			this._merchantsToggle.ToggleSilently(false);
			this._ragfairToggle.ToggleSilently(false);
		}

		// Token: 0x0600F57A RID: 62842 RVA: 0x0021D4C2 File Offset: 0x0021B6C2
		[CompilerGenerated]
		public void method_11()
		{
			this.ScreenController.CloseScreen();
		}

		// Token: 0x0600F57B RID: 62843 RVA: 0x0021D4CF File Offset: 0x0021B6CF
		[CompilerGenerated]
		public void method_12(bool arg)
		{
			if (arg)
			{
				this.method_10(TradingScreen.ETradingScreenTab.Merchants);
			}
		}

		// Token: 0x0600F57C RID: 62844 RVA: 0x0021D4DB File Offset: 0x0021B6DB
		[CompilerGenerated]
		public void method_13(bool arg)
		{
			if (arg)
			{
				this.method_10(TradingScreen.ETradingScreenTab.FleaMarket);
			}
		}

		// Token: 0x0600F57D RID: 62845 RVA: 0x0021D4E7 File Offset: 0x0021B6E7
		[CompilerGenerated]
		public void method_14(RagFairClass.ERagFairStatus status)
		{
			this.method_5();
		}

		// Token: 0x0400BC4E RID: 48206
		[SerializeField]
		private DefaultUIButton _exitButton;

		// Token: 0x0400BC4F RID: 48207
		[SerializeField]
		private UIAnimatedToggleSpawner _merchantsToggle;

		// Token: 0x0400BC50 RID: 48208
		[SerializeField]
		private UIAnimatedToggleSpawner _ragfairToggle;

		// Token: 0x0400BC51 RID: 48209
		[SerializeField]
		private GameObject _ragfairLockIcon;

		// Token: 0x0400BC52 RID: 48210
		[SerializeField]
		private MerchantsList _merchantsList;

		// Token: 0x0400BC53 RID: 48211
		[SerializeField]
		private RagfairScreen _ragfairScreen;

		// Token: 0x0400BC54 RID: 48212
		[SerializeField]
		private HoverTooltipArea _tooltipArea;

		// Token: 0x0400BC55 RID: 48213
		[SerializeField]
		private GameObject _loader;

		// Token: 0x0400BC56 RID: 48214
		[SerializeField]
		public TraderScreensGroup TraderScreensGroup;

		// Token: 0x0400BC57 RID: 48215
		private ISession iSession;

		// Token: 0x0400BC58 RID: 48216
		private IHealthController ihealthController_0;

		// Token: 0x0400BC59 RID: 48217
		private InventoryController inventoryController_0;

		// Token: 0x0400BC5A RID: 48218
		private AbstractQuestControllerClass abstractQuestControllerClass;

		// Token: 0x0400BC5B RID: 48219
		private AbstractAchievementControllerClass abstractAchievementControllerClass;

		// Token: 0x0400BC5C RID: 48220
		private Profile profile_0;

		// Token: 0x0400BC5D RID: 48221
		private RagFairClass ragFairClass;

		// Token: 0x0400BC5E RID: 48222
		private GClass3943 gclass3943_0;

		// Token: 0x0400BC5F RID: 48223
		private GClass3817 gclass3817_0;

		// Token: 0x0400BC60 RID: 48224
		private GClass3817 gclass3817_1;

		// Token: 0x0400BC61 RID: 48225
		private DateTime dateTime_0;

		// Token: 0x02003628 RID: 13864
		public enum ETradingScreenTab
		{
			// Token: 0x04011C5F RID: 72799
			Merchants = 1,
			// Token: 0x04011C60 RID: 72800
			FleaMarket
		}

		// Token: 0x02003629 RID: 13865
		public abstract class GClass3890 : CurrentScreenSingletonClass.GClass3861<TradingScreen.GClass3890, TradingScreen>
		{
			// Token: 0x17003467 RID: 13415
			// (get) Token: 0x0601508A RID: 86154
			public abstract TradingScreen.ETradingScreenTab Tab { get; }

			// Token: 0x17003468 RID: 13416
			// (get) Token: 0x0601508B RID: 86155 RVA: 0x0025C9E4 File Offset: 0x0025ABE4
			public override EStateSwitcher MenuChatBarVisibility
			{
				get
				{
					return EStateSwitcher.Enabled;
				}
			}

			// Token: 0x17003469 RID: 13417
			// (get) Token: 0x0601508C RID: 86156 RVA: 0x0025C9E7 File Offset: 0x0025ABE7
			public override EStateSwitcher TaskBarButtonsAvailability
			{
				get
				{
					return EStateSwitcher.Enabled;
				}
			}

			// Token: 0x0601508D RID: 86157 RVA: 0x0025C9EA File Offset: 0x0025ABEA
			public GClass3890(ISession session, IHealthController healthController, InventoryController inventoryController, AbstractQuestControllerClass questController, AbstractAchievementControllerClass achievementsController, GClass3943 ragfairSearch)
			{
				this.Session = session;
				this.HealthController = healthController;
				this.InventoryController = inventoryController;
				this.QuestController = questController;
				this.AchievementsController = achievementsController;
				this.RagfairSearch = ragfairSearch;
			}

			// Token: 0x04011C61 RID: 72801
			public readonly ISession Session;

			// Token: 0x04011C62 RID: 72802
			public readonly IHealthController HealthController;

			// Token: 0x04011C63 RID: 72803
			public readonly InventoryController InventoryController;

			// Token: 0x04011C64 RID: 72804
			public readonly AbstractQuestControllerClass QuestController;

			// Token: 0x04011C65 RID: 72805
			public readonly AbstractAchievementControllerClass AchievementsController;

			// Token: 0x04011C66 RID: 72806
			public readonly GClass3943 RagfairSearch;
		}

		// Token: 0x0200362A RID: 13866
		public class GClass3891 : TradingScreen.GClass3890
		{
			// Token: 0x1700346A RID: 13418
			// (get) Token: 0x0601508E RID: 86158 RVA: 0x0025CA1F File Offset: 0x0025AC1F
			public override EEftScreenType ScreenType
			{
				get
				{
					return EEftScreenType.Traders;
				}
			}

			// Token: 0x1700346B RID: 13419
			// (get) Token: 0x0601508F RID: 86159 RVA: 0x0025CA23 File Offset: 0x0025AC23
			public override TradingScreen.ETradingScreenTab Tab
			{
				get
				{
					return TradingScreen.ETradingScreenTab.Merchants;
				}
			}

			// Token: 0x06015090 RID: 86160 RVA: 0x0025CA26 File Offset: 0x0025AC26
			public GClass3891(ISession session, IHealthController healthController, InventoryController inventoryController, AbstractQuestControllerClass questController, AbstractAchievementControllerClass achievementsController) : base(session, healthController, inventoryController, questController, achievementsController, null)
			{
			}
		}

		// Token: 0x0200362B RID: 13867
		public class GClass3892 : TradingScreen.GClass3890
		{
			// Token: 0x1700346C RID: 13420
			// (get) Token: 0x06015091 RID: 86161 RVA: 0x0025CA36 File Offset: 0x0025AC36
			public override EEftScreenType ScreenType
			{
				get
				{
					return EEftScreenType.FleaMarket;
				}
			}

			// Token: 0x1700346D RID: 13421
			// (get) Token: 0x06015092 RID: 86162 RVA: 0x0025CA3A File Offset: 0x0025AC3A
			public override TradingScreen.ETradingScreenTab Tab
			{
				get
				{
					return TradingScreen.ETradingScreenTab.FleaMarket;
				}
			}

			// Token: 0x06015093 RID: 86163 RVA: 0x0025CA3D File Offset: 0x0025AC3D
			public GClass3892(ISession session, IHealthController healthController, InventoryController inventoryController, AbstractQuestControllerClass questController, AbstractAchievementControllerClass achievementsController, GClass3943 ragfairSearch) : base(session, healthController, inventoryController, questController, achievementsController, ragfairSearch)
			{
			}
		}

		// Token: 0x0200362C RID: 13868
		[CompilerGenerated]
		[Serializable]
		public class Class3124
		{
			// Token: 0x06015096 RID: 86166 RVA: 0x0025CA62 File Offset: 0x0025AC62
			public bool method_0(TraderClass trader)
			{
				return !trader.Settings.AvailableInRaid;
			}

			// Token: 0x04011C67 RID: 72807
			public static readonly TradingScreen.Class3124 class3124_0 = new TradingScreen.Class3124();

			// Token: 0x04011C68 RID: 72808
			public static Func<TraderClass, bool> func_0;
		}

		// Token: 0x0200362D RID: 13869
		[CompilerGenerated]
		public class Class3125
		{
			// Token: 0x06015098 RID: 86168 RVA: 0x0025CA7A File Offset: 0x0025AC7A
			public bool method_0(TraderPanel e)
			{
				return e.TraderId.Equals(this.traderId);
			}

			// Token: 0x04011C69 RID: 72809
			public string traderId;
		}
	}
}
