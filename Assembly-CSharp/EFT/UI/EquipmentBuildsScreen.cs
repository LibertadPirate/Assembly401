using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using Diz.LanguageExtensions;
using EFT.Builds;
using EFT.Communications;
using EFT.HealthSystem;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI.Builds;
using EFT.UI.Health;
using EFT.UI.Ragfair;
using EFT.UI.Screens;
using EFT.Utilities;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001DEC RID: 7660
	public class EquipmentBuildsScreen : EftScreen<EquipmentBuildsScreen.GClass3870, EquipmentBuildsScreen>
	{
		// Token: 0x0600EAA2 RID: 60066 RVA: 0x005BA81C File Offset: 0x005B8A1C
		[UsedImplicitly]
		public void Awake()
		{
			this._backButton.OnClick.AddListener(new UnityAction(this.method_22));
			this._alternativeBackButton.onClick.AddListener(new UnityAction(this.method_23));
			this._equipButton.OnClick.AddListener(new UnityAction(this.method_15));
			this._exchangeButton.OnClick.AddListener(new UnityAction(this.method_17));
			this._searchInputField.onValueChanged.AddListener(new UnityAction<string>(this.method_24));
			this.gclass3808_0 = new GClass3808(new Tab[]
			{
				this._slotsTab,
				this._containersTab
			}, this._slotsTab, true);
			this._slotsTab.Init(new GClass3806(this._equipmentPanel));
			this._containersTab.Init(new GClass3806(this._containersPanel));
			this.dictionary_0 = new Dictionary<EEquipmentBuildType, Tab>
			{
				{
					EEquipmentBuildType.Standard,
					this._standardBuildsTab
				},
				{
					EEquipmentBuildType.Custom,
					this._customBuildsTab
				}
			};
			this.gclass3808_1 = new GClass3808(this.dictionary_0.Values.ToArray<Tab>(), this._customBuildsTab, false);
			this._standardBuildsTab.Init(new EquipmentBuildsScreen.Class3064(this, EEquipmentBuildType.Standard));
			this._customBuildsTab.Init(new EquipmentBuildsScreen.Class3064(this, EEquipmentBuildType.Custom));
		}

		// Token: 0x0600EAA3 RID: 60067 RVA: 0x00214C17 File Offset: 0x00212E17
		public override void Show(EquipmentBuildsScreen.GClass3870 controller)
		{
			this.Show(controller.Session, controller.InventoryController, controller.HealthController, controller.EquipmentToApply);
		}

		// Token: 0x0600EAA4 RID: 60068 RVA: 0x005BA978 File Offset: 0x005B8B78
		public void Show(ISession session, GClass3387 inventoryController, IHealthController healthController, InventoryEquipment equipmentToApply)
		{
			EquipmentBuildsScreen.Class2822 @class = new EquipmentBuildsScreen.Class2822();
			this.ShowGameObject(false);
			base.CanvasGroup.blocksRaycasts = true;
			this._equipButton.Interactable = true;
			this._exchangeButton.Interactable = true;
			this.iSession = session;
			this.profile_0 = this.iSession.Profile;
			this.skillManager_0 = this.profile_0.Skills;
			this.bool_1 = this.skillManager_0.StrengthBuffElite;
			this.equipmentBuildsStorageClass = this.iSession.EquipmentBuildsStorage;
			this.gclass3387_0 = inventoryController;
			this.inventoryEquipment_0 = equipmentToApply;
			this.eequipmentBuildType_0 = this.ScreenController.LastEquipmentBuildType;
			if (this.eequipmentBuildType_0 == EEquipmentBuildType.Storage)
			{
				this.eequipmentBuildType_0 = EEquipmentBuildType.Custom;
			}
			bool active = this.equipmentBuildsStorageClass.HasCustomBuilds || this.gclass3387_0.Inventory.HideoutAreaStashes.ContainsKey(EAreaType.EquipmentPresetsStand);
			this._customBuildsTab.vmethod_0(active);
			this.gclass3808_1.Reset();
			this.gclass3808_1.Show(this.dictionary_0[this.eequipmentBuildType_0], false);
			this.inventoryController_0 = new InventoryController(this.gclass3387_0.Profile, true);
			this.itemUiContext_0 = ItemUiContext.Instance;
			float num = this.skillManager_0.CarryingWeightRelativeModifier * healthController.CarryingWeightRelativeModifier;
			float carryingWeightAbsoluteModifier = healthController.CarryingWeightAbsoluteModifier;
			BackendConfigSettingsClass.GClass1736 stamina = Singleton<BackendConfigSettingsClass>.Instance.Stamina;
			this.float_0 = stamina.LowerOverweightLimit * num + carryingWeightAbsoluteModifier;
			this.float_1 = stamina.UpperOverweightLimit * num + carryingWeightAbsoluteModifier;
			this.itemUiContext_0.Configure(this.inventoryController_0, this.profile_0, this.iSession, this.iSession.InsuranceCompany, null, healthController, null, EItemUiContextType.Hideout, ECursorResult.ShowCursor, null, inventoryController.Inventory.Equipment, null);
			this.method_5();
			EquipmentBuildsScreen.Class2830 class2 = this.list_1.First<EquipmentBuildsScreen.Class2830>();
			@class.lastSelectedBuildId = this.ScreenController.LastSelectedBuildId;
			if (!@class.lastSelectedBuildId.IsNullOrEmpty())
			{
				class2 = (this.list_1.FirstOrDefault(new Func<EquipmentBuildsScreen.Class2830, bool>(@class.method_0)) ?? class2);
			}
			class2.Selected = true;
			this.UI.AddDisposable<EquipmentBuildGear>(this._equipmentPanel);
			this.UI.AddDisposable<ContainersPanel>(this._containersPanel);
			this.UI.AddDisposable<PlayerModelView>(this._playerModelView);
			this.UI.AddDisposable<CompositeDisposableClass>(this.compositeDisposableClass);
		}

		// Token: 0x0600EAA5 RID: 60069 RVA: 0x00214C37 File Offset: 0x00212E37
		public void method_3()
		{
			if (string.IsNullOrEmpty(this.string_3))
			{
				this.gclass3820_0.FilterBy(null);
				return;
			}
			this.gclass3820_0.FilterBy(new Func<EquipmentBuildsScreen.Class2830, bool>(this.method_25));
		}

		// Token: 0x0600EAA6 RID: 60070 RVA: 0x00214C6A File Offset: 0x00212E6A
		public void method_4(EEquipmentBuildType buildType)
		{
			this.eequipmentBuildType_0 = buildType;
			this.method_5();
		}

		// Token: 0x0600EAA7 RID: 60071 RVA: 0x005BABD8 File Offset: 0x005B8DD8
		public void method_5()
		{
			if (this.eequipmentBuildType_0 == EEquipmentBuildType.Custom && !this.equipmentBuildsStorageClass.HasCustomBuilds && !this.gclass3387_0.Inventory.HideoutAreaStashes.ContainsKey(EAreaType.EquipmentPresetsStand))
			{
				this._customBuildsTab.vmethod_0(false);
				this._customBuildsTab.Deselect().HandleExceptions();
				this.gclass3808_1.Show(this._standardBuildsTab, true);
				return;
			}
			this._searchInputField.text = string.Empty;
			this.compositeDisposableClass.Dispose();
			List<GClass3953> list = this.equipmentBuildsStorageClass.EquipmentBuilds.Values.Where(new Func<GClass3953, bool>(this.method_26)).ToList<GClass3953>();
			if (this.eequipmentBuildType_0 == EEquipmentBuildType.Custom)
			{
				list = list.OrderByDescending(new Func<GClass3953, MongoID>(EquipmentBuildsScreen.Class2821.class2821_0.method_0)).ToList<GClass3953>();
				CompoundItem compoundItem;
				if (this.gclass3387_0.Inventory.HideoutAreaStashes.TryGetValue(EAreaType.EquipmentPresetsStand, out compoundItem))
				{
					for (int i = 0; i < compoundItem.Slots.Length; i++)
					{
						InventoryEquipment inventoryEquipment = (InventoryEquipment)compoundItem.Slots[i].ContainedItem;
						string text = string.Format("Hideout/EquipmentPresetsStand/MannequinTab".Localized(null), i + 1);
						if (inventoryEquipment != null)
						{
							GClass3953 item = new GClass3953(text, inventoryEquipment);
							list.Add(item);
						}
						else
						{
							Debug.LogError(text + " Equipment Not Found!");
						}
					}
				}
			}
			this.list_1 = list.Select(new Func<GClass3953, EquipmentBuildsScreen.Class2830>(EquipmentBuildsScreen.Class2821.class2821_0.method_1)).ToList<EquipmentBuildsScreen.Class2830>();
			if (this.list_1.IsNullOrEmpty<EquipmentBuildsScreen.Class2830>())
			{
				Debug.LogError("_buildList empty");
				this.ScreenController.CloseScreen();
				return;
			}
			using (List<EquipmentBuildsScreen.Class2830>.Enumerator enumerator = this.list_1.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					EquipmentBuildsScreen.Class2823 @class = new EquipmentBuildsScreen.Class2823();
					@class.equipmentBuildsScreen_0 = this;
					@class.buildWrapper = enumerator.Current;
					this.compositeDisposableClass.SubscribeEvent<bool>(@class.buildWrapper.OnSelect, new Action<bool>(@class.method_0));
					this.compositeDisposableClass.SubscribeEvent(@class.buildWrapper.OnRemove, new Action(@class.method_1));
					this.compositeDisposableClass.SubscribeEvent(@class.buildWrapper.OnEdit, new Action(@class.method_2));
					GClass3820<EquipmentBuildsScreen.Class2830, EquipmentBuildListView> gclass = this.gclass3820_0;
					if (gclass != null)
					{
						gclass.Clear();
					}
					this.gclass3820_0 = this.UI.AddViewListAsync<EquipmentBuildsScreen.Class2830, EquipmentBuildListView>(this.list_1, this._buildListViewTemplate, this._buildsListContainer, new Action<EquipmentBuildsScreen.Class2830, EquipmentBuildListView>(this.method_27));
				}
			}
		}

		// Token: 0x0600EAA8 RID: 60072 RVA: 0x005BAE98 File Offset: 0x005B9098
		public void method_6(GClass3953 selectedBuild)
		{
			foreach (EquipmentBuildsScreen.Class2830 @class in this.list_1)
			{
				@class.Selected = (@class.Build == selectedBuild);
			}
			this.method_9(selectedBuild);
		}

		// Token: 0x0600EAA9 RID: 60073 RVA: 0x005BAEFC File Offset: 0x005B90FC
		public Task method_7(GClass3953 equipmentBuild)
		{
			EquipmentBuildsScreen.Struct1039 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.equipmentBuildsScreen_0 = this;
			@struct.equipmentBuild = equipmentBuild;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<EquipmentBuildsScreen.Struct1039>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600EAAA RID: 60074 RVA: 0x005BAF48 File Offset: 0x005B9148
		public Task method_8(GClass3953 equipmentBuild)
		{
			EquipmentBuildsScreen.Struct1040 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.equipmentBuildsScreen_0 = this;
			@struct.equipmentBuild = equipmentBuild;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<EquipmentBuildsScreen.Struct1040>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600EAAB RID: 60075 RVA: 0x005BAF94 File Offset: 0x005B9194
		public void method_9(GClass3953 equipmentBuild)
		{
			this.gclass3953_0 = equipmentBuild;
			this._buildName.text = this.gclass3953_0.Name;
			Error error = null;
			List<Item> list = new List<Item>();
			bool flag = this.method_13(out list, out error) && list.Count == 0;
			this._equipButton.Interactable = (error == null);
			this._exchangeButton.gameObject.SetActive(equipmentBuild.BuildType == EEquipmentBuildType.Storage);
			InventoryError inventoryError = error as InventoryError;
			if (inventoryError != null)
			{
				this._equipButton.SetDisabledTooltip(inventoryError.GetLocalizedDescription(), false);
			}
			this._equipBuildIcon.sprite = (flag ? this._canEquip : this._cantEquip);
			float num = this.bool_1 ? this.gclass3953_0.EquipmentWeightElite : this.gclass3953_0.EquipmentWeight;
			this._weight.SetParameterValue(new ValueStruct
			{
				Current = num,
				Maximum = this.float_1
			}, 0f, 1, false, false);
			this._weight.SetWarningColor(num > this.float_0, num < this.float_1);
			this.method_10(list);
		}

		// Token: 0x0600EAAC RID: 60076 RVA: 0x005BB0BC File Offset: 0x005B92BC
		public void method_10(IEnumerable<Item> notFoundItems)
		{
			EquipmentBuildsScreen.Class2825 @class = new EquipmentBuildsScreen.Class2825();
			@class.equipmentBuildsScreen_0 = this;
			if (this.gclass3953_0.BuildType != EEquipmentBuildType.Storage)
			{
				this.gclass3953_0.Equipment.CurrentAddress = this.inventoryController_0.CreateItemAddress();
			}
			LastPlayerStateClass visualRepresentation = this.method_12();
			this.method_11(visualRepresentation);
			GClass3452<InventoryEquipment> gclass = this.gclass3452_0;
			if (gclass != null)
			{
				gclass.CloseDependentWindows();
			}
			@class.notFoundDict = notFoundItems.ToDictionary(new Func<Item, string>(EquipmentBuildsScreen.Class2821.class2821_0.method_5), new Func<Item, int>(EquipmentBuildsScreen.Class2821.class2821_0.method_6));
			this.gclass3452_0 = new GClass3452<InventoryEquipment>(this.gclass3953_0.Equipment, @class.notFoundDict, EItemViewType.EquipmentBuild);
			this.itemUiContext_0.RegisterView(this.gclass3452_0);
			this.UI.AddDisposable(new Action(@class.method_0));
			this._equipmentPanel.Show(this.gclass3452_0, this.gclass3953_0.Equipment, this.inventoryController_0, this.skillManager_0, null, true);
			this._containersPanel.Close();
			this._containersPanel.Show(this.gclass3452_0, this.gclass3953_0.Equipment, this.inventoryController_0, this.skillManager_0, null, true);
			bool validationColor = true;
			bool validationColor2 = true;
			if (@class.notFoundDict.Count != 0)
			{
				EquipmentSlot[] array = this.equipmentSlot_0;
				for (int i = 0; i < array.Length; i++)
				{
					EquipmentSlot equipmentSlot = array[i];
					Item containedItem = this.gclass3953_0.Equipment.GetSlot(equipmentSlot).ContainedItem;
					if (containedItem != null)
					{
						IEnumerable<Item> source = this.equipmentSlot_1.Contains(equipmentSlot) ? containedItem.ToEnumerable<Item>() : containedItem.GetAllItems();
						Func<Item, bool> predicate;
						if ((predicate = @class.func_0) == null)
						{
							predicate = (@class.func_0 = new Func<Item, bool>(@class.method_1));
						}
						if (source.Any(predicate))
						{
							validationColor = false;
							IL_1E2:
							foreach (EquipmentSlot slotName in this.equipmentSlot_1)
							{
								Item containedItem2 = this.gclass3953_0.Equipment.GetSlot(slotName).ContainedItem;
								if (containedItem2 != null)
								{
									IEnumerable<Item> source2 = containedItem2.GetAllItems().Skip(1);
									Func<Item, bool> predicate2;
									if ((predicate2 = @class.func_1) == null)
									{
										predicate2 = (@class.func_1 = new Func<Item, bool>(@class.method_2));
									}
									if (source2.Any(predicate2))
									{
										validationColor2 = false;
										break;
									}
								}
							}
							goto IL_25A;
						}
					}
				}
				goto IL_1E2;
			}
			IL_25A:
			this._slotsTab.SetValidationColor(validationColor);
			this._containersTab.SetValidationColor(validationColor2);
			this.gclass3808_0.Reset();
			this.gclass3808_0.Show(this._slotsTab, true);
		}

		// Token: 0x0600EAAD RID: 60077 RVA: 0x005BB358 File Offset: 0x005B9558
		public void method_11(LastPlayerStateClass visualRepresentation)
		{
			this._playerModelView.Show(visualRepresentation, null, new Action(this.method_28), 0f, null, true).HandleExceptions();
		}

		// Token: 0x0600EAAE RID: 60078 RVA: 0x005BB394 File Offset: 0x005B9594
		public LastPlayerStateClass method_12()
		{
			return new LastPlayerStateClass(new GClass1410
			{
				Level = this.profile_0.Info.Level,
				MemberCategory = this.profile_0.Info.SelectedMemberCategory,
				Nickname = this.profile_0.Info.Nickname,
				Side = this.profile_0.Info.Side
			}, this.profile_0.Customization, this.gclass3953_0.Equipment.CloneVisibleItem<InventoryEquipment>());
		}

		// Token: 0x0600EAAF RID: 60079 RVA: 0x005BB420 File Offset: 0x005B9620
		public bool method_13(out List<Item> notFoundItems, out Error error)
		{
			Inventory inventory = this.gclass3387_0.Inventory;
			notFoundItems = new List<Item>();
			error = null;
			CompoundItem transferSource;
			InventoryEquipment presetItem;
			this.method_14(inventory, this.gclass3953_0, out transferSource, out presetItem);
			GStruct156<IEnumerable<IRaiseEvents>> gstruct = InteractionsHandlerClass.TransferContent(presetItem, this.inventoryEquipment_0, inventory.SortingTable.ToEnumerable<SortingTableItemClass>(), transferSource, this.gclass3387_0, notFoundItems, this.method_18(this.gclass3953_0.BuildType), true, true);
			if (gstruct.Failed)
			{
				InventoryError inventoryError = gstruct.Error as InventoryError;
				if (inventoryError != null)
				{
					NotificationManagerClass.DisplayWarningNotification(inventoryError.GetLocalizedDescription(), ENotificationDurationType.Default);
				}
				else
				{
					Debug.LogError(gstruct.Error);
				}
				error = gstruct.Error;
				return false;
			}
			return true;
		}

		// Token: 0x0600EAB0 RID: 60080 RVA: 0x00214C79 File Offset: 0x00212E79
		public void method_14(Inventory inventory, GClass3953 build, out CompoundItem applyFrom, out InventoryEquipment presetItem)
		{
			if (build.BuildType == EEquipmentBuildType.Storage)
			{
				applyFrom = build.Equipment;
				presetItem = build.Equipment.CloneItem(null);
				return;
			}
			applyFrom = inventory.Stash;
			presetItem = build.Equipment;
		}

		// Token: 0x0600EAB1 RID: 60081 RVA: 0x005BB4CC File Offset: 0x005B96CC
		public void method_15()
		{
			List<Item> list;
			Error error;
			if (!this.method_13(out list, out error))
			{
				return;
			}
			if (list.Count > 0)
			{
				EquipmentBuildsScreen.Class2828 @class = new EquipmentBuildsScreen.Class2828();
				@class.equipmentBuildsScreen_0 = this;
				@class.outOfCollectionItems = new List<Item>();
				using (List<Item>.Enumerator enumerator = list.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						EquipmentBuildsScreen.Class2829 class2 = new EquipmentBuildsScreen.Class2829();
						class2.notFoundItem = enumerator.Current;
						int num = @class.outOfCollectionItems.FindIndex(new Predicate<Item>(class2.method_0));
						if (num != -1)
						{
							@class.outOfCollectionItems[num].StackObjectsCount += class2.notFoundItem.StackObjectsCount;
						}
						else
						{
							@class.outOfCollectionItems.Add(class2.notFoundItem);
						}
					}
				}
				ItemUiContext.Instance.ShowMissingItemsWindow(@class.outOfCollectionItems, null, false, new Action(this.method_30), new Action<bool>(@class.method_0));
				return;
			}
			this.method_16(this.gclass3953_0);
		}

		// Token: 0x0600EAB2 RID: 60082 RVA: 0x005BB5E4 File Offset: 0x005B97E4
		public void method_16(GClass3953 build)
		{
			Inventory inventory = this.gclass3387_0.Inventory;
			CompoundItem transferSource;
			InventoryEquipment presetItem;
			this.method_14(inventory, build, out transferSource, out presetItem);
			GStruct156<IEnumerable<IRaiseEvents>> gstruct = InteractionsHandlerClass.TransferContent(presetItem, this.inventoryEquipment_0, inventory.SortingTable.ToEnumerable<SortingTableItemClass>(), transferSource, this.gclass3387_0, null, this.method_18(build.BuildType), false, true);
			if (gstruct.Succeeded)
			{
				this.method_20(gstruct.Value).HandleExceptions();
				return;
			}
			InventoryError inventoryError = gstruct.Error as InventoryError;
			if (inventoryError != null)
			{
				NotificationManagerClass.DisplayWarningNotification(inventoryError.GetLocalizedDescription(), ENotificationDurationType.Default);
				return;
			}
			Debug.LogError(gstruct.Error);
		}

		// Token: 0x0600EAB3 RID: 60083 RVA: 0x005BB680 File Offset: 0x005B9880
		public void method_17()
		{
			GStruct156<IEnumerable<IRaiseEvents>> gstruct = InteractionsHandlerClass.SwapEquipment(this.gclass3387_0, this.gclass3953_0.Equipment, this.method_18(EEquipmentBuildType.Storage));
			if (gstruct.Succeeded)
			{
				this.method_20(gstruct.Value).HandleExceptions();
				return;
			}
			InventoryError inventoryError = gstruct.Error as InventoryError;
			if (inventoryError != null)
			{
				NotificationManagerClass.DisplayWarningNotification(inventoryError.GetLocalizedDescription(), ENotificationDurationType.Default);
				return;
			}
			Debug.LogError(gstruct.Error);
		}

		// Token: 0x0600EAB4 RID: 60084 RVA: 0x005BB6F0 File Offset: 0x005B98F0
		public IEnumerable<string> method_18(EEquipmentBuildType buildType)
		{
			List<string> list = new List<string>
			{
				EquipmentSlot.Dogtag.ToStringNoBox<EquipmentSlot>()
			};
			if (buildType == EEquipmentBuildType.Storage)
			{
				list.Add(EquipmentSlot.SecuredContainer.ToStringNoBox<EquipmentSlot>());
				list.Add(EquipmentSlot.Scabbard.ToStringNoBox<EquipmentSlot>());
			}
			return list;
		}

		// Token: 0x0600EAB5 RID: 60085 RVA: 0x005BB730 File Offset: 0x005B9930
		public void method_19(IReadOnlyCollection<Item> itemsToBuy)
		{
			if (itemsToBuy.Count <= 0)
			{
				Debug.LogError("No items to buy");
				return;
			}
			Dictionary<string, int> buildItems = itemsToBuy.ToDictionary(new Func<Item, string>(EquipmentBuildsScreen.Class2821.class2821_0.method_7), new Func<Item, int>(EquipmentBuildsScreen.Class2821.class2821_0.method_8));
			BuildItemSearchValue buildSearch = new BuildItemSearchValue
			{
				BuildName = this.gclass3953_0.Name,
				BuildItems = buildItems,
				BuildCount = 1
			};
			this.equipmentBuildsStorageClass.SearchBuildOnRagfair(buildSearch);
		}

		// Token: 0x0600EAB6 RID: 60086 RVA: 0x005BB7C8 File Offset: 0x005B99C8
		public Task method_20(IEnumerable<IRaiseEvents> results)
		{
			EquipmentBuildsScreen.Struct1041 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.equipmentBuildsScreen_0 = this;
			@struct.results = results;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<EquipmentBuildsScreen.Struct1041>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600EAB7 RID: 60087 RVA: 0x00214CAD File Offset: 0x00212EAD
		public void method_21(PointerEventData pointerData)
		{
			this._rotator.Rotate(pointerData.delta.x);
		}

		// Token: 0x0600EAB8 RID: 60088 RVA: 0x00214CC5 File Offset: 0x00212EC5
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (command.IsCommand(ECommand.Escape))
			{
				this.ScreenController.CloseScreen();
				return InputNode.ETranslateResult.BlockAll;
			}
			return InputNode.GetDefaultBlockResult(command);
		}

		// Token: 0x0600EAB9 RID: 60089 RVA: 0x00214CE4 File Offset: 0x00212EE4
		public override void Close()
		{
			SortingTableItemClass sortingTable = this.gclass3387_0.Inventory.SortingTable;
			if (sortingTable != null)
			{
				sortingTable.Close();
			}
			this.iSession.FlushOperationQueue();
			base.Close();
		}

		// Token: 0x0600EABB RID: 60091 RVA: 0x00214D13 File Offset: 0x00212F13
		[CompilerGenerated]
		public void method_22()
		{
			this.ScreenController.CloseScreen();
		}

		// Token: 0x0600EABC RID: 60092 RVA: 0x00214D20 File Offset: 0x00212F20
		[CompilerGenerated]
		public void method_23()
		{
			this.ScreenController.CloseScreen();
		}

		// Token: 0x0600EABD RID: 60093 RVA: 0x00214D2D File Offset: 0x00212F2D
		[CompilerGenerated]
		public void method_24(string arg)
		{
			this.string_3 = arg;
			this.method_3();
		}

		// Token: 0x0600EABE RID: 60094 RVA: 0x00214D3C File Offset: 0x00212F3C
		[CompilerGenerated]
		public bool method_25(EquipmentBuildsScreen.Class2830 item)
		{
			return item.Build.Name.IndexOf(this.string_3, StringComparison.OrdinalIgnoreCase) >= 0;
		}

		// Token: 0x0600EABF RID: 60095 RVA: 0x00214D5B File Offset: 0x00212F5B
		[CompilerGenerated]
		public bool method_26(GClass3953 build)
		{
			return build.BuildType == this.eequipmentBuildType_0;
		}

		// Token: 0x0600EAC0 RID: 60096 RVA: 0x005BB86C File Offset: 0x005B9A6C
		[CompilerGenerated]
		public void method_27(EquipmentBuildsScreen.Class2830 equipmentBuildWrapper, EquipmentBuildListView view)
		{
			float item = this.bool_1 ? equipmentBuildWrapper.Build.EquipmentWeightElite : equipmentBuildWrapper.Build.EquipmentWeight;
			view.Show(equipmentBuildWrapper, new ValueTuple<float, float, float>?(new ValueTuple<float, float, float>(item, this.float_0, this.float_1)));
		}

		// Token: 0x0600EAC1 RID: 60097 RVA: 0x005BB8B8 File Offset: 0x005B9AB8
		[CompilerGenerated]
		public void method_28()
		{
			this._rotator.Init(this._playerModelView.ModelPlayerPoser.transform);
			this._dragTrigger.onDrag -= this.method_21;
			this._dragTrigger.onDrag += this.method_21;
			this.UI.AddDisposable(new Action(this.method_29));
		}

		// Token: 0x0600EAC2 RID: 60098 RVA: 0x00214D6B File Offset: 0x00212F6B
		[CompilerGenerated]
		public void method_29()
		{
			this._dragTrigger.onDrag -= this.method_21;
		}

		// Token: 0x0600EAC3 RID: 60099 RVA: 0x00214D84 File Offset: 0x00212F84
		[CompilerGenerated]
		public void method_30()
		{
			this.method_16(this.gclass3953_0);
		}

		// Token: 0x0400B23E RID: 45630
		private readonly EquipmentSlot[] equipmentSlot_0 = new EquipmentSlot[]
		{
			EquipmentSlot.TacticalVest,
			EquipmentSlot.Pockets,
			EquipmentSlot.Backpack,
			EquipmentSlot.SecuredContainer,
			EquipmentSlot.FirstPrimaryWeapon,
			EquipmentSlot.SecondPrimaryWeapon,
			EquipmentSlot.Holster,
			EquipmentSlot.ArmorVest,
			EquipmentSlot.Scabbard,
			EquipmentSlot.Eyewear,
			EquipmentSlot.FaceCover,
			EquipmentSlot.Headwear,
			EquipmentSlot.Earpiece,
			EquipmentSlot.Dogtag,
			EquipmentSlot.ArmBand
		};

		// Token: 0x0400B23F RID: 45631
		private readonly EquipmentSlot[] equipmentSlot_1 = new EquipmentSlot[]
		{
			EquipmentSlot.TacticalVest,
			EquipmentSlot.Pockets,
			EquipmentSlot.Backpack,
			EquipmentSlot.SecuredContainer
		};

		// Token: 0x0400B240 RID: 45632
		public const string EQUIPMENT_BUILD_REPLACE_WARNING = "EquipmentBuild/ReplaceMessage";

		// Token: 0x0400B241 RID: 45633
		public const string EQUIPMENT_BUILD_NAME_WINDOW_CAPTION = "EquipmentBuild/SetNameWindowCaption";

		// Token: 0x0400B242 RID: 45634
		public const string EQUIPMENT_BUILD_NAME_WINDOW_PLACEHOLDER = "EquipmentBuild/SetNameWindowPlaceholder";

		// Token: 0x0400B243 RID: 45635
		public const string EQUIPMENT_BUILD_SAVED_NOTIFICATION = "EquipmentBuilds/PresetSaved";

		// Token: 0x0400B244 RID: 45636
		private const string string_0 = "EquipmentBuild/RemoveMessage";

		// Token: 0x0400B245 RID: 45637
		private const string string_1 = "EquipmentBuilds/PresetRenamed";

		// Token: 0x0400B246 RID: 45638
		private const string string_2 = "EquipmentBuilds/PresetRemoved";

		// Token: 0x0400B247 RID: 45639
		[SerializeField]
		private DefaultUIButton _backButton;

		// Token: 0x0400B248 RID: 45640
		[SerializeField]
		private Button _alternativeBackButton;

		// Token: 0x0400B249 RID: 45641
		[SerializeField]
		private TMP_InputField _searchInputField;

		// Token: 0x0400B24A RID: 45642
		[SerializeField]
		private DefaultUIButton _equipButton;

		// Token: 0x0400B24B RID: 45643
		[SerializeField]
		private DefaultUIButton _exchangeButton;

		// Token: 0x0400B24C RID: 45644
		[SerializeField]
		private TextMeshProUGUI _buildName;

		// Token: 0x0400B24D RID: 45645
		[SerializeField]
		private HealthParameterPanel _weight;

		// Token: 0x0400B24E RID: 45646
		[SerializeField]
		private RectTransform _buildsListContainer;

		// Token: 0x0400B24F RID: 45647
		[SerializeField]
		private EquipmentBuildListView _buildListViewTemplate;

		// Token: 0x0400B250 RID: 45648
		[SerializeField]
		private EquipmentBuildGear _equipmentPanel;

		// Token: 0x0400B251 RID: 45649
		[SerializeField]
		private ContainersPanel _containersPanel;

		// Token: 0x0400B252 RID: 45650
		[SerializeField]
		private PlayerModelView _playerModelView;

		// Token: 0x0400B253 RID: 45651
		[SerializeField]
		private XCoordRotation _rotator;

		// Token: 0x0400B254 RID: 45652
		[SerializeField]
		private DragTrigger _dragTrigger;

		// Token: 0x0400B255 RID: 45653
		[SerializeField]
		private Image _equipBuildIcon;

		// Token: 0x0400B256 RID: 45654
		[SerializeField]
		private Sprite _canEquip;

		// Token: 0x0400B257 RID: 45655
		[SerializeField]
		private Sprite _cantEquip;

		// Token: 0x0400B258 RID: 45656
		[Header("Build tabs")]
		[SerializeField]
		private Tab _standardBuildsTab;

		// Token: 0x0400B259 RID: 45657
		[SerializeField]
		private Tab _customBuildsTab;

		// Token: 0x0400B25A RID: 45658
		[Header("Equipment tabs")]
		[SerializeField]
		private TabWithValidationColors _slotsTab;

		// Token: 0x0400B25B RID: 45659
		[SerializeField]
		private TabWithValidationColors _containersTab;

		// Token: 0x0400B25C RID: 45660
		private ISession iSession;

		// Token: 0x0400B25D RID: 45661
		private EquipmentBuildsStorageClass equipmentBuildsStorageClass;

		// Token: 0x0400B25E RID: 45662
		private GClass3387 gclass3387_0;

		// Token: 0x0400B25F RID: 45663
		private InventoryController inventoryController_0;

		// Token: 0x0400B260 RID: 45664
		private GClass3953 gclass3953_0;

		// Token: 0x0400B261 RID: 45665
		private ItemUiContext itemUiContext_0;

		// Token: 0x0400B262 RID: 45666
		private List<EquipmentBuildsScreen.Class2830> list_1 = new List<EquipmentBuildsScreen.Class2830>();

		// Token: 0x0400B263 RID: 45667
		private readonly CompositeDisposableClass compositeDisposableClass = new CompositeDisposableClass();

		// Token: 0x0400B264 RID: 45668
		private string string_3;

		// Token: 0x0400B265 RID: 45669
		private GClass3808 gclass3808_0;

		// Token: 0x0400B266 RID: 45670
		private GClass3452<InventoryEquipment> gclass3452_0;

		// Token: 0x0400B267 RID: 45671
		private Profile profile_0;

		// Token: 0x0400B268 RID: 45672
		private SkillManager skillManager_0;

		// Token: 0x0400B269 RID: 45673
		private float float_0;

		// Token: 0x0400B26A RID: 45674
		private float float_1;

		// Token: 0x0400B26B RID: 45675
		private bool bool_1;

		// Token: 0x0400B26C RID: 45676
		private GClass3820<EquipmentBuildsScreen.Class2830, EquipmentBuildListView> gclass3820_0;

		// Token: 0x0400B26D RID: 45677
		private GClass3808 gclass3808_1;

		// Token: 0x0400B26E RID: 45678
		private EEquipmentBuildType eequipmentBuildType_0;

		// Token: 0x0400B26F RID: 45679
		private Dictionary<EEquipmentBuildType, Tab> dictionary_0;

		// Token: 0x0400B270 RID: 45680
		private bool bool_2;

		// Token: 0x0400B271 RID: 45681
		private InventoryEquipment inventoryEquipment_0;

		// Token: 0x02003459 RID: 13401
		public class Class3064 : GClass3799
		{
			// Token: 0x06014B54 RID: 84820 RVA: 0x00258B40 File Offset: 0x00256D40
			public Class3064(EquipmentBuildsScreen screen, EEquipmentBuildType equipmentBuildType)
			{
				this.EquipmentBuildsScreen_0 = screen;
				this.EequipmentBuildType_0 = equipmentBuildType;
			}

			// Token: 0x06014B55 RID: 84821 RVA: 0x00258B56 File Offset: 0x00256D56
			public override void Show()
			{
				this.EquipmentBuildsScreen_0.method_4(this.EequipmentBuildType_0);
			}

			// Token: 0x0401164D RID: 71245
			[NonSerialized]
			public EquipmentBuildsScreen EquipmentBuildsScreen_0;

			// Token: 0x0401164E RID: 71246
			[NonSerialized]
			public EEquipmentBuildType EequipmentBuildType_0;
		}

		// Token: 0x0200345A RID: 13402
		public class GClass3870 : CurrentScreenSingletonClass.GClass3861<EquipmentBuildsScreen.GClass3870, EquipmentBuildsScreen>
		{
			// Token: 0x170033EF RID: 13295
			// (get) Token: 0x06014B56 RID: 84822 RVA: 0x00258B69 File Offset: 0x00256D69
			public override EEftScreenType ScreenType
			{
				get
				{
					return EEftScreenType.EquipmentBuilds;
				}
			}

			// Token: 0x170033F0 RID: 13296
			// (get) Token: 0x06014B57 RID: 84823 RVA: 0x00258B6D File Offset: 0x00256D6D
			// (set) Token: 0x06014B58 RID: 84824 RVA: 0x00258B75 File Offset: 0x00256D75
			public string LastSelectedBuildId { get; set; }

			// Token: 0x170033F1 RID: 13297
			// (get) Token: 0x06014B59 RID: 84825 RVA: 0x00258B7E File Offset: 0x00256D7E
			// (set) Token: 0x06014B5A RID: 84826 RVA: 0x00258B86 File Offset: 0x00256D86
			public EEquipmentBuildType LastEquipmentBuildType { get; set; }

			// Token: 0x06014B5B RID: 84827 RVA: 0x00258B8F File Offset: 0x00256D8F
			public GClass3870(ISession session, GClass3387 inventoryController, IHealthController healthController, InventoryEquipment equipmentToApply)
			{
				this.Session = session;
				this.InventoryController = inventoryController;
				this.HealthController = healthController;
				this.EquipmentToApply = equipmentToApply;
			}

			// Token: 0x06014B5C RID: 84828 RVA: 0x00258BB4 File Offset: 0x00256DB4
			public override void CloseAction(bool moveForward)
			{
				base.CloseAction(moveForward);
				if (!moveForward)
				{
					return;
				}
				this.LastSelectedBuildId = this.Gparam_0.gclass3953_0.Id;
				this.LastEquipmentBuildType = this.Gparam_0.gclass3953_0.BuildType;
			}

			// Token: 0x06014B5D RID: 84829 RVA: 0x00258BF2 File Offset: 0x00256DF2
			public override Task<bool> CloseScreenInterruption(bool moveForward)
			{
				if (this.Gparam_0.bool_2)
				{
					return Task.FromResult<bool>(false);
				}
				return base.CloseScreenInterruption(moveForward);
			}

			// Token: 0x0401164F RID: 71247
			public readonly ISession Session;

			// Token: 0x04011650 RID: 71248
			public readonly GClass3387 InventoryController;

			// Token: 0x04011651 RID: 71249
			public readonly IHealthController HealthController;

			// Token: 0x04011652 RID: 71250
			public readonly InventoryEquipment EquipmentToApply;

			// Token: 0x04011653 RID: 71251
			[CompilerGenerated]
			[NonSerialized]
			public string String_0;

			// Token: 0x04011654 RID: 71252
			[CompilerGenerated]
			[NonSerialized]
			public EEquipmentBuildType EequipmentBuildType_0;
		}

		// Token: 0x0200345B RID: 13403
		public class Class2830 : GClass3749<GClass3953>
		{
			// Token: 0x06014B5E RID: 84830 RVA: 0x00258C0F File Offset: 0x00256E0F
			public Class2830(GClass3953 equipmentBuild) : base(equipmentBuild)
			{
			}
		}

		// Token: 0x0200345C RID: 13404
		[CompilerGenerated]
		[Serializable]
		public class Class2821
		{
			// Token: 0x06014B61 RID: 84833 RVA: 0x00258C2C File Offset: 0x00256E2C
			public MongoID method_0(GClass3953 buildToOrder)
			{
				return buildToOrder.Id;
			}

			// Token: 0x06014B62 RID: 84834 RVA: 0x00258C34 File Offset: 0x00256E34
			public EquipmentBuildsScreen.Class2830 method_1(GClass3953 build)
			{
				return new EquipmentBuildsScreen.Class2830(build);
			}

			// Token: 0x06014B63 RID: 84835 RVA: 0x00258C3C File Offset: 0x00256E3C
			public void method_2()
			{
			}

			// Token: 0x06014B64 RID: 84836 RVA: 0x00258C3E File Offset: 0x00256E3E
			public void method_3()
			{
			}

			// Token: 0x06014B65 RID: 84837 RVA: 0x00258C40 File Offset: 0x00256E40
			public void method_4()
			{
			}

			// Token: 0x06014B66 RID: 84838 RVA: 0x00258C42 File Offset: 0x00256E42
			public string method_5(Item x)
			{
				return x.Id;
			}

			// Token: 0x06014B67 RID: 84839 RVA: 0x00258C4A File Offset: 0x00256E4A
			public int method_6(Item x)
			{
				return x.StackObjectsCount;
			}

			// Token: 0x06014B68 RID: 84840 RVA: 0x00258C52 File Offset: 0x00256E52
			public string method_7(Item dictKey)
			{
				return dictKey.StringTemplateId;
			}

			// Token: 0x06014B69 RID: 84841 RVA: 0x00258C5A File Offset: 0x00256E5A
			public int method_8(Item dictValue)
			{
				return dictValue.StackObjectsCount;
			}

			// Token: 0x04011655 RID: 71253
			public static readonly EquipmentBuildsScreen.Class2821 class2821_0 = new EquipmentBuildsScreen.Class2821();

			// Token: 0x04011656 RID: 71254
			public static Func<GClass3953, MongoID> func_0;

			// Token: 0x04011657 RID: 71255
			public static Func<GClass3953, EquipmentBuildsScreen.Class2830> func_1;

			// Token: 0x04011658 RID: 71256
			public static Action action_0;

			// Token: 0x04011659 RID: 71257
			public static Action action_1;

			// Token: 0x0401165A RID: 71258
			public static Action action_2;

			// Token: 0x0401165B RID: 71259
			public static Func<Item, string> func_2;

			// Token: 0x0401165C RID: 71260
			public static Func<Item, int> func_3;

			// Token: 0x0401165D RID: 71261
			public static Func<Item, string> func_4;

			// Token: 0x0401165E RID: 71262
			public static Func<Item, int> func_5;
		}

		// Token: 0x0200345D RID: 13405
		[CompilerGenerated]
		public class Class2822
		{
			// Token: 0x06014B6B RID: 84843 RVA: 0x00258C6A File Offset: 0x00256E6A
			public bool method_0(EquipmentBuildsScreen.Class2830 build)
			{
				return build.Build.Id == this.lastSelectedBuildId;
			}

			// Token: 0x0401165F RID: 71263
			public string lastSelectedBuildId;
		}

		// Token: 0x0200345E RID: 13406
		[CompilerGenerated]
		public class Class2823
		{
			// Token: 0x06014B6D RID: 84845 RVA: 0x00258C8F File Offset: 0x00256E8F
			public void method_0(bool selected)
			{
				if (selected)
				{
					this.equipmentBuildsScreen_0.method_6(this.buildWrapper.Build);
				}
			}

			// Token: 0x06014B6E RID: 84846 RVA: 0x00258CAA File Offset: 0x00256EAA
			public void method_1()
			{
				this.equipmentBuildsScreen_0.method_7(this.buildWrapper.Build).HandleExceptions();
			}

			// Token: 0x06014B6F RID: 84847 RVA: 0x00258CC7 File Offset: 0x00256EC7
			public void method_2()
			{
				this.equipmentBuildsScreen_0.method_8(this.buildWrapper.Build).HandleExceptions();
			}

			// Token: 0x04011660 RID: 71264
			public EquipmentBuildsScreen.Class2830 buildWrapper;

			// Token: 0x04011661 RID: 71265
			public EquipmentBuildsScreen equipmentBuildsScreen_0;
		}

		// Token: 0x0200345F RID: 13407
		[CompilerGenerated]
		public class Class2824
		{
			// Token: 0x06014B71 RID: 84849 RVA: 0x00258CEC File Offset: 0x00256EEC
			public bool method_0(EquipmentBuildsScreen.Class2830 item)
			{
				return item.Build.Id == this.equipmentBuild.Id;
			}

			// Token: 0x04011662 RID: 71266
			public GClass3953 equipmentBuild;
		}

		// Token: 0x02003460 RID: 13408
		[CompilerGenerated]
		public class Class2825
		{
			// Token: 0x06014B73 RID: 84851 RVA: 0x00258D11 File Offset: 0x00256F11
			public void method_0()
			{
				this.equipmentBuildsScreen_0.itemUiContext_0.UnregisterView(this.equipmentBuildsScreen_0.gclass3452_0);
			}

			// Token: 0x06014B74 RID: 84852 RVA: 0x006F9F68 File Offset: 0x006F8168
			public bool method_1(Item itemInsideSlot)
			{
				EquipmentBuildsScreen.Class2826 @class = new EquipmentBuildsScreen.Class2826();
				@class.itemInsideSlot = itemInsideSlot;
				return this.notFoundDict.Keys.Any(new Func<string, bool>(@class.method_0));
			}

			// Token: 0x06014B75 RID: 84853 RVA: 0x006F9FA0 File Offset: 0x006F81A0
			public bool method_2(Item itemInsideSlot)
			{
				EquipmentBuildsScreen.Class2827 @class = new EquipmentBuildsScreen.Class2827();
				@class.itemInsideSlot = itemInsideSlot;
				return this.notFoundDict.Keys.Any(new Func<string, bool>(@class.method_0));
			}

			// Token: 0x04011663 RID: 71267
			public EquipmentBuildsScreen equipmentBuildsScreen_0;

			// Token: 0x04011664 RID: 71268
			public Dictionary<string, int> notFoundDict;

			// Token: 0x04011665 RID: 71269
			public Func<Item, bool> func_0;

			// Token: 0x04011666 RID: 71270
			public Func<Item, bool> func_1;
		}

		// Token: 0x02003461 RID: 13409
		[CompilerGenerated]
		public class Class2826
		{
			// Token: 0x06014B77 RID: 84855 RVA: 0x00258D36 File Offset: 0x00256F36
			public bool method_0(string notFoundItemId)
			{
				return notFoundItemId == this.itemInsideSlot.Id;
			}

			// Token: 0x04011667 RID: 71271
			public Item itemInsideSlot;
		}

		// Token: 0x02003462 RID: 13410
		[CompilerGenerated]
		public class Class2827
		{
			// Token: 0x06014B79 RID: 84857 RVA: 0x00258D51 File Offset: 0x00256F51
			public bool method_0(string notFoundItemId)
			{
				return notFoundItemId == this.itemInsideSlot.Id;
			}

			// Token: 0x04011668 RID: 71272
			public Item itemInsideSlot;
		}

		// Token: 0x02003463 RID: 13411
		[CompilerGenerated]
		public class Class2828
		{
			// Token: 0x06014B7B RID: 84859 RVA: 0x00258D6C File Offset: 0x00256F6C
			public void method_0(bool contained)
			{
				this.equipmentBuildsScreen_0.method_19(this.outOfCollectionItems);
			}

			// Token: 0x04011669 RID: 71273
			public List<Item> outOfCollectionItems;

			// Token: 0x0401166A RID: 71274
			public EquipmentBuildsScreen equipmentBuildsScreen_0;
		}

		// Token: 0x02003464 RID: 13412
		[CompilerGenerated]
		public class Class2829
		{
			// Token: 0x06014B7D RID: 84861 RVA: 0x00258D87 File Offset: 0x00256F87
			public bool method_0(Item item)
			{
				return item.TemplateId == this.notFoundItem.TemplateId;
			}

			// Token: 0x0401166B RID: 71275
			public Item notFoundItem;
		}
	}
}
