using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using Diz.Binding;
using EFT.Hideout;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI.Ragfair;
using EFT.UI.Screens;
using EFT.UI.WeaponModding;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001E5D RID: 7773
	[UsedImplicitly]
	public class EditBuildScreen : ItemObserveScreen<EditBuildScreen.GClass3881, EditBuildScreen>
	{
		// Token: 0x170028D7 RID: 10455
		// (get) Token: 0x0600EF6C RID: 61292 RVA: 0x005CF144 File Offset: 0x005CD344
		public ItemFactoryClass ItemFactoryClass
		{
			get
			{
				ItemFactoryClass result;
				if ((result = this.itemFactoryClass) == null)
				{
					result = (this.itemFactoryClass = Singleton<ItemFactoryClass>.Instance);
				}
				return result;
			}
		}

		// Token: 0x170028D8 RID: 10456
		// (get) Token: 0x0600EF6D RID: 61293 RVA: 0x005CF16C File Offset: 0x005CD36C
		public string String_0
		{
			get
			{
				string text = string.Empty;
				if (!this.gclass1643_0.Value)
				{
					text += "No changes to save".Localized(null);
				}
				if (!this.gclass1643_1.Value)
				{
					return text;
				}
				if (!string.IsNullOrEmpty(text))
				{
					text += "\n";
				}
				return text + "Your weapon miss some vital parts".Localized(null);
			}
		}

		// Token: 0x170028D9 RID: 10457
		// (get) Token: 0x0600EF6E RID: 61294 RVA: 0x002187E7 File Offset: 0x002169E7
		public string String_1
		{
			get
			{
				Item[] array = this.item_2;
				if (array == null || array.Length == 0)
				{
					return "Build can't be assembled. No suitable weapon";
				}
				if (this.item_1 != null)
				{
					return "Build can't be assembled. Necessary mods are missing";
				}
				return "Build can't be assembled. Select weapon";
			}
		}

		// Token: 0x170028DA RID: 10458
		// (get) Token: 0x0600EF6F RID: 61295 RVA: 0x00218815 File Offset: 0x00216A15
		public IBindable<bool> IBindable_0
		{
			get
			{
				return GClass1641.Combine<bool, bool, bool, bool>(this.gclass1643_0, this.gclass1643_1, this.gclass1643_3, new Func<bool, bool, bool, bool>(this.method_36));
			}
		}

		// Token: 0x170028DB RID: 10459
		// (get) Token: 0x0600EF70 RID: 61296 RVA: 0x0021883A File Offset: 0x00216A3A
		public IBindable<bool> IBindable_1
		{
			get
			{
				return GClass1641.Combine<bool, bool, bool>(this.gclass1643_4, this.gclass1643_5, new Func<bool, bool, bool>(this.method_37));
			}
		}

		// Token: 0x0600EF71 RID: 61297 RVA: 0x005CF1D4 File Offset: 0x005CD3D4
		public override void Awake()
		{
			base.Awake();
			this._newBuildButton.onClick.AddListener(new UnityAction(this.method_17));
			this._openBuildButton.onClick.AddListener(new UnityAction(this.method_18));
			this._saveAsBuildButton.onClick.AddListener(new UnityAction(this.method_38));
			this._selectItemButton.onClick.AddListener(new UnityAction(this.method_25));
			this._findPartsButton.onClick.AddListener(new UnityAction(this.method_39));
			this._publishButton.onClick.AddListener(new UnityAction(EditBuildScreen.Class2964.class2964_0.method_0));
			this._deleteBuildButton.onClick.AddListener(new UnityAction(this.method_24));
			this._saveButton.Show(new Action(this.method_40));
			this._assembleButton.Show(new Action(this.method_27));
			this._itemReadyToAssembleButton.onClick.AddListener(new UnityAction(this.method_27));
			this._onlyAvailableToggle.onValueChanged.AddListener(new UnityAction<bool>(this.method_41));
		}

		// Token: 0x0600EF72 RID: 61298 RVA: 0x00218859 File Offset: 0x00216A59
		public override void Show(EditBuildScreen.GClass3881 controller)
		{
			this.Show(controller.Item, controller.BuildItem, controller.InventoryController, controller.Session);
		}

		// Token: 0x0600EF73 RID: 61299 RVA: 0x005CF324 File Offset: 0x005CD524
		public void Show(Item itemBody, Item buildItem, InventoryController inventoryController, ISession session)
		{
			this.profile_0 = this.ScreenController.Profile;
			this.item_2 = null;
			this.ragFairClass = session.RagFair;
			this.handbookClass = Singleton<HandbookClass>.Instance;
			this.weaponBuildsStorageClass = session.WeaponBuildsStorage;
			this.iSession = session;
			if (this.itemAddress_0 == null)
			{
				this.itemAddress_0 = this.method_29(Array.Empty<Item>()).CreateItemAddress();
			}
			this._onlyAvailableToggle.SetIsOnWithoutNotify(false);
			if (((itemBody != null) ? itemBody.CurrentAddress : null) != null)
			{
				this.item_1 = itemBody;
			}
			base.Show(buildItem, inventoryController);
			if (buildItem != null)
			{
				WeaponBuildClass weaponBuildClass = session.WeaponBuildsStorage.FindBuild(buildItem);
				if (weaponBuildClass != null)
				{
					this.method_19(weaponBuildClass);
				}
			}
			else
			{
				this.gclass1643_0.Value = false;
				this.method_19(null);
				this.method_30(false, false);
				this.method_18();
			}
			this.UI.AddDisposable(this.IBindable_0.Bind(new Action<bool>(this.method_42)));
			this.UI.AddDisposable(this.IBindable_1.Bind(new Action<bool>(this.method_43)));
			this.UI.AddDisposable(this.gclass1643_2.Bind(new Action<bool>(this.method_44)));
			this.UI.AddDisposable(this.gclass1643_1.Bind(new Action<bool>(this.method_45)));
			this.UI.AddDisposable(this.gclass1643_4.Bind(new Action<bool>(this.method_46)));
			this._itemUiContext.Configure(inventoryController, this.profile_0, session, session.InsuranceCompany, null, null, new CompoundItem[]
			{
				this.profile_0.Inventory.Stash
			}, EItemUiContextType.RagfairScreen, ECursorResult.ShowCursor, null, null, null);
			this.UpdateItem(buildItem);
		}

		// Token: 0x0600EF74 RID: 61300 RVA: 0x005CF4E8 File Offset: 0x005CD6E8
		public override GClass3467 CreateBuildManipulation()
		{
			this.list_1 = base.InventoryController.Inventory.GetPlayerItems(EPlayerItems.Stash).ToList<Item>();
			Item[] playerItems = this.list_1.Where(new Func<Item, bool>(this.method_16)).ToArray<Item>();
			if (this.traderControllerClass == null)
			{
				this.traderControllerClass = this.method_29(this.ItemFactoryClass.CreateAllModsEver());
			}
			InventoryController controller = new InventoryController(this.profile_0, false);
			this.gclass3468_0 = new GClass3468(controller, new CompoundItem[]
			{
				(CompoundItem)this.traderControllerClass.RootItem
			}, playerItems, this.profile_0, this.iSession.RagFair.Available);
			IEnumerable<Mod> items = this.profile_0.Inventory.Stash.GetAllItemsFromCollection().OfType<Mod>().Where(new Func<Mod, bool>(EditBuildScreen.Class2964.class2964_0.method_1)).Select(new Func<Mod, Mod>(EditBuildScreen.Class2964.class2964_0.method_2));
			TraderControllerClass traderControllerClass = this.method_29(items);
			this.gclass3467_1 = new GClass3468(controller, new CompoundItem[]
			{
				(CompoundItem)traderControllerClass.RootItem
			}, null, null, this.iSession.RagFair.Available);
			return this.gclass3468_0;
		}

		// Token: 0x0600EF75 RID: 61301 RVA: 0x005CF63C File Offset: 0x005CD83C
		public void method_15()
		{
			Item[] playerItems = this.list_1.Where(new Func<Item, bool>(this.method_16)).ToArray<Item>();
			this.gclass3468_0 = this.gclass3468_0.CreateOtherManipulation(playerItems, this.profile_0, this.iSession.RagFair.Available);
		}

		// Token: 0x0600EF76 RID: 61302 RVA: 0x005CF690 File Offset: 0x005CD890
		public bool method_16(Item itemToCheck)
		{
			if (itemToCheck == null)
			{
				return false;
			}
			if (itemToCheck.PinLockState == EItemPinLockState.Locked)
			{
				return false;
			}
			if (base.InventoryController.IsItemEquipped(itemToCheck))
			{
				return false;
			}
			if (itemToCheck.CurrentAddress != null)
			{
				using (Dictionary<EAreaType, CompoundItem>.Enumerator enumerator = base.InventoryController.Inventory.HideoutAreaStashes.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						KeyValuePair<EAreaType, CompoundItem> keyValuePair = enumerator.Current;
						EAreaType eareaType;
						CompoundItem compoundItem;
						keyValuePair.Deconstruct(out eareaType, out compoundItem);
						CompoundItem stash = compoundItem;
						if (HideoutAreaStashController.IsContainerOfItemIsLocalStash(itemToCheck.CurrentAddress.Container, stash))
						{
							return false;
						}
					}
					goto IL_8B;
				}
				bool result;
				return result;
			}
			IL_8B:
			return (itemToCheck.GetRootItem() is Mod || itemToCheck.IsChildOf(this.item_1)) && (itemToCheck.Parent.Container.ParentItem.IsContainer || itemToCheck.IsChildOf(this.item_1));
		}

		// Token: 0x0600EF77 RID: 61303 RVA: 0x005CF77C File Offset: 0x005CD97C
		public void method_17()
		{
			this.method_33(!this.gclass1643_0.Value || this.Item == null, "Are you sure you want to discard your changes?".Localized(null), new Action(this.method_47), new Action(EditBuildScreen.Class2964.class2964_0.method_3));
		}

		// Token: 0x0600EF78 RID: 61304 RVA: 0x005CF7E0 File Offset: 0x005CD9E0
		public void method_18()
		{
			if (this._openBuildWindow.gameObject.activeSelf)
			{
				this._openBuildWindow.Close();
			}
			GClass3838 gclass = this.gclass3838_0;
			if (gclass != null)
			{
				gclass.Close();
			}
			OpenBuildWindow openBuildWindow = this._openBuildWindow;
			RagFairClass ragfair = this.ragFairClass;
			HandbookClass handbook = this.handbookClass;
			WeaponBuildsStorageClass storage = this.weaponBuildsStorageClass;
			Item item = this.Item;
			MongoID? mongoID = (item != null) ? new MongoID?(item.TemplateId) : null;
			openBuildWindow.Show(ragfair, handbook, storage, (mongoID != null) ? mongoID.GetValueOrDefault() : null, new Action<WeaponBuildClass>(this.method_48));
		}

		// Token: 0x0600EF79 RID: 61305 RVA: 0x005CF87C File Offset: 0x005CDA7C
		public void method_19([CanBeNull] WeaponBuildClass build)
		{
			this.weaponBuildClass = build;
			bool flag2;
			bool flag = (flag2 = (this.weaponBuildClass != null)) && !this.weaponBuildClass.FromPreset;
			this.gclass1643_2.Value = flag;
			this.gclass1643_0.Value = !flag2;
			this._buildName.text = (flag ? this.weaponBuildClass.HandbookName : string.Empty);
		}

		// Token: 0x0600EF7A RID: 61306 RVA: 0x005CF8EC File Offset: 0x005CDAEC
		public Task method_20(bool asNewBuild = true)
		{
			EditBuildScreen.Struct1093 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.editBuildScreen_0 = this;
			@struct.asNewBuild = asNewBuild;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<EditBuildScreen.Struct1093>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600EF7B RID: 61307 RVA: 0x005CF938 File Offset: 0x005CDB38
		public void method_21(bool onlyContained, List<Mod> alreadyInstalledMods)
		{
			EditBuildScreen.Class2967 @class = new EditBuildScreen.Class2967();
			List<Item> list = onlyContained ? this.method_23(alreadyInstalledMods) : this.method_22();
			if (list.Count <= 0)
			{
				UnityEngine.Debug.LogError("No items to buy");
				return;
			}
			MongoID[] source = list.Select(new Func<Item, MongoID>(EditBuildScreen.Class2964.class2964_0.method_6)).ToArray<MongoID>();
			@class.buildItems = new Dictionary<string, int>();
			IEnumerable<Item> source2 = list;
			Func<Item, bool> predicate;
			if ((predicate = @class.func_0) == null)
			{
				predicate = (@class.func_0 = new Func<Item, bool>(@class.method_0));
			}
			using (IEnumerator<Item> enumerator = source2.Where(predicate).GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					EditBuildScreen.Class2968 class2 = new EditBuildScreen.Class2968();
					class2.item = enumerator.Current;
					@class.buildItems.Add(class2.item.TemplateId, source.Count(new Func<MongoID, bool>(class2.method_0)));
				}
			}
			BuildItemSearchValue buildItemSearchValue = new BuildItemSearchValue();
			WeaponBuildClass weaponBuildClass = this.weaponBuildClass;
			buildItemSearchValue.BuildName = ((weaponBuildClass != null) ? weaponBuildClass.HandbookName : null);
			buildItemSearchValue.BuildItems = @class.buildItems;
			buildItemSearchValue.BuildCount = 1;
			BuildItemSearchValue value = buildItemSearchValue;
			this.iSession.RagFair.CancellableFilters.Store();
			this.iSession.RagFair.CancellableFilters.Clear();
			this.iSession.RagFair.ExternalRagfairSearch(new GClass3943(EFilterType.BuildItems, value, true));
		}

		// Token: 0x0600EF7C RID: 61308 RVA: 0x005CFAB8 File Offset: 0x005CDCB8
		public List<Item> method_22()
		{
			Weapon weapon = this.Item as Weapon;
			if (weapon == null)
			{
				return new List<Item>();
			}
			List<Item> list = weapon.AllSlots.Select(new Func<Slot, Item>(EditBuildScreen.Class2964.class2964_0.method_7)).Where(new Func<Item, bool>(EditBuildScreen.Class2964.class2964_0.method_8)).ToList<Item>();
			list.Add(weapon);
			return list;
		}

		// Token: 0x0600EF7D RID: 61309 RVA: 0x005CFB34 File Offset: 0x005CDD34
		public List<Item> method_23(List<Mod> alreadyInstalledMods)
		{
			List<Item> itemsToCheck = this.method_22();
			List<Item> list = this.gclass3468_0.GetMissingItems(itemsToCheck, alreadyInstalledMods).ToList<Item>();
			if (this.item_1 != null)
			{
				list.RemoveAll(new Predicate<Item>(this.method_49));
			}
			return list;
		}

		// Token: 0x0600EF7E RID: 61310 RVA: 0x005CFB78 File Offset: 0x005CDD78
		public void method_24()
		{
			EditBuildScreen.Class2969 @class = new EditBuildScreen.Class2969();
			@class.editBuildScreen_0 = this;
			if (this.weaponBuildClass == null)
			{
				UnityEngine.Debug.LogError("Trying to remove null build");
				return;
			}
			if (this._openBuildWindow.gameObject.activeSelf)
			{
				this._openBuildWindow.Close();
			}
			@class.buildId = this.weaponBuildClass.Id;
			this.method_33(false, "Are you sure you want to delete this build?".Localized(null), new Action(@class.method_0), new Action(EditBuildScreen.Class2964.class2964_0.method_9));
		}

		// Token: 0x0600EF7F RID: 61311 RVA: 0x00218879 File Offset: 0x00216A79
		public void method_25()
		{
			this.method_26(true);
		}

		// Token: 0x0600EF80 RID: 61312 RVA: 0x005CFC10 File Offset: 0x005CDE10
		public void method_26(bool force)
		{
			if (this.iSession.Profile == null)
			{
				return;
			}
			if (this.Item == null)
			{
				return;
			}
			if (!force)
			{
				Item item = this.item_1;
				MongoID? mongoID = (item != null) ? new MongoID?(item.TemplateId) : null;
				MongoID templateId = this.Item.TemplateId;
				if (mongoID != null && (mongoID == null || mongoID.GetValueOrDefault() == templateId))
				{
					return;
				}
			}
			GClass3838 gclass = this.gclass3838_0;
			if (gclass != null)
			{
				gclass.Close();
			}
			if (this._selectWeaponBodyWindow.gameObject.activeSelf)
			{
				this._selectWeaponBodyWindow.Close();
			}
			if (this.item_2.Length == 0)
			{
				return;
			}
			this._selectWeaponBodyWindow.Show(this.item_2, this.item_1, this.iSession.Profile, base.InventoryController, new Action<Weapon>(this.method_50), true);
		}

		// Token: 0x0600EF81 RID: 61313 RVA: 0x005CFCFC File Offset: 0x005CDEFC
		public void method_27()
		{
			EditBuildScreen.Class2970 @class = new EditBuildScreen.Class2970();
			@class.editBuildScreen_0 = this;
			if (this.item_1 == null)
			{
				this.method_25();
				return;
			}
			@class.alreadyInstalledMods = GClass3470.GetInstalledMods(this.item_1 as Weapon);
			List<Item> list = this.method_23(@class.alreadyInstalledMods);
			if (list.Count > 0)
			{
				this._itemUiContext.ShowMissingItemsWindow(list, this.method_22(), true, new Action(@class.method_0), new Action<bool>(@class.method_1));
				return;
			}
			this.method_28(@class.alreadyInstalledMods).HandleExceptions();
		}

		// Token: 0x0600EF82 RID: 61314 RVA: 0x005CFD90 File Offset: 0x005CDF90
		public Task method_28(IEnumerable<Mod> alreadyInstalledMods)
		{
			EditBuildScreen.Struct1092 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.editBuildScreen_0 = this;
			@struct.alreadyInstalledMods = alreadyInstalledMods;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<EditBuildScreen.Struct1092>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600EF83 RID: 61315 RVA: 0x005CFDDC File Offset: 0x005CDFDC
		public TraderControllerClass method_29(IEnumerable<Item> items)
		{
			StashItemClass stashItemClass = this.ItemFactoryClass.CreateFakeStash(null);
			stashItemClass.Grids[0] = new GClass3115(Guid.NewGuid().ToString(), 30, 1, true, Array.Empty<ItemFilter>(), stashItemClass);
			string name = Guid.NewGuid().ToString();
			TraderControllerClass result = new TraderControllerClass(stashItemClass, "here lies profile id", name, false, EOwnerType.Profile);
			foreach (Item item in items)
			{
				item.StackObjectsCount = item.StackMaxSize;
				foreach (Item item2 in item.GetAllItems())
				{
					item2.PinLockState = EItemPinLockState.Free;
				}
				stashItemClass.Grid.AddAnywhere(item, EErrorHandlingType.Throw);
			}
			return result;
		}

		// Token: 0x0600EF84 RID: 61316 RVA: 0x00218882 File Offset: 0x00216A82
		public override void WeaponUpdate()
		{
			this.method_30(false, false);
			base.WeaponUpdate();
			this.ScreenController.BuildItem = this.Item;
			this.method_34();
		}

		// Token: 0x0600EF85 RID: 61317 RVA: 0x005CFEE8 File Offset: 0x005CE0E8
		public override void CheckForVitalParts()
		{
			if (this.RefreshingWeapon)
			{
				return;
			}
			Weapon weapon = this.Item as Weapon;
			if (weapon == null)
			{
				this.gclass1643_1.Value = true;
				this.method_30(false, false);
				return;
			}
			this.gclass1643_1.Value = weapon.MissingVitalParts.Any<Slot>();
			List<Mod> installedMods = GClass3470.GetInstalledMods(this.item_1 as Weapon);
			List<Item> list = this.method_23(installedMods);
			this.method_30(!GClass3470.CheckIfAlreadyBuilt(installedMods, this.Item as Weapon) && this.item_1 != null, list.Count <= 0);
		}

		// Token: 0x0600EF86 RID: 61318 RVA: 0x002188A9 File Offset: 0x00216AA9
		public void method_30(bool readyToAssemble, bool noMissingMods = false)
		{
			this.gclass1643_5.Value = readyToAssemble;
			this._itemReadyToAssemble.SetActive(readyToAssemble && noMissingMods);
		}

		// Token: 0x0600EF87 RID: 61319 RVA: 0x002188C5 File Offset: 0x00216AC5
		public void method_31(WeaponBuildClass build)
		{
			this.method_19(build);
			if (this.weaponBuildClass == null)
			{
				return;
			}
			this.UpdateItem(this.weaponBuildClass.Item.CloneItem(null));
		}

		// Token: 0x0600EF88 RID: 61320 RVA: 0x002188EE File Offset: 0x00216AEE
		public void method_32(Item newBody)
		{
			this.ScreenController.Item = newBody;
			this.item_1 = newBody;
			this.method_15();
		}

		// Token: 0x0600EF89 RID: 61321 RVA: 0x005CFF84 File Offset: 0x005CE184
		public override void UpdateItem(Item newItem)
		{
			EditBuildScreen.Class2971 @class = new EditBuildScreen.Class2971();
			@class.newItem = newItem;
			if (this.Item != null)
			{
				GStruct154<GClass3413> gstruct = this.itemAddress_0.Remove(this.Item, false);
				if (gstruct.Failed)
				{
					UnityEngine.Debug.LogError(gstruct.Error);
				}
			}
			this.ScreenController.BuildItem = @class.newItem;
			if (@class.newItem != null)
			{
				GStruct154<GClass3414> gstruct2 = this.itemAddress_0.Add(this.ScreenController.BuildItem, false);
				if (gstruct2.Failed)
				{
					UnityEngine.Debug.LogError(gstruct2.Error);
				}
			}
			this._findPartsHoverArea.SetUnlockStatus(@class.newItem != null && !this.ragFairClass.Disabled, true);
			MongoID? mongoID;
			if (@class.newItem != null)
			{
				Item item = this.item_1;
				mongoID = ((item != null) ? new MongoID?(item.TemplateId) : null);
				MongoID templateId = @class.newItem.TemplateId;
				if (mongoID != null && (mongoID == null || !(mongoID.GetValueOrDefault() != templateId)))
				{
					goto IL_10D;
				}
			}
			this.method_32(null);
			IL_10D:
			Item newItem2 = @class.newItem;
			mongoID = ((newItem2 != null) ? new MongoID?(newItem2.TemplateId) : null);
			Item item2 = this.Item;
			if (mongoID != ((item2 != null) ? new MongoID?(item2.TemplateId) : null) || this.item_2 == null)
			{
				this.item_2 = ((@class.newItem != null) ? this.list_1.Where(new Func<Item, bool>(this.method_16)).Where(new Func<Item, bool>(@class.method_0)).ToArray<Item>() : Array.Empty<Item>());
			}
			base.UpdateItem(@class.newItem);
			if (this.item_1 == null)
			{
				this.method_26(false);
			}
			this._selectItemHoverArea.SetUnlockStatus(this.item_2.Length != 0, true);
		}

		// Token: 0x0600EF8A RID: 61322 RVA: 0x00218909 File Offset: 0x00216B09
		public void method_33(bool autoAccept, string message, [CanBeNull] Action acceptAction, [CanBeNull] Action cancelAction = null)
		{
			if (autoAccept)
			{
				if (acceptAction != null)
				{
					acceptAction();
				}
				return;
			}
			this._itemUiContext.ShowMessageWindow(message, acceptAction, cancelAction, null, 0f, false, TextAlignmentOptions.Center);
		}

		// Token: 0x0600EF8B RID: 61323 RVA: 0x005D0190 File Offset: 0x005CE390
		public void method_34()
		{
			this.gclass1643_0.Value = true;
			WeaponBuildClass weaponBuildClass = this.iSession.WeaponBuildsStorage.FindBuild(this.Item);
			if (weaponBuildClass == null)
			{
				return;
			}
			this.method_19(weaponBuildClass);
		}

		// Token: 0x0600EF8C RID: 61324 RVA: 0x005D01CC File Offset: 0x005CE3CC
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (!command.IsCommand(ECommand.Escape))
			{
				return InputNode.GetDefaultBlockResult(command);
			}
			if (this._openBuildWindow.gameObject.activeSelf)
			{
				this._openBuildWindow.Close();
				return InputNode.ETranslateResult.Block;
			}
			if (this._selectWeaponBodyWindow.gameObject.activeSelf)
			{
				this._selectWeaponBodyWindow.Close();
				return InputNode.ETranslateResult.Block;
			}
			this.ScreenController.CloseScreen();
			return InputNode.ETranslateResult.BlockAll;
		}

		// Token: 0x0600EF8D RID: 61325 RVA: 0x005D0234 File Offset: 0x005CE434
		public Task<bool> method_35()
		{
			EditBuildScreen.Class2972 @class = new EditBuildScreen.Class2972();
			if (this.gclass1643_0.Value && this.Item != null)
			{
				@class.taskSource = new TaskCompletionSource<bool>();
				this.method_33(false, "Are you sure you want to discard your changes?".Localized(null), new Action(@class.method_0), new Action(@class.method_1));
				return @class.taskSource.Task;
			}
			return Task.FromResult<bool>(true);
		}

		// Token: 0x0600EF8E RID: 61326 RVA: 0x005D02A4 File Offset: 0x005CE4A4
		public override void Close()
		{
			if (this._openBuildWindow)
			{
				this._openBuildWindow.Close();
			}
			this._selectWeaponBodyWindow.Close();
			this.gclass1643_0.Value = false;
			this.gclass1643_1.Value = false;
			this.method_30(false, false);
			this.method_19(null);
			if (MonoBehaviourSingleton<PreloaderUI>.Instantiated)
			{
				MonoBehaviourSingleton<PreloaderUI>.Instance.CloseErrorScreen();
			}
			base.Close();
		}

		// Token: 0x0600EF90 RID: 61328 RVA: 0x00218934 File Offset: 0x00216B34
		[CompilerGenerated]
		public bool method_36(bool changed, bool missingParts, bool isSaving)
		{
			this._saveHoverArea.SetMessageText(this.String_0, true);
			return changed && !missingParts && !isSaving;
		}

		// Token: 0x0600EF91 RID: 61329 RVA: 0x00218954 File Offset: 0x00216B54
		[CompilerGenerated]
		public bool method_37(bool isAssembling, bool isAssemblingAvailable)
		{
			bool flag = !isAssembling && isAssemblingAvailable;
			if (!flag)
			{
				this._assembleHoverArea.SetMessageText(isAssembling ? string.Empty : this.String_1, false);
			}
			return flag;
		}

		// Token: 0x0600EF92 RID: 61330 RVA: 0x0021897B File Offset: 0x00216B7B
		[CompilerGenerated]
		public void method_38()
		{
			this.method_20(true).HandleExceptions();
		}

		// Token: 0x0600EF93 RID: 61331 RVA: 0x00218989 File Offset: 0x00216B89
		[CompilerGenerated]
		public void method_39()
		{
			this.method_21(false, new List<Mod>());
		}

		// Token: 0x0600EF94 RID: 61332 RVA: 0x00218997 File Offset: 0x00216B97
		[CompilerGenerated]
		public void method_40()
		{
			this.method_20(false).HandleExceptions();
		}

		// Token: 0x0600EF95 RID: 61333 RVA: 0x002189A5 File Offset: 0x00216BA5
		[CompilerGenerated]
		public void method_41(bool arg)
		{
			base.UpdateManipulation(arg ? this.gclass3467_1 : this.gclass3468_0);
			base.RefreshWeapon();
		}

		// Token: 0x0600EF96 RID: 61334 RVA: 0x002189C4 File Offset: 0x00216BC4
		[CompilerGenerated]
		public void method_42(bool arg)
		{
			this._saveHoverArea.SetUnlockStatus(arg);
		}

		// Token: 0x0600EF97 RID: 61335 RVA: 0x002189D2 File Offset: 0x00216BD2
		[CompilerGenerated]
		public void method_43(bool arg)
		{
			this._assembleHoverArea.SetUnlockStatus(arg);
		}

		// Token: 0x0600EF98 RID: 61336 RVA: 0x002189E0 File Offset: 0x00216BE0
		[CompilerGenerated]
		public void method_44(bool arg)
		{
			this._deleteCanvasGroup.SetUnlockStatus(arg, true);
		}

		// Token: 0x0600EF99 RID: 61337 RVA: 0x002189EF File Offset: 0x00216BEF
		[CompilerGenerated]
		public void method_45(bool anyMissing)
		{
			this._saveAsHoverArea.SetUnlockStatus(!anyMissing);
		}

		// Token: 0x0600EF9A RID: 61338 RVA: 0x005D0378 File Offset: 0x005CE578
		[CompilerGenerated]
		public void method_46(bool inProgress)
		{
			EditBuildScreen.Class2965 @class = new EditBuildScreen.Class2965();
			@class.inProgress = inProgress;
			this.ModIcons.ExecuteForEach(new Action<Transform, ModdingScreenSlotView>(@class.method_0));
		}

		// Token: 0x0600EF9B RID: 61339 RVA: 0x00218A00 File Offset: 0x00216C00
		[CompilerGenerated]
		public void method_47()
		{
			this._buildName.text = string.Empty;
			Item item = this.Item;
			this.UpdateItem((item != null) ? item.CloneBodyItem<Item>() : null);
			this.method_19(null);
		}

		// Token: 0x0600EF9C RID: 61340 RVA: 0x005D03AC File Offset: 0x005CE5AC
		[CompilerGenerated]
		public void method_48(WeaponBuildClass build)
		{
			EditBuildScreen.Class2966 @class = new EditBuildScreen.Class2966();
			@class.editBuildScreen_0 = this;
			@class.build = build;
			if (@class.build == this.weaponBuildClass)
			{
				this._openBuildWindow.Close();
			}
			this.method_33(!this.gclass1643_0.Value || this.Item == null, "Are you sure you want to discard your changes?".Localized(null), new Action(@class.method_0), new Action(EditBuildScreen.Class2964.class2964_0.method_4));
		}

		// Token: 0x0600EF9D RID: 61341 RVA: 0x00218A31 File Offset: 0x00216C31
		[CompilerGenerated]
		public bool method_49(Item x)
		{
			return x.TemplateId == this.item_1.TemplateId;
		}

		// Token: 0x0600EF9E RID: 61342 RVA: 0x00218A49 File Offset: 0x00216C49
		[CompilerGenerated]
		public void method_50(Weapon selectedWeapon)
		{
			if (selectedWeapon == null)
			{
				return;
			}
			this.method_32(selectedWeapon);
			this.CheckForVitalParts();
		}

		// Token: 0x0600EF9F RID: 61343 RVA: 0x00218A5C File Offset: 0x00216C5C
		[CompilerGenerated]
		public bool method_51()
		{
			return !this.gclass1643_3.Value;
		}

		// Token: 0x0400B65E RID: 46686
		private const string string_1 = "Build with the same name will be replaced. Continue?";

		// Token: 0x0400B65F RID: 46687
		private const string string_2 = "Are you sure you want to delete this build?";

		// Token: 0x0400B660 RID: 46688
		private const string string_3 = "WeaponBuild/SetNameWindowCaption";

		// Token: 0x0400B661 RID: 46689
		private const string string_4 = "WeaponBuild/SetNameWindowPlaceholder";

		// Token: 0x0400B662 RID: 46690
		private const string string_5 = "Are you sure you want to discard your changes?";

		// Token: 0x0400B663 RID: 46691
		private const string string_6 = "Weapon has been built";

		// Token: 0x0400B664 RID: 46692
		[SerializeField]
		private Toggle _onlyAvailableToggle;

		// Token: 0x0400B665 RID: 46693
		[SerializeField]
		private Button _newBuildButton;

		// Token: 0x0400B666 RID: 46694
		[SerializeField]
		private Button _openBuildButton;

		// Token: 0x0400B667 RID: 46695
		[SerializeField]
		private HoverTooltipArea _saveAsHoverArea;

		// Token: 0x0400B668 RID: 46696
		[SerializeField]
		private Button _saveAsBuildButton;

		// Token: 0x0400B669 RID: 46697
		[SerializeField]
		private CanvasGroup _selectItemHoverArea;

		// Token: 0x0400B66A RID: 46698
		[SerializeField]
		private Button _selectItemButton;

		// Token: 0x0400B66B RID: 46699
		[SerializeField]
		private CanvasGroup _findPartsHoverArea;

		// Token: 0x0400B66C RID: 46700
		[SerializeField]
		private Button _findPartsButton;

		// Token: 0x0400B66D RID: 46701
		[SerializeField]
		private Button _publishButton;

		// Token: 0x0400B66E RID: 46702
		[SerializeField]
		private Button _deleteBuildButton;

		// Token: 0x0400B66F RID: 46703
		[SerializeField]
		private CanvasGroup _deleteCanvasGroup;

		// Token: 0x0400B670 RID: 46704
		[SerializeField]
		private ButtonWithHint _saveButton;

		// Token: 0x0400B671 RID: 46705
		[SerializeField]
		private HoverTooltipArea _saveHoverArea;

		// Token: 0x0400B672 RID: 46706
		[SerializeField]
		private ButtonWithHint _assembleButton;

		// Token: 0x0400B673 RID: 46707
		[SerializeField]
		private HoverTooltipArea _assembleHoverArea;

		// Token: 0x0400B674 RID: 46708
		[SerializeField]
		private ValidationInputField _buildName;

		// Token: 0x0400B675 RID: 46709
		[SerializeField]
		private GameObject _itemReadyToAssemble;

		// Token: 0x0400B676 RID: 46710
		[SerializeField]
		private Button _itemReadyToAssembleButton;

		// Token: 0x0400B677 RID: 46711
		[SerializeField]
		private OpenBuildWindow _openBuildWindow;

		// Token: 0x0400B678 RID: 46712
		[SerializeField]
		private SelectWeaponBodyWindow _selectWeaponBodyWindow;

		// Token: 0x0400B679 RID: 46713
		private readonly BindableStateClass<bool> gclass1643_0 = new BindableStateClass<bool>(false, null);

		// Token: 0x0400B67A RID: 46714
		private readonly BindableStateClass<bool> gclass1643_1 = new BindableStateClass<bool>(false, null);

		// Token: 0x0400B67B RID: 46715
		private readonly BindableStateClass<bool> gclass1643_2 = new BindableStateClass<bool>(false, null);

		// Token: 0x0400B67C RID: 46716
		private readonly BindableStateClass<bool> gclass1643_3 = new BindableStateClass<bool>(false, null);

		// Token: 0x0400B67D RID: 46717
		private readonly BindableStateClass<bool> gclass1643_4 = new BindableStateClass<bool>(false, null);

		// Token: 0x0400B67E RID: 46718
		private readonly BindableStateClass<bool> gclass1643_5 = new BindableStateClass<bool>(false, null);

		// Token: 0x0400B67F RID: 46719
		[CanBeNull]
		private Item item_1;

		// Token: 0x0400B680 RID: 46720
		private ItemFactoryClass itemFactoryClass;

		// Token: 0x0400B681 RID: 46721
		private RagFairClass ragFairClass;

		// Token: 0x0400B682 RID: 46722
		private HandbookClass handbookClass;

		// Token: 0x0400B683 RID: 46723
		private WeaponBuildsStorageClass weaponBuildsStorageClass;

		// Token: 0x0400B684 RID: 46724
		[CanBeNull]
		private WeaponBuildClass weaponBuildClass;

		// Token: 0x0400B685 RID: 46725
		private TraderControllerClass traderControllerClass;

		// Token: 0x0400B686 RID: 46726
		private GClass3468 gclass3468_0;

		// Token: 0x0400B687 RID: 46727
		private GClass3467 gclass3467_1;

		// Token: 0x0400B688 RID: 46728
		private ISession iSession;

		// Token: 0x0400B689 RID: 46729
		private List<Item> list_1;

		// Token: 0x0400B68A RID: 46730
		private Item[] item_2;

		// Token: 0x0400B68B RID: 46731
		private ItemAddress itemAddress_0;

		// Token: 0x0400B68C RID: 46732
		private Profile profile_0;

		// Token: 0x0400B68D RID: 46733
		private GClass3838 gclass3838_0;

		// Token: 0x02003530 RID: 13616
		public class GClass3881 : CurrentScreenSingletonClass.GClass3861<EditBuildScreen.GClass3881, EditBuildScreen>
		{
			// Token: 0x17003438 RID: 13368
			// (get) Token: 0x06014DE9 RID: 85481 RVA: 0x0025A97C File Offset: 0x00258B7C
			public override EEftScreenType ScreenType
			{
				get
				{
					return EEftScreenType.EditBuild;
				}
			}

			// Token: 0x17003439 RID: 13369
			// (get) Token: 0x06014DEA RID: 85482 RVA: 0x0025A980 File Offset: 0x00258B80
			public Profile Profile
			{
				get
				{
					return this.Session.Profile;
				}
			}

			// Token: 0x1700343A RID: 13370
			// (get) Token: 0x06014DEB RID: 85483 RVA: 0x0025A98D File Offset: 0x00258B8D
			// (set) Token: 0x06014DEC RID: 85484 RVA: 0x0025A995 File Offset: 0x00258B95
			public Item Item
			{
				get
				{
					return this.Item_0;
				}
				set
				{
					this.Item_0 = value;
					this.Bool_4 = (this.Item_0 != null);
				}
			}

			// Token: 0x1700343B RID: 13371
			// (get) Token: 0x06014DED RID: 85485 RVA: 0x0025A9AD File Offset: 0x00258BAD
			public override bool QueuePreviousScreen
			{
				get
				{
					return this.Bool_4;
				}
			}

			// Token: 0x1700343C RID: 13372
			// (get) Token: 0x06014DEE RID: 85486 RVA: 0x0025A9B5 File Offset: 0x00258BB5
			public override EStateSwitcher EnvironmentOverlay
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x06014DEF RID: 85487 RVA: 0x0025A9B8 File Offset: 0x00258BB8
			public GClass3881(Item item, InventoryController inventoryController, ISession session)
			{
				this.Item = item;
				this.BuildItem = ((item != null) ? item.CloneItem(null) : null);
				this.InventoryController = inventoryController;
				this.Session = session;
			}

			// Token: 0x06014DF0 RID: 85488 RVA: 0x00700080 File Offset: 0x006FE280
			public override Task<bool> CloseScreenInterruption(bool moveForward)
			{
				EditBuildScreen.GClass3881.Struct1090 @struct;
				@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
				@struct.gclass3881_0 = this;
				@struct.moveForward = moveForward;
				@struct.int_0 = -1;
				@struct.asyncTaskMethodBuilder_0.Start<EditBuildScreen.GClass3881.Struct1090>(ref @struct);
				return @struct.asyncTaskMethodBuilder_0.Task;
			}

			// Token: 0x06014DF1 RID: 85489 RVA: 0x0025A9E8 File Offset: 0x00258BE8
			[CompilerGenerated]
			[DebuggerHidden]
			public Task<bool> method_11(bool moveForward)
			{
				return base.CloseScreenInterruption(moveForward);
			}

			// Token: 0x04011916 RID: 71958
			public readonly InventoryController InventoryController;

			// Token: 0x04011917 RID: 71959
			public readonly ISession Session;

			// Token: 0x04011918 RID: 71960
			[NonSerialized]
			public bool Bool_4;

			// Token: 0x04011919 RID: 71961
			[NonSerialized]
			public Item Item_0;

			// Token: 0x0401191A RID: 71962
			public Item BuildItem;
		}

		// Token: 0x02003531 RID: 13617
		[CompilerGenerated]
		[Serializable]
		public class Class2964
		{
			// Token: 0x06014DF4 RID: 85492 RVA: 0x0025AA05 File Offset: 0x00258C05
			public void method_0()
			{
				UnityEngine.Debug.Log("Publish?");
			}

			// Token: 0x06014DF5 RID: 85493 RVA: 0x0025AA11 File Offset: 0x00258C11
			public bool method_1(Mod item)
			{
				return item.GetRootItem() is Mod;
			}

			// Token: 0x06014DF6 RID: 85494 RVA: 0x0025AA21 File Offset: 0x00258C21
			public Mod method_2(Mod playerItem)
			{
				return playerItem.CloneItem(null);
			}

			// Token: 0x06014DF7 RID: 85495 RVA: 0x0025AA2A File Offset: 0x00258C2A
			public void method_3()
			{
			}

			// Token: 0x06014DF8 RID: 85496 RVA: 0x0025AA2C File Offset: 0x00258C2C
			public void method_4()
			{
			}

			// Token: 0x06014DF9 RID: 85497 RVA: 0x0025AA2E File Offset: 0x00258C2E
			public void method_5()
			{
			}

			// Token: 0x06014DFA RID: 85498 RVA: 0x0025AA30 File Offset: 0x00258C30
			public MongoID method_6(Item y)
			{
				return y.TemplateId;
			}

			// Token: 0x06014DFB RID: 85499 RVA: 0x0025AA38 File Offset: 0x00258C38
			public Item method_7(Slot slot)
			{
				return slot.ContainedItem;
			}

			// Token: 0x06014DFC RID: 85500 RVA: 0x0025AA40 File Offset: 0x00258C40
			public bool method_8(Item x)
			{
				return x is Mod;
			}

			// Token: 0x06014DFD RID: 85501 RVA: 0x0025AA4B File Offset: 0x00258C4B
			public void method_9()
			{
			}

			// Token: 0x0401191B RID: 71963
			public static readonly EditBuildScreen.Class2964 class2964_0 = new EditBuildScreen.Class2964();

			// Token: 0x0401191C RID: 71964
			public static UnityAction unityAction_0;

			// Token: 0x0401191D RID: 71965
			public static Func<Mod, bool> func_0;

			// Token: 0x0401191E RID: 71966
			public static Func<Mod, Mod> func_1;

			// Token: 0x0401191F RID: 71967
			public static Action action_0;

			// Token: 0x04011920 RID: 71968
			public static Action action_1;

			// Token: 0x04011921 RID: 71969
			public static Action action_2;

			// Token: 0x04011922 RID: 71970
			public static Func<Item, MongoID> func_2;

			// Token: 0x04011923 RID: 71971
			public static Func<Slot, Item> func_3;

			// Token: 0x04011924 RID: 71972
			public static Func<Item, bool> func_4;

			// Token: 0x04011925 RID: 71973
			public static Action action_3;
		}

		// Token: 0x02003532 RID: 13618
		[CompilerGenerated]
		public class Class2965
		{
			// Token: 0x06014DFF RID: 85503 RVA: 0x0025AA55 File Offset: 0x00258C55
			public void method_0(Transform _, ModdingScreenSlotView view)
			{
				view.SetLockedStatus(this.inProgress);
			}

			// Token: 0x04011926 RID: 71974
			public bool inProgress;
		}

		// Token: 0x02003533 RID: 13619
		[CompilerGenerated]
		public class Class2966
		{
			// Token: 0x06014E01 RID: 85505 RVA: 0x007000CC File Offset: 0x006FE2CC
			public void method_0()
			{
				this.editBuildScreen_0.gclass1643_0.Value = false;
				if (this.build == null)
				{
					throw new Exception("You are trying to open build which is null");
				}
				if (this.build.Item == null)
				{
					throw new Exception("Item in build is null");
				}
				this.editBuildScreen_0.method_31(this.build);
				this.editBuildScreen_0._openBuildWindow.Close();
			}

			// Token: 0x04011927 RID: 71975
			public WeaponBuildClass build;

			// Token: 0x04011928 RID: 71976
			public EditBuildScreen editBuildScreen_0;
		}

		// Token: 0x02003534 RID: 13620
		[CompilerGenerated]
		public class Class2967
		{
			// Token: 0x06014E03 RID: 85507 RVA: 0x0025AA73 File Offset: 0x00258C73
			public bool method_0(Item item)
			{
				return !this.buildItems.ContainsKey(item.TemplateId);
			}

			// Token: 0x04011929 RID: 71977
			public Dictionary<string, int> buildItems;

			// Token: 0x0401192A RID: 71978
			public Func<Item, bool> func_0;
		}

		// Token: 0x02003535 RID: 13621
		[CompilerGenerated]
		public class Class2968
		{
			// Token: 0x06014E05 RID: 85509 RVA: 0x0025AA96 File Offset: 0x00258C96
			public bool method_0(MongoID z)
			{
				return z == this.item.TemplateId;
			}

			// Token: 0x0401192B RID: 71979
			public Item item;
		}

		// Token: 0x02003536 RID: 13622
		[CompilerGenerated]
		public class Class2969
		{
			// Token: 0x06014E07 RID: 85511 RVA: 0x0025AAB1 File Offset: 0x00258CB1
			public void method_0()
			{
				this.method_1().HandleExceptions();
			}

			// Token: 0x06014E08 RID: 85512 RVA: 0x00700138 File Offset: 0x006FE338
			public Task method_1()
			{
				EditBuildScreen.Class2969.Struct1091 @struct;
				@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
				@struct.class2969_0 = this;
				@struct.int_0 = -1;
				@struct.asyncTaskMethodBuilder_0.Start<EditBuildScreen.Class2969.Struct1091>(ref @struct);
				return @struct.asyncTaskMethodBuilder_0.Task;
			}

			// Token: 0x0401192C RID: 71980
			public EditBuildScreen editBuildScreen_0;

			// Token: 0x0401192D RID: 71981
			public MongoID buildId;

			// Token: 0x02003ACE RID: 15054
			[StructLayout(LayoutKind.Auto)]
			public struct Struct1091 : IAsyncStateMachine
			{
				// Token: 0x060161DD RID: 90589 RVA: 0x0073B4CC File Offset: 0x007396CC
				public void MoveNext()
				{
					int num = this.int_0;
					EditBuildScreen.Class2969 @class = this.class2969_0;
					try
					{
						TaskAwaiter<IResult> taskAwaiter_;
						if (num != 0)
						{
							taskAwaiter_ = @class.editBuildScreen_0.weaponBuildsStorageClass.RemoveBuild(@class.buildId).FailIfCancelled(@class.editBuildScreen_0.UI.CancellationToken).GetAwaiter();
							if (!taskAwaiter_.IsCompleted)
							{
								this.int_0 = 0;
								this.TaskAwaiter_0 = taskAwaiter_;
								this.asyncTaskMethodBuilder_0.AwaitUnsafeOnCompleted<TaskAwaiter<IResult>, EditBuildScreen.Class2969.Struct1091>(ref taskAwaiter_, ref this);
								return;
							}
						}
						else
						{
							taskAwaiter_ = this.TaskAwaiter_0;
							this.TaskAwaiter_0 = default(TaskAwaiter<IResult>);
							this.int_0 = -1;
						}
						if (taskAwaiter_.GetResult().Succeed)
						{
							@class.editBuildScreen_0.method_17();
						}
					}
					catch (Exception exception)
					{
						this.int_0 = -2;
						this.asyncTaskMethodBuilder_0.SetException(exception);
						return;
					}
					this.int_0 = -2;
					this.asyncTaskMethodBuilder_0.SetResult();
				}

				// Token: 0x060161DE RID: 90590 RVA: 0x00269CA0 File Offset: 0x00267EA0
				[DebuggerHidden]
				public void SetStateMachine(IAsyncStateMachine stateMachine)
				{
					this.asyncTaskMethodBuilder_0.SetStateMachine(stateMachine);
				}

				// Token: 0x04012C82 RID: 76930
				public int int_0;

				// Token: 0x04012C83 RID: 76931
				public AsyncTaskMethodBuilder asyncTaskMethodBuilder_0;

				// Token: 0x04012C84 RID: 76932
				public EditBuildScreen.Class2969 class2969_0;

				// Token: 0x04012C85 RID: 76933
				[NonSerialized]
				public TaskAwaiter<IResult> TaskAwaiter_0;
			}
		}

		// Token: 0x02003537 RID: 13623
		[CompilerGenerated]
		public class Class2970
		{
			// Token: 0x06014E0A RID: 85514 RVA: 0x0025AAC6 File Offset: 0x00258CC6
			public void method_0()
			{
				this.editBuildScreen_0.method_28(this.alreadyInstalledMods).HandleExceptions();
			}

			// Token: 0x06014E0B RID: 85515 RVA: 0x0025AADE File Offset: 0x00258CDE
			public void method_1(bool arg)
			{
				this.editBuildScreen_0.method_21(arg, this.alreadyInstalledMods);
			}

			// Token: 0x0401192E RID: 71982
			public EditBuildScreen editBuildScreen_0;

			// Token: 0x0401192F RID: 71983
			public List<Mod> alreadyInstalledMods;
		}

		// Token: 0x02003538 RID: 13624
		[CompilerGenerated]
		public class Class2971
		{
			// Token: 0x06014E0D RID: 85517 RVA: 0x0025AAFA File Offset: 0x00258CFA
			public bool method_0(Item x)
			{
				return this.newItem.TemplateId == x.TemplateId;
			}

			// Token: 0x04011930 RID: 71984
			public Item newItem;
		}

		// Token: 0x02003539 RID: 13625
		[CompilerGenerated]
		public class Class2972
		{
			// Token: 0x06014E0F RID: 85519 RVA: 0x0025AB1A File Offset: 0x00258D1A
			public void method_0()
			{
				this.taskSource.SetResult(true);
			}

			// Token: 0x06014E10 RID: 85520 RVA: 0x0025AB28 File Offset: 0x00258D28
			public void method_1()
			{
				this.taskSource.SetResult(false);
			}

			// Token: 0x04011931 RID: 71985
			public TaskCompletionSource<bool> taskSource;
		}
	}
}
