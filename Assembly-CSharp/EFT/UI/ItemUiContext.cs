using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Bsg.GameSettings;
using ChatShared;
using Comfort.Common;
using Diz.Binding;
using EFT.Communications;
using EFT.Customization;
using EFT.HealthSystem;
using EFT.Hideout;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.InventoryLogic.Operations;
using EFT.UI.Builds;
using EFT.UI.DragAndDrop;
using EFT.UI.Insurance;
using EFT.UI.Ragfair;
using EFT.UI.Screens;
using EFT.UI.WeaponModding;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001E48 RID: 7752
	[UsedImplicitly]
	public class ItemUiContext : UIInputNode
	{
		// Token: 0x140003DE RID: 990
		// (add) Token: 0x0600EE08 RID: 60936 RVA: 0x005C9214 File Offset: 0x005C7414
		// (remove) Token: 0x0600EE09 RID: 60937 RVA: 0x005C924C File Offset: 0x005C744C
		public event Action<IEffect> OnEffectsChange
		{
			[CompilerGenerated]
			add
			{
				Action<IEffect> action = this.action_0;
				Action<IEffect> action2;
				do
				{
					action2 = action;
					Action<IEffect> value2 = (Action<IEffect>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<IEffect>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<IEffect> action = this.action_0;
				Action<IEffect> action2;
				do
				{
					action2 = action;
					Action<IEffect> value2 = (Action<IEffect>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<IEffect>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x140003DF RID: 991
		// (add) Token: 0x0600EE0A RID: 60938 RVA: 0x005C9284 File Offset: 0x005C7484
		// (remove) Token: 0x0600EE0B RID: 60939 RVA: 0x005C92BC File Offset: 0x005C74BC
		public event Action<bool> OnInventoryLocked
		{
			[CompilerGenerated]
			add
			{
				Action<bool> action = this.action_1;
				Action<bool> action2;
				do
				{
					action2 = action;
					Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<bool>>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<bool> action = this.action_1;
				Action<bool> action2;
				do
				{
					action2 = action;
					Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<bool>>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x170028A4 RID: 10404
		// (get) Token: 0x0600EE0C RID: 60940 RVA: 0x00217902 File Offset: 0x00215B02
		// (set) Token: 0x0600EE0D RID: 60941 RVA: 0x00217909 File Offset: 0x00215B09
		public static ItemUiContext Instance { get; set; }

		// Token: 0x170028A5 RID: 10405
		// (get) Token: 0x0600EE0E RID: 60942 RVA: 0x00217911 File Offset: 0x00215B11
		public RectTransform ContextMenuArea
		{
			get
			{
				return this._contextMenuArea;
			}
		}

		// Token: 0x170028A6 RID: 10406
		// (get) Token: 0x0600EE0F RID: 60943 RVA: 0x00217919 File Offset: 0x00215B19
		// (set) Token: 0x0600EE10 RID: 60944 RVA: 0x00217921 File Offset: 0x00215B21
		public ContextInteractionSwitcherClass ContextInteractionsSwitcher { get; set; }

		// Token: 0x170028A7 RID: 10407
		// (get) Token: 0x0600EE11 RID: 60945 RVA: 0x0021792A File Offset: 0x00215B2A
		// (set) Token: 0x0600EE12 RID: 60946 RVA: 0x00217932 File Offset: 0x00215B32
		public ISession Session { get; set; }

		// Token: 0x170028A8 RID: 10408
		// (get) Token: 0x0600EE13 RID: 60947 RVA: 0x0021793B File Offset: 0x00215B3B
		// (set) Token: 0x0600EE14 RID: 60948 RVA: 0x00217943 File Offset: 0x00215B43
		public IBackEndSession ClientSession { get; set; }

		// Token: 0x170028A9 RID: 10409
		// (get) Token: 0x0600EE15 RID: 60949 RVA: 0x0021794C File Offset: 0x00215B4C
		// (set) Token: 0x0600EE16 RID: 60950 RVA: 0x00217954 File Offset: 0x00215B54
		public EItemUiContextType ContextType { get; set; }

		// Token: 0x170028AA RID: 10410
		// (get) Token: 0x0600EE17 RID: 60951 RVA: 0x0021795D File Offset: 0x00215B5D
		public GClass2067 WishlistManager
		{
			get
			{
				return this.profile_0.WishlistManager;
			}
		}

		// Token: 0x170028AB RID: 10411
		// (get) Token: 0x0600EE18 RID: 60952 RVA: 0x0021796A File Offset: 0x00215B6A
		public bool SortAvailable
		{
			get
			{
				return this.ContextType == EItemUiContextType.InventoryScreen || this.ContextType == EItemUiContextType.ProfileEditor;
			}
		}

		// Token: 0x170028AC RID: 10412
		// (get) Token: 0x0600EE19 RID: 60953 RVA: 0x00217981 File Offset: 0x00215B81
		public SplitDialog SplitDialog
		{
			get
			{
				if (this.splitDialog_0 == null)
				{
					this.splitDialog_0 = UnityEngine.Object.Instantiate<SplitDialog>(this._splitDialogTemplate, this._infoWindowsContainer);
				}
				return this.splitDialog_0;
			}
		}

		// Token: 0x170028AD RID: 10413
		// (get) Token: 0x0600EE1A RID: 60954 RVA: 0x002179AE File Offset: 0x00215BAE
		// (set) Token: 0x0600EE1B RID: 60955 RVA: 0x002179B6 File Offset: 0x00215BB6
		public ItemContextAbstractClass ItemContextAbstractClass { get; set; }

		// Token: 0x170028AE RID: 10414
		// (get) Token: 0x0600EE1C RID: 60956 RVA: 0x002179BF File Offset: 0x00215BBF
		public SimpleContextMenu ContextMenu
		{
			get
			{
				return this._contextMenu;
			}
		}

		// Token: 0x170028AF RID: 10415
		// (get) Token: 0x0600EE1D RID: 60957 RVA: 0x002179C7 File Offset: 0x00215BC7
		public WeaponPreviewPool WeaponPreviewPool
		{
			get
			{
				return this._weaponPreviewPool;
			}
		}

		// Token: 0x170028B0 RID: 10416
		// (get) Token: 0x0600EE1E RID: 60958 RVA: 0x002179CF File Offset: 0x00215BCF
		public SimpleTooltip Tooltip
		{
			get
			{
				return this._simpleTooltip;
			}
		}

		// Token: 0x170028B1 RID: 10417
		// (get) Token: 0x0600EE1F RID: 60959 RVA: 0x002179D7 File Offset: 0x00215BD7
		public ItemTooltip ItemTooltip
		{
			get
			{
				return this._itemTooltip;
			}
		}

		// Token: 0x170028B2 RID: 10418
		// (get) Token: 0x0600EE20 RID: 60960 RVA: 0x002179DF File Offset: 0x00215BDF
		public PriceTooltip PriceTooltip
		{
			get
			{
				return this._priceTooltip;
			}
		}

		// Token: 0x170028B3 RID: 10419
		// (get) Token: 0x0600EE21 RID: 60961 RVA: 0x002179E7 File Offset: 0x00215BE7
		public ItemsListWindow ItemsListWindow
		{
			get
			{
				return this._itemsListWindow;
			}
		}

		// Token: 0x170028B4 RID: 10420
		// (get) Token: 0x0600EE22 RID: 60962 RVA: 0x002179EF File Offset: 0x00215BEF
		public SkillTooltip SkillTooltip
		{
			get
			{
				return this._skillTooltip;
			}
		}

		// Token: 0x170028B5 RID: 10421
		// (get) Token: 0x0600EE23 RID: 60963 RVA: 0x002179F7 File Offset: 0x00215BF7
		public CustomizationOfferTooltip CustomizationOfferTooltip
		{
			get
			{
				return this._customizationOfferTooltip;
			}
		}

		// Token: 0x170028B6 RID: 10422
		// (get) Token: 0x0600EE24 RID: 60964 RVA: 0x002179FF File Offset: 0x00215BFF
		public MasteringTooltip MasteringTooltip
		{
			get
			{
				return this._masteringTooltip;
			}
		}

		// Token: 0x170028B7 RID: 10423
		// (get) Token: 0x0600EE25 RID: 60965 RVA: 0x00217A07 File Offset: 0x00215C07
		public MultiLineTooltip MultiLineTooltip
		{
			get
			{
				return this._multiLineTooltip;
			}
		}

		// Token: 0x170028B8 RID: 10424
		// (get) Token: 0x0600EE26 RID: 60966 RVA: 0x00217A0F File Offset: 0x00215C0F
		public CompoundTooltip CompoundTooltip
		{
			get
			{
				return this._compoundTooltip;
			}
		}

		// Token: 0x170028B9 RID: 10425
		// (get) Token: 0x0600EE27 RID: 60967 RVA: 0x00217A17 File Offset: 0x00215C17
		public TaskRewardsTooltip TaskRewardsTooltip
		{
			get
			{
				return this._taskRewardsTooltip;
			}
		}

		// Token: 0x170028BA RID: 10426
		// (get) Token: 0x0600EE28 RID: 60968 RVA: 0x00217A1F File Offset: 0x00215C1F
		public TaskConditionsTooltip TaskConditionsTooltip
		{
			get
			{
				return this._taskConditionsTooltip;
			}
		}

		// Token: 0x170028BB RID: 10427
		// (get) Token: 0x0600EE29 RID: 60969 RVA: 0x00217A27 File Offset: 0x00215C27
		public AchievementGlobalProgressTooltip AchievementGlobalProgressTooltip
		{
			get
			{
				return this._achievementGlobalProgressTooltip;
			}
		}

		// Token: 0x170028BC RID: 10428
		// (get) Token: 0x0600EE2A RID: 60970 RVA: 0x00217A2F File Offset: 0x00215C2F
		public HandoverExchangeableItemsWindow HandoverItemsWindow
		{
			get
			{
				return this._handoverItemsWindow;
			}
		}

		// Token: 0x170028BD RID: 10429
		// (get) Token: 0x0600EE2B RID: 60971 RVA: 0x00217A37 File Offset: 0x00215C37
		public HandoverQuestItemsWindow HandoverQuestItemsWindow
		{
			get
			{
				return this._handoverQuestItemsWindow;
			}
		}

		// Token: 0x170028BE RID: 10430
		// (get) Token: 0x0600EE2C RID: 60972 RVA: 0x00217A3F File Offset: 0x00215C3F
		public bool MessageWindowActive
		{
			get
			{
				return this._messageWindow.gameObject.activeSelf;
			}
		}

		// Token: 0x170028BF RID: 10431
		// (get) Token: 0x0600EE2D RID: 60973 RVA: 0x00217A51 File Offset: 0x00215C51
		public bool Boolean_0
		{
			get
			{
				return this._scrolledMessageWindow.gameObject.activeSelf;
			}
		}

		// Token: 0x170028C0 RID: 10432
		// (get) Token: 0x0600EE2E RID: 60974 RVA: 0x00217A63 File Offset: 0x00215C63
		public HandbookClass HandbookClass
		{
			get
			{
				return Singleton<HandbookClass>.Instance;
			}
		}

		// Token: 0x170028C1 RID: 10433
		// (get) Token: 0x0600EE2F RID: 60975 RVA: 0x00217A6A File Offset: 0x00215C6A
		public SharedGameSettingsClass SharedGameSettingsClass
		{
			get
			{
				return Singleton<SharedGameSettingsClass>.Instance;
			}
		}

		// Token: 0x170028C2 RID: 10434
		// (get) Token: 0x0600EE30 RID: 60976 RVA: 0x00217A71 File Offset: 0x00215C71
		public CompoundItem[] CompoundItem_0
		{
			get
			{
				InventoryEquipment inventoryEquipment = this.inventoryEquipment_0;
				CompoundItem[] result;
				if (inventoryEquipment != null)
				{
					if ((result = inventoryEquipment.GetCollections(InventoryEquipment.AllSlotNames).Concat(this.CompoundItem_1).ToArray<CompoundItem>()) != null)
					{
						return result;
					}
				}
				result = Array.Empty<CompoundItem>();
				return result;
			}
		}

		// Token: 0x170028C3 RID: 10435
		// (get) Token: 0x0600EE31 RID: 60977 RVA: 0x00217AA3 File Offset: 0x00215CA3
		public GClass1085.EPriorityWindowMode EPriorityWindowMode_0
		{
			get
			{
				return this.SharedGameSettingsClass.Game.Settings.PriorityWindowMode;
			}
		}

		// Token: 0x170028C4 RID: 10436
		// (get) Token: 0x0600EE32 RID: 60978 RVA: 0x00217ABF File Offset: 0x00215CBF
		public CompoundItem[] CompoundItem_1
		{
			get
			{
				return this.compoundItem_0 ?? Enumerable.Empty<CompoundItem>().ToArray<CompoundItem>();
			}
		}

		// Token: 0x170028C5 RID: 10437
		// (get) Token: 0x0600EE33 RID: 60979 RVA: 0x00217AD5 File Offset: 0x00215CD5
		public IBindable<GClass3831> CurrentPriorityGridWindowContext
		{
			get
			{
				return this.gclass1643_0;
			}
		}

		// Token: 0x170028C6 RID: 10438
		// (get) Token: 0x0600EE34 RID: 60980 RVA: 0x00217ADD File Offset: 0x00215CDD
		public GClass3831 GClass3831_0
		{
			get
			{
				return this.CurrentPriorityGridWindowContext.Value;
			}
		}

		// Token: 0x0600EE35 RID: 60981 RVA: 0x00217AEA File Offset: 0x00215CEA
		public static void Init(ItemUiContext instance)
		{
			ItemUiContext.Instance = instance;
		}

		// Token: 0x0600EE36 RID: 60982 RVA: 0x005C92F4 File Offset: 0x005C74F4
		public void method_0()
		{
			this._simpleTooltip.Close();
			this._itemTooltip.Close();
			this._priceTooltip.Close();
			this._itemsListWindow.Close();
			this._skillTooltip.Close();
			this._customizationOfferTooltip.Close();
			this._masteringTooltip.Close();
			this._multiLineTooltip.Close();
			this._compoundTooltip.Close();
			this._taskRewardsTooltip.Close();
			this._taskConditionsTooltip.Close();
			this._achievementGlobalProgressTooltip.Close();
		}

		// Token: 0x0600EE37 RID: 60983 RVA: 0x005C9388 File Offset: 0x005C7588
		public void Configure(TraderControllerClass itemController, Profile profile, [CanBeNull] ISession backEndSession, InsuranceCompanyClass insurance, [CanBeNull] TraderClass trader, IHealthController healthController, [CanBeNull] CompoundItem[] rightPanelItems, EItemUiContextType contextType, ECursorResult contextCursor = ECursorResult.ShowCursor, [CanBeNull] CompoundItem leftPanelItem = null, [CanBeNull] InventoryEquipment equipment = null, [CanBeNull] AbstractQuestControllerClass questController = null)
		{
			this.ShowGameObject(false);
			if (backEndSession != null)
			{
				this.Session = backEndSession;
				this.ClientSession = backEndSession;
				this.ragFairClass = backEndSession.RagFair;
				this._captchaHandler.Init(this.Session);
			}
			this.insuranceCompanyClass = insurance;
			this.traderControllerClass = itemController;
			this.inventoryController_0 = (itemController as InventoryController);
			this.profile_0 = profile;
			this.inventory_0 = this.profile_0.Inventory;
			this.traderClass = trader;
			this.ihealthController_0 = healthController;
			this.compoundItem_0 = rightPanelItems;
			this.compoundItem_1 = leftPanelItem;
			this.ContextType = contextType;
			this.ecursorResult_0 = contextCursor;
			this.inventoryEquipment_0 = equipment;
			if (questController != null)
			{
				this.abstractQuestControllerClass = questController;
			}
			this.ContextInteractionsSwitcher = new ContextInteractionSwitcherClass(this.traderControllerClass, this.ihealthController_0, this.insuranceCompanyClass, this.ragFairClass, this, this.inventoryEquipment_0);
			if (this.traderControllerClass != null)
			{
				this.traderControllerClass.ActiveEventsChanged += this.method_3;
				this.traderControllerClass.OnLockedStatusChange += this.method_5;
			}
			if (this.ihealthController_0 != null)
			{
				this.ihealthController_0.EffectStartedEvent += this.method_4;
				this.ihealthController_0.EffectResidualEvent += this.method_4;
			}
		}

		// Token: 0x0600EE38 RID: 60984 RVA: 0x005C94D8 File Offset: 0x005C76D8
		public void Configure(InventoryController inventoryController, Profile profile, IBackEndSession backEndSession, EItemUiContextType contextType, ECursorResult contextCursor)
		{
			this.ShowGameObject(false);
			if (this.inventoryController_0 != null)
			{
				this.inventoryController_0.ActiveEventsChanged -= this.method_3;
				this.inventoryController_0.OnLockedStatusChange -= this.method_5;
			}
			if (this.ihealthController_0 != null)
			{
				this.ihealthController_0.EffectStartedEvent -= this.method_4;
				this.ihealthController_0.EffectResidualEvent -= this.method_4;
			}
			this.Session = null;
			this.ClientSession = backEndSession;
			this.insuranceCompanyClass = null;
			this.ragFairClass = null;
			this.inventoryController_0 = inventoryController;
			this.profile_0 = profile;
			this.traderClass = null;
			this.ihealthController_0 = null;
			this.compoundItem_0 = Array.Empty<CompoundItem>();
			this.compoundItem_1 = null;
			this.inventoryEquipment_0 = null;
			this.ContextType = contextType;
			this.ecursorResult_0 = contextCursor;
			this.ContextInteractionsSwitcher = new ContextInteractionSwitcherClass(this.inventoryController_0, this.ihealthController_0, this.insuranceCompanyClass, this.ragFairClass, this, this.inventoryEquipment_0);
			if (this.inventoryController_0 != null)
			{
				this.inventoryController_0.ActiveEventsChanged += this.method_3;
				this.inventoryController_0.OnLockedStatusChange += this.method_5;
			}
		}

		// Token: 0x0600EE39 RID: 60985 RVA: 0x005C961C File Offset: 0x005C781C
		public void ShowContextMenu(ItemContextAbstractClass itemContext, Vector2 position)
		{
			IPlayerSearchController playerSearchController = this.traderControllerClass.SearchController as IPlayerSearchController;
			if (playerSearchController != null && playerSearchController.SearchOperations.Any<SearchContentOperation>())
			{
				NotificationManagerClass.DisplayWarningNotification("Can't open context menu while searching".Localized(null), ENotificationDurationType.Default);
				return;
			}
			this.gclass3753_0 = this.GetItemContextInteractions(itemContext, null);
			if (this.gclass3753_0.AllInteractions.Contains(EItemInfoButton.AddOffer))
			{
				RagFairClass ragFair = this.Session.RagFair;
				if (ragFair != null && ragFair.Available)
				{
					int myOffersCount = ragFair.MyOffersCount;
					int maxOffersCount = ragFair.MaxOffersCount;
					string value = string.Format("AddOfferButton{0}/{1}".Localized(null), myOffersCount, maxOffersCount);
					this.dictionary_0[EItemInfoButton.AddOffer] = value;
				}
			}
			this.ContextMenu.Show<EItemInfoButton>(position, this.gclass3753_0, this.dictionary_0, itemContext.Item);
		}

		// Token: 0x0600EE3A RID: 60986 RVA: 0x005C96F0 File Offset: 0x005C78F0
		public void InitSpecificationPanel(ItemSpecificationPanel panel, ItemContextAbstractClass itemContext, ItemInfoInteractionsAbstractClass<EItemInfoButton> contextInteractions)
		{
			Profile profile = this.profile_0;
			List<MongoID> checkedChambers = (profile != null) ? profile.CheckedChambers : null;
			TraderControllerClass itemController = this.traderControllerClass;
			CompoundItem[] playerCollections = this.CompoundItem_0;
			Profile profile2 = this.profile_0;
			panel.Show(itemContext, checkedChambers, itemController, playerCollections, (profile2 != null) ? profile2.Skills : null, this.WeaponPreviewPool, this, contextInteractions, this._simpleTooltip, this.inventoryEquipment_0);
		}

		// Token: 0x0600EE3B RID: 60987 RVA: 0x005C9748 File Offset: 0x005C7948
		public bool CanShowUnloadItemsWindow()
		{
			SharedGameSettingsClass instance = Singleton<SharedGameSettingsClass>.Instance;
			bool? flag;
			if (instance == null)
			{
				flag = null;
			}
			else
			{
				SharedGameSettingsClass.GClass2390<GClass1085, GClass1076> game = instance.Game;
				if (game == null)
				{
					flag = null;
				}
				else
				{
					GClass1085 settings = game.Settings;
					if (settings == null)
					{
						flag = null;
					}
					else
					{
						GameSetting<GClass1085.EQuestItemNotificationMode> questItemNotificationMode = settings.QuestItemNotificationMode;
						flag = ((questItemNotificationMode != null) ? new GClass1085.EQuestItemNotificationMode?(questItemNotificationMode.Value) : null);
					}
				}
			}
			if (!(flag ?? true))
			{
				return false;
			}
			if (this._questItemsUnloadWindow == null)
			{
				return false;
			}
			if (this.abstractQuestControllerClass == null)
			{
				return false;
			}
			if (this.inventoryController_0 == null)
			{
				return false;
			}
			if (this.profile_0 == null)
			{
				return false;
			}
			return this.profile_0.Inventory.QuestRaidItems.SingleItemAsEnumerable<StashItemClass>().GetAllItemsFromCollections().Any(new Func<Item, bool>(ItemUiContext.Class2919.class2919_0.method_0));
		}

		// Token: 0x0600EE3C RID: 60988 RVA: 0x00217AF2 File Offset: 0x00215CF2
		public bool TryShowUnloadItemsWindow(out GClass3834 context)
		{
			context = null;
			return this.CanShowUnloadItemsWindow() && this._questItemsUnloadWindow.TryShow(this.inventoryController_0, this.abstractQuestControllerClass, this.profile_0, out context);
		}

		// Token: 0x0600EE3D RID: 60989 RVA: 0x005C9830 File Offset: 0x005C7A30
		public Task<bool> ShowMessageWindow(out GClass3834 windowContext, string description, string caption = null, bool forceShow = false)
		{
			ItemUiContext.Class2921 @class = new ItemUiContext.Class2921();
			@class.taskSource = new TaskCompletionSource<bool>();
			windowContext = this.method_1(this._messageWindow, description, new Action(@class.method_0), new Action(@class.method_1), caption, 0f, forceShow);
			return @class.taskSource.Task;
		}

		// Token: 0x0600EE3E RID: 60990 RVA: 0x00217B1F File Offset: 0x00215D1F
		public GClass3834 ShowMessageWindow(string description, [CanBeNull] Action acceptAction, Action cancelAction = null, string caption = null, float time = 0f, bool forceShow = false, TextAlignmentOptions alignment = TextAlignmentOptions.Center)
		{
			this._messageWindow.MessageAlignment = alignment;
			return this.method_1(this._messageWindow, description, acceptAction, cancelAction, caption, time, forceShow);
		}

		// Token: 0x0600EE3F RID: 60991 RVA: 0x00217B43 File Offset: 0x00215D43
		public GClass3834 ShowInviteInGroupWindow(GClass1413 groupInvite)
		{
			GClass3752.RequestGlobalClose();
			return this.method_10<GClass3834>(this._groupInviteWindow, this._groupInviteWindow.Show(groupInvite));
		}

		// Token: 0x0600EE40 RID: 60992 RVA: 0x00217B62 File Offset: 0x00215D62
		public GClass3834 ShowInviteInRaidWindow(GInterface225<RaidSettings> session, RaidSettings raidSettings, GClass3388 inventoryController, GroupPlayerDataClass player)
		{
			GClass3752.RequestGlobalClose();
			return this.method_10<GClass3834>(this._raidInviteWindow, this._raidInviteWindow.Show(session, player, raidSettings, inventoryController));
		}

		// Token: 0x0600EE41 RID: 60993 RVA: 0x00217B85 File Offset: 0x00215D85
		public CaptchaHandler ShowCaptchaHandler()
		{
			return this._captchaHandler;
		}

		// Token: 0x0600EE42 RID: 60994 RVA: 0x00217B8D File Offset: 0x00215D8D
		public void RegisterCaptchaWindow(CaptchaWindow captchaWindow, GClass3834 captchaWindowContext)
		{
			this.method_10<GClass3834>(captchaWindow, captchaWindowContext);
		}

		// Token: 0x0600EE43 RID: 60995 RVA: 0x005C9888 File Offset: 0x005C7A88
		public GClass3829 ShowMissingItemsWindow(IReadOnlyCollection<Item> outOfCollectionItems, IReadOnlyCollection<Item> itemsInBuild, bool canUseAllItems, Action onIgnoreClicked, Action<bool> onBuyClicked)
		{
			Window<GClass3829> missingBuildItemsWindow = this._missingBuildItemsWindow;
			AssembleBuildWindow missingBuildItemsWindow2 = this._missingBuildItemsWindow;
			HandbookClass gclass3536_ = this.HandbookClass;
			TraderControllerClass itemController = this.traderControllerClass;
			ISession session = this.Session;
			return this.method_10<GClass3829>(missingBuildItemsWindow, missingBuildItemsWindow2.Show(gclass3536_, outOfCollectionItems, itemsInBuild, itemController, (session != null) ? session.InsuranceCompany : null, canUseAllItems, onIgnoreClicked, onBuyClicked));
		}

		// Token: 0x0600EE44 RID: 60996 RVA: 0x00217B98 File Offset: 0x00215D98
		public GClass3829 ShowMagPresetsWindow(GClass3458 itemContext, MongoID? presetId = null)
		{
			Window<GClass3834> magPresetWindow = this._magPresetWindow;
			MagPresetsWindow magPresetWindow2 = this._magPresetWindow;
			ISession session = this.Session;
			return this.method_10<GClass3834>(magPresetWindow, magPresetWindow2.Show(itemContext, presetId, (session != null) ? session.MagBuildsStorage : null, this.inventoryController_0));
		}

		// Token: 0x0600EE45 RID: 60997 RVA: 0x005C98D4 File Offset: 0x005C7AD4
		public GClass3834 ShowAddOfferWindow(Item itemToSelect = null)
		{
			CompoundItem[] lootItems = new CompoundItem[]
			{
				this.inventoryController_0.Inventory.Stash
			};
			return this.method_10<GClass3834>(this._addOfferWindow, this._addOfferWindow.Show(this.inventoryController_0, lootItems, this.Session.RagFair, this.HandbookClass, this, this._weaponPreviewPool, itemToSelect));
		}

		// Token: 0x0600EE46 RID: 60998 RVA: 0x00217BCB File Offset: 0x00215DCB
		public GClass3836 ShowPlayerEquipmentWindow(GroupPlayerDataClass groupPlayer, Profile profile)
		{
			return this.method_10<GClass3836>(this._playerEquipmentWindow, this._playerEquipmentWindow.Show(groupPlayer, profile, this.insuranceCompanyClass));
		}

		// Token: 0x0600EE47 RID: 60999 RVA: 0x00217BEC File Offset: 0x00215DEC
		public GClass3838 ShowEditBuildNameWindow(string savedName, string caption, string placeholderText)
		{
			return this.method_10<GClass3838>(this._editBuildNameWindow, this._editBuildNameWindow.Show(savedName, caption, placeholderText));
		}

		// Token: 0x0600EE48 RID: 61000 RVA: 0x005C9934 File Offset: 0x005C7B34
		public Task<bool> ShowScrolledMessageWindow(out GClass3834 windowContext, string description, string caption = null, bool forceShow = false)
		{
			ItemUiContext.Class2922 @class = new ItemUiContext.Class2922();
			@class.taskSource = new TaskCompletionSource<bool>();
			windowContext = this.method_1(this._scrolledMessageWindow, description, new Action(@class.method_0), new Action(@class.method_1), caption, 0f, forceShow);
			return @class.taskSource.Task;
		}

		// Token: 0x0600EE49 RID: 61001 RVA: 0x00217C08 File Offset: 0x00215E08
		public GClass3834 ShowScrolledMessageWindow(string description, [CanBeNull] Action acceptAction, Action cancelAction = null, string caption = null, float time = 0f, bool forceShow = false)
		{
			return this.method_1(this._scrolledMessageWindow, description, acceptAction, cancelAction, caption, time, forceShow);
		}

		// Token: 0x0600EE4A RID: 61002 RVA: 0x005C998C File Offset: 0x005C7B8C
		public GClass3834 method_1(MessageWindow windowTemplate, string description, [CanBeNull] Action acceptAction, Action cancelAction = null, string caption = null, float time = 0f, bool forceShow = false)
		{
			ItemUiContext.Class2923 @class = new ItemUiContext.Class2923();
			@class.acceptAction = acceptAction;
			@class.cancelAction = cancelAction;
			if (this.MessageWindowActive)
			{
				this._messageWindow.Decline();
			}
			if (this.Boolean_0)
			{
				this._scrolledMessageWindow.Decline();
			}
			if (GClass2340.InRaid && !forceShow)
			{
				Action acceptAction2 = @class.acceptAction;
				if (acceptAction2 != null)
				{
					acceptAction2();
				}
				GClass3834 gclass = new GClass3834();
				gclass.Accept();
				return gclass;
			}
			GClass3752.RequestGlobalClose();
			bool canShowCloseButton = @class.cancelAction != null;
			@class.windowContext = windowTemplate.Show(caption ?? "Confirmation".Localized(null), description, canShowCloseButton, time);
			@class.windowContext.OnAccept += @class.method_0;
			@class.windowContext.OnDecline += @class.method_1;
			@class.windowContext.OnClose += @class.method_2;
			return this.method_10<GClass3834>(windowTemplate, @class.windowContext);
		}

		// Token: 0x0600EE4B RID: 61003 RVA: 0x005C9A80 File Offset: 0x005C7C80
		public void RegisterView(ItemContextAbstractClass itemContext)
		{
			if (this.bool_0)
			{
				throw new Exception(string.Format("CheckCompatibleItemsError in {0}", itemContext));
			}
			ItemContextClass itemContextClass = itemContext as ItemContextClass;
			if (itemContextClass != null)
			{
				if (itemContextClass.DragAvailable)
				{
					this.itemContextClass = itemContextClass;
					this.method_2();
				}
				return;
			}
			this.hashSet_1.Add(itemContext);
			if (this.itemContextClass != null)
			{
				try
				{
					itemContext.CheckAccept(this.itemContextClass);
				}
				catch (Exception message)
				{
					UnityEngine.Debug.LogError(message);
				}
			}
		}

		// Token: 0x0600EE4C RID: 61004 RVA: 0x005C9B04 File Offset: 0x005C7D04
		[UsedImplicitly]
		public void Update()
		{
			if (this.itemContextClass == null)
			{
				return;
			}
			if (!Input.GetKeyDown(KeyCode.LeftControl) && !Input.GetKeyDown(KeyCode.RightControl) && !Input.GetKeyDown(KeyCode.LeftShift) && !Input.GetKeyDown(KeyCode.RightShift) && !Input.GetKeyDown(KeyCode.LeftAlt) && !Input.GetKeyDown(KeyCode.RightAlt) && !Input.GetKeyUp(KeyCode.LeftControl) && !Input.GetKeyUp(KeyCode.RightControl) && !Input.GetKeyUp(KeyCode.LeftShift) && !Input.GetKeyUp(KeyCode.RightShift) && !Input.GetKeyUp(KeyCode.LeftAlt) && !Input.GetKeyUp(KeyCode.RightAlt))
			{
				return;
			}
			ItemContextClass itemContextClass = this.itemContextClass;
			this.itemContextClass = null;
			this.method_2();
			this.itemContextClass = itemContextClass;
			this.method_2();
		}

		// Token: 0x0600EE4D RID: 61005 RVA: 0x005C9BD0 File Offset: 0x005C7DD0
		public void UnregisterView(ItemContextAbstractClass itemContext)
		{
			if (this.bool_0)
			{
				throw new Exception(string.Format("CheckCompatibleItemsError in {0}", itemContext));
			}
			ItemContextClass itemContextClass = itemContext as ItemContextClass;
			if (itemContextClass != null && this.itemContextClass == itemContextClass)
			{
				this.itemContextClass = null;
				this.method_2();
				return;
			}
			this.hashSet_1.Remove(itemContext);
		}

		// Token: 0x0600EE4E RID: 61006 RVA: 0x005C9C24 File Offset: 0x005C7E24
		public void method_2()
		{
			this.bool_0 = true;
			foreach (ItemContextAbstractClass itemContextAbstractClass in this.hashSet_1)
			{
				try
				{
					itemContextAbstractClass.CheckAccept(this.itemContextClass);
				}
				catch (Exception message)
				{
					UnityEngine.Debug.LogError(message);
				}
			}
			this.bool_0 = false;
		}

		// Token: 0x0600EE4F RID: 61007 RVA: 0x00217C1F File Offset: 0x00215E1F
		public void method_3(GEventArgs1 activeEvent)
		{
			if (activeEvent is GEventArgs3)
			{
				ContextInteractionsAbstractClass.RequestCloseForItem(activeEvent.Item.Id);
			}
			GClass3752.RequestGlobalRedraw();
		}

		// Token: 0x0600EE50 RID: 61008 RVA: 0x00217C3E File Offset: 0x00215E3E
		public void method_4(IEffect effect)
		{
			Action<IEffect> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(effect);
		}

		// Token: 0x0600EE51 RID: 61009 RVA: 0x00217C51 File Offset: 0x00215E51
		public void method_5(bool locked)
		{
			Action<bool> action = this.action_1;
			if (action == null)
			{
				return;
			}
			action(locked);
		}

		// Token: 0x0600EE52 RID: 61010 RVA: 0x005C9CA0 File Offset: 0x005C7EA0
		public void method_6<T, U>(ItemContextAbstractClass itemContext, T template, Func<T, U> show) where T : Window<U>, GInterface488 where U : GClass3829, new()
		{
			ItemUiContext.Class2924<T, U> @class = new ItemUiContext.Class2924<T, U>();
			@class.itemUiContext_0 = this;
			if (!base.gameObject.activeSelf)
			{
				return;
			}
			Item item = itemContext.Item;
			Type typeFromHandle = typeof(T);
			UIInputNode uiinputNode = null;
			ItemUiContext.Class2918 class2 = null;
			UIInputNode uiinputNode2 = null;
			ItemUiContext.Class2918 class3 = null;
			int num = 0;
			int num2 = 0;
			foreach (ItemUiContext.Class2918 class4 in this.list_1)
			{
				if (!class4.Single)
				{
					num++;
					if (uiinputNode == null)
					{
						uiinputNode = class4.Window;
					}
					if (class3 == null || class3.Index < class4.Index)
					{
						class3 = class4;
					}
					if (!(class4.WindowType != typeFromHandle))
					{
						num2++;
						if (class4.Item == item)
						{
							class2 = class4;
						}
						if (uiinputNode2 == null)
						{
							uiinputNode2 = class4.Window;
						}
					}
				}
			}
			if (class2 != null)
			{
				this.method_7(class2);
				return;
			}
			if (num2 >= 4 && uiinputNode2 != null)
			{
				uiinputNode2.Close();
			}
			else if (num >= 8 && uiinputNode != null)
			{
				uiinputNode.Close();
			}
			@class.window = UnityEngine.Object.Instantiate<T>(template, this._infoWindowsContainer, false);
			@class.context = show(@class.window);
			@class.windowData = new ItemUiContext.Class2918(item, @class.window, typeFromHandle, false, @class.context);
			this.list_1.Add(@class.windowData);
			this._children.Add(@class.window);
			@class.context.OnSelected += @class.method_0;
			@class.context.OnClose += @class.method_1;
			RectTransform rectTransform = (RectTransform)@class.window.transform;
			LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
			if (class3 != null)
			{
				RectTransform rectTransform2 = (RectTransform)class3.Window.transform;
				Vector2 vector = rectTransform2.anchoredPosition + rectTransform2.GetTopLeftToPivotDelta();
				Vector2 a = new Vector2(vector.x + 40f, vector.y - 40f);
				rectTransform.anchoredPosition = a - rectTransform.GetTopLeftToPivotDelta();
				rectTransform.CorrectPositionResolution(default(MarginsStruct));
				return;
			}
			rectTransform.anchoredPosition = new Vector2((float)Screen.width / 2f, (float)Screen.height / 2f).Divide(rectTransform.lossyScale);
		}

		// Token: 0x0600EE53 RID: 61011 RVA: 0x005C9F44 File Offset: 0x005C8144
		public void method_7([NotNull] ItemUiContext.Class2918 data)
		{
			if (this.list_1.LastOrDefault<ItemUiContext.Class2918>() != data)
			{
				this.list_1.Remove(data);
				this.list_1.Add(data);
				this._children.Remove(data.Window);
				this._children.Add(data.Window);
			}
			data.Window.transform.SetAsLastSibling();
		}

		// Token: 0x0600EE54 RID: 61012 RVA: 0x005C9FAC File Offset: 0x005C81AC
		public void SetGridWindowSelectedAsTarget(GClass3831 context, ItemContextAbstractClass itemContext, bool active)
		{
			if (!GClass3831.CanSelectGridWindow(itemContext))
			{
				active = false;
			}
			GClass3831 gclass3831_ = this.GClass3831_0;
			if (gclass3831_ != null)
			{
				gclass3831_.SetSelectedAsTarget(false);
			}
			if (active)
			{
				this.gclass1643_0.Value = context;
				GClass3831 gclass3831_2 = this.GClass3831_0;
				if (gclass3831_2 != null)
				{
					gclass3831_2.SetSelectedAsTarget(true);
				}
				this.compoundItem_2 = (CompoundItem)itemContext.Item;
				return;
			}
			this.gclass1643_0.Value = null;
			this.compoundItem_2 = null;
		}

		// Token: 0x0600EE55 RID: 61013 RVA: 0x00217C64 File Offset: 0x00215E64
		public void ResetCurrentPriorityWindow()
		{
			this.SetGridWindowSelectedAsTarget(null, null, false);
		}

		// Token: 0x0600EE56 RID: 61014 RVA: 0x00217C6F File Offset: 0x00215E6F
		public GClass3834 ShowChangeQuestConfirm(GStruct446 arguments)
		{
			return this.method_10<GClass3834>(this._acceptQuestChangeWindow, this._acceptQuestChangeWindow.Show(arguments));
		}

		// Token: 0x0600EE57 RID: 61015 RVA: 0x005CA020 File Offset: 0x005C8220
		public void ShowDelayTypeWindow(string title, string message, string imageUrl = null, float time = 0f)
		{
			ItemUiContext.Class2925 @class = new ItemUiContext.Class2925();
			@class.itemUiContext_0 = this;
			@class.title = title;
			@class.message = message;
			@class.imageUrl = imageUrl;
			@class.time = time;
			this.queue_0.Enqueue(new Func<GClass3829>(@class.method_0));
			this.method_8();
		}

		// Token: 0x0600EE58 RID: 61016 RVA: 0x005CA074 File Offset: 0x005C8274
		public GClass3829 ShowStashSearchWindow(ItemContextAbstractClass itemContext, InventoryEquipment equipment)
		{
			GClass3834 windowContext = this._stashSearchWindow.Show(this.inventory_0.Stash, equipment, this.profile_0, this.traderControllerClass, itemContext);
			return this.method_10<GClass3834>(this._stashSearchWindow, windowContext);
		}

		// Token: 0x0600EE59 RID: 61017 RVA: 0x005CA0B4 File Offset: 0x005C82B4
		public SortingTableWindow.GClass3832 ShowSortingTable(ItemContextAbstractClass itemContext, SortingTableItemClass sortingTable)
		{
			GClass3387 gclass = this.inventoryController_0 as GClass3387;
			if (gclass == null)
			{
				return new SortingTableWindow.GClass3832();
			}
			SortingTableWindow.GClass3832 windowContext = this._sortingTableWindow.Show(itemContext, sortingTable, gclass, this);
			return this.method_10<SortingTableWindow.GClass3832>(this._sortingTableWindow, windowContext);
		}

		// Token: 0x0600EE5A RID: 61018 RVA: 0x005CA0F4 File Offset: 0x005C82F4
		public void method_8()
		{
			if (this.gclass3829_0 != null)
			{
				return;
			}
			Func<GClass3829> func;
			if (!this.queue_0.TryDequeue(out func))
			{
				return;
			}
			this.gclass3829_0 = func();
			this.gclass3829_0.OnClose += this.method_9;
		}

		// Token: 0x0600EE5B RID: 61019 RVA: 0x00217C89 File Offset: 0x00215E89
		public void method_9()
		{
			this.gclass3829_0.OnClose -= this.method_9;
			this.gclass3829_0 = null;
			this.method_8();
		}

		// Token: 0x0600EE5C RID: 61020 RVA: 0x00217CAF File Offset: 0x00215EAF
		public GClass3829 ShowPlayersInviteWindow(string profileId, GClass1628<UpdatableChatMember> friendsList, IMatchmakerPlayersController matchmakerPlayersController, float offsetX, float offsetY)
		{
			return this.method_10<GClass3829>(this._playersInviteWindow, this._playersInviteWindow.Show(profileId, friendsList, matchmakerPlayersController, offsetX, offsetY));
		}

		// Token: 0x0600EE5D RID: 61021 RVA: 0x00217CCF File Offset: 0x00215ECF
		public GClass3829 ShowEquipItemWindow(Slot slot, Vector3 position)
		{
			return this.method_10<GClass3829>(this._equipItemWindow, this._equipItemWindow.Show(slot, this.inventoryController_0, this.Session, this.profile_0.Skills, position));
		}

		// Token: 0x0600EE5E RID: 61022 RVA: 0x005CA140 File Offset: 0x005C8340
		public GClass3834 ShowClothingConfirmation(ClothingItem.ClothingOfferClass offer, Profile profile, Profile.TraderInfo trader, QuestBookClass quests, GClass1638 achievements, OfferRequirements requirements, StashGridClass stashGrid, Sprite clothingSprite)
		{
			return this.method_10<GClass3834>(this._clothingConfirmation, this._clothingConfirmation.Show(offer, profile, trader, quests, achievements, requirements, stashGrid, clothingSprite));
		}

		// Token: 0x0600EE5F RID: 61023 RVA: 0x005CA174 File Offset: 0x005C8374
		public T method_10<T>(Window<T> window, T windowContext) where T : GClass3829, new()
		{
			ItemUiContext.Class2926<T> @class = new ItemUiContext.Class2926<T>();
			@class.itemUiContext_0 = this;
			@class.windowContext = windowContext;
			@class.window = window;
			@class.windowData = new ItemUiContext.Class2918(null, @class.window, @class.window.GetType(), true, @class.windowContext);
			this._children.Remove(@class.window);
			this._children.Add(@class.window);
			this.list_1.Remove(@class.windowData);
			this.list_1.Add(@class.windowData);
			@class.windowContext.OnSelected += @class.method_0;
			@class.windowContext.OnClose += @class.method_1;
			return @class.windowContext;
		}

		// Token: 0x0600EE60 RID: 61024 RVA: 0x005CA24C File Offset: 0x005C844C
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (command <= ECommand.Enter)
			{
				if (command != ECommand.Escape)
				{
					if (command == ECommand.Enter)
					{
						if (this.splitDialog_0 != null && this.splitDialog_0.gameObject.activeSelf)
						{
							this.splitDialog_0.Accept();
							return InputNode.ETranslateResult.Block;
						}
						return InputNode.ETranslateResult.Ignore;
					}
				}
				else
				{
					if (this.ContextMenu.gameObject.activeSelf)
					{
						this.ContextMenu.Close();
						return InputNode.ETranslateResult.Block;
					}
					if (this.splitDialog_0 != null && this.splitDialog_0.gameObject.activeSelf)
					{
						this.splitDialog_0.Hide();
						return InputNode.ETranslateResult.Block;
					}
					if (this._clothingConfirmation != null && this._clothingConfirmation.gameObject.activeSelf)
					{
						this._clothingConfirmation.Close();
						return InputNode.ETranslateResult.Block;
					}
					if (this.ItemsListWindow.gameObject.activeSelf)
					{
						this.ItemsListWindow.Close();
						return InputNode.ETranslateResult.Block;
					}
					if (this.HandoverItemsWindow.gameObject.activeSelf)
					{
						this.HandoverItemsWindow.Close();
						return InputNode.ETranslateResult.Block;
					}
					if (this._handoverQuestItemsWindow.gameObject.activeSelf)
					{
						this._handoverQuestItemsWindow.Close();
						return InputNode.ETranslateResult.Block;
					}
					return InputNode.ETranslateResult.Ignore;
				}
			}
			else
			{
				if (command == ECommand.MakeScreenshot)
				{
					MonoBehaviourSingleton<PreloaderUI>.Instance.MakeScreenshot();
					return InputNode.ETranslateResult.Block;
				}
				if (command == ECommand.ThrowItem)
				{
					if (this.ItemContextAbstractClass == null)
					{
						return InputNode.ETranslateResult.Block;
					}
					this.GetItemContextInteractions(this.ItemContextAbstractClass, null).ExecuteInteraction(EItemInfoButton.Discard);
					return InputNode.ETranslateResult.Block;
				}
			}
			if (this.MessageWindowActive)
			{
				return InputNode.ETranslateResult.Block;
			}
			if (this.dictionary_1.ContainsKey(command) && this.ItemContextAbstractClass != null)
			{
				this.method_13(this.ItemContextAbstractClass.Item, this.dictionary_1[command]);
			}
			return InputNode.ETranslateResult.Ignore;
		}

		// Token: 0x0600EE61 RID: 61025 RVA: 0x00217D01 File Offset: 0x00215F01
		public override void TranslateAxes(ref float[] axes)
		{
		}

		// Token: 0x0600EE62 RID: 61026 RVA: 0x00217D03 File Offset: 0x00215F03
		public override ECursorResult ShouldLockCursor()
		{
			return this.ecursorResult_0;
		}

		// Token: 0x0600EE63 RID: 61027 RVA: 0x00217D0B File Offset: 0x00215F0B
		public void RegisterCurrentItemContext(ItemContextAbstractClass itemContext)
		{
			this.ItemContextAbstractClass = itemContext;
		}

		// Token: 0x0600EE64 RID: 61028 RVA: 0x00217D14 File Offset: 0x00215F14
		public void UnregisterCurrentItemContext(ItemContextAbstractClass itemContext)
		{
			if (this.ItemContextAbstractClass == itemContext)
			{
				this.ItemContextAbstractClass = null;
			}
		}

		// Token: 0x0600EE65 RID: 61029 RVA: 0x005CA3F0 File Offset: 0x005C85F0
		public Task<ValueTuple<Item, bool>> SelectItem(IEnumerable<Item> availableItems, Func<Item, string> getDetails, bool showEmptyCell, SelectingItemView itemTemplate, RectTransform elementPosition, Vector2 offset, EContextPriorDirection direction = EContextPriorDirection.BottomRightToLeft)
		{
			ItemUiContext.Struct1079 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<ValueTuple<Item, bool>>.Create();
			@struct.itemUiContext_0 = this;
			@struct.availableItems = availableItems;
			@struct.getDetails = getDetails;
			@struct.showEmptyCell = showEmptyCell;
			@struct.itemTemplate = itemTemplate;
			@struct.elementPosition = elementPosition;
			@struct.offset = offset;
			@struct.direction = direction;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ItemUiContext.Struct1079>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600EE66 RID: 61030 RVA: 0x00217D26 File Offset: 0x00215F26
		public void CloseSelectItemMenu()
		{
			this._selectItemMenu.Close();
		}

		// Token: 0x0600EE67 RID: 61031 RVA: 0x005CA470 File Offset: 0x005C8670
		public void CloseAllWindows()
		{
			this.UI.Dispose();
			this.ecursorResult_0 = ECursorResult.Ignore;
			GClass3752.RequestGlobalClose();
			this.method_11();
			if (this._itemsListWindow.gameObject.activeSelf)
			{
				this._itemsListWindow.Close();
			}
			if (this._handoverItemsWindow.gameObject.activeSelf)
			{
				this._handoverItemsWindow.Close();
			}
			if (this._handoverQuestItemsWindow.gameObject.activeSelf)
			{
				this._handoverQuestItemsWindow.Close();
			}
			if (this._clothingConfirmation != null && this._clothingConfirmation.gameObject.activeSelf)
			{
				this._clothingConfirmation.Close();
			}
			if (this.ContextMenu.gameObject.activeSelf)
			{
				this.ContextMenu.Close();
			}
			if (this.splitDialog_0 != null)
			{
				this.splitDialog_0.Hide();
			}
			if (this._itemTooltip.Displayed)
			{
				this._itemTooltip.Close();
			}
			if (this._priceTooltip.Displayed)
			{
				this._priceTooltip.Close();
			}
			if (this._simpleTooltip.Displayed)
			{
				this._simpleTooltip.Close();
			}
			if (this._skillTooltip.Displayed)
			{
				this._skillTooltip.Close();
			}
			if (this._customizationOfferTooltip.Displayed)
			{
				this._customizationOfferTooltip.Close();
			}
			if (this._taskRewardsTooltip.Displayed)
			{
				this._taskRewardsTooltip.Close();
			}
			if (this._taskConditionsTooltip.Displayed)
			{
				this._taskConditionsTooltip.Close();
			}
			if (this._achievementGlobalProgressTooltip.Displayed)
			{
				this._achievementGlobalProgressTooltip.Close();
			}
			this.method_0();
		}

		// Token: 0x0600EE68 RID: 61032 RVA: 0x005CA618 File Offset: 0x005C8818
		public void method_11()
		{
			for (int i = this.list_1.Count - 1; i >= 0; i--)
			{
				this.list_1.ElementAt(i).Window.Close();
			}
		}

		// Token: 0x0600EE69 RID: 61033 RVA: 0x00217D33 File Offset: 0x00215F33
		public override void Close()
		{
			this.CloseAllWindows();
		}

		// Token: 0x140003E0 RID: 992
		// (add) Token: 0x0600EE6A RID: 61034 RVA: 0x005CA654 File Offset: 0x005C8854
		// (remove) Token: 0x0600EE6B RID: 61035 RVA: 0x005CA68C File Offset: 0x005C888C
		public event Action<Weapon> OnShowWeaponBuilds
		{
			[CompilerGenerated]
			add
			{
				Action<Weapon> action = this.action_2;
				Action<Weapon> action2;
				do
				{
					action2 = action;
					Action<Weapon> value2 = (Action<Weapon>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<Weapon>>(ref this.action_2, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<Weapon> action = this.action_2;
				Action<Weapon> action2;
				do
				{
					action2 = action;
					Action<Weapon> value2 = (Action<Weapon>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<Weapon>>(ref this.action_2, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600EE6C RID: 61036 RVA: 0x005CA6C4 File Offset: 0x005C88C4
		public Task<GStruct155> ApplyMagPreset(MagazineBuildPresetClass preset, IReadOnlyCollection<MagazineItemClass> magazines)
		{
			ItemUiContext.Struct1071 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<GStruct155>.Create();
			@struct.itemUiContext_0 = this;
			@struct.preset = preset;
			@struct.magazines = magazines;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ItemUiContext.Struct1071>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600EE6D RID: 61037 RVA: 0x005CA718 File Offset: 0x005C8918
		public Task<OtherPlayerProfileScreen.GClass3883> ShowPlayerProfileScreen(string accId, EItemViewType viewType = EItemViewType.OtherPlayerProfile)
		{
			ItemUiContext.Struct1081 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<OtherPlayerProfileScreen.GClass3883>.Create();
			@struct.itemUiContext_0 = this;
			@struct.accId = accId;
			@struct.viewType = viewType;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ItemUiContext.Struct1081>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600EE6E RID: 61038 RVA: 0x005CA76C File Offset: 0x005C896C
		public void Inspect(ItemContextAbstractClass itemContext, ItemInfoInteractionsAbstractClass<EItemInfoButton> contextInteractions)
		{
			ItemUiContext.Class2927 @class = new ItemUiContext.Class2927();
			@class.itemContext = itemContext;
			@class.itemUiContext_0 = this;
			@class.contextInteractions = contextInteractions;
			if (@class.itemContext.ViewType == EItemViewType.Empty)
			{
				return;
			}
			Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.MenuInspectorWindowOpen);
			if (@class.contextInteractions == null)
			{
				@class.contextInteractions = this.GetItemContextInteractions(@class.itemContext, null);
			}
			this.method_6<InfoWindow, GClass3829>(@class.itemContext, this._infoWindowTemplate, new Func<InfoWindow, GClass3829>(@class.method_0));
		}

		// Token: 0x0600EE6F RID: 61039 RVA: 0x005CA7E8 File Offset: 0x005C89E8
		public Dictionary<string, int> FindCompatibleAmmo(MagazineItemClass magazine)
		{
			List<Item> list = new List<Item>();
			this.inventory_0.Stash.GetAllAssembledItemsNonAlloc(list);
			this.inventoryEquipment_0.GetAllAssembledItemsNonAlloc(list);
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			foreach (Item item in list)
			{
				AmmoItemClass ammoItemClass = item as AmmoItemClass;
				if (ammoItemClass != null && this.method_12(ammoItemClass) && magazine.CheckCompatibility(ammoItemClass))
				{
					MongoID templateId = ammoItemClass.TemplateId;
					int num;
					if (dictionary.TryGetValue(templateId, out num))
					{
						dictionary[templateId] = num + ammoItemClass.StackObjectsCount;
					}
					else
					{
						dictionary.Add(templateId, ammoItemClass.StackObjectsCount);
					}
				}
			}
			return dictionary;
		}

		// Token: 0x0600EE70 RID: 61040 RVA: 0x00217D3B File Offset: 0x00215F3B
		public bool method_12(Item ammo)
		{
			return ammo.PinLockState != EItemPinLockState.Locked && !(ammo.Parent.Container is Slot);
		}

		// Token: 0x0600EE71 RID: 61041 RVA: 0x005CA8B8 File Offset: 0x005C8AB8
		public Task LoadAmmoByType(MagazineItemClass magazine, string ammoTemplateId, Action callback = null)
		{
			ItemUiContext.Struct1075 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.itemUiContext_0 = this;
			@struct.magazine = magazine;
			@struct.ammoTemplateId = ammoTemplateId;
			@struct.callback = callback;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ItemUiContext.Struct1075>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600EE72 RID: 61042 RVA: 0x00217D5E File Offset: 0x00215F5E
		public void CheckMagazine(MagazineItemClass magazine)
		{
			if (!this.profile_0.IsCheckedMagazines(magazine.Id))
			{
				this.inventoryController_0.InventoryCheckMagazine(magazine, true);
			}
		}

		// Token: 0x0600EE73 RID: 61043 RVA: 0x005CA914 File Offset: 0x005C8B14
		public void TopUpItem(Item targetItem)
		{
			ItemUiContext.Struct1083 @struct;
			@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
			@struct.itemUiContext_0 = this;
			@struct.targetItem = targetItem;
			@struct.int_0 = -1;
			@struct.asyncVoidMethodBuilder_0.Start<ItemUiContext.Struct1083>(ref @struct);
		}

		// Token: 0x0600EE74 RID: 61044 RVA: 0x005CA954 File Offset: 0x005C8B54
		public Task<IResult> UnpackItem(Item targetItem)
		{
			ItemUiContext.Struct1087 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<IResult>.Create();
			@struct.itemUiContext_0 = this;
			@struct.targetItem = targetItem;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ItemUiContext.Struct1087>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600EE75 RID: 61045 RVA: 0x005CA9A0 File Offset: 0x005C8BA0
		public bool HasSourcesForTopUp(Item targetItem)
		{
			ItemUiContext.Class2930 @class = new ItemUiContext.Class2930();
			@class.targetItem = targetItem;
			@class.itemUiContext_0 = this;
			@class.itemsBuffer = new List<Item>();
			return @class.method_0(this.inventory_0.Stash) || @class.method_0(this.inventoryEquipment_0);
		}

		// Token: 0x0600EE76 RID: 61046 RVA: 0x005CA9F0 File Offset: 0x005C8BF0
		public void Examine(Item item, Action callback = null)
		{
			ItemUiContext.Class2931 @class = new ItemUiContext.Class2931();
			@class.item = item;
			@class.callback = callback;
			this.traderControllerClass.Examine(@class.item, new Callback(@class.method_0));
		}

		// Token: 0x0600EE77 RID: 61047 RVA: 0x00217D85 File Offset: 0x00215F85
		public void ExternalRagfairSearch(GClass3943 ragfairSearch)
		{
			ISession session = this.Session;
			if (session == null)
			{
				return;
			}
			session.RagFair.ExternalRagfairSearch(ragfairSearch);
		}

		// Token: 0x0600EE78 RID: 61048 RVA: 0x005CAA30 File Offset: 0x005C8C30
		public void AddToWishList(MongoID templateId, EWishlistGroup group)
		{
			GClass2067 wishlistManager = this.WishlistManager;
			EWishlistGroup ewishlistGroup;
			if (wishlistManager.IsInWishlist(templateId, false, out ewishlistGroup))
			{
				this.inventoryController_0.TryRunNetworkTransaction(wishlistManager.ChangeItemGroup(templateId, group, true), null);
				return;
			}
			this.inventoryController_0.TryRunNetworkTransaction(wishlistManager.AddToWishlist(templateId, group, true), null);
		}

		// Token: 0x0600EE79 RID: 61049 RVA: 0x00217D9D File Offset: 0x00215F9D
		public void RemoveFromWishList(MongoID templateId)
		{
			this.inventoryController_0.TryRunNetworkTransaction(this.WishlistManager.RemoveFromWishlist(templateId, true), null);
		}

		// Token: 0x0600EE7A RID: 61050 RVA: 0x00217DBE File Offset: 0x00215FBE
		public void AddToFavorites(Item item, Action callback)
		{
			if (!this.inventoryController_0.Inventory.FavoriteItemsStorage.TryAddItemToFavorites(item, this.inventoryController_0.Inventory))
			{
				return;
			}
			if (callback != null)
			{
				callback();
			}
		}

		// Token: 0x0600EE7B RID: 61051 RVA: 0x00217DED File Offset: 0x00215FED
		public void RemoveFromFavorites(Item item, Action callback)
		{
			if (!this.inventoryController_0.Inventory.FavoriteItemsStorage.RemoveItemFromFavorites(item))
			{
				return;
			}
			if (callback != null)
			{
				callback();
			}
		}

		// Token: 0x0600EE7C RID: 61052 RVA: 0x00217E11 File Offset: 0x00216011
		public bool IsInFavoritesList(Item item)
		{
			return this.inventoryController_0.Inventory.FavoriteItemsStorage.Contains(item.Id);
		}

		// Token: 0x0600EE7D RID: 61053 RVA: 0x00217E33 File Offset: 0x00216033
		public void EditWeaponBuild(Weapon weapon)
		{
			Action<Weapon> action = this.action_2;
			if (action == null)
			{
				return;
			}
			action(weapon);
		}

		// Token: 0x0600EE7E RID: 61054 RVA: 0x00217E46 File Offset: 0x00216046
		public void Insure(ItemClass item)
		{
			this.insuranceCompanyClass.AddItemToInsuranceQueue(item, true, true);
		}

		// Token: 0x0600EE7F RID: 61055 RVA: 0x00217E56 File Offset: 0x00216056
		public void Uncover(ItemClass item)
		{
			this.insuranceCompanyClass.RemoveItemFromInsuranceQueue(item, true);
		}

		// Token: 0x0600EE80 RID: 61056 RVA: 0x00217E65 File Offset: 0x00216065
		public void ModWeapon(Item item)
		{
			if (GClass2340.InRaid)
			{
				return;
			}
			new WeaponModdingScreen.GClass3922(item, this.inventoryController_0, this.CompoundItem_0).ShowScreen(EScreenState.Queued);
		}

		// Token: 0x0600EE81 RID: 61057 RVA: 0x005CAA88 File Offset: 0x005C8C88
		public void EditTag(ItemContextAbstractClass itemContext, TagComponent tagComponent)
		{
			ItemUiContext.Class2932 @class = new ItemUiContext.Class2932();
			@class.tagComponent = tagComponent;
			@class.itemUiContext_0 = this;
			if (this._editTagWindowTemplate == null)
			{
				UnityEngine.Debug.LogWarning("Edit tag window template is null");
				return;
			}
			this.method_6<EditTagWindow, GClass3830>(itemContext, this._editTagWindowTemplate, new Func<EditTagWindow, GClass3830>(@class.method_0));
		}

		// Token: 0x0600EE82 RID: 61058 RVA: 0x005CAADC File Offset: 0x005C8CDC
		public Task SetPinLockState(Item item, EItemPinLockState state)
		{
			ItemUiContext.Struct1080 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.itemUiContext_0 = this;
			@struct.item = item;
			@struct.state = state;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ItemUiContext.Struct1080>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600EE83 RID: 61059 RVA: 0x00217E87 File Offset: 0x00216087
		public void ResetTag(TagComponent tagComponent)
		{
			this.traderControllerClass.TryRunNetworkTransaction(tagComponent.Set(string.Empty, 0, true), null);
		}

		// Token: 0x0600EE84 RID: 61060 RVA: 0x00217EA8 File Offset: 0x002160A8
		public Task<IResult> ToggleItem(TogglableComponent togglable)
		{
			return this.traderControllerClass.TryRunNetworkTransaction(togglable.Set(!togglable.On, true, false), null);
		}

		// Token: 0x0600EE85 RID: 61061 RVA: 0x005CAB30 File Offset: 0x005C8D30
		public Task ThrowItem(Item item)
		{
			ItemUiContext.Struct1082 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.itemUiContext_0 = this;
			@struct.item = item;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ItemUiContext.Struct1082>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600EE86 RID: 61062 RVA: 0x00217ECC File Offset: 0x002160CC
		public void method_13(Item item, EBoundItem bindIndex)
		{
			if (item.Owner != this.inventoryController_0)
			{
				return;
			}
			this.traderControllerClass.TryRunNetworkTransaction(GClass3431.Run(this.inventoryController_0, this.ItemContextAbstractClass.Item, bindIndex, true), null);
		}

		// Token: 0x0600EE87 RID: 61063 RVA: 0x005CAB7C File Offset: 0x005C8D7C
		public void OpenInsuranceWindow(ItemContextAbstractClass itemContext)
		{
			ItemUiContext.Class2934 @class = new ItemUiContext.Class2934();
			@class.itemContext = itemContext;
			@class.itemUiContext_0 = this;
			if (this._insuranceWindowTemplate == null)
			{
				return;
			}
			Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.MenuInspectorWindowOpen);
			this.method_6<InsuranceWindow, GClass3829>(@class.itemContext, this._insuranceWindowTemplate, new Func<InsuranceWindow, GClass3829>(@class.method_0));
		}

		// Token: 0x0600EE88 RID: 61064 RVA: 0x005CABD8 File Offset: 0x005C8DD8
		public void OpenRepairWindow(RepairControllerClass repairController, ItemContextAbstractClass itemContext)
		{
			ItemUiContext.Class2935 @class = new ItemUiContext.Class2935();
			@class.repairController = repairController;
			@class.itemContext = itemContext;
			@class.itemUiContext_0 = this;
			Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.MenuInspectorWindowOpen);
			this.method_6<RepairWindow, GClass3829>(@class.itemContext, this._repairWindowTemplate, new Func<RepairWindow, GClass3829>(@class.method_0));
		}

		// Token: 0x0600EE89 RID: 61065 RVA: 0x005CAC2C File Offset: 0x005C8E2C
		public void UseItem(Item item)
		{
			FoodDrinkItemClass foodDrinkItemClass = item as FoodDrinkItemClass;
			if (foodDrinkItemClass != null)
			{
				this.method_15(this.ihealthController_0, foodDrinkItemClass);
				return;
			}
			MedsItemClass medsItemClass = item as MedsItemClass;
			if (medsItemClass == null)
			{
				return;
			}
			this.ihealthController_0.ApplyItem(medsItemClass, this.method_14(item), null);
		}

		// Token: 0x0600EE8A RID: 61066 RVA: 0x005CAC7C File Offset: 0x005C8E7C
		public GStruct382<EBodyPart> method_14(Item item)
		{
			bool continuousHealEnabled = Singleton<SharedGameSettingsClass>.Instance.Game.Settings.ContinuousHealMode == GClass1085.EContinuousHealMode.Enabled;
			return this.ihealthController_0.BodyPartsPriority(item, continuousHealEnabled);
		}

		// Token: 0x0600EE8B RID: 61067 RVA: 0x005CACB4 File Offset: 0x005C8EB4
		public void UseAll(Item item)
		{
			FoodDrinkItemClass foodDrinkItemClass = item as FoodDrinkItemClass;
			if (foodDrinkItemClass != null)
			{
				this.ihealthController_0.ApplyItem(foodDrinkItemClass, EBodyPart.Common, null);
			}
		}

		// Token: 0x0600EE8C RID: 61068 RVA: 0x005CACE4 File Offset: 0x005C8EE4
		public void HealAll(MedsItemClass meds)
		{
			while (this.inventory_0.AllRealPlayerItems.Contains(meds) && this.ihealthController_0.ApplyItem(meds, EBodyPart.Common, null))
			{
			}
		}

		// Token: 0x0600EE8D RID: 61069 RVA: 0x005CAD1C File Offset: 0x005C8F1C
		public Task Uninstall(ItemContextAbstractClass itemContext, bool putInStash = false)
		{
			ItemUiContext.Struct1084 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.itemUiContext_0 = this;
			@struct.itemContext = itemContext;
			@struct.putInStash = putInStash;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ItemUiContext.Struct1084>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600EE8E RID: 61070 RVA: 0x005CAD70 File Offset: 0x005C8F70
		public void method_15(IHealthController healthController, FoodDrinkItemClass foodDrink)
		{
			ItemUiContext.Class2936 @class = new ItemUiContext.Class2936();
			@class.itemUiContext_0 = this;
			@class.healthController = healthController;
			@class.foodDrink = foodDrink;
			@class.maxValue = (int)@class.foodDrink.FoodDrinkComponent.MaxResource;
			int minValue = (int)((float)@class.maxValue - @class.foodDrink.FoodDrinkComponent.HpPercent + 1f);
			this.SplitDialog.Show("Use".Localized(null).ToUpper(), 1, @class.maxValue, minValue, @class.maxValue, @class.maxValue, Input.mousePosition, new Action<int>(@class.method_0), new Action(@class.method_1), SplitDialog.ESplitDialogType.Int, false);
		}

		// Token: 0x0600EE8F RID: 61071 RVA: 0x005CAE24 File Offset: 0x005C9024
		public Task EquipItem(Item item)
		{
			ItemUiContext.Struct1073 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.itemUiContext_0 = this;
			@struct.item = item;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ItemUiContext.Struct1073>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600EE90 RID: 61072 RVA: 0x005CAE70 File Offset: 0x005C9070
		public void FoldItem(Item item)
		{
			EItemUiContextType contextType = this.ContextType;
			if (contextType - EItemUiContextType.InsuranceScreen <= 1)
			{
				return;
			}
			FoldableComponent foldableComponent;
			if (!InteractionsHandlerClass.CanFold(item, out foldableComponent))
			{
				return;
			}
			Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.MenuStock);
			GStruct154<GClass3428> value = InteractionsHandlerClass.Fold(foldableComponent, !foldableComponent.Folded, true);
			this.traderControllerClass.TryRunNetworkTransaction(value, null);
		}

		// Token: 0x0600EE91 RID: 61073 RVA: 0x005CAEC8 File Offset: 0x005C90C8
		public void RecodeItem(Item item)
		{
			RecodableComponent recodableComponent = ((GInterface412)item).RecodableComponent;
			this.traderControllerClass.TryRunNetworkTransaction(InteractionsHandlerClass.Recode(recodableComponent, !recodableComponent.IsEncoded, this.traderControllerClass.ID, true), null);
		}

		// Token: 0x0600EE92 RID: 61074 RVA: 0x005CAF10 File Offset: 0x005C9110
		public void OpenItem(CompoundItem item, ItemContextAbstractClass itemContext)
		{
			ItemUiContext.Class2937 @class = new ItemUiContext.Class2937();
			@class.item = item;
			@class.itemContext = itemContext;
			@class.itemUiContext_0 = this;
			LockableContainerItemClass lockableContainerItemClass = @class.item as LockableContainerItemClass;
			if (lockableContainerItemClass != null && lockableContainerItemClass.Lockable.Locked)
			{
				NotificationManagerClass.DisplayWarningNotification("Container is locked".Localized(null), ENotificationDurationType.Default);
				return;
			}
			AudioClip itemClip = Singleton<GUISounds>.Instance.GetItemClip(@class.item.ItemSound, EInventorySoundType.open);
			if (itemClip != null)
			{
				Singleton<GUISounds>.Instance.PlaySound(itemClip, false, false, 1f);
			}
			else
			{
				Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.MenuOpenContainer);
			}
			this.method_6<GridWindow, GClass3831>(@class.itemContext, this._gridWindowTemplate, new Func<GridWindow, GClass3831>(@class.method_0));
		}

		// Token: 0x0600EE93 RID: 61075 RVA: 0x005CAFC4 File Offset: 0x005C91C4
		public bool method_16(Weapon weapon)
		{
			GInterface415 ginterface = this.inventoryController_0;
			if (ginterface == null)
			{
				return false;
			}
			if (weapon.MalfState.State != Weapon.EMalfunctionState.Feed)
			{
				return false;
			}
			if (!ginterface.HasKnownMalfunction(weapon))
			{
				this.inventoryController_0.ExamineMalfunction(weapon, false);
			}
			return true;
		}

		// Token: 0x0600EE94 RID: 61076 RVA: 0x005CB004 File Offset: 0x005C9204
		public Task UnloadWeapon(Weapon weapon)
		{
			ItemUiContext.Struct1086 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.itemUiContext_0 = this;
			@struct.weapon = weapon;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ItemUiContext.Struct1086>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600EE95 RID: 61077 RVA: 0x005CB050 File Offset: 0x005C9250
		public void ReloadWeapon(Weapon weapon, IEnumerable<CompoundItem> collections)
		{
			ItemUiContext.Class2939 @class = new ItemUiContext.Class2939();
			@class.itemUiContext_0 = this;
			if (weapon.IsUnderBarrelDeviceActive)
			{
				return;
			}
			Slot magazineSlot = weapon.GetMagazineSlot();
			@class.magSlotAddress = magazineSlot.CreateItemAddress();
			if (this.method_16(weapon))
			{
				return;
			}
			@class.foundMagazine = this.method_18(magazineSlot, collections);
			if (@class.foundMagazine == null)
			{
				NotificationManagerClass.DisplayWarningNotification("Can't find any non-empty magazine".Localized(null), ENotificationDurationType.Default);
				return;
			}
			ItemUiContext.Class2940 class2 = new ItemUiContext.Class2940();
			if (@class.foundMagazine.PinLockState == EItemPinLockState.Locked)
			{
				NotificationManagerClass.DisplaySingletonWarningNotification(new InteractionsHandlerClass.GClass1606(@class.foundMagazine).GetLocalizedDescription(), ENotificationDurationType.Default);
				return;
			}
			class2.currentMagazine = weapon.GetCurrentMagazine();
			if (class2.currentMagazine != null && !this.traderControllerClass.Examined(class2.currentMagazine))
			{
				NotificationManagerClass.DisplaySingletonWarningNotification("Attached magazine is not examined.".Localized(null), ENotificationDurationType.Default);
				return;
			}
			if (class2.currentMagazine == null)
			{
				this.traderControllerClass.TryRunNetworkTransaction(InteractionsHandlerClass.Move(@class.foundMagazine, @class.magSlotAddress, this.traderControllerClass, true), null);
				return;
			}
			GClass3393 gclass = this.inventoryEquipment_0.GetPrioritizedGridsForUnloadedObject(true).Select(new Func<StashGridClass, GClass3393>(class2.method_0)).Where(new Func<GClass3393, bool>(ItemUiContext.Class2919.class2919_0.method_4)).OrderBy(new Func<GClass3393, int>(ItemUiContext.Class2919.class2919_0.method_5)).FirstOrDefault<GClass3393>();
			if (gclass != null)
			{
				this.traderControllerClass.TryRunNetworkTransaction(InteractionsHandlerClass.Swap(class2.currentMagazine, gclass, @class.foundMagazine, @class.magSlotAddress, this.traderControllerClass, true), null);
				return;
			}
			if (!GClass2340.InRaid)
			{
				NotificationManagerClass.DisplayWarningNotification("Can't find a place for item".Localized(null), ENotificationDurationType.Default);
				return;
			}
			this.traderControllerClass.ThrowItem(class2.currentMagazine, false, new Callback(@class.method_0));
		}

		// Token: 0x0600EE96 RID: 61078 RVA: 0x005CB22C File Offset: 0x005C942C
		public Task LoadWeapon(Weapon weapon, CompoundItem[] collections)
		{
			ItemUiContext.Struct1076 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.itemUiContext_0 = this;
			@struct.weapon = weapon;
			@struct.collections = collections;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ItemUiContext.Struct1076>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600EE97 RID: 61079 RVA: 0x005CB280 File Offset: 0x005C9480
		public Task InstallMod(ItemContextAbstractClass itemContext, CompoundItem[] collections)
		{
			ItemUiContext.Struct1074 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.itemUiContext_0 = this;
			@struct.itemContext = itemContext;
			@struct.collections = collections;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ItemUiContext.Struct1074>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600EE98 RID: 61080 RVA: 0x005CB2D4 File Offset: 0x005C94D4
		public Task UnloadAmmo(ItemContextAbstractClass itemContext)
		{
			ItemUiContext.Struct1085 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.itemUiContext_0 = this;
			@struct.itemContext = itemContext;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ItemUiContext.Struct1085>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600EE99 RID: 61081 RVA: 0x005CB320 File Offset: 0x005C9520
		public Task Disassemble(ItemContextAbstractClass itemContext)
		{
			ItemUiContext.Struct1072 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.itemUiContext_0 = this;
			@struct.itemContext = itemContext;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ItemUiContext.Struct1072>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600EE9A RID: 61082 RVA: 0x005CB36C File Offset: 0x005C956C
		public List<GStruct153> method_17(ItemContextAbstractClass itemContext, bool simulate)
		{
			Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.MenuWeaponDisassemble);
			Weapon weapon = itemContext.Item as Weapon;
			if (weapon == null)
			{
				throw new ArgumentException("Item to disassemble is not a weapon");
			}
			List<GStruct153> list = new List<GStruct153>();
			foreach (Mod item in weapon.Mods.Where(new Func<Mod, bool>(this.method_19)))
			{
				ItemContextAbstractClass itemContext2 = itemContext.CreateChild(item);
				GStruct153 item2 = this.QuickFindAppropriatePlace(itemContext2, this.traderControllerClass, !GClass2340.InRaid, false, false);
				if (item2.Succeeded)
				{
					list.Add(item2);
				}
			}
			if (simulate)
			{
				list.RollBack();
			}
			return list;
		}

		// Token: 0x0600EE9B RID: 61083 RVA: 0x005CB42C File Offset: 0x005C962C
		public static Task<IResult> smethod_0(TraderControllerClass itemController, Item item, GStruct153 operationResult, [CanBeNull] Callback callback = null)
		{
			ItemUiContext.Struct1078 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<IResult>.Create();
			@struct.itemController = itemController;
			@struct.item = item;
			@struct.operationResult = operationResult;
			@struct.callback = callback;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ItemUiContext.Struct1078>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600EE9C RID: 61084 RVA: 0x005CB488 File Offset: 0x005C9688
		public static void PlayOperationSound(Item item, IRaiseEvents operationResult)
		{
			GClass3411 gclass = operationResult as GClass3411;
			ItemAddress itemAddress;
			if (gclass == null)
			{
				GClass3424 gclass2 = operationResult as GClass3424;
				if (gclass2 == null)
				{
					GClass3417 gclass3 = operationResult as GClass3417;
					if (gclass3 == null)
					{
						GClass3425 gclass4 = operationResult as GClass3425;
						itemAddress = ((gclass4 != null) ? gclass4.TargetItem.Parent : null);
					}
					else
					{
						itemAddress = gclass3.TargetItem.Parent;
					}
				}
				else
				{
					itemAddress = gclass2.To;
				}
			}
			else
			{
				itemAddress = gclass.To;
			}
			ItemAddress itemAddress2 = itemAddress;
			GClass3391 gclass5 = itemAddress2 as GClass3391;
			Item item2;
			if (gclass5 == null)
			{
				GClass3392 gclass6 = itemAddress2 as GClass3392;
				item2 = ((gclass6 != null) ? gclass6.StackSlot.ParentItem : null);
			}
			else
			{
				item2 = gclass5.Slot.ParentItem;
			}
			Item item3 = item2;
			if (item3 is Weapon && item is Mod)
			{
				if (item is MagazineItemClass)
				{
					Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.MenuInstallMag);
					return;
				}
				EModClass modClass = ItemViewFactory.GetModClass(item.GetType());
				if (Singleton<GUISounds>.Instance.PlayItemSound(modClass))
				{
					return;
				}
			}
			Singleton<GUISounds>.Instance.PlayItemSound(item.ItemSound, (item3 is InventoryEquipment || item3 is MagazineItemClass) ? EInventorySoundType.use : EInventorySoundType.drop, false);
		}

		// Token: 0x0600EE9D RID: 61085 RVA: 0x005CB58C File Offset: 0x005C978C
		public GStruct153 QuickFindAppropriatePlace(ItemContextAbstractClass itemContext, TraderControllerClass controller, bool forcePutInStash = false, bool displayWarnings = true, bool simulate = true)
		{
			InteractionsHandlerClass.EMoveItemOrder emoveItemOrder = InteractionsHandlerClass.EMoveItemOrder.MoveToAnotherSide;
			Item item = itemContext.Item;
			CompoundItem compoundItem = this.compoundItem_2;
			IEnumerable<CompoundItem> enumerable;
			if (item.Parent.GetOwner().OwnerType == EOwnerType.Mail || forcePutInStash)
			{
				CompoundItem val;
				if ((val = compoundItem) == null)
				{
					val = (controller.Root ?? this.traderControllerClass.Root);
				}
				enumerable = val.ToEnumerable<CompoundItem>();
				emoveItemOrder |= InteractionsHandlerClass.EMoveItemOrder.IgnoreItemParent;
			}
			else
			{
				CompoundItem compoundItem2 = this.compoundItem_1 ?? this.inventoryController_0.Inventory.Equipment;
				if (compoundItem != null && !item.IsChildOf(compoundItem))
				{
					ETargetContainer targetContainer = compoundItem.IsChildOf(compoundItem2) ? ETargetContainer.Equipment : ETargetContainer.Stash;
					if (!itemContext.CanQuickMoveTo(targetContainer))
					{
						return new GClass1522("Can't find appropriate container");
					}
					enumerable = compoundItem.ToEnumerable<CompoundItem>();
				}
				else
				{
					bool flag;
					if (!(flag = (itemContext.CanQuickMoveTo(ETargetContainer.Stash) && !this.compoundItem_0.IsNullOrEmpty<CompoundItem>() && !this.compoundItem_0.Any(new Func<CompoundItem, bool>(item.IsChildOf)))) && !itemContext.CanQuickMoveTo(ETargetContainer.Equipment))
					{
						return new GClass1522("Can't find appropriate container");
					}
					enumerable = (flag ? this.compoundItem_0.First<CompoundItem>().ToEnumerable<CompoundItem>() : compoundItem2.ToEnumerable<CompoundItem>());
					if (flag && compoundItem2.Contains(item) && !enumerable.Contains(compoundItem2))
					{
						enumerable = enumerable.Concat(compoundItem2.ToEnumerable<CompoundItem>());
					}
				}
			}
			GStruct154<GInterface424> value = InteractionsHandlerClass.QuickFindAppropriatePlace(item, controller, enumerable, emoveItemOrder, simulate);
			if (value.Failed && displayWarnings)
			{
				InventoryError inventoryError = value.Error as InventoryError;
				string text = (inventoryError != null) ? inventoryError.GetLocalizedDescription() : value.Error.ToString();
				UnityEngine.Debug.LogWarningFormat("Cannot put {0}, {1}", new object[]
				{
					item,
					text
				});
				NotificationManagerClass.DisplayWarningNotification(text.Localized(null), ENotificationDurationType.Default);
			}
			return value;
		}

		// Token: 0x0600EE9E RID: 61086 RVA: 0x005CB750 File Offset: 0x005C9950
		public Task QuickMoveFromSortingTable(GClass3387 controller)
		{
			ItemUiContext.Struct1077 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.itemUiContext_0 = this;
			@struct.controller = controller;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ItemUiContext.Struct1077>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600EE9F RID: 61087 RVA: 0x005CB79C File Offset: 0x005C999C
		public GStruct153 QuickMoveToSortingTable(ItemContextAbstractClass itemContext, TraderControllerClass controller, bool simulate = true)
		{
			SortingTableItemClass sortingTable = this.inventoryController_0.Inventory.SortingTable;
			if (sortingTable == null)
			{
				return new GClass1522("SortingTable/NoSortingTableError");
			}
			if (!sortingTable.IsNotEmpty)
			{
				return new GClass1522("SortingTable/VisibilityError");
			}
			if (!itemContext.CanQuickMoveTo(ETargetContainer.SortingTable))
			{
				return new GClass1522("Can't find appropriate container");
			}
			Item item = itemContext.Item;
			GClass3393 gclass = sortingTable.Grid.FindLocationForItem(item);
			if (gclass == null)
			{
				return new GClass1549(item);
			}
			return InteractionsHandlerClass.Move(item, gclass, controller, simulate);
		}

		// Token: 0x0600EEA0 RID: 61088 RVA: 0x005CB830 File Offset: 0x005C9A30
		public MagazineItemClass method_18(Slot magazineSlot, IEnumerable<CompoundItem> collections)
		{
			ItemUiContext.Class2942 @class = new ItemUiContext.Class2942();
			@class.itemUiContext_0 = this;
			@class.magazineSlot = magazineSlot;
			return (GClass2340.InRaid ? this.inventoryController_0.GetReachableItemsOfType<MagazineItemClass>(null) : collections.GetTopLevelItems().OfType<MagazineItemClass>()).OrderByDescending(new Func<MagazineItemClass, bool>(ItemUiContext.Class2919.class2919_0.method_7)).ThenByDescending(new Func<MagazineItemClass, int>(ItemUiContext.Class2919.class2919_0.method_8)).FirstOrDefault(new Func<MagazineItemClass, bool>(@class.method_0));
		}

		// Token: 0x0600EEA1 RID: 61089 RVA: 0x005CB8CC File Offset: 0x005C9ACC
		public ItemInfoInteractionsAbstractClass<EItemInfoButton> GetItemContextInteractions(ItemContextAbstractClass itemContext, Action closeAction)
		{
			Action action;
			if ((action = closeAction) == null)
			{
				action = new Action(this.ContextMenu.Close);
			}
			closeAction = action;
			ItemInfoInteractionsAbstractClass<EItemInfoButton> itemContextInteractions = itemContext.GetItemContextInteractions(closeAction);
			if (itemContextInteractions != null)
			{
				return itemContextInteractions;
			}
			switch (itemContext.ViewType)
			{
			case EItemViewType.Empty:
			case EItemViewType.TradingSell:
			case EItemViewType.WeaponModdingSimple:
			case EItemViewType.Captcha:
			case EItemViewType.Dropdown:
				return new GClass3777();
			case EItemViewType.Handbook:
			case EItemViewType.Hideout:
				return new GClass3761(itemContext, this, closeAction);
			case EItemViewType.Inventory:
			case EItemViewType.HideoutAreaStash:
			case EItemViewType.Search:
			case EItemViewType.SearchMinimal:
			case EItemViewType.InventoryWithoutDiscard:
				return new GClass3758(itemContext, this, this.CompoundItem_0, closeAction);
			case EItemViewType.ScavInventory:
				return new GClass3768(itemContext, this, closeAction);
			case EItemViewType.TradingPlayer:
				return new GClass3767(itemContext, this, closeAction);
			case EItemViewType.TradingTrader:
				return new GClass3766(itemContext, this, closeAction);
			case EItemViewType.TransferPlayer:
				return new GClass3770(itemContext, this, closeAction);
			case EItemViewType.TransferTrader:
				return new GClass3771(itemContext, this, closeAction);
			case EItemViewType.Ragfair:
				return new GClass3772(this.ragFairClass, itemContext, this, closeAction);
			case EItemViewType.NewOffer:
				return new GClass3773(this.ragFairClass, itemContext, this, closeAction);
			case EItemViewType.Insurance:
			{
				GClass3466 gclass = itemContext as GClass3466;
				if (gclass != null)
				{
					return new GClass3774(this.insuranceCompanyClass, gclass, this, closeAction);
				}
				break;
			}
			case EItemViewType.Quest:
				return new GClass3765(itemContext, this, closeAction);
			case EItemViewType.EquipmentBuild:
				return new GClass3760(itemContext, this, closeAction);
			case EItemViewType.OtherPlayerProfile:
				return new GClass3763(itemContext, this, closeAction);
			case EItemViewType.OtherPlayerProfileSimple:
				return new GClass3764(itemContext, this, closeAction);
			case EItemViewType.InventoryDuringMatching:
				return new GClass3759(itemContext, this, this.CompoundItem_1, closeAction);
			}
			throw new ArgumentOutOfRangeException();
		}

		// Token: 0x0600EEA2 RID: 61090 RVA: 0x005CBA40 File Offset: 0x005C9C40
		public ItemView CreateSlotItemView(Item item, ItemContextAbstractClass sourceContext, TraderControllerClass itemController, IItemOwner itemOwner, SkillManager skills)
		{
			itemOwner = (itemOwner ?? item.Owner);
			EItemViewType viewType = sourceContext.ViewType;
			if (viewType == EItemViewType.Insurance)
			{
				return InsuranceSlotItemView.Create(item, sourceContext, itemController, itemOwner, this, skills, this.insuranceCompanyClass);
			}
			if (viewType == EItemViewType.Search)
			{
				return SelectableSlotItemView.Create(item, sourceContext, itemController, itemOwner, this, skills, this.insuranceCompanyClass);
			}
			if (viewType != EItemViewType.SearchMinimal)
			{
				return SlotItemView.Create(item, sourceContext, itemController, itemOwner, this, skills, this.insuranceCompanyClass, this.WishlistManager);
			}
			return TextOnlySelectableSlotItemView.Create(item, sourceContext, itemController, itemOwner, this, skills, this.insuranceCompanyClass);
		}

		// Token: 0x0600EEA3 RID: 61091 RVA: 0x005CBAC8 File Offset: 0x005C9CC8
		public ItemView CreateItemView(Item item, ItemContextAbstractClass sourceContext, ItemRotation rotation, TraderControllerClass itemController, IItemOwner itemOwner, FilterPanel filterPanel, global::IContainer container, bool slotView, bool canSelect)
		{
			EItemViewType viewType = sourceContext.ViewType;
			itemOwner = (itemOwner ?? item.Owner);
			GClass3461 gclass = sourceContext as GClass3461;
			if (gclass != null && !slotView)
			{
				return TransferItemView.Create(item, gclass, rotation, itemController, itemOwner, filterPanel, container, this, this.insuranceCompanyClass);
			}
			GClass3456 gclass2 = sourceContext as GClass3456;
			if (gclass2 != null && !slotView)
			{
				return ModdingSelectableItemView.Create(item, gclass2, rotation, itemController, itemOwner, filterPanel, container, this, this.insuranceCompanyClass, canSelect);
			}
			GClass3452<Item> gclass3 = sourceContext as GClass3452<Item>;
			if (gclass3 != null)
			{
				return GridItemView.Create(item, gclass3, rotation, itemController, itemOwner, filterPanel, container, this, this.insuranceCompanyClass, this.WishlistManager);
			}
			GClass3464 gclass4 = sourceContext as GClass3464;
			if (gclass4 != null)
			{
				return MailTransferItemsGridItemView.Create(item, gclass4, rotation, itemController, itemOwner, filterPanel, container, this, this.insuranceCompanyClass, this.WishlistManager);
			}
			GClass3455 gclass5 = sourceContext as GClass3455;
			if (gclass5 != null)
			{
				switch (viewType)
				{
				case EItemViewType.Inventory:
				case EItemViewType.ScavInventory:
				case EItemViewType.TradingPlayer:
				case EItemViewType.TradingTrader:
				case EItemViewType.TransferPlayer:
				case EItemViewType.TransferTrader:
				case EItemViewType.HideoutAreaStash:
				case EItemViewType.InventoryWithoutDiscard:
				case EItemViewType.InventoryDuringMatching:
					goto IL_1CE;
				case EItemViewType.Ragfair:
					return RagfairSelectableItemView.Create(item, gclass5, rotation, itemController, itemOwner, filterPanel, container, this, this.insuranceCompanyClass);
				case EItemViewType.WeaponModdingSimple:
					return HandoverItemView.Create(item, gclass5, rotation, itemController, itemOwner, filterPanel, container, this, this.insuranceCompanyClass);
				case EItemViewType.Hideout:
				case EItemViewType.Quest:
					return SelectableItemView.Create(item, gclass5, rotation, itemController, itemOwner, filterPanel, container, this, this.insuranceCompanyClass);
				case EItemViewType.Captcha:
					return CaptchaGridItemView.Create(item, gclass5, rotation, itemController, itemOwner, this);
				case EItemViewType.WeaponModdingInteractable:
					if (slotView)
					{
						goto IL_1CE;
					}
					break;
				case EItemViewType.Dropdown:
					return DropdownSelectableItemView.Create(item, gclass5, rotation, itemController, itemOwner, filterPanel, container, this, this.insuranceCompanyClass);
				}
				throw new InvalidEnumArgumentException(viewType.ToString());
			}
			IL_1CE:
			switch (viewType)
			{
			case EItemViewType.Handbook:
			case EItemViewType.Hideout:
			case EItemViewType.WeaponModdingInteractable:
				break;
			case EItemViewType.Inventory:
			case EItemViewType.ScavInventory:
			case EItemViewType.TransferPlayer:
			case EItemViewType.TransferTrader:
			case EItemViewType.Ragfair:
			case EItemViewType.Search:
			case EItemViewType.SearchMinimal:
			case EItemViewType.OtherPlayerProfile:
			case EItemViewType.OtherPlayerProfileSimple:
			case EItemViewType.InventoryWithoutDiscard:
			case EItemViewType.InventoryDuringMatching:
				goto IL_359;
			case EItemViewType.TradingPlayer:
				return TradingPlayerItemView.Create(item, sourceContext, rotation, this.traderClass, itemController, itemOwner, filterPanel, container, ((GClass3460)sourceContext).TradeMode, false, true, ETradingItemViewType.Person, this, this.insuranceCompanyClass, this.WishlistManager, slotView);
			case EItemViewType.TradingTrader:
				return TradingItemView.Create(item, sourceContext, rotation, this.traderClass, itemController, itemOwner, filterPanel, container, ((GClass3460)sourceContext).TradeMode, canSelect, !slotView, ETradingItemViewType.Person, this, this.insuranceCompanyClass, this.WishlistManager, slotView);
			case EItemViewType.TradingSell:
				return TradingPlayerItemView.Create(item, sourceContext, rotation, this.traderClass, itemController, itemOwner, filterPanel, container, ETradeMode.Sale, false, false, ETradingItemViewType.TradingTable, this, this.insuranceCompanyClass, this.WishlistManager, slotView);
			case EItemViewType.WeaponModdingSimple:
			case EItemViewType.Captcha:
			case EItemViewType.Drag:
			case EItemViewType.Dropdown:
			case EItemViewType.EquipmentBuild:
			case EItemViewType.TransferToHideoutAreaStash:
				goto IL_353;
			case EItemViewType.NewOffer:
				return RagfairNewOfferItemView.Create(item, (GClass3465)sourceContext, rotation, itemController, itemOwner, filterPanel, container, this, this.insuranceCompanyClass, canSelect);
			case EItemViewType.Insurance:
				return InsuranceItemView.Create(item, sourceContext, rotation, itemController, itemOwner, filterPanel, container, this, this.insuranceCompanyClass);
			case EItemViewType.Quest:
				return QuestItemView.Create(item, sourceContext, rotation, itemController, itemOwner, filterPanel, container, this, this.insuranceCompanyClass);
			case EItemViewType.HideoutAreaStash:
				if (!slotView)
				{
					goto IL_359;
				}
				if (!slotView)
				{
					goto IL_353;
				}
				break;
			default:
				goto IL_353;
			}
			return HideoutItemView.Create(item, sourceContext, rotation, itemController, this, this.insuranceCompanyClass, this.WishlistManager, slotView);
			IL_353:
			throw new ArgumentOutOfRangeException();
			IL_359:
			return GridItemView.Create(item, sourceContext, rotation, itemController, itemOwner, filterPanel, container, this, this.insuranceCompanyClass, this.WishlistManager);
		}

		// Token: 0x0600EEA5 RID: 61093 RVA: 0x00217F07 File Offset: 0x00216107
		[CompilerGenerated]
		public bool method_19(Mod x)
		{
			return this.traderControllerClass.Examined(x);
		}

		// Token: 0x0400B52F RID: 46383
		[Header("Tooltips")]
		[SerializeField]
		private SimpleTooltip _simpleTooltip;

		// Token: 0x0400B530 RID: 46384
		[SerializeField]
		private ItemTooltip _itemTooltip;

		// Token: 0x0400B531 RID: 46385
		[SerializeField]
		private PriceTooltip _priceTooltip;

		// Token: 0x0400B532 RID: 46386
		[SerializeField]
		private SkillTooltip _skillTooltip;

		// Token: 0x0400B533 RID: 46387
		[SerializeField]
		private CustomizationOfferTooltip _customizationOfferTooltip;

		// Token: 0x0400B534 RID: 46388
		[SerializeField]
		private MasteringTooltip _masteringTooltip;

		// Token: 0x0400B535 RID: 46389
		[SerializeField]
		private MultiLineTooltip _multiLineTooltip;

		// Token: 0x0400B536 RID: 46390
		[SerializeField]
		private CompoundTooltip _compoundTooltip;

		// Token: 0x0400B537 RID: 46391
		[SerializeField]
		private TaskRewardsTooltip _taskRewardsTooltip;

		// Token: 0x0400B538 RID: 46392
		[SerializeField]
		private TaskConditionsTooltip _taskConditionsTooltip;

		// Token: 0x0400B539 RID: 46393
		[SerializeField]
		private AchievementGlobalProgressTooltip _achievementGlobalProgressTooltip;

		// Token: 0x0400B53A RID: 46394
		[SerializeField]
		private QuestItemsUnloadWindow _questItemsUnloadWindow;

		// Token: 0x0400B53B RID: 46395
		[Header("Windows")]
		[SerializeField]
		private RepairWindow _repairWindowTemplate;

		// Token: 0x0400B53C RID: 46396
		[SerializeField]
		private InsuranceWindow _insuranceWindowTemplate;

		// Token: 0x0400B53D RID: 46397
		[SerializeField]
		private ItemsListWindow _itemsListWindow;

		// Token: 0x0400B53E RID: 46398
		[SerializeField]
		private SplitDialog _splitDialogTemplate;

		// Token: 0x0400B53F RID: 46399
		[SerializeField]
		private InfoWindow _infoWindowTemplate;

		// Token: 0x0400B540 RID: 46400
		[SerializeField]
		private MessageWindow _messageWindow;

		// Token: 0x0400B541 RID: 46401
		[SerializeField]
		private MessageWindow _scrolledMessageWindow;

		// Token: 0x0400B542 RID: 46402
		[SerializeField]
		private GroupInviteWindow _groupInviteWindow;

		// Token: 0x0400B543 RID: 46403
		[SerializeField]
		private RaidInviteWindow _raidInviteWindow;

		// Token: 0x0400B544 RID: 46404
		[SerializeField]
		private AcceptQuestChangeWindow _acceptQuestChangeWindow;

		// Token: 0x0400B545 RID: 46405
		[SerializeField]
		private PlayersInviteWindow _playersInviteWindow;

		// Token: 0x0400B546 RID: 46406
		[SerializeField]
		private HandoverExchangeableItemsWindow _handoverItemsWindow;

		// Token: 0x0400B547 RID: 46407
		[SerializeField]
		private AssembleBuildWindow _missingBuildItemsWindow;

		// Token: 0x0400B548 RID: 46408
		[SerializeField]
		private EditBuildNameWindow _editBuildNameWindow;

		// Token: 0x0400B549 RID: 46409
		[SerializeField]
		private MagPresetsWindow _magPresetWindow;

		// Token: 0x0400B54A RID: 46410
		[SerializeField]
		private AddOfferWindow _addOfferWindow;

		// Token: 0x0400B54B RID: 46411
		[SerializeField]
		private PlayerEquipmentWindow _playerEquipmentWindow;

		// Token: 0x0400B54C RID: 46412
		[SerializeField]
		private GridWindow _gridWindowTemplate;

		// Token: 0x0400B54D RID: 46413
		[SerializeField]
		private EditTagWindow _editTagWindowTemplate;

		// Token: 0x0400B54E RID: 46414
		[SerializeField]
		private ClothingConfirmationWindow _clothingConfirmation;

		// Token: 0x0400B54F RID: 46415
		[SerializeField]
		private CaptchaHandler _captchaHandler;

		// Token: 0x0400B550 RID: 46416
		[SerializeField]
		private EquipItemWindow _equipItemWindow;

		// Token: 0x0400B551 RID: 46417
		[SerializeField]
		private HandoverQuestItemsWindow _handoverQuestItemsWindow;

		// Token: 0x0400B552 RID: 46418
		[SerializeField]
		private DelayTypeWindow _delayTypeWindow;

		// Token: 0x0400B553 RID: 46419
		[SerializeField]
		private StashSearchWindow _stashSearchWindow;

		// Token: 0x0400B554 RID: 46420
		[SerializeField]
		private SortingTableWindow _sortingTableWindow;

		// Token: 0x0400B555 RID: 46421
		[Header("Other")]
		[SerializeField]
		private RectTransform _infoWindowsContainer;

		// Token: 0x0400B556 RID: 46422
		[SerializeField]
		private WeaponPreviewPool _weaponPreviewPool;

		// Token: 0x0400B557 RID: 46423
		[SerializeField]
		private SelectItemContextMenu _selectItemMenu;

		// Token: 0x0400B558 RID: 46424
		[SerializeField]
		private SimpleContextMenu _contextMenu;

		// Token: 0x0400B559 RID: 46425
		[SerializeField]
		private RectTransform _contextMenuArea;

		// Token: 0x0400B55A RID: 46426
		[SerializeField]
		public Transform DragLayer;

		// Token: 0x0400B55B RID: 46427
		[CompilerGenerated]
		private Action<IEffect> action_0;

		// Token: 0x0400B55C RID: 46428
		[CompilerGenerated]
		private Action<bool> action_1;

		// Token: 0x0400B55D RID: 46429
		private readonly HashSet<ItemContextAbstractClass> hashSet_1 = new HashSet<ItemContextAbstractClass>();

		// Token: 0x0400B55E RID: 46430
		private ItemContextClass itemContextClass;

		// Token: 0x0400B55F RID: 46431
		private readonly Dictionary<EItemInfoButton, string> dictionary_0 = new Dictionary<EItemInfoButton, string>();

		// Token: 0x0400B560 RID: 46432
		private readonly Dictionary<ECommand, EBoundItem> dictionary_1 = new Dictionary<ECommand, EBoundItem>(7, GClass866<ECommand>.EqualityComparer)
		{
			{
				ECommand.SelectFastSlot4,
				EBoundItem.Item4
			},
			{
				ECommand.SelectFastSlot5,
				EBoundItem.Item5
			},
			{
				ECommand.SelectFastSlot6,
				EBoundItem.Item6
			},
			{
				ECommand.SelectFastSlot7,
				EBoundItem.Item7
			},
			{
				ECommand.SelectFastSlot8,
				EBoundItem.Item8
			},
			{
				ECommand.SelectFastSlot9,
				EBoundItem.Item9
			},
			{
				ECommand.SelectFastSlot0,
				EBoundItem.Item10
			}
		};

		// Token: 0x0400B561 RID: 46433
		private readonly List<ItemUiContext.Class2918> list_1 = new List<ItemUiContext.Class2918>();

		// Token: 0x0400B562 RID: 46434
		private TraderControllerClass traderControllerClass;

		// Token: 0x0400B563 RID: 46435
		private InventoryController inventoryController_0;

		// Token: 0x0400B564 RID: 46436
		private Profile profile_0;

		// Token: 0x0400B565 RID: 46437
		private Inventory inventory_0;

		// Token: 0x0400B566 RID: 46438
		private IHealthController ihealthController_0;

		// Token: 0x0400B567 RID: 46439
		private CompoundItem[] compoundItem_0;

		// Token: 0x0400B568 RID: 46440
		private CompoundItem compoundItem_1;

		// Token: 0x0400B569 RID: 46441
		private InsuranceCompanyClass insuranceCompanyClass;

		// Token: 0x0400B56A RID: 46442
		private RagFairClass ragFairClass;

		// Token: 0x0400B56B RID: 46443
		private TraderClass traderClass;

		// Token: 0x0400B56C RID: 46444
		private InventoryEquipment inventoryEquipment_0;

		// Token: 0x0400B56D RID: 46445
		private AbstractQuestControllerClass abstractQuestControllerClass;

		// Token: 0x0400B56E RID: 46446
		private SplitDialog splitDialog_0;

		// Token: 0x0400B56F RID: 46447
		private ECursorResult ecursorResult_0;

		// Token: 0x0400B570 RID: 46448
		private bool bool_0;

		// Token: 0x0400B571 RID: 46449
		private readonly Queue<Func<GClass3829>> queue_0 = new Queue<Func<GClass3829>>();

		// Token: 0x0400B572 RID: 46450
		private GClass3829 gclass3829_0;

		// Token: 0x0400B573 RID: 46451
		private ItemInfoInteractionsAbstractClass<EItemInfoButton> gclass3753_0;

		// Token: 0x0400B574 RID: 46452
		[CompilerGenerated]
		private static ItemUiContext itemUiContext_0;

		// Token: 0x0400B575 RID: 46453
		[CompilerGenerated]
		private ContextInteractionSwitcherClass contextInteractionSwitcherClass;

		// Token: 0x0400B576 RID: 46454
		[CompilerGenerated]
		private ISession iSession;

		// Token: 0x0400B577 RID: 46455
		[CompilerGenerated]
		private IBackEndSession iBackEndSession;

		// Token: 0x0400B578 RID: 46456
		[CompilerGenerated]
		private EItemUiContextType eitemUiContextType_0;

		// Token: 0x0400B579 RID: 46457
		[CompilerGenerated]
		private ItemContextAbstractClass itemContextAbstractClass;

		// Token: 0x0400B57A RID: 46458
		private readonly BindableStateClass<GClass3831> gclass1643_0 = new BindableStateClass<GClass3831>();

		// Token: 0x0400B57B RID: 46459
		private CompoundItem compoundItem_2;

		// Token: 0x0400B57C RID: 46460
		private const string string_0 = "MagPreset/LoadingComplete";

		// Token: 0x0400B57D RID: 46461
		[CompilerGenerated]
		private Action<Weapon> action_2;

		// Token: 0x020034EA RID: 13546
		public class Class2918
		{
			// Token: 0x06014D1C RID: 85276 RVA: 0x006FDC08 File Offset: 0x006FBE08
			public Class2918(Item item, UIInputNode window, Type windowType, bool single, GClass3829 windowContext)
			{
				this.Item = item;
				this.Window = window;
				this.WindowType = windowType;
				this.WindowContext = windowContext;
				this.Index = ItemUiContext.Class2918.Int_0;
				this.Single = single;
				ItemUiContext.Class2918.Int_0++;
			}

			// Token: 0x0401181A RID: 71706
			[NonSerialized]
			public static int Int_0;

			// Token: 0x0401181B RID: 71707
			public readonly Item Item;

			// Token: 0x0401181C RID: 71708
			public readonly UIInputNode Window;

			// Token: 0x0401181D RID: 71709
			public readonly Type WindowType;

			// Token: 0x0401181E RID: 71710
			public readonly GClass3829 WindowContext;

			// Token: 0x0401181F RID: 71711
			public readonly int Index;

			// Token: 0x04011820 RID: 71712
			public readonly bool Single;
		}

		// Token: 0x020034EB RID: 13547
		[CompilerGenerated]
		[Serializable]
		public class Class2919
		{
			// Token: 0x06014D1F RID: 85279 RVA: 0x00259FC7 File Offset: 0x002581C7
			public bool method_0(Item item)
			{
				return item.QuestItem;
			}

			// Token: 0x06014D20 RID: 85280 RVA: 0x00259FCF File Offset: 0x002581CF
			public bool method_1(AmmoItemClass item)
			{
				return item.SpawnedInSession;
			}

			// Token: 0x06014D21 RID: 85281 RVA: 0x00259FD7 File Offset: 0x002581D7
			public int method_2(AmmoItemClass item)
			{
				return item.StackObjectsCount;
			}

			// Token: 0x06014D22 RID: 85282 RVA: 0x00259FDF File Offset: 0x002581DF
			public int method_3(Item x, Item y)
			{
				return x.StackObjectsCount.CompareTo(y.StackObjectsCount);
			}

			// Token: 0x06014D23 RID: 85283 RVA: 0x00259FF2 File Offset: 0x002581F2
			public bool method_4(GClass3393 g)
			{
				return g != null;
			}

			// Token: 0x06014D24 RID: 85284 RVA: 0x00259FF8 File Offset: 0x002581F8
			public int method_5(GClass3393 g)
			{
				return g.Grid.GridWidth * g.Grid.GridHeight;
			}

			// Token: 0x06014D25 RID: 85285 RVA: 0x0025A011 File Offset: 0x00258211
			public IEnumerable<Slot> method_6(Weapon weapon)
			{
				return weapon.AllSlots;
			}

			// Token: 0x06014D26 RID: 85286 RVA: 0x0025A019 File Offset: 0x00258219
			public bool method_7(MagazineItemClass mag)
			{
				return mag.PinLockState != EItemPinLockState.Locked;
			}

			// Token: 0x06014D27 RID: 85287 RVA: 0x0025A027 File Offset: 0x00258227
			public int method_8(MagazineItemClass mag)
			{
				return mag.Count;
			}

			// Token: 0x04011821 RID: 71713
			public static readonly ItemUiContext.Class2919 class2919_0 = new ItemUiContext.Class2919();

			// Token: 0x04011822 RID: 71714
			public static Func<Item, bool> func_0;

			// Token: 0x04011823 RID: 71715
			public static Func<AmmoItemClass, bool> func_1;

			// Token: 0x04011824 RID: 71716
			public static Func<AmmoItemClass, int> func_2;

			// Token: 0x04011825 RID: 71717
			public static Comparison<Item> comparison_0;

			// Token: 0x04011826 RID: 71718
			public static Func<GClass3393, bool> func_3;

			// Token: 0x04011827 RID: 71719
			public static Func<GClass3393, int> func_4;

			// Token: 0x04011828 RID: 71720
			public static Func<Weapon, IEnumerable<Slot>> func_5;

			// Token: 0x04011829 RID: 71721
			public static Func<MagazineItemClass, bool> func_6;

			// Token: 0x0401182A RID: 71722
			public static Func<MagazineItemClass, int> func_7;
		}

		// Token: 0x020034EC RID: 13548
		[CompilerGenerated]
		[Serializable]
		public class Class2920<TWindow, TContext> where TWindow : Window<TContext>, GInterface488 where TContext : GClass3829, new()
		{
			// Token: 0x06014D2A RID: 85290 RVA: 0x0025A043 File Offset: 0x00258243
			public bool method_0(ItemUiContext.Class2918 data)
			{
				return data.Window is GridWindow;
			}

			// Token: 0x0401182B RID: 71723
			public static readonly ItemUiContext.Class2920<TWindow, TContext> class2920_0 = new ItemUiContext.Class2920<TWindow, TContext>();

			// Token: 0x0401182C RID: 71724
			public static Func<ItemUiContext.Class2918, bool> func_0;
		}

		// Token: 0x020034ED RID: 13549
		[CompilerGenerated]
		public class Class2921
		{
			// Token: 0x06014D2C RID: 85292 RVA: 0x0025A05B File Offset: 0x0025825B
			public void method_0()
			{
				this.taskSource.SetResult(true);
			}

			// Token: 0x06014D2D RID: 85293 RVA: 0x0025A069 File Offset: 0x00258269
			public void method_1()
			{
				this.taskSource.SetResult(false);
			}

			// Token: 0x0401182D RID: 71725
			public TaskCompletionSource<bool> taskSource;
		}

		// Token: 0x020034EE RID: 13550
		[CompilerGenerated]
		public class Class2922
		{
			// Token: 0x06014D2F RID: 85295 RVA: 0x0025A07F File Offset: 0x0025827F
			public void method_0()
			{
				this.taskSource.SetResult(true);
			}

			// Token: 0x06014D30 RID: 85296 RVA: 0x0025A08D File Offset: 0x0025828D
			public void method_1()
			{
				this.taskSource.SetResult(false);
			}

			// Token: 0x0401182E RID: 71726
			public TaskCompletionSource<bool> taskSource;
		}

		// Token: 0x020034EF RID: 13551
		[CompilerGenerated]
		public class Class2923
		{
			// Token: 0x06014D32 RID: 85298 RVA: 0x0025A0A3 File Offset: 0x002582A3
			public void method_0()
			{
				Action action = this.acceptAction;
				if (action == null)
				{
					return;
				}
				action();
			}

			// Token: 0x06014D33 RID: 85299 RVA: 0x0025A0B5 File Offset: 0x002582B5
			public void method_1()
			{
				Action action = this.cancelAction;
				if (action == null)
				{
					return;
				}
				action();
			}

			// Token: 0x06014D34 RID: 85300 RVA: 0x006FDC58 File Offset: 0x006FBE58
			public void method_2()
			{
				this.windowContext.OnAccept -= this.method_0;
				this.windowContext.OnDecline -= this.method_1;
				this.windowContext.OnClose -= this.method_2;
			}

			// Token: 0x0401182F RID: 71727
			public Action acceptAction;

			// Token: 0x04011830 RID: 71728
			public Action cancelAction;

			// Token: 0x04011831 RID: 71729
			public GClass3834 windowContext;
		}

		// Token: 0x020034F0 RID: 13552
		[CompilerGenerated]
		public class Class2924<T, U> where T : Window<U>, GInterface488 where U : GClass3829, new()
		{
			// Token: 0x06014D36 RID: 85302 RVA: 0x0025A0CF File Offset: 0x002582CF
			public void method_0()
			{
				this.itemUiContext_0.method_7(this.windowData);
			}

			// Token: 0x06014D37 RID: 85303 RVA: 0x006FDCAC File Offset: 0x006FBEAC
			public void method_1()
			{
				this.context.OnSelected -= this.method_0;
				this.context.OnClose -= this.method_1;
				this.itemUiContext_0.list_1.Remove(this.windowData);
				this.itemUiContext_0._children.Remove(this.window);
				bool flag = this.itemUiContext_0.EPriorityWindowMode_0 == GClass1085.EPriorityWindowMode.Auto;
				ItemUiContext.Class2918 @class = this.itemUiContext_0.list_1.LastOrDefault(new Func<ItemUiContext.Class2918, bool>(ItemUiContext.Class2920<T, U>.class2920_0.method_0));
				GClass3829 gclass = (@class != null) ? @class.WindowContext : null;
				if (flag && gclass != null)
				{
					gclass.SetSelected();
				}
				UnityEngine.Object.Destroy(this.window.gameObject);
			}

			// Token: 0x04011832 RID: 71730
			public ItemUiContext itemUiContext_0;

			// Token: 0x04011833 RID: 71731
			public ItemUiContext.Class2918 windowData;

			// Token: 0x04011834 RID: 71732
			public U context;

			// Token: 0x04011835 RID: 71733
			public T window;
		}

		// Token: 0x020034F1 RID: 13553
		[CompilerGenerated]
		public class Class2925
		{
			// Token: 0x06014D39 RID: 85305 RVA: 0x006FDD90 File Offset: 0x006FBF90
			public GClass3834 method_0()
			{
				return this.itemUiContext_0.method_10<GClass3834>(this.itemUiContext_0._delayTypeWindow, this.itemUiContext_0._delayTypeWindow.Show(this.title, this.message, this.itemUiContext_0.Session, this.imageUrl, this.time));
			}

			// Token: 0x04011836 RID: 71734
			public ItemUiContext itemUiContext_0;

			// Token: 0x04011837 RID: 71735
			public string title;

			// Token: 0x04011838 RID: 71736
			public string message;

			// Token: 0x04011839 RID: 71737
			public string imageUrl;

			// Token: 0x0401183A RID: 71738
			public float time;
		}

		// Token: 0x020034F2 RID: 13554
		[CompilerGenerated]
		public class Class2926<T> where T : GClass3829, new()
		{
			// Token: 0x06014D3B RID: 85307 RVA: 0x0025A0F2 File Offset: 0x002582F2
			public void method_0()
			{
				this.itemUiContext_0.method_7(this.windowData);
			}

			// Token: 0x06014D3C RID: 85308 RVA: 0x006FDDE8 File Offset: 0x006FBFE8
			public void method_1()
			{
				this.windowContext.OnSelected -= this.method_0;
				this.windowContext.OnClose -= this.method_1;
				this.itemUiContext_0.list_1.Remove(this.windowData);
				this.itemUiContext_0._children.Remove(this.window);
			}

			// Token: 0x0401183B RID: 71739
			public ItemUiContext itemUiContext_0;

			// Token: 0x0401183C RID: 71740
			public ItemUiContext.Class2918 windowData;

			// Token: 0x0401183D RID: 71741
			public T windowContext;

			// Token: 0x0401183E RID: 71742
			public Window<T> window;
		}

		// Token: 0x020034F3 RID: 13555
		[CompilerGenerated]
		public class Class2927
		{
			// Token: 0x06014D3E RID: 85310 RVA: 0x0025A10D File Offset: 0x0025830D
			public GClass3829 method_0(InfoWindow window)
			{
				return window.Show(this.itemContext, this.itemUiContext_0.traderControllerClass, this.itemUiContext_0.traderClass, this.itemUiContext_0, this.contextInteractions);
			}

			// Token: 0x0401183F RID: 71743
			public ItemContextAbstractClass itemContext;

			// Token: 0x04011840 RID: 71744
			public ItemUiContext itemUiContext_0;

			// Token: 0x04011841 RID: 71745
			public ItemInfoInteractionsAbstractClass<EItemInfoButton> contextInteractions;
		}

		// Token: 0x020034F4 RID: 13556
		[CompilerGenerated]
		public class Class2928
		{
			// Token: 0x06014D40 RID: 85312 RVA: 0x006FDE5C File Offset: 0x006FC05C
			public Task<bool> method_0(CompoundItem container)
			{
				ItemUiContext.Class2928.Struct1069 @struct;
				@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
				@struct.class2928_0 = this;
				@struct.container = container;
				@struct.int_0 = -1;
				@struct.asyncTaskMethodBuilder_0.Start<ItemUiContext.Class2928.Struct1069>(ref @struct);
				return @struct.asyncTaskMethodBuilder_0.Task;
			}

			// Token: 0x06014D41 RID: 85313 RVA: 0x0025A145 File Offset: 0x00258345
			public bool method_1(AmmoItemClass ammoStack)
			{
				return ammoStack.TemplateId == this.ammoTemplateId && this.itemUiContext_0.method_12(ammoStack);
			}

			// Token: 0x04011842 RID: 71746
			public List<AmmoItemClass> ammo;

			// Token: 0x04011843 RID: 71747
			public string ammoTemplateId;

			// Token: 0x04011844 RID: 71748
			public ItemUiContext itemUiContext_0;

			// Token: 0x04011845 RID: 71749
			public MagazineItemClass magazine;

			// Token: 0x02003ACA RID: 15050
			[StructLayout(LayoutKind.Auto)]
			public struct Struct1069 : IAsyncStateMachine
			{
				// Token: 0x060161D5 RID: 90581 RVA: 0x0073AE74 File Offset: 0x00739074
				public void MoveNext()
				{
					int num = this.int_0;
					ItemUiContext.Class2928 @class = this.class2928_0;
					bool result;
					try
					{
						if (num != 0)
						{
							this.container.GetAllAssembledItems(@class.ammo);
							List<AmmoItemClass> list = @class.ammo.Where(new Func<AmmoItemClass, bool>(@class.method_1)).OrderBy(new Func<AmmoItemClass, bool>(ItemUiContext.Class2919.class2919_0.method_1)).ThenBy(new Func<AmmoItemClass, int>(ItemUiContext.Class2919.class2919_0.method_2)).ToList<AmmoItemClass>();
							@class.ammo.Clear();
							this.Enumerator_0 = list.GetEnumerator();
						}
						try
						{
							TaskAwaiter<IResult> taskAwaiter_;
							if (num == 0)
							{
								taskAwaiter_ = this.TaskAwaiter_0;
								this.TaskAwaiter_0 = default(TaskAwaiter<IResult>);
								int num2 = -1;
								num = -1;
								this.int_0 = num2;
								goto IL_188;
							}
							goto IL_FE;
							IL_F7:
							this.AmmoItemClass = null;
							IL_FE:
							if (!this.Enumerator_0.MoveNext())
							{
								goto IL_1DE;
							}
							this.AmmoItemClass = this.Enumerator_0.Current;
							IL_11F:
							this.Int_1 = this.AmmoItemClass.StackObjectsCount;
							if (this.Int_1 == 0)
							{
								goto IL_F7;
							}
							GStruct153 operationResult = @class.magazine.Apply(@class.itemUiContext_0.traderControllerClass, this.AmmoItemClass, int.MaxValue, true);
							if (operationResult.Failed)
							{
								result = true;
								goto IL_207;
							}
							taskAwaiter_ = @class.itemUiContext_0.traderControllerClass.TryRunNetworkTransaction(operationResult, null).GetAwaiter();
							if (!taskAwaiter_.IsCompleted)
							{
								int num3 = 0;
								num = 0;
								this.int_0 = num3;
								this.TaskAwaiter_0 = taskAwaiter_;
								this.asyncTaskMethodBuilder_0.AwaitUnsafeOnCompleted<TaskAwaiter<IResult>, ItemUiContext.Class2928.Struct1069>(ref taskAwaiter_, ref this);
								return;
							}
							IL_188:
							if (taskAwaiter_.GetResult().Failed)
							{
								result = true;
								goto IL_207;
							}
							if (@class.magazine.MaxCount == @class.magazine.Count)
							{
								result = true;
								goto IL_207;
							}
							if (this.Int_1 == this.AmmoItemClass.StackObjectsCount)
							{
								goto IL_F7;
							}
							goto IL_11F;
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)this.Enumerator_0).Dispose();
							}
						}
						IL_1DE:
						this.Enumerator_0 = default(List<AmmoItemClass>.Enumerator);
						result = false;
					}
					catch (Exception exception)
					{
						this.int_0 = -2;
						this.asyncTaskMethodBuilder_0.SetException(exception);
						return;
					}
					IL_207:
					this.int_0 = -2;
					this.asyncTaskMethodBuilder_0.SetResult(result);
				}

				// Token: 0x060161D6 RID: 90582 RVA: 0x00269C68 File Offset: 0x00267E68
				[DebuggerHidden]
				public void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					this.asyncTaskMethodBuilder_0.SetStateMachine(stateMachine);
				}

				// Token: 0x04012C6B RID: 76907
				public int int_0;

				// Token: 0x04012C6C RID: 76908
				public AsyncTaskMethodBuilder<bool> asyncTaskMethodBuilder_0;

				// Token: 0x04012C6D RID: 76909
				public CompoundItem container;

				// Token: 0x04012C6E RID: 76910
				public ItemUiContext.Class2928 class2928_0;

				// Token: 0x04012C6F RID: 76911
				[NonSerialized]
				public List<AmmoItemClass>.Enumerator Enumerator_0;

				// Token: 0x04012C70 RID: 76912
				[NonSerialized]
				public AmmoItemClass AmmoItemClass;

				// Token: 0x04012C71 RID: 76913
				[NonSerialized]
				public int Int_1;

				// Token: 0x04012C72 RID: 76914
				[NonSerialized]
				public TaskAwaiter<IResult> TaskAwaiter_0;
			}
		}

		// Token: 0x020034F5 RID: 13557
		[CompilerGenerated]
		public class Class2929
		{
			// Token: 0x06014D43 RID: 85315 RVA: 0x0025A175 File Offset: 0x00258375
			public bool method_0()
			{
				return this.targetItem.StackObjectsCount >= this.targetItem.StackMaxSize;
			}

			// Token: 0x06014D44 RID: 85316 RVA: 0x006FDEA8 File Offset: 0x006FC0A8
			public Task method_1(Item container)
			{
				ItemUiContext.Class2929.Struct1070 @struct;
				@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
				@struct.class2929_0 = this;
				@struct.container = container;
				@struct.int_0 = -1;
				@struct.asyncTaskMethodBuilder_0.Start<ItemUiContext.Class2929.Struct1070>(ref @struct);
				return @struct.asyncTaskMethodBuilder_0.Task;
			}

			// Token: 0x06014D45 RID: 85317 RVA: 0x0025A192 File Offset: 0x00258392
			public bool method_2(Item x)
			{
				return !this.targetItem.IsSameItem(x) || !this.itemUiContext_0.method_12(x);
			}

			// Token: 0x06014D46 RID: 85318 RVA: 0x0025A1B3 File Offset: 0x002583B3
			public void method_3(GEventArgs18 args)
			{
				this.inventoryChanged |= (args.Item != this.targetItem && args.Item != this.currentSource);
			}

			// Token: 0x06014D47 RID: 85319 RVA: 0x0025A1E4 File Offset: 0x002583E4
			public void method_4(GEventArgs3 args)
			{
				if (args.Status == CommandStatus.Succeed)
				{
					this.inventoryChanged |= (args.Item != this.targetItem && args.Item != this.currentSource);
				}
			}

			// Token: 0x04011846 RID: 71750
			public Item targetItem;

			// Token: 0x04011847 RID: 71751
			public List<Item> sourcesBuffer;

			// Token: 0x04011848 RID: 71752
			public ItemUiContext itemUiContext_0;

			// Token: 0x04011849 RID: 71753
			public Item currentSource;

			// Token: 0x0401184A RID: 71754
			public bool inventoryChanged;

			// Token: 0x02003ACB RID: 15051
			[StructLayout(LayoutKind.Auto)]
			public struct Struct1070 : IAsyncStateMachine
			{
				// Token: 0x060161D7 RID: 90583 RVA: 0x0073B0D0 File Offset: 0x007392D0
				public void MoveNext()
				{
					int num = this.int_0;
					ItemUiContext.Class2929 @class = this.class2929_0;
					try
					{
						TaskAwaiter<IResult> taskAwaiter_;
						if (num == 0)
						{
							taskAwaiter_ = this.TaskAwaiter_0;
							this.TaskAwaiter_0 = default(TaskAwaiter<IResult>);
							this.int_0 = -1;
							goto IL_142;
						}
						if (this.container == null || @class.method_0())
						{
							goto IL_19A;
						}
						this.Int_1 = 0;
						@class.sourcesBuffer.Clear();
						this.container.GetAllAssembledItemsNonAlloc(@class.sourcesBuffer);
						@class.sourcesBuffer.RemoveAll(new Predicate<Item>(@class.method_2));
						@class.sourcesBuffer.Sort(new Comparison<Item>(ItemUiContext.Class2919.class2919_0.method_3));
						IL_111:
						while (!@class.method_0() && this.Int_1 < @class.sourcesBuffer.Count)
						{
							ItemUiContext.Class2929 class2 = @class;
							List<Item> sourcesBuffer = @class.sourcesBuffer;
							int int_ = this.Int_1;
							this.Int_1 = int_ + 1;
							class2.currentSource = sourcesBuffer[int_];
							GStruct154<GInterface429> value = InteractionsHandlerClass.TransferOrMerge(@class.currentSource, @class.targetItem, @class.itemUiContext_0.traderControllerClass, true);
							if (!value.Failed)
							{
								taskAwaiter_ = @class.itemUiContext_0.traderControllerClass.TryRunNetworkTransaction(value, null).GetAwaiter();
								if (taskAwaiter_.IsCompleted)
								{
									goto IL_142;
								}
								this.int_0 = 0;
								this.TaskAwaiter_0 = taskAwaiter_;
								this.asyncTaskMethodBuilder_0.AwaitUnsafeOnCompleted<TaskAwaiter<IResult>, ItemUiContext.Class2929.Struct1070>(ref taskAwaiter_, ref this);
								return;
							}
						}
						goto IL_17F;
						IL_142:
						taskAwaiter_.GetResult();
						if (!@class.inventoryChanged)
						{
							goto IL_111;
						}
						UnityEngine.Debug.LogError("TopUp canceled due to inventory changes!");
						IL_17F:;
					}
					catch (Exception exception)
					{
						this.int_0 = -2;
						this.asyncTaskMethodBuilder_0.SetException(exception);
						return;
					}
					IL_19A:
					this.int_0 = -2;
					this.asyncTaskMethodBuilder_0.SetResult();
				}

				// Token: 0x060161D8 RID: 90584 RVA: 0x00269C76 File Offset: 0x00267E76
				[DebuggerHidden]
				public void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					this.asyncTaskMethodBuilder_0.SetStateMachine(stateMachine);
				}

				// Token: 0x04012C73 RID: 76915
				public int int_0;

				// Token: 0x04012C74 RID: 76916
				public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

				// Token: 0x04012C75 RID: 76917
				public Item container;

				// Token: 0x04012C76 RID: 76918
				public ItemUiContext.Class2929 class2929_0;

				// Token: 0x04012C77 RID: 76919
				[NonSerialized]
				public int Int_1;

				// Token: 0x04012C78 RID: 76920
				[NonSerialized]
				public TaskAwaiter<IResult> TaskAwaiter_0;
			}
		}

		// Token: 0x020034F6 RID: 13558
		[CompilerGenerated]
		public class Class2930
		{
			// Token: 0x06014D49 RID: 85321 RVA: 0x006FDEF4 File Offset: 0x006FC0F4
			public bool method_0(Item container)
			{
				if (container == null)
				{
					return false;
				}
				this.itemsBuffer.Clear();
				container.GetAllAssembledItemsNonAlloc(this.itemsBuffer);
				this.itemsBuffer.RemoveAll(new Predicate<Item>(this.method_1));
				if (this.itemsBuffer.Count > 0)
				{
					this.itemsBuffer.Clear();
					return true;
				}
				return false;
			}

			// Token: 0x06014D4A RID: 85322 RVA: 0x0025A226 File Offset: 0x00258426
			public bool method_1(Item x)
			{
				return !this.targetItem.IsSameItem(x) || !this.itemUiContext_0.method_12(x);
			}

			// Token: 0x0401184B RID: 71755
			public List<Item> itemsBuffer;

			// Token: 0x0401184C RID: 71756
			public Item targetItem;

			// Token: 0x0401184D RID: 71757
			public ItemUiContext itemUiContext_0;
		}

		// Token: 0x020034F7 RID: 13559
		[CompilerGenerated]
		public class Class2931
		{
			// Token: 0x06014D4C RID: 85324 RVA: 0x006FDF54 File Offset: 0x006FC154
			public void method_0(IResult result)
			{
				if (result.Succeed)
				{
					NotificationManagerClass.DisplayMessageNotification(string.Concat(new string[]
					{
						"Item examined: ".Localized(null),
						this.item.ShortName.Localized(null),
						" (+",
						this.item.ExamineExperience.ToString(),
						" exp)"
					}), ENotificationDurationType.Default, ENotificationIconType.Default, null);
				}
				Action action = this.callback;
				if (action == null)
				{
					return;
				}
				action();
			}

			// Token: 0x0401184E RID: 71758
			public Item item;

			// Token: 0x0401184F RID: 71759
			public Action callback;
		}

		// Token: 0x020034F8 RID: 13560
		[CompilerGenerated]
		public class Class2932
		{
			// Token: 0x06014D4E RID: 85326 RVA: 0x006FDFDC File Offset: 0x006FC1DC
			public GClass3830 method_0(EditTagWindow window)
			{
				ItemUiContext.Class2933 @class = new ItemUiContext.Class2933();
				@class.class2932_0 = this;
				@class.context = window.Show(this.tagComponent);
				@class.context.OnSave += this.method_1;
				@class.context.OnClose += @class.method_0;
				return @class.context;
			}

			// Token: 0x06014D4F RID: 85327 RVA: 0x0025A257 File Offset: 0x00258457
			public void method_1(string tagName, int tagColor)
			{
				this.itemUiContext_0.traderControllerClass.TryRunNetworkTransaction(this.tagComponent.Set(tagName, tagColor, true), null);
			}

			// Token: 0x04011850 RID: 71760
			public TagComponent tagComponent;

			// Token: 0x04011851 RID: 71761
			public ItemUiContext itemUiContext_0;
		}

		// Token: 0x020034F9 RID: 13561
		[CompilerGenerated]
		public class Class2933
		{
			// Token: 0x06014D51 RID: 85329 RVA: 0x0025A286 File Offset: 0x00258486
			public void method_0()
			{
				this.context.OnSave -= this.class2932_0.method_1;
				this.context.OnClose -= this.method_0;
			}

			// Token: 0x04011852 RID: 71762
			public GClass3830 context;

			// Token: 0x04011853 RID: 71763
			public ItemUiContext.Class2932 class2932_0;
		}

		// Token: 0x020034FA RID: 13562
		[CompilerGenerated]
		public class Class2934
		{
			// Token: 0x06014D53 RID: 85331 RVA: 0x006FE03C File Offset: 0x006FC23C
			public GClass3829 method_0(InsuranceWindow window)
			{
				return window.Show(this.itemContext, this.itemUiContext_0.profile_0.Inventory, this.itemUiContext_0.ClientSession.InsuranceCompany, this.itemUiContext_0._messageWindow, this.itemUiContext_0.profile_0.Skills, this.itemUiContext_0.WeaponPreviewPool);
			}

			// Token: 0x04011854 RID: 71764
			public ItemContextAbstractClass itemContext;

			// Token: 0x04011855 RID: 71765
			public ItemUiContext itemUiContext_0;
		}

		// Token: 0x020034FB RID: 13563
		[CompilerGenerated]
		public class Class2935
		{
			// Token: 0x06014D55 RID: 85333 RVA: 0x006FE09C File Offset: 0x006FC29C
			public GClass3829 method_0(RepairWindow window)
			{
				return window.Show(this.repairController, this.itemContext, this.itemUiContext_0.inventoryController_0.Inventory, this.itemUiContext_0._messageWindow, this.itemUiContext_0.traderControllerClass, this.itemUiContext_0.profile_0.Skills, this.itemUiContext_0.WeaponPreviewPool);
			}

			// Token: 0x04011856 RID: 71766
			public RepairControllerClass repairController;

			// Token: 0x04011857 RID: 71767
			public ItemContextAbstractClass itemContext;

			// Token: 0x04011858 RID: 71768
			public ItemUiContext itemUiContext_0;
		}

		// Token: 0x020034FC RID: 13564
		[CompilerGenerated]
		public class Class2936
		{
			// Token: 0x06014D57 RID: 85335 RVA: 0x0025A2D3 File Offset: 0x002584D3
			public void method_0(int amount)
			{
				this.itemUiContext_0.SplitDialog.Hide();
				this.healthController.ApplyItem(this.foodDrink, EBodyPart.Common, new float?((float)amount / (float)this.maxValue));
			}

			// Token: 0x06014D58 RID: 85336 RVA: 0x0025A307 File Offset: 0x00258507
			public void method_1()
			{
				this.itemUiContext_0.SplitDialog.Hide();
			}

			// Token: 0x04011859 RID: 71769
			public ItemUiContext itemUiContext_0;

			// Token: 0x0401185A RID: 71770
			public IHealthController healthController;

			// Token: 0x0401185B RID: 71771
			public FoodDrinkItemClass foodDrink;

			// Token: 0x0401185C RID: 71772
			public int maxValue;
		}

		// Token: 0x020034FD RID: 13565
		[CompilerGenerated]
		public class Class2937
		{
			// Token: 0x06014D5A RID: 85338 RVA: 0x006FE0FC File Offset: 0x006FC2FC
			public GClass3831 method_0(GridWindow window)
			{
				ItemUiContext.Class2938 @class = new ItemUiContext.Class2938();
				@class.class2937_0 = this;
				@class.context = window.Show(this.item, this.itemContext, this.itemUiContext_0.traderControllerClass, this.itemUiContext_0, this.itemUiContext_0.EPriorityWindowMode_0);
				@class.context.OnSelected += @class.method_0;
				@class.context.OnClose += @class.method_1;
				return @class.context;
			}

			// Token: 0x0401185D RID: 71773
			public CompoundItem item;

			// Token: 0x0401185E RID: 71774
			public ItemContextAbstractClass itemContext;

			// Token: 0x0401185F RID: 71775
			public ItemUiContext itemUiContext_0;
		}

		// Token: 0x020034FE RID: 13566
		[CompilerGenerated]
		public class Class2938
		{
			// Token: 0x06014D5C RID: 85340 RVA: 0x0025A329 File Offset: 0x00258529
			public void method_0()
			{
				if (this.class2937_0.itemUiContext_0.EPriorityWindowMode_0 == GClass1085.EPriorityWindowMode.Auto)
				{
					this.class2937_0.itemUiContext_0.SetGridWindowSelectedAsTarget(this.context, this.class2937_0.itemContext, true);
				}
			}

			// Token: 0x06014D5D RID: 85341 RVA: 0x0025A362 File Offset: 0x00258562
			public void method_1()
			{
				this.context.OnSelected -= this.method_0;
				this.context.OnClose -= this.method_1;
			}

			// Token: 0x04011860 RID: 71776
			public GClass3831 context;

			// Token: 0x04011861 RID: 71777
			public ItemUiContext.Class2937 class2937_0;
		}

		// Token: 0x020034FF RID: 13567
		[CompilerGenerated]
		public class Class2939
		{
			// Token: 0x06014D5F RID: 85343 RVA: 0x0025A39A File Offset: 0x0025859A
			public void method_0(IResult result)
			{
				this.itemUiContext_0.traderControllerClass.TryRunNetworkTransaction(InteractionsHandlerClass.Move(this.foundMagazine, this.magSlotAddress, this.itemUiContext_0.traderControllerClass, true), null);
			}

			// Token: 0x04011862 RID: 71778
			public ItemUiContext itemUiContext_0;

			// Token: 0x04011863 RID: 71779
			public MagazineItemClass foundMagazine;

			// Token: 0x04011864 RID: 71780
			public ItemAddress magSlotAddress;
		}

		// Token: 0x02003500 RID: 13568
		[CompilerGenerated]
		public class Class2940
		{
			// Token: 0x06014D61 RID: 85345 RVA: 0x0025A3D8 File Offset: 0x002585D8
			public GClass3393 method_0(StashGridClass grid)
			{
				return grid.FindLocationForItem(this.currentMagazine);
			}

			// Token: 0x04011865 RID: 71781
			public MagazineItemClass currentMagazine;
		}

		// Token: 0x02003501 RID: 13569
		[CompilerGenerated]
		public class Class2941
		{
			// Token: 0x06014D63 RID: 85347 RVA: 0x0025A3EE File Offset: 0x002585EE
			public bool method_0(Weapon weapon)
			{
				return this.itemUiContext_0.traderControllerClass.Examined(weapon);
			}

			// Token: 0x06014D64 RID: 85348 RVA: 0x0025A401 File Offset: 0x00258601
			public bool method_1(Slot slot)
			{
				return slot.CanAccept(this.mod);
			}

			// Token: 0x04011866 RID: 71782
			public ItemUiContext itemUiContext_0;

			// Token: 0x04011867 RID: 71783
			public Mod mod;

			// Token: 0x04011868 RID: 71784
			public Func<Slot, bool> func_0;
		}

		// Token: 0x02003502 RID: 13570
		[CompilerGenerated]
		public class Class2942
		{
			// Token: 0x06014D66 RID: 85350 RVA: 0x0025A417 File Offset: 0x00258617
			public bool method_0(MagazineItemClass mag)
			{
				return mag.Count > 0 && !(mag.GetRootItem() is Weapon) && this.itemUiContext_0.traderControllerClass.Examined(mag) && this.magazineSlot.CanAccept(mag);
			}

			// Token: 0x04011869 RID: 71785
			public ItemUiContext itemUiContext_0;

			// Token: 0x0401186A RID: 71786
			public Slot magazineSlot;
		}
	}
}
