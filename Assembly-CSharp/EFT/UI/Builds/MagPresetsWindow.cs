using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Diz.LanguageExtensions;
using EFT.Communications;
using EFT.HandBook;
using EFT.InventoryLogic;
using EFT.UI.Ragfair;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Builds
{
	// Token: 0x020020C5 RID: 8389
	[UsedImplicitly]
	public class MagPresetsWindow : Window<GClass3834>, GClass3455.ISelectionContext
	{
		// Token: 0x14000455 RID: 1109
		// (add) Token: 0x06010637 RID: 67127 RVA: 0x0062908C File Offset: 0x0062728C
		// (remove) Token: 0x06010638 RID: 67128 RVA: 0x006290C4 File Offset: 0x006272C4
		public event Action<Item, bool> OnItemSelected
		{
			[CompilerGenerated]
			add
			{
				Action<Item, bool> action = this.action_0;
				Action<Item, bool> action2;
				do
				{
					action2 = action;
					Action<Item, bool> value2 = (Action<Item, bool>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<Item, bool>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<Item, bool> action = this.action_0;
				Action<Item, bool> action2;
				do
				{
					action2 = action;
					Action<Item, bool> value2 = (Action<Item, bool>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<Item, bool>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x06010639 RID: 67129 RVA: 0x006290FC File Offset: 0x006272FC
		public GClass3834 Show(GClass3458 itemContext, MongoID? presetId, MagazineBuildClass storage, InventoryController controller)
		{
			MagPresetsWindow.Class3493 @class = new MagPresetsWindow.Class3493();
			@class.magPresetsWindow_0 = this;
			@class.controller = controller;
			GClass3834 result = base.Show();
			this.inventoryController_0 = @class.controller;
			this.magazineBuildClass = storage;
			this.magazineBuildPresetClass = this.magazineBuildClass.CreateNewPreset();
			this.method_5(this.bool_0);
			this.UI.AddDisposable<EntityIcon>(this._magPreview);
			this._presetsList.Show(this.magazineBuildClass, presetId);
			this.UI.AddDisposable<MagPresetsListView>(this._presetsList);
			this.UI.SubscribeEvent<MagazineBuildPresetClass>(this._presetsList.OnSelected, new Action<MagazineBuildPresetClass>(@class.method_0));
			this.UI.SubscribeEvent<MagazineBuildPresetClass>(this._presetsList.OnDelete, new Action<MagazineBuildPresetClass>(@class.method_1));
			this.UI.SubscribeEvent<MagazineBuildPresetClass>(this._presetsList.OnRename, new Action<MagazineBuildPresetClass>(@class.method_2));
			this._presetEditor.Show(this.magazineBuildClass);
			this.UI.SubscribeEvent(this._presetEditor.OnPresetUpdate, new Action(this.method_16));
			this.UI.SubscribeEvent<string>(this._presetEditor.OnCaliberSelected, new Action<string>(@class.method_3));
			this.UI.AddDisposable<MagPresetEditor>(this._presetEditor);
			this.UI.SubscribeEvent(this._saveButton.OnClick, new Action(this.method_9));
			this.UI.SubscribeEvent(this._loadMagButton.OnClick, new Action(@class.method_4));
			this.UI.SubscribeEvent(this._showListButton.OnClick, new Action(@class.method_5));
			this.UI.SubscribeEvent(this._hideListButton.OnClick, new Action(@class.method_6));
			itemContext.Enable(this);
			this.UI.AddDisposable(new Action(this.method_23));
			this.UI.AddDisposable(new Action(itemContext.Disable));
			@class.controller.AddItemEvent += this.method_2;
			@class.controller.RemoveItemEvent += this.method_3;
			this.UI.AddDisposable(new Action(@class.method_7));
			MagazineBuildPresetClass preset;
			this.magazineBuildClass.TryFindPresetById(presetId.GetValueOrDefault(), out preset);
			this.method_6(preset, true).HandleExceptions();
			this.method_11(itemContext.Item).HandleExceptions();
			return result;
		}

		// Token: 0x0601063A RID: 67130 RVA: 0x0062938C File Offset: 0x0062758C
		public void method_2(GEventArgs2 eventArgs)
		{
			if (eventArgs.Status == CommandStatus.Succeed && !this.bool_1 && eventArgs.Item is CompoundItem)
			{
				Item item = eventArgs.Item;
				for (int i = this.list_2.Count - 1; i >= 0; i--)
				{
					MagazineItemClass magazineItemClass = this.list_2[i];
					if (magazineItemClass == item || magazineItemClass.IsChildOf(item))
					{
						if (MagazineBuildClass.TryFindPresetSource(magazineItemClass).Succeeded)
						{
							this.method_12(magazineItemClass);
						}
						this.list_2.Remove(magazineItemClass);
					}
				}
				return;
			}
		}

		// Token: 0x0601063B RID: 67131 RVA: 0x00629418 File Offset: 0x00627618
		public void method_3(GEventArgs3 eventArgs)
		{
			if (eventArgs.Status == CommandStatus.Succeed && !this.bool_1 && eventArgs.Item is CompoundItem)
			{
				Item item = eventArgs.Item;
				for (int i = this.list_1.Count - 1; i >= 0; i--)
				{
					MagazineItemClass magazineItemClass = this.list_1[i];
					if (magazineItemClass == item || magazineItemClass.IsChildOf(item))
					{
						bool flag;
						if (!(flag = (item.CurrentAddress == null)) && !this.list_2.Contains(magazineItemClass))
						{
							this.list_2.Add(magazineItemClass);
						}
						this.method_13(magazineItemClass, !flag);
						EFT.InventoryLogic.IContainer container = eventArgs.From.Container;
						if (container.MergesWithChildren())
						{
							this.method_4(container.ParentItem, false);
						}
					}
				}
				return;
			}
		}

		// Token: 0x0601063C RID: 67132 RVA: 0x006294DC File Offset: 0x006276DC
		public void method_4(Item item, bool selected)
		{
			Item arg = (item.CurrentAddress != null) ? item.GetRootMergedItem() : item;
			Action<Item, bool> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(arg, selected);
		}

		// Token: 0x0601063D RID: 67133 RVA: 0x00629510 File Offset: 0x00627710
		public void method_5(bool visible)
		{
			this.bool_0 = visible;
			this._presetsContainer.SetActive(this.bool_0);
			this._showListButton.gameObject.SetActive(!visible);
			this._hideListButton.gameObject.SetActive(visible);
			LayoutRebuilder.ForceRebuildLayoutImmediate(this.RectTransform);
			base.CorrectPosition(default(MarginsStruct));
		}

		// Token: 0x0601063E RID: 67134 RVA: 0x00629574 File Offset: 0x00627774
		public Task<bool> method_6(MagazineBuildPresetClass preset, bool forced = false)
		{
			MagPresetsWindow.Struct1258 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
			@struct.magPresetsWindow_0 = this;
			@struct.preset = preset;
			@struct.forced = forced;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<MagPresetsWindow.Struct1258>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0601063F RID: 67135 RVA: 0x006295C8 File Offset: 0x006277C8
		public Task<bool> method_7()
		{
			GClass3834 gclass = ItemUiContext.Instance.ShowMessageWindow("MagPreset/DiscardCahangesDescription".Localized(null), new Action(MagPresetsWindow.Class3492.class3492_0.method_0), new Action(MagPresetsWindow.Class3492.class3492_0.method_1), string.Empty, 0f, false, TextAlignmentOptions.Center);
			this.UI.AddDisposable<GClass3834>(gclass);
			this.task_1 = gclass.WindowResult;
			return this.task_1;
		}

		// Token: 0x06010640 RID: 67136 RVA: 0x00629658 File Offset: 0x00627858
		public Task<bool> method_8(string caliber)
		{
			MagPresetsWindow.Struct1251 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
			@struct.magPresetsWindow_0 = this;
			@struct.caliber = caliber;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<MagPresetsWindow.Struct1251>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06010641 RID: 67137 RVA: 0x006296A4 File Offset: 0x006278A4
		public void method_9()
		{
			MagazineBuildPresetClass preset = this._presetEditor.Preset;
			string presetName = this._presetEditor.PresetName;
			if (preset.Name != presetName)
			{
				GStruct155 gstruct = preset.SetName(presetName, false);
				if (gstruct.Failed)
				{
					GClass1540 gclass = gstruct.Error as GClass1540;
					string message;
					if (gclass == null)
					{
						Error error = gstruct.Error;
						message = ((error != null) ? error.ToString() : null);
					}
					else
					{
						message = gclass.GetLocalizedDescription();
					}
					NotificationManagerClass.DisplayWarningNotification(message, ENotificationDurationType.Default);
					return;
				}
			}
			this.method_10(preset).HandleExceptions();
		}

		// Token: 0x06010642 RID: 67138 RVA: 0x00629728 File Offset: 0x00627928
		public Task method_10(MagazineBuildPresetClass preset)
		{
			MagPresetsWindow.Struct1256 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.magPresetsWindow_0 = this;
			@struct.preset = preset;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<MagPresetsWindow.Struct1256>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06010643 RID: 67139 RVA: 0x00629774 File Offset: 0x00627974
		public Task method_11(Item item)
		{
			MagPresetsWindow.Struct1252 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.magPresetsWindow_0 = this;
			@struct.item = item;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<MagPresetsWindow.Struct1252>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06010644 RID: 67140 RVA: 0x006297C0 File Offset: 0x006279C0
		public void method_12(MagazineItemClass magazine)
		{
			MagazineItemClass magazineItemClass = this.list_1.FirstOrDefault<MagazineItemClass>();
			MongoID? mongoID = (magazineItemClass != null) ? new MongoID?(magazineItemClass.TemplateId) : null;
			MongoID templateId = magazine.TemplateId;
			if (mongoID == null || (mongoID != null && mongoID.GetValueOrDefault() != templateId))
			{
				this.method_23();
				this._magPreview.Close();
				this._magPreview.Show(magazine);
			}
			if (!this.list_1.Contains(magazine))
			{
				this.list_1.Add(magazine);
			}
			this.method_4(magazine, true);
			this._presetEditor.SetFilters(magazine.Cartridges.Filters);
			this.method_15();
		}

		// Token: 0x06010645 RID: 67141 RVA: 0x0022A70E File Offset: 0x0022890E
		public void method_13(MagazineItemClass magazine, bool updateHighlight)
		{
			this.list_1.Remove(magazine);
			if (updateHighlight)
			{
				this.method_4(magazine, false);
			}
			this.method_15();
		}

		// Token: 0x06010646 RID: 67142 RVA: 0x0062987C File Offset: 0x00627A7C
		public Task method_14(AmmoItemClass selectedAmmo)
		{
			MagPresetsWindow.Struct1257 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.magPresetsWindow_0 = this;
			@struct.selectedAmmo = selectedAmmo;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<MagPresetsWindow.Struct1257>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06010647 RID: 67143 RVA: 0x006298C8 File Offset: 0x00627AC8
		public void method_15()
		{
			string label = string.Format("{0} x {1}", "UI/MagPreset/Load".Localized(null), this.list_1.Count);
			this._loadMagButton.SetLabel(label);
			this._emptyIcon.SetActive(false);
			this.method_16();
		}

		// Token: 0x06010648 RID: 67144 RVA: 0x0022A72E File Offset: 0x0022892E
		public override Task<bool> CloseInterruption()
		{
			return this.method_6(null, true);
		}

		// Token: 0x06010649 RID: 67145 RVA: 0x0062991C File Offset: 0x00627B1C
		public void method_16()
		{
			MagPresetsWindow.Class3494 @class = new MagPresetsWindow.Class3494();
			@class.preset = this._presetEditor.Preset;
			if (@class.preset == null)
			{
				this._saveButton.SetAvailability(false, null);
				this._loadMagButton.SetAvailability(false, null);
				return;
			}
			bool flag = false;
			foreach (MagazineBuildPresetClass.GClass2578 gclass in @class.preset.Items)
			{
				if (gclass != null && @class.preset.Loop.Contains(gclass))
				{
					flag = true;
					break;
				}
			}
			bool flag2 = !this.magazineBuildClass.TryFindPresetByName(@class.preset.Name, out @class.conflictingPreset) && this.magazineBuildClass.Presets.Count<MagazineBuildPresetClass>() >= 30;
			int num = this.magazineBuildClass.Presets.Count(new Func<MagazineBuildPresetClass, bool>(@class.method_0));
			MagazineBuildPresetClass conflictingPreset = @class.conflictingPreset;
			bool flag3 = ((conflictingPreset != null) ? conflictingPreset.Caliber : null) != @class.preset.Caliber && num >= 5;
			bool flag4 = @class.preset.Equivalent(this.magazineBuildPresetClass_1);
			bool flag5 = @class.preset.Caliber.IsNullOrEmpty();
			StringBuilder stringBuilder = new StringBuilder();
			if (flag2)
			{
				stringBuilder.AppendLine("<color=red>" + "MagPreset/Tooltip/TotalLimitReached".Localized(null) + "</color>");
			}
			if (flag3)
			{
				stringBuilder.AppendLine("<color=red>" + "MagPreset/Tooltip/CaliberLimitReached".Localized(null) + "</color>");
			}
			if (!flag || flag5)
			{
				stringBuilder.AppendLine("<color=red>" + "MagPreset/Tooltip/LoopAmmoRequired".Localized(null) + "</color>");
			}
			if (flag4)
			{
				stringBuilder.AppendLine("MagPreset/Tooltip/HasNoChanges".Localized(null));
			}
			this._saveButton.SetAvailability(!flag5 && !flag2 && !flag3 && flag && !flag4, stringBuilder.ToString());
			MagazineItemClass magazineItemClass = this.list_1.FirstOrDefault<MagazineItemClass>();
			if (magazineItemClass == null)
			{
				this._loadMagButton.SetAvailability(false, "<color=red>" + "MagPreset/Tooltip/NoMagsSelected".Localized(null) + "</color>");
				return;
			}
			bool flag6 = true;
			foreach (MagazineBuildPresetClass.GClass2578 gclass2 in @class.preset.Items)
			{
				if (gclass2 != null)
				{
					AmmoItemClass ammoByTemplate = this.magazineBuildClass.GetAmmoByTemplate(gclass2.TemplateId);
					if (!magazineItemClass.Cartridges.Filters.CheckItemFilter(ammoByTemplate))
					{
						flag6 = false;
						break;
					}
				}
			}
			stringBuilder.Clear();
			if (!flag6)
			{
				stringBuilder.AppendLine("<color=red>" + "MagPreset/Tooltip/IncompatibleAmmo".Localized(null) + "</color>");
			}
			if (!flag)
			{
				stringBuilder.AppendLine("<color=red>" + "MagPreset/Tooltip/LoopAmmoRequired".Localized(null) + "</color>");
			}
			this._loadMagButton.SetAvailability(flag6 && flag, stringBuilder.ToString());
		}

		// Token: 0x0601064A RID: 67146 RVA: 0x00629C4C File Offset: 0x00627E4C
		public Task method_17()
		{
			MagPresetsWindow.Struct1253 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.magPresetsWindow_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<MagPresetsWindow.Struct1253>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0601064B RID: 67147 RVA: 0x00629C90 File Offset: 0x00627E90
		public void method_18(string presetName, IReadOnlyDictionary<MongoID, int> itemsToBuy)
		{
			Dictionary<string, int> buildItems = itemsToBuy.ToDictionary(new Func<KeyValuePair<MongoID, int>, string>(MagPresetsWindow.Class3492.class3492_0.method_3), new Func<KeyValuePair<MongoID, int>, int>(MagPresetsWindow.Class3492.class3492_0.method_4));
			BuildItemSearchValue buildSearch = new BuildItemSearchValue
			{
				BuildName = presetName,
				BuildItems = buildItems,
				BuildCount = 1
			};
			this.magazineBuildClass.SearchBuildOnRagfair(buildSearch);
		}

		// Token: 0x0601064C RID: 67148 RVA: 0x00629D0C File Offset: 0x00627F0C
		public Task method_19(MagazineBuildPresetClass preset)
		{
			MagPresetsWindow.Struct1254 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.magPresetsWindow_0 = this;
			@struct.preset = preset;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<MagPresetsWindow.Struct1254>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0601064D RID: 67149 RVA: 0x0022A738 File Offset: 0x00228938
		public void method_20()
		{
			this.magazineBuildPresetClass.SetName(this.magazineBuildClass.GetDefaultPresetName(), false);
		}

		// Token: 0x0601064E RID: 67150 RVA: 0x00629D58 File Offset: 0x00627F58
		public Task<bool> method_21(MagazineBuildPresetClass preset, bool rename)
		{
			MagPresetsWindow.Struct1259 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
			@struct.magPresetsWindow_0 = this;
			@struct.preset = preset;
			@struct.rename = rename;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<MagPresetsWindow.Struct1259>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0601064F RID: 67151 RVA: 0x00629DAC File Offset: 0x00627FAC
		public Task method_22(MagazineBuildPresetClass preset)
		{
			MagPresetsWindow.Struct1255 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.magPresetsWindow_0 = this;
			@struct.preset = preset;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<MagPresetsWindow.Struct1255>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x06010650 RID: 67152 RVA: 0x00629DF8 File Offset: 0x00627FF8
		public void method_23()
		{
			while (this.list_1.Any<MagazineItemClass>())
			{
				MagazineItemClass item = this.list_1.First<MagazineItemClass>();
				this.list_1.Remove(item);
				foreach (Item arg in item.GetAllParentItemsAndSelf(true))
				{
					Action<Item, bool> action = this.action_0;
					if (action != null)
					{
						action(arg, false);
					}
				}
			}
			this.list_2.Clear();
		}

		// Token: 0x06010651 RID: 67153 RVA: 0x00629E88 File Offset: 0x00628088
		public bool IsActive(ItemContextAbstractClass context, out string tooltip)
		{
			tooltip = null;
			return MagazineBuildClass.TryFindPresetSource(context.Item).Succeeded;
		}

		// Token: 0x06010652 RID: 67154 RVA: 0x00629EAC File Offset: 0x006280AC
		public bool IsSelected(Item item)
		{
			using (List<MagazineItemClass>.Enumerator enumerator = this.list_1.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.GetRootMergedItem() == item)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06010653 RID: 67155 RVA: 0x0022A752 File Offset: 0x00228952
		public void ToggleSelection(GClass3455 context)
		{
			this.method_11(context.Item).HandleExceptions();
		}

		// Token: 0x0400C9E5 RID: 51685
		[CompilerGenerated]
		private Action<Item, bool> action_0;

		// Token: 0x0400C9E6 RID: 51686
		private const string string_0 = "MagPreset/DiscardCahangesDescription";

		// Token: 0x0400C9E7 RID: 51687
		private const string string_1 = "MagPreset/HasMissingItems";

		// Token: 0x0400C9E8 RID: 51688
		private const string string_2 = "MagPreset/ReplaceMessage";

		// Token: 0x0400C9E9 RID: 51689
		private const string string_3 = "MagPreset/SetNameWindowCaption";

		// Token: 0x0400C9EA RID: 51690
		private const string string_4 = "MagPreset/SetNameWindowPlaceholder";

		// Token: 0x0400C9EB RID: 51691
		private const string string_5 = "MagPreset/RemoveCaption";

		// Token: 0x0400C9EC RID: 51692
		private const string string_6 = "MagPreset/RemoveMessage{0}";

		// Token: 0x0400C9ED RID: 51693
		private const string string_7 = "MagPreset/PresetSaved{0}";

		// Token: 0x0400C9EE RID: 51694
		private const string string_8 = "MagPreset/PresetRemoved{0}";

		// Token: 0x0400C9EF RID: 51695
		private const string string_9 = "MagPreset/PresetRenamed{0}";

		// Token: 0x0400C9F0 RID: 51696
		private const string string_10 = "MagPreset/Tooltip/IncompatibleAmmo";

		// Token: 0x0400C9F1 RID: 51697
		private const string string_11 = "MagPreset/Tooltip/LoopAmmoRequired";

		// Token: 0x0400C9F2 RID: 51698
		private const string string_12 = "MagPreset/Tooltip/TotalLimitReached";

		// Token: 0x0400C9F3 RID: 51699
		private const string string_13 = "MagPreset/Tooltip/CaliberLimitReached";

		// Token: 0x0400C9F4 RID: 51700
		private const string string_14 = "MagPreset/Tooltip/HasNoChanges";

		// Token: 0x0400C9F5 RID: 51701
		private const string string_15 = "MagPreset/Tooltip/NoMagsSelected";

		// Token: 0x0400C9F6 RID: 51702
		[SerializeField]
		private MagPresetsListView _presetsList;

		// Token: 0x0400C9F7 RID: 51703
		[SerializeField]
		private GameObject _presetsContainer;

		// Token: 0x0400C9F8 RID: 51704
		[SerializeField]
		private MagPresetEditor _presetEditor;

		// Token: 0x0400C9F9 RID: 51705
		[SerializeField]
		private EntityIcon _magPreview;

		// Token: 0x0400C9FA RID: 51706
		[SerializeField]
		private GameObject _emptyIcon;

		// Token: 0x0400C9FB RID: 51707
		[SerializeField]
		private DefaultUiButtonNewStyle _saveButton;

		// Token: 0x0400C9FC RID: 51708
		[SerializeField]
		private DefaultUiButtonNewStyle _loadMagButton;

		// Token: 0x0400C9FD RID: 51709
		[SerializeField]
		private DefaultUiButtonNewStyle _showListButton;

		// Token: 0x0400C9FE RID: 51710
		[SerializeField]
		private DefaultUiButtonNewStyle _hideListButton;

		// Token: 0x0400C9FF RID: 51711
		[SerializeField]
		private CanvasGroup _canvasGroup;

		// Token: 0x0400CA00 RID: 51712
		private List<MagazineItemClass> list_1 = new List<MagazineItemClass>();

		// Token: 0x0400CA01 RID: 51713
		private List<MagazineItemClass> list_2 = new List<MagazineItemClass>();

		// Token: 0x0400CA02 RID: 51714
		private AmmoItemClass ammoItemClass;

		// Token: 0x0400CA03 RID: 51715
		private MagazineBuildPresetClass magazineBuildPresetClass;

		// Token: 0x0400CA04 RID: 51716
		private InventoryController inventoryController_0;

		// Token: 0x0400CA05 RID: 51717
		private MagazineBuildClass magazineBuildClass;

		// Token: 0x0400CA06 RID: 51718
		private MagazineBuildPresetClass magazineBuildPresetClass_1;

		// Token: 0x0400CA07 RID: 51719
		private bool bool_0;

		// Token: 0x0400CA08 RID: 51720
		private Task<bool> task_1;

		// Token: 0x0400CA09 RID: 51721
		private bool bool_1;

		// Token: 0x0200382D RID: 14381
		[Serializable]
		public struct CompositionGroup
		{
			// Token: 0x040122FE RID: 74494
			[SerializeField]
			[UsedImplicitly]
			public GameObject View;

			// Token: 0x040122FF RID: 74495
			[SerializeField]
			[UsedImplicitly]
			public RectTransform Container;

			// Token: 0x04012300 RID: 74496
			[SerializeField]
			[UsedImplicitly]
			public GameObject Blocker;
		}

		// Token: 0x0200382E RID: 14382
		[CompilerGenerated]
		[Serializable]
		public class Class3492
		{
			// Token: 0x06015715 RID: 87829 RVA: 0x002615A8 File Offset: 0x0025F7A8
			public void method_0()
			{
			}

			// Token: 0x06015716 RID: 87830 RVA: 0x002615AA File Offset: 0x0025F7AA
			public void method_1()
			{
			}

			// Token: 0x06015717 RID: 87831 RVA: 0x002615AC File Offset: 0x0025F7AC
			public bool method_2(MagazineBuildPresetClass.GClass2578 item)
			{
				return item != null;
			}

			// Token: 0x06015718 RID: 87832 RVA: 0x00715E88 File Offset: 0x00714088
			public string method_3(KeyValuePair<MongoID, int> itemData)
			{
				return itemData.Key.ToString();
			}

			// Token: 0x06015719 RID: 87833 RVA: 0x002615B2 File Offset: 0x0025F7B2
			public int method_4(KeyValuePair<MongoID, int> itemData)
			{
				return itemData.Value;
			}

			// Token: 0x0601571A RID: 87834 RVA: 0x002615BB File Offset: 0x0025F7BB
			public void method_5()
			{
			}

			// Token: 0x0601571B RID: 87835 RVA: 0x002615BD File Offset: 0x0025F7BD
			public void method_6()
			{
			}

			// Token: 0x0601571C RID: 87836 RVA: 0x002615BF File Offset: 0x0025F7BF
			public void method_7()
			{
			}

			// Token: 0x04012301 RID: 74497
			public static readonly MagPresetsWindow.Class3492 class3492_0 = new MagPresetsWindow.Class3492();

			// Token: 0x04012302 RID: 74498
			public static Action action_0;

			// Token: 0x04012303 RID: 74499
			public static Action action_1;

			// Token: 0x04012304 RID: 74500
			public static Func<MagazineBuildPresetClass.GClass2578, bool> func_0;

			// Token: 0x04012305 RID: 74501
			public static Func<KeyValuePair<MongoID, int>, string> func_1;

			// Token: 0x04012306 RID: 74502
			public static Func<KeyValuePair<MongoID, int>, int> func_2;

			// Token: 0x04012307 RID: 74503
			public static Action action_2;

			// Token: 0x04012308 RID: 74504
			public static Action action_3;

			// Token: 0x04012309 RID: 74505
			public static Action action_4;
		}

		// Token: 0x0200382F RID: 14383
		[CompilerGenerated]
		public class Class3493
		{
			// Token: 0x0601571E RID: 87838 RVA: 0x002615C9 File Offset: 0x0025F7C9
			public void method_0(MagazineBuildPresetClass preset)
			{
				this.magPresetsWindow_0.method_6(preset, false).HandleExceptions();
			}

			// Token: 0x0601571F RID: 87839 RVA: 0x002615DD File Offset: 0x0025F7DD
			public void method_1(MagazineBuildPresetClass preset)
			{
				this.magPresetsWindow_0.method_19(preset).HandleExceptions();
			}

			// Token: 0x06015720 RID: 87840 RVA: 0x002615F0 File Offset: 0x0025F7F0
			public void method_2(MagazineBuildPresetClass preset)
			{
				this.magPresetsWindow_0.method_22(preset).HandleExceptions();
			}

			// Token: 0x06015721 RID: 87841 RVA: 0x00261603 File Offset: 0x0025F803
			public void method_3(string caliber)
			{
				this.magPresetsWindow_0.method_8(caliber).HandleExceptions();
			}

			// Token: 0x06015722 RID: 87842 RVA: 0x00261616 File Offset: 0x0025F816
			public void method_4()
			{
				this.magPresetsWindow_0.method_17().HandleExceptions();
			}

			// Token: 0x06015723 RID: 87843 RVA: 0x00261628 File Offset: 0x0025F828
			public void method_5()
			{
				this.magPresetsWindow_0.method_5(true);
			}

			// Token: 0x06015724 RID: 87844 RVA: 0x00261636 File Offset: 0x0025F836
			public void method_6()
			{
				this.magPresetsWindow_0.method_5(false);
			}

			// Token: 0x06015725 RID: 87845 RVA: 0x00715EAC File Offset: 0x007140AC
			public void method_7()
			{
				this.controller.AddItemEvent -= this.magPresetsWindow_0.method_2;
				this.controller.RemoveItemEvent -= this.magPresetsWindow_0.method_3;
				this.magPresetsWindow_0.ammoItemClass = null;
				this.magPresetsWindow_0.task_1 = null;
				this.magPresetsWindow_0.magazineBuildClass = null;
			}

			// Token: 0x0401230A RID: 74506
			public MagPresetsWindow magPresetsWindow_0;

			// Token: 0x0401230B RID: 74507
			public InventoryController controller;
		}

		// Token: 0x02003830 RID: 14384
		[CompilerGenerated]
		public class Class3494
		{
			// Token: 0x06015727 RID: 87847 RVA: 0x0026164C File Offset: 0x0025F84C
			public bool method_0(MagazineBuildPresetClass foundPreset)
			{
				return foundPreset.Caliber == this.preset.Caliber && foundPreset != this.conflictingPreset;
			}

			// Token: 0x0401230C RID: 74508
			public MagazineBuildPresetClass preset;

			// Token: 0x0401230D RID: 74509
			public MagazineBuildPresetClass conflictingPreset;
		}

		// Token: 0x02003831 RID: 14385
		[CompilerGenerated]
		public class Class3495
		{
			// Token: 0x06015729 RID: 87849 RVA: 0x0026167C File Offset: 0x0025F87C
			public void method_0()
			{
				this.taskSource.SetResult(false);
			}

			// Token: 0x0601572A RID: 87850 RVA: 0x0026168A File Offset: 0x0025F88A
			public void method_1(bool contained)
			{
				this.taskSource.SetResult(true);
			}

			// Token: 0x0401230E RID: 74510
			public TaskCompletionSource<bool> taskSource;
		}

		// Token: 0x02003832 RID: 14386
		[CompilerGenerated]
		public class Class3496
		{
			// Token: 0x0601572C RID: 87852 RVA: 0x002616A0 File Offset: 0x0025F8A0
			public bool method_0(MagazineBuildPresetClass oldPreset)
			{
				return oldPreset.Id != this.preset.Id && oldPreset.Name == this.preset.Name;
			}

			// Token: 0x0401230F RID: 74511
			public MagazineBuildPresetClass preset;
		}
	}
}
