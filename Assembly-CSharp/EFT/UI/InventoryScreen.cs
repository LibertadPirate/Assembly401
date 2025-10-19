using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.HealthSystem;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.Quests;
using EFT.UI.Map;
using EFT.UI.Prestige;
using EFT.UI.Screens;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI
{
	// Token: 0x02001E43 RID: 7747
	[UsedImplicitly]
	public class InventoryScreen : EftScreen<InventoryScreen.GClass3871, InventoryScreen>
	{
		// Token: 0x0600EDDE RID: 60894 RVA: 0x005C83D4 File Offset: 0x005C65D4
		[UsedImplicitly]
		public void Awake()
		{
			this._backButton.OnClick.AddListener(new UnityAction(this.method_8));
			this._overallScreen.PlayerModelWithStatsWindow.OnCustomizationChanged += this.method_6;
			this._overallScreen.OnBackButtonClick += this.method_8;
			this._itemsPanel.OnBackButtonClick += this.method_8;
			this._tasksScreen.OnBackButtonClick += this.method_8;
			this._achievementsScreen.PlayerModelWithStatsWindow.OnCustomizationChanged += this.method_6;
		}

		// Token: 0x0600EDDF RID: 60895 RVA: 0x0021776B File Offset: 0x0021596B
		public void method_3(MapComponent map)
		{
			this._mapScreen.Init(map);
			this.gclass3808_0.TryHide();
			this.gclass3808_0.Show(this._tabDictionary[EInventoryTab.Map], true);
		}

		// Token: 0x0600EDE0 RID: 60896 RVA: 0x005C847C File Offset: 0x005C667C
		public override void Show(InventoryScreen.GClass3871 controller)
		{
			this.Show(controller.HealthController, controller.InventoryController, controller.QuestController, controller.AchievementsController, controller.PrestigeController, controller.LootItem, controller.InventoryTab, controller.Session, controller.ItemContext, controller.ShowAsGridContent);
		}

		// Token: 0x0600EDE1 RID: 60897 RVA: 0x005C84CC File Offset: 0x005C66CC
		public void Show(IHealthController healthController, InventoryController controller, AbstractQuestControllerClass questController, AbstractAchievementControllerClass achievementsController, AbstractPrestigeControllerClass prestigeController, CompoundItem lootItem, EInventoryTab tab, ISession session, ItemContextAbstractClass itemContext, bool showAsGridContent)
		{
			InventoryScreen.Class2912 @class = new InventoryScreen.Class2912();
			@class.inventoryScreen_0 = this;
			MetricsCollectorClass instance = Singleton<MetricsCollectorClass>.Instance;
			if (instance != null)
			{
				instance.TryPauseFrameRelatedMetrics(GClass14.EPauseReason.Inventory);
			}
			@class.originalLootItem = lootItem;
			if (showAsGridContent && lootItem != null)
			{
				XYCellSizeStruct xycellSizeStruct = lootItem.CalculateCellSize();
				StashItemClass stashItemClass = Singleton<ItemFactoryClass>.Instance.CreateFakeStash(null);
				GClass3116 gclass = new GClass3116("fake stash modify", xycellSizeStruct.X, xycellSizeStruct.Y, false, false, Array.Empty<ItemFilter>(), stashItemClass, false);
				stashItemClass.Grids[0] = gclass;
				new TraderControllerClass(stashItemClass, "fake stash modify", lootItem.LocalizedShortName(), false, EOwnerType.Profile);
				GClass3393 gclass2 = gclass.FindLocationForItem(lootItem);
				gclass.AddItemWithoutRestrictions(lootItem, gclass2.LocationInGrid);
				lootItem = stashItemClass;
			}
			this.ihealthController_0 = healthController;
			this.iSession = session;
			this.profile_0 = this.ScreenController.Profile;
			this.inventoryController_0 = controller;
			this.abstractQuestControllerClass = questController;
			this.abstractAchievementControllerClass = achievementsController;
			this.abstractPrestigeControllerClass = prestigeController;
			this.compoundItem_0 = lootItem;
			this.insuranceCompanyClass = this.iSession.InsuranceCompany;
			this.itemContextAbstractClass = itemContext;
			this.bool_1 = this.ScreenController.IsInventoryBlocked;
			this.UI.Dispose();
			this.gclass3808_0 = new GClass3808(this._tabDictionary.Values.ToArray<Tab>(), this._tabDictionary[EInventoryTab.Gear], true);
			this.UI.AddDisposable(new Action(this.gclass3808_0.Close));
			Player.PlayerInventoryController playerInventoryController = this.inventoryController_0 as Player.PlayerInventoryController;
			if (playerInventoryController != null)
			{
				playerInventoryController.SetNextProcessLocked(false);
			}
			if (this.ScreenController is InventoryScreen.GClass3873 || this.ScreenController is InventoryScreen.GClass3876)
			{
				CameraClass.Instance.Blur(true, 0.5f);
			}
			this.ShowGameObject(false);
			if (this.ScreenController.LastSelectedTab != null)
			{
				tab = this.ScreenController.LastSelectedTab.Value;
			}
			base.StartCoroutine(this.method_4(tab, true));
			this.dictionary_0.Clear();
			this.dictionary_1 = new Dictionary<EBodyModelPart, MongoID>(this.profile_0.Customization);
			CompoundItem originalLootItem = @class.originalLootItem;
			GClass3390 gclass3 = ((originalLootItem != null) ? originalLootItem.Parent : null) as GClass3390;
			if (gclass3 != null)
			{
				InventoryScreen.Class2913 class2 = new InventoryScreen.Class2913();
				class2.class2912_0 = @class;
				class2.itemOwner = gclass3.GetOwner();
				class2.itemOwner.RemoveItemEvent += class2.class2912_0.method_0;
				this.UI.AddDisposable(new Action(class2.method_0));
			}
			if (this._playBackpackSounds)
			{
				Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.BackpackOpen);
			}
		}

		// Token: 0x0600EDE2 RID: 60898 RVA: 0x0021779D File Offset: 0x0021599D
		public IEnumerator method_4(EInventoryTab tab, bool splitInFrames)
		{
			InventoryScreen.Class2914 @class = new InventoryScreen.Class2914();
			@class.inventoryScreen_0 = this;
			CancellationToken cancellationToken = this.UI.CancellationToken;
			if (splitInFrames)
			{
				yield return null;
			}
			if (cancellationToken.IsCancellationRequested)
			{
				yield break;
			}
			this._tabDictionary[EInventoryTab.Overall].Init(new OverallScreen.GClass3803(this._overallScreen, this.profile_0, this.iSession.AllProfiles, this.iSession.OverallAccountStats, this.ScreenController.InRaid ? this.inventoryController_0 : null, this.bool_1));
			this._itemsPanel.SplitInFrames = splitInFrames;
			this._tabDictionary[EInventoryTab.Gear].Init(new ItemsPanel.GClass3802(this._itemsPanel, this.itemContextAbstractClass, this.compoundItem_0, this.iSession, this.inventoryController_0, this.ihealthController_0, this.profile_0, this.insuranceCompanyClass ?? new InsuranceCompanyClass(null, this.profile_0), this.iSession.EquipmentBuildsStorage, ItemsPanel.EItemsTab.Gear, this.ScreenController.InRaid, this.ScreenController.ShowSortingTable ? this.inventoryController_0.Inventory.SortingTable : null, this.ScreenController.SearchAvailability, this.ScreenController.IsInventoryBlocked));
			this._tabDictionary[EInventoryTab.Health].Init(new ItemsPanel.GClass3802(this._itemsPanel, this.itemContextAbstractClass, this.compoundItem_0, this.iSession, this.inventoryController_0, this.ihealthController_0, this.profile_0, this.insuranceCompanyClass ?? new InsuranceCompanyClass(null, this.profile_0), null, ItemsPanel.EItemsTab.Health, this.ScreenController.InRaid, null, SimpleStashPanel.EStashSearchAvailability.Unavailable, this.ScreenController.IsInventoryBlocked));
			this._tabDictionary[EInventoryTab.Skills].Init(new SkillsAndMasteringScreen.GClass3804(this._skillsAndMasteringScreen, this.profile_0, this.inventoryController_0, this.ihealthController_0));
			this._tabDictionary[EInventoryTab.Map].Init(new MapScreen.GClass3805(this._mapScreen, this.inventoryController_0, this.compoundItem_0));
			this._tabDictionary[EInventoryTab.Notes].Init(new TasksScreen.TasksTabController(this._tasksScreen, this.inventoryController_0, this.abstractQuestControllerClass, this.iSession, this.profile_0.Notes, this.ScreenController.IsInventoryBlocked));
			this._tabDictionary[EInventoryTab.Achievements].Init(new AchievementsScreen.AchievementsTabController(this.profile_0, this._achievementsScreen, this.abstractAchievementControllerClass, this.ScreenController.InRaid ? this.inventoryController_0 : null, this.iSession));
			Tab tab2 = this._tabDictionary[EInventoryTab.Prestige];
			tab2.Init(new PrestigeScreen.InventoryPrestigeTabController(this.profile_0, this.abstractPrestigeControllerClass, this.inventoryController_0, this.iSession, this._prestigeScreen));
			tab2.vmethod_0(this.abstractPrestigeControllerClass != null && !this.ScreenController.IsInventoryBlocked && !this.ScreenController.InRaid);
			tab2.gameObject.SetActive(this.iSession.SessionMode == ESessionMode.Regular);
			if (this._prestigeNewLevelIcon != null && this.abstractPrestigeControllerClass != null)
			{
				@class.nextPrestigeLevel = this.abstractPrestigeControllerClass.NextPrestigeLevel;
				if (@class.nextPrestigeLevel != null)
				{
					this.method_5(@class.nextPrestigeLevel, true);
					@class.nextPrestigeLevel.OnStatusChanged += this.method_5;
					this.UI.AddDisposable(new Action(@class.method_0));
				}
				else
				{
					this._prestigeNewLevelIcon.gameObject.SetActive(false);
				}
			}
			if (splitInFrames)
			{
				yield return null;
			}
			if (cancellationToken.IsCancellationRequested)
			{
				yield break;
			}
			this.gclass3808_0.Show((tab == EInventoryTab.Unchanged) ? null : this._tabDictionary[tab], true);
			if (!splitInFrames)
			{
				yield break;
			}
			yield return null;
			if (cancellationToken.IsCancellationRequested)
			{
				yield break;
			}
			this._itemsPanel.SplitInFrames = false;
			yield break;
		}

		// Token: 0x0600EDE3 RID: 60899 RVA: 0x005C8778 File Offset: 0x005C6978
		public void method_5(GClass3994 prestigeLevel, bool _)
		{
			bool active = prestigeLevel.QuestStatus == EQuestStatus.AvailableForFinish && !prestigeLevel.IsCompletionViewed;
			this._prestigeNewLevelIcon.gameObject.SetActive(active);
		}

		// Token: 0x0600EDE4 RID: 60900 RVA: 0x002177BA File Offset: 0x002159BA
		public void method_6(GClass3682 suite)
		{
			this.dictionary_0[suite.MainBodyPart] = suite;
		}

		// Token: 0x0600EDE5 RID: 60901 RVA: 0x002177CE File Offset: 0x002159CE
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (command.IsCommand(ECommand.Escape))
			{
				this.ScreenController.CloseScreen();
				return InputNode.ETranslateResult.BlockAll;
			}
			if (command.IsCommand(ECommand.ToggleInventory))
			{
				this.ScreenController.CloseScreen();
				return InputNode.ETranslateResult.BlockAll;
			}
			return InputNode.GetDefaultBlockResult(command);
		}

		// Token: 0x0600EDE6 RID: 60902 RVA: 0x005C87AC File Offset: 0x005C69AC
		public Task method_7(MongoID[] suites)
		{
			InventoryScreen.Struct1065 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.inventoryScreen_0 = this;
			@struct.suites = suites;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<InventoryScreen.Struct1065>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600EDE7 RID: 60903 RVA: 0x005C87F8 File Offset: 0x005C69F8
		public override void Close()
		{
			Player.PlayerInventoryController playerInventoryController = this.inventoryController_0 as Player.PlayerInventoryController;
			if (playerInventoryController != null)
			{
				playerInventoryController.SetNextProcessLocked(true);
			}
			if (this.ScreenController is InventoryScreen.GClass3873 || this.ScreenController is InventoryScreen.GClass3876)
			{
				CameraClass.Instance.Blur(false, 0.5f);
			}
			InventoryController inventoryController = this.inventoryController_0;
			if (inventoryController != null)
			{
				inventoryController.StopProcesses();
			}
			base.Close();
			MetricsCollectorClass instance = Singleton<MetricsCollectorClass>.Instance;
			if (instance != null)
			{
				instance.TryResumeFrameRelatedMetrics(GClass14.EPauseReason.Inventory);
			}
			this.iSession = null;
			this.insuranceCompanyClass = null;
			this.profile_0 = null;
			this.inventoryController_0 = null;
			this.ihealthController_0 = null;
			this.abstractQuestControllerClass = null;
			this.abstractAchievementControllerClass = null;
			this.compoundItem_0 = null;
		}

		// Token: 0x0600EDE9 RID: 60905 RVA: 0x00217817 File Offset: 0x00215A17
		[CompilerGenerated]
		public void method_8()
		{
			this.ScreenController.CloseScreen();
		}

		// Token: 0x0400B4F7 RID: 46327
		[SerializeField]
		private SimpleStashPanel _simpleStashPanel;

		// Token: 0x0400B4F8 RID: 46328
		[SerializeField]
		private ItemsPanel _itemsPanel;

		// Token: 0x0400B4F9 RID: 46329
		[SerializeField]
		private MapScreen _mapScreen;

		// Token: 0x0400B4FA RID: 46330
		[SerializeField]
		private TasksScreen _tasksScreen;

		// Token: 0x0400B4FB RID: 46331
		[SerializeField]
		private AchievementsScreen _achievementsScreen;

		// Token: 0x0400B4FC RID: 46332
		[SerializeField]
		private PrestigeScreen _prestigeScreen;

		// Token: 0x0400B4FD RID: 46333
		[SerializeField]
		private SkillsAndMasteringScreen _skillsAndMasteringScreen;

		// Token: 0x0400B4FE RID: 46334
		[SerializeField]
		private OverallScreen _overallScreen;

		// Token: 0x0400B4FF RID: 46335
		[SerializeField]
		private GameObject _prestigeNewLevelIcon;

		// Token: 0x0400B500 RID: 46336
		[SerializeField]
		private bool _playBackpackSounds;

		// Token: 0x0400B501 RID: 46337
		[SerializeField]
		private DefaultUIButton _backButton;

		// Token: 0x0400B502 RID: 46338
		private GClass3808 gclass3808_0;

		// Token: 0x0400B503 RID: 46339
		[SerializeField]
		private IReadOnlyDictionary<EInventoryTab, Tab> _tabDictionary;

		// Token: 0x0400B504 RID: 46340
		private ItemsPanel.GClass3802 gclass3802_0;

		// Token: 0x0400B505 RID: 46341
		private InventoryController inventoryController_0;

		// Token: 0x0400B506 RID: 46342
		private IHealthController ihealthController_0;

		// Token: 0x0400B507 RID: 46343
		[CanBeNull]
		private CompoundItem compoundItem_0;

		// Token: 0x0400B508 RID: 46344
		private Profile profile_0;

		// Token: 0x0400B509 RID: 46345
		private ISession iSession;

		// Token: 0x0400B50A RID: 46346
		private InsuranceCompanyClass insuranceCompanyClass;

		// Token: 0x0400B50B RID: 46347
		private AbstractQuestControllerClass abstractQuestControllerClass;

		// Token: 0x0400B50C RID: 46348
		private AbstractAchievementControllerClass abstractAchievementControllerClass;

		// Token: 0x0400B50D RID: 46349
		private AbstractPrestigeControllerClass abstractPrestigeControllerClass;

		// Token: 0x0400B50E RID: 46350
		private ItemContextAbstractClass itemContextAbstractClass;

		// Token: 0x0400B50F RID: 46351
		private readonly Dictionary<EBodyModelPart, GClass3682> dictionary_0 = new Dictionary<EBodyModelPart, GClass3682>();

		// Token: 0x0400B510 RID: 46352
		private Dictionary<EBodyModelPart, MongoID> dictionary_1;

		// Token: 0x0400B511 RID: 46353
		private bool bool_1;

		// Token: 0x020034D7 RID: 13527
		public abstract class GClass3871 : CurrentScreenSingletonClass.GClass3861<InventoryScreen.GClass3871, InventoryScreen>
		{
			// Token: 0x17003408 RID: 13320
			// (get) Token: 0x06014CCD RID: 85197 RVA: 0x00259D7E File Offset: 0x00257F7E
			public override EEftScreenType ScreenType
			{
				get
				{
					return EEftScreenType.Inventory;
				}
			}

			// Token: 0x17003409 RID: 13321
			// (get) Token: 0x06014CCE RID: 85198
			public abstract ItemContextAbstractClass ItemContext { get; }

			// Token: 0x1700340A RID: 13322
			// (get) Token: 0x06014CCF RID: 85199 RVA: 0x00259D82 File Offset: 0x00257F82
			public virtual EItemUiContextType ContextType
			{
				get
				{
					return EItemUiContextType.InventoryScreen;
				}
			}

			// Token: 0x1700340B RID: 13323
			// (get) Token: 0x06014CD0 RID: 85200 RVA: 0x00259D85 File Offset: 0x00257F85
			public virtual Profile Profile
			{
				get
				{
					return this.Session.Profile;
				}
			}

			// Token: 0x1700340C RID: 13324
			// (get) Token: 0x06014CD1 RID: 85201 RVA: 0x00259D92 File Offset: 0x00257F92
			public virtual bool InRaid
			{
				get
				{
					return false;
				}
			}

			// Token: 0x1700340D RID: 13325
			// (get) Token: 0x06014CD2 RID: 85202 RVA: 0x00259D95 File Offset: 0x00257F95
			public virtual bool ShowAsGridContent
			{
				get
				{
					return false;
				}
			}

			// Token: 0x1700340E RID: 13326
			// (get) Token: 0x06014CD3 RID: 85203 RVA: 0x00259D98 File Offset: 0x00257F98
			public virtual bool ShowSortingTable
			{
				get
				{
					return false;
				}
			}

			// Token: 0x1700340F RID: 13327
			// (get) Token: 0x06014CD4 RID: 85204 RVA: 0x00259D9B File Offset: 0x00257F9B
			public virtual SimpleStashPanel.EStashSearchAvailability SearchAvailability
			{
				get
				{
					return SimpleStashPanel.EStashSearchAvailability.Unavailable;
				}
			}

			// Token: 0x17003410 RID: 13328
			// (get) Token: 0x06014CD5 RID: 85205 RVA: 0x00259D9E File Offset: 0x00257F9E
			public virtual bool IsInventoryBlocked
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17003411 RID: 13329
			// (get) Token: 0x06014CD6 RID: 85206 RVA: 0x00259DA1 File Offset: 0x00257FA1
			public override EStateSwitcher MenuChatBarVisibility
			{
				get
				{
					return EStateSwitcher.Enabled;
				}
			}

			// Token: 0x17003412 RID: 13330
			// (get) Token: 0x06014CD7 RID: 85207 RVA: 0x00259DA4 File Offset: 0x00257FA4
			public override EStateSwitcher TaskBarButtonsAvailability
			{
				get
				{
					return EStateSwitcher.Enabled;
				}
			}

			// Token: 0x17003413 RID: 13331
			// (get) Token: 0x06014CD8 RID: 85208 RVA: 0x00259DA7 File Offset: 0x00257FA7
			// (set) Token: 0x06014CD9 RID: 85209 RVA: 0x00259DAF File Offset: 0x00257FAF
			public EInventoryTab? LastSelectedTab { get; set; }

			// Token: 0x06014CDA RID: 85210 RVA: 0x006FCE64 File Offset: 0x006FB064
			public GClass3871(ISession session, IHealthController healthController, InventoryController inventoryController, AbstractQuestControllerClass questController, AbstractAchievementControllerClass achievementsController, AbstractPrestigeControllerClass prestigeController, CompoundItem lootItem, EInventoryTab inventoryTab)
			{
				this.Session = session;
				this.HealthController = healthController;
				this.InventoryController = inventoryController;
				this.QuestController = questController;
				this.AchievementsController = achievementsController;
				this.PrestigeController = prestigeController;
				this.LootItem = lootItem;
				this.InventoryTab = inventoryTab;
			}

			// Token: 0x06014CDB RID: 85211 RVA: 0x006FCEB4 File Offset: 0x006FB0B4
			public override void ShowAction(InventoryScreen screen)
			{
				InventoryEquipment equipment = (!this.IsInventoryBlocked) ? this.InventoryController.Inventory.Equipment : null;
				CompoundItem[] array;
				if (!this.ShowAsGridContent && this.LootItem != null)
				{
					(array = new CompoundItem[1])[0] = this.LootItem;
				}
				else
				{
					array = null;
				}
				CompoundItem[] rightPanelItems = array;
				ItemUiContext.Instance.Configure(this.InventoryController, this.Profile, this.Session, this.Session.InsuranceCompany, null, this.HealthController, rightPanelItems, this.ContextType, ECursorResult.ShowCursor, null, equipment, this.QuestController);
			}

			// Token: 0x06014CDC RID: 85212 RVA: 0x006FCF40 File Offset: 0x006FB140
			public override Task<bool> CloseScreenInterruption(bool moveForward)
			{
				InventoryScreen.GClass3871.Struct1064 @struct;
				@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
				@struct.gclass3871_0 = this;
				@struct.moveForward = moveForward;
				@struct.int_0 = -1;
				@struct.asyncTaskMethodBuilder_0.Start<InventoryScreen.GClass3871.Struct1064>(ref @struct);
				return @struct.asyncTaskMethodBuilder_0.Task;
			}

			// Token: 0x06014CDD RID: 85213 RVA: 0x006FCF8C File Offset: 0x006FB18C
			public override void CloseAction(bool moveForward)
			{
				if (this.Gparam_0 != null && moveForward)
				{
					int selectedTabIndex = this.Gparam_0.gclass3808_0.SelectedTabIndex;
					EInventoryTab key = this.Gparam_0._tabDictionary.ElementAt(selectedTabIndex).Key;
					this.LastSelectedTab = new EInventoryTab?(key);
				}
				else
				{
					this.LastSelectedTab = null;
				}
				if (this.Gparam_0 != null)
				{
					this.Gparam_0._itemsPanel.Close();
				}
				base.CloseAction(moveForward);
			}

			// Token: 0x06014CDE RID: 85214 RVA: 0x00259DB8 File Offset: 0x00257FB8
			public void ShowMap(MapComponent map)
			{
				if (this.Gparam_0 != null && !base.Closed)
				{
					this.Gparam_0.method_3(map);
				}
			}

			// Token: 0x06014CDF RID: 85215 RVA: 0x00259DDC File Offset: 0x00257FDC
			[CompilerGenerated]
			[DebuggerHidden]
			public Task<bool> method_11(bool moveForward)
			{
				return base.CloseScreenInterruption(moveForward);
			}

			// Token: 0x040117D7 RID: 71639
			public readonly ISession Session;

			// Token: 0x040117D8 RID: 71640
			public readonly IHealthController HealthController;

			// Token: 0x040117D9 RID: 71641
			public readonly InventoryController InventoryController;

			// Token: 0x040117DA RID: 71642
			public readonly AbstractQuestControllerClass QuestController;

			// Token: 0x040117DB RID: 71643
			public readonly AbstractAchievementControllerClass AchievementsController;

			// Token: 0x040117DC RID: 71644
			[CanBeNull]
			public readonly AbstractPrestigeControllerClass PrestigeController;

			// Token: 0x040117DD RID: 71645
			public readonly CompoundItem LootItem;

			// Token: 0x040117DE RID: 71646
			public readonly EInventoryTab InventoryTab;

			// Token: 0x040117DF RID: 71647
			[CompilerGenerated]
			[NonSerialized]
			public EInventoryTab? Nullable_0;

			// Token: 0x02003AC8 RID: 15048
			[CompilerGenerated]
			[Serializable]
			public class Class2910
			{
				// Token: 0x060161D2 RID: 90578 RVA: 0x00269C4C File Offset: 0x00267E4C
				public MongoID method_0(KeyValuePair<EBodyModelPart, GClass3682> equipped)
				{
					return equipped.Value.Id;
				}

				// Token: 0x04012C63 RID: 76899
				public static readonly InventoryScreen.GClass3871.Class2910 class2910_0 = new InventoryScreen.GClass3871.Class2910();

				// Token: 0x04012C64 RID: 76900
				public static Func<KeyValuePair<EBodyModelPart, GClass3682>, MongoID> func_0;
			}
		}

		// Token: 0x020034D8 RID: 13528
		public class GClass3872 : InventoryScreen.GClass3871
		{
			// Token: 0x17003414 RID: 13332
			// (get) Token: 0x06014CE0 RID: 85216 RVA: 0x00259DE5 File Offset: 0x00257FE5
			public override bool ShowSortingTable
			{
				get
				{
					return true;
				}
			}

			// Token: 0x17003415 RID: 13333
			// (get) Token: 0x06014CE1 RID: 85217 RVA: 0x00259DE8 File Offset: 0x00257FE8
			public override SimpleStashPanel.EStashSearchAvailability SearchAvailability
			{
				get
				{
					return SimpleStashPanel.EStashSearchAvailability.All;
				}
			}

			// Token: 0x06014CE2 RID: 85218 RVA: 0x006FD018 File Offset: 0x006FB218
			public GClass3872(ISession session, IHealthController healthController, InventoryController inventoryController, AbstractQuestControllerClass questController, AbstractAchievementControllerClass achievementsController, AbstractPrestigeControllerClass prestigeController, CompoundItem lootItem, EInventoryTab inventoryTab) : base(session, healthController, inventoryController, questController, achievementsController, prestigeController, lootItem, inventoryTab)
			{
				this.ItemContext = new GClass3458(EItemViewType.Inventory);
			}

			// Token: 0x17003416 RID: 13334
			// (get) Token: 0x06014CE3 RID: 85219 RVA: 0x00259DEB File Offset: 0x00257FEB
			public override ItemContextAbstractClass ItemContext { get; }

			// Token: 0x040117E0 RID: 71648
			[CompilerGenerated]
			[NonSerialized]
			public ItemContextAbstractClass ItemContextAbstractClass;
		}

		// Token: 0x020034D9 RID: 13529
		public class GClass3874 : InventoryScreen.GClass3871
		{
			// Token: 0x17003417 RID: 13335
			// (get) Token: 0x06014CE4 RID: 85220 RVA: 0x00259DF3 File Offset: 0x00257FF3
			public override bool ShowSortingTable
			{
				get
				{
					return true;
				}
			}

			// Token: 0x17003418 RID: 13336
			// (get) Token: 0x06014CE5 RID: 85221 RVA: 0x00259DF6 File Offset: 0x00257FF6
			public override SimpleStashPanel.EStashSearchAvailability SearchAvailability
			{
				get
				{
					return SimpleStashPanel.EStashSearchAvailability.StashOnly;
				}
			}

			// Token: 0x06014CE6 RID: 85222 RVA: 0x006FD044 File Offset: 0x006FB244
			public GClass3874(ISession session, IHealthController healthController, InventoryController inventoryController, AbstractQuestControllerClass questController, AbstractAchievementControllerClass achievementsController, CompoundItem lootItem, EInventoryTab inventoryTab) : base(session, healthController, inventoryController, questController, achievementsController, null, lootItem, inventoryTab)
			{
				this.ItemContext = new GClass3458(EItemViewType.InventoryDuringMatching);
			}

			// Token: 0x17003419 RID: 13337
			// (get) Token: 0x06014CE7 RID: 85223 RVA: 0x00259DF9 File Offset: 0x00257FF9
			public override ItemContextAbstractClass ItemContext { get; }

			// Token: 0x1700341A RID: 13338
			// (get) Token: 0x06014CE8 RID: 85224 RVA: 0x00259E01 File Offset: 0x00258001
			public override bool IsInventoryBlocked
			{
				get
				{
					return true;
				}
			}

			// Token: 0x1700341B RID: 13339
			// (get) Token: 0x06014CE9 RID: 85225 RVA: 0x00259E04 File Offset: 0x00258004
			public override EStateSwitcher TaskBarButtonsAvailability
			{
				get
				{
					return EStateSwitcher.LastState;
				}
			}

			// Token: 0x1700341C RID: 13340
			// (get) Token: 0x06014CEA RID: 85226 RVA: 0x00259E07 File Offset: 0x00258007
			public override string TaskBarButtonCustomTooltip
			{
				get
				{
					return "UnavailableDuringMatching";
				}
			}

			// Token: 0x06014CEB RID: 85227 RVA: 0x00259E0E File Offset: 0x0025800E
			public override void CloseAllWindows()
			{
			}

			// Token: 0x06014CEC RID: 85228 RVA: 0x00259E10 File Offset: 0x00258010
			public override void CloseAction(bool moveForward)
			{
				if (this.Gparam_0 != null)
				{
					this.Gparam_0._itemsPanel.Close();
					base.CloseAllWindows();
				}
				base.CloseAction(moveForward);
			}

			// Token: 0x040117E1 RID: 71649
			[CompilerGenerated]
			[NonSerialized]
			public ItemContextAbstractClass ItemContextAbstractClass;
		}

		// Token: 0x020034DA RID: 13530
		public abstract class GClass3875 : InventoryScreen.GClass3871
		{
			// Token: 0x1700341D RID: 13341
			// (get) Token: 0x06014CED RID: 85229 RVA: 0x00259E3D File Offset: 0x0025803D
			public override Profile Profile { get; }

			// Token: 0x1700341E RID: 13342
			// (get) Token: 0x06014CEE RID: 85230 RVA: 0x00259E45 File Offset: 0x00258045
			public override bool InRaid
			{
				get
				{
					return true;
				}
			}

			// Token: 0x1700341F RID: 13343
			// (get) Token: 0x06014CEF RID: 85231 RVA: 0x00259E48 File Offset: 0x00258048
			public override EStateSwitcher UnrestrictedFrameRate
			{
				get
				{
					return EStateSwitcher.Enabled;
				}
			}

			// Token: 0x17003420 RID: 13344
			// (get) Token: 0x06014CF0 RID: 85232 RVA: 0x00259E4B File Offset: 0x0025804B
			public override EStateSwitcher MenuChatBarVisibility
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x17003421 RID: 13345
			// (get) Token: 0x06014CF1 RID: 85233 RVA: 0x00259E4E File Offset: 0x0025804E
			public override EStateSwitcher TaskBarButtonsAvailability
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x17003422 RID: 13346
			// (get) Token: 0x06014CF2 RID: 85234 RVA: 0x00259E51 File Offset: 0x00258051
			public override EStateSwitcher EnvironmentOverlay
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x17003423 RID: 13347
			// (get) Token: 0x06014CF3 RID: 85235 RVA: 0x00259E54 File Offset: 0x00258054
			public override ItemContextAbstractClass ItemContext { get; }

			// Token: 0x06014CF4 RID: 85236 RVA: 0x006FD070 File Offset: 0x006FB270
			public GClass3875(ISession session, Profile profile, IHealthController healthController, InventoryController inventoryController, AbstractQuestControllerClass questController, AbstractAchievementControllerClass achievementsController, AbstractPrestigeControllerClass prestigeController, CompoundItem lootItem, EInventoryTab inventoryTab, EItemViewType viewType) : base(session, healthController, inventoryController, questController, achievementsController, prestigeController, lootItem, inventoryTab)
			{
				this.Profile = profile;
				this.ItemContext = new GClass3450(viewType);
			}

			// Token: 0x040117E2 RID: 71650
			[CompilerGenerated]
			[NonSerialized]
			public Profile Profile_0;

			// Token: 0x040117E3 RID: 71651
			[CompilerGenerated]
			[NonSerialized]
			public ItemContextAbstractClass ItemContextAbstractClass;
		}

		// Token: 0x020034DB RID: 13531
		public class GClass3876 : InventoryScreen.GClass3875
		{
			// Token: 0x17003424 RID: 13348
			// (get) Token: 0x06014CF5 RID: 85237 RVA: 0x00259E5C File Offset: 0x0025805C
			public override bool ShowAsGridContent { get; }

			// Token: 0x06014CF6 RID: 85238 RVA: 0x006FD0A8 File Offset: 0x006FB2A8
			public GClass3876(ISession session, Profile profile, IHealthController healthController, InventoryController inventoryController, AbstractQuestControllerClass questController, AbstractAchievementControllerClass achievementsController, AbstractPrestigeControllerClass prestigeController, CompoundItem lootItem, EInventoryTab inventoryTab, bool showAsGridContent, EItemViewType viewType) : base(session, profile, healthController, inventoryController, questController, achievementsController, prestigeController, lootItem, inventoryTab, viewType)
			{
				this.ShowAsGridContent = showAsGridContent;
			}

			// Token: 0x040117E4 RID: 71652
			[CompilerGenerated]
			[NonSerialized]
			public bool Bool_4;
		}

		// Token: 0x020034DC RID: 13532
		public class GClass3873 : InventoryScreen.GClass3872
		{
			// Token: 0x17003425 RID: 13349
			// (get) Token: 0x06014CF7 RID: 85239 RVA: 0x00259E64 File Offset: 0x00258064
			public override EStateSwitcher UnrestrictedFrameRate
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x17003426 RID: 13350
			// (get) Token: 0x06014CF8 RID: 85240 RVA: 0x00259E67 File Offset: 0x00258067
			public override EStateSwitcher MenuChatBarVisibility
			{
				get
				{
					return EStateSwitcher.Enabled;
				}
			}

			// Token: 0x17003427 RID: 13351
			// (get) Token: 0x06014CF9 RID: 85241 RVA: 0x00259E6A File Offset: 0x0025806A
			public override EStateSwitcher TaskBarButtonsAvailability
			{
				get
				{
					return EStateSwitcher.Enabled;
				}
			}

			// Token: 0x17003428 RID: 13352
			// (get) Token: 0x06014CFA RID: 85242 RVA: 0x00259E6D File Offset: 0x0025806D
			public override EStateSwitcher EnvironmentOverlay
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x06014CFB RID: 85243 RVA: 0x006FD0D4 File Offset: 0x006FB2D4
			public GClass3873(ISession session, IHealthController healthController, InventoryController inventoryController, AbstractQuestControllerClass questController, AbstractAchievementControllerClass achievementsController, AbstractPrestigeControllerClass prestigeController, CompoundItem lootItem, EInventoryTab inventoryTab) : base(session, healthController, inventoryController, questController, achievementsController, prestigeController, lootItem, inventoryTab)
			{
			}
		}

		// Token: 0x020034DD RID: 13533
		[CompilerGenerated]
		[Serializable]
		public class Class2911
		{
			// Token: 0x06014CFE RID: 85246 RVA: 0x00259E84 File Offset: 0x00258084
			public GClass1852 method_0(MongoID id)
			{
				return new GClass1852(id, ECustomizationType.Suite, ECustomizationSource.UnlockedInGame);
			}

			// Token: 0x040117E5 RID: 71653
			public static readonly InventoryScreen.Class2911 class2911_0 = new InventoryScreen.Class2911();

			// Token: 0x040117E6 RID: 71654
			public static Func<MongoID, GClass1852> func_0;
		}

		// Token: 0x020034DE RID: 13534
		[CompilerGenerated]
		public class Class2912
		{
			// Token: 0x06014D00 RID: 85248 RVA: 0x00259E96 File Offset: 0x00258096
			public void method_0(GEventArgs3 removeArgs)
			{
				if (removeArgs.Status == CommandStatus.Succeed && removeArgs.Item == this.originalLootItem)
				{
					this.inventoryScreen_0.ScreenController.CloseScreen();
				}
			}

			// Token: 0x040117E7 RID: 71655
			public CompoundItem originalLootItem;

			// Token: 0x040117E8 RID: 71656
			public InventoryScreen inventoryScreen_0;
		}

		// Token: 0x020034DF RID: 13535
		[CompilerGenerated]
		public class Class2913
		{
			// Token: 0x06014D02 RID: 85250 RVA: 0x00259EC7 File Offset: 0x002580C7
			public void method_0()
			{
				this.itemOwner.RemoveItemEvent -= this.class2912_0.method_0;
			}

			// Token: 0x040117E9 RID: 71657
			public IItemOwner itemOwner;

			// Token: 0x040117EA RID: 71658
			public InventoryScreen.Class2912 class2912_0;
		}

		// Token: 0x020034E0 RID: 13536
		[CompilerGenerated]
		public class Class2914
		{
			// Token: 0x06014D04 RID: 85252 RVA: 0x00259EED File Offset: 0x002580ED
			public void method_0()
			{
				this.nextPrestigeLevel.OnStatusChanged -= this.inventoryScreen_0.method_5;
			}

			// Token: 0x040117EB RID: 71659
			public InventoryScreen inventoryScreen_0;

			// Token: 0x040117EC RID: 71660
			public GClass3994 nextPrestigeLevel;
		}
	}
}
