using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using TMPro;
using UI.DragAndDrop.ItemViews;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.DragAndDrop
{
	// Token: 0x02002023 RID: 8227
	public class GridItemView : ItemView, IOnItemAdded, GInterface179, IOnItemRemoved, GInterface182, GInterface183, GInterface184, GInterface185, GInterface186, GInterface187, GInterface188, GInterface189
	{
		// Token: 0x17002A50 RID: 10832
		// (get) Token: 0x0600FF45 RID: 65349 RVA: 0x00224D9E File Offset: 0x00222F9E
		public ItemViewStats ItemViewStats
		{
			get
			{
				return this.BottomPanel.ItemViewStats;
			}
		}

		// Token: 0x17002A51 RID: 10833
		// (get) Token: 0x0600FF46 RID: 65350 RVA: 0x00224DAB File Offset: 0x00222FAB
		public TextMeshProUGUI TextMeshProUGUI_0
		{
			get
			{
				return this.BottomPanel.ItemInscription;
			}
		}

		// Token: 0x17002A52 RID: 10834
		// (get) Token: 0x0600FF47 RID: 65351 RVA: 0x00224DB8 File Offset: 0x00222FB8
		public TextMeshProUGUI ItemValue
		{
			get
			{
				return this.BottomPanel.ItemValue;
			}
		}

		// Token: 0x17002A53 RID: 10835
		// (get) Token: 0x0600FF48 RID: 65352 RVA: 0x00224DC5 File Offset: 0x00222FC5
		public PointerEventsProxy PointerEventsProxy_0
		{
			get
			{
				return this.BottomPanel.ValuePointerEventsProxy;
			}
		}

		// Token: 0x17002A54 RID: 10836
		// (get) Token: 0x0600FF49 RID: 65353 RVA: 0x00224DD2 File Offset: 0x00222FD2
		public virtual string ValueFormat
		{
			get
			{
				return "<color={2}>{0}</color>/{1}";
			}
		}

		// Token: 0x17002A55 RID: 10837
		// (get) Token: 0x0600FF4A RID: 65354 RVA: 0x00224DD9 File Offset: 0x00222FD9
		public ItemClass ItemClass
		{
			get
			{
				return ItemClass.FindOrCreate(base.Item);
			}
		}

		// Token: 0x17002A56 RID: 10838
		// (get) Token: 0x0600FF4B RID: 65355 RVA: 0x00224DE6 File Offset: 0x00222FE6
		public Image SecureIcon
		{
			get
			{
				return this._secureIcon;
			}
		}

		// Token: 0x17002A57 RID: 10839
		// (get) Token: 0x0600FF4C RID: 65356 RVA: 0x00224DEE File Offset: 0x00222FEE
		public Image LockedIcon
		{
			get
			{
				return this._lockedIcon;
			}
		}

		// Token: 0x17002A58 RID: 10840
		// (get) Token: 0x0600FF4D RID: 65357 RVA: 0x00224DF6 File Offset: 0x00222FF6
		public Image TogglableIcon
		{
			get
			{
				return this._togglableIcon;
			}
		}

		// Token: 0x17002A59 RID: 10841
		// (get) Token: 0x0600FF4E RID: 65358 RVA: 0x00224DFE File Offset: 0x00222FFE
		public override bool IsInteractable
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17002A5A RID: 10842
		// (get) Token: 0x0600FF4F RID: 65359 RVA: 0x00224E01 File Offset: 0x00223001
		// (set) Token: 0x0600FF50 RID: 65360 RVA: 0x00224E09 File Offset: 0x00223009
		public string CurrentItemValue
		{
			get
			{
				return this.string_0;
			}
			set
			{
				this.string_0 = value;
				this.ItemValue.SetText(value, true);
			}
		}

		// Token: 0x0600FF51 RID: 65361 RVA: 0x00224E1F File Offset: 0x0022301F
		public override void OnBeingExaminedChanged(bool isBeingExamined)
		{
			base.OnBeingExaminedChanged(isBeingExamined);
			this.SetInscriptionVisibility(!isBeingExamined);
			this.SetValueVisibility(!isBeingExamined);
			this.Caption.gameObject.SetActive(!isBeingExamined);
		}

		// Token: 0x0600FF52 RID: 65362 RVA: 0x0060A4A0 File Offset: 0x006086A0
		public static GridItemView Create(Item item, ItemContextAbstractClass sourceContext, ItemRotation rotation, TraderControllerClass itemController, IItemOwner itemOwner, [CanBeNull] FilterPanel filterPanel, [CanBeNull] global::IContainer container, [CanBeNull] ItemUiContext itemUiContext, InsuranceCompanyClass insurance, GClass2067 wishlistManager)
		{
			GridItemView gridItemView = ItemViewFactory.CreateFromPool<GridItemView>("grid_layout");
			gridItemView.NewGridItemView(item, sourceContext, rotation, itemController, itemOwner, filterPanel, container, itemUiContext, insurance, wishlistManager);
			gridItemView.Init();
			return gridItemView;
		}

		// Token: 0x0600FF53 RID: 65363 RVA: 0x0060A4D4 File Offset: 0x006086D4
		public GridItemView NewGridItemView(Item item, ItemContextAbstractClass sourceContext, ItemRotation rotation, TraderControllerClass itemController, IItemOwner itemOwner, [CanBeNull] FilterPanel filterPanel, [CanBeNull] global::IContainer container, [CanBeNull] ItemUiContext itemUiContext, InsuranceCompanyClass insurance, [CanBeNull] GClass2067 wishlistManger = null)
		{
			GridItemView.Class3350 @class = new GridItemView.Class3350();
			@class.gridItemView_0 = this;
			@class.filterPanel = filterPanel;
			this.bool_6 = GClass2340.InRaid;
			this.bool_7 = false;
			this.gclass2067_0 = wishlistManger;
			base.NewItemView(item, sourceContext, rotation, itemController, container, itemOwner, itemUiContext);
			this.IsConflicting = false;
			ItemAddress currentAddress = item.CurrentAddress;
			base.IsSearched = (!(((currentAddress != null) ? currentAddress.Container : null) is GInterface215) || itemController.SearchController.IsItemKnown(item, null));
			base.RectTransform.anchorMin = new Vector2(0f, 0f);
			base.RectTransform.anchorMax = new Vector2(0f, 0f);
			this.insuranceCompanyClass = insurance;
			this.filterPanel_0 = @class.filterPanel;
			this.method_18(false);
			if (this.insuranceCompanyClass != null)
			{
				this.CompositeDisposable.SubscribeEvent<ItemClass>(insurance.OnItemInsured, new Action<ItemClass>(this.ChangeInsuredStatus));
				this.ChangeInsuredStatus(this.ItemClass);
				if (base.HoverTrigger != null && insurance.Insured(base.Item.Id))
				{
					if (this.ItemClass.InsurerId != null)
					{
						base.HoverTrigger.OnHoverStart += this.method_17;
						base.HoverTrigger.OnHoverEnd += this.method_16;
						this.CompositeDisposable.AddDisposable(new Action(@class.method_0));
					}
					else
					{
						insurance.Logger.LogError("<b>Insurance.</b> [Insurer] on {0} is null.", new object[]
						{
							base.Item.ShortName.Localized(null)
						});
					}
				}
			}
			if (this._wishlistView != null)
			{
				this._wishlistView.Show(wishlistManger, item.TemplateId, this.Examined);
			}
			this.ChangeRepairBuffStatus();
			base.ItemContext.OnInventoryError += this.method_12;
			this.CompositeDisposable.AddDisposable(new Action(@class.method_1));
			if (this.bool_6 && this.method_30(item, out @class.weapon))
			{
				@class.weapon.MalfState.OnStateChanged += this.UpdateInfo;
				this.CompositeDisposable.AddDisposable(new Action(@class.method_2));
			}
			if (this.ItemOwner != null)
			{
				this.ItemOwner.RegisterView(this);
				this.CompositeDisposable.AddDisposable(new Action(@class.method_3));
			}
			if (this.ItemController != this.ItemOwner && this.ItemController != null)
			{
				this.ItemController.RegisterView(this);
				this.CompositeDisposable.AddDisposable(new Action(@class.method_4));
			}
			if (this.ItemController != null)
			{
				this.ItemController.ExamineEvent += this.method_24;
				this.CompositeDisposable.AddDisposable(new Action(@class.method_5));
			}
			bool flag = true;
			using (IEnumerator<GEventArgs2> enumerator = this.ItemController.SelectEvents<GEventArgs2>(base.Item).GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.Status != CommandStatus.Succeed)
					{
						flag = false;
						break;
					}
				}
			}
			this.SetItemBinding(flag ? ItemView.GetBindingForItem(this.ItemController, base.Item) : null);
			this.CompositeDisposable.BindState<bool>(base.IsBeingDragged, new Action<bool>(this.method_15));
			this.method_21();
			if (this._missingLayout != null)
			{
				this._missingLayout.gameObject.SetActive(false);
			}
			GInterface435 ginterface = base.ItemContext as GInterface435;
			if (ginterface != null && this._missingLayout != null)
			{
				this._missingLayout.gameObject.SetActive(ginterface.HasMissingChildren);
			}
			ItemContextAbstractClass itemContext = base.ItemContext;
			@class.selectableContext = (itemContext as GClass3455);
			if (@class.selectableContext != null)
			{
				EItemViewType viewType = @class.selectableContext.ViewType;
				switch (viewType)
				{
				case EItemViewType.Empty:
				case EItemViewType.Inventory:
				case EItemViewType.ScavInventory:
				case EItemViewType.TradingPlayer:
				case EItemViewType.TransferPlayer:
				case EItemViewType.TransferTrader:
					break;
				case EItemViewType.Handbook:
				case EItemViewType.TradingTrader:
				case EItemViewType.TradingSell:
					goto IL_472;
				default:
					if (viewType != EItemViewType.HideoutAreaStash && viewType - EItemViewType.InventoryWithoutDiscard > 1)
					{
						goto IL_472;
					}
					break;
				}
				this.gclass3455_0 = @class.selectableContext;
				this.ChangeSelectedStatus(@class.selectableContext.IsSelected);
				@class.selectableContext.OnSelected += this.ChangeSelectedStatus;
				this.CompositeDisposable.AddDisposable(new Action(@class.method_6));
			}
			IL_472:
			if (this.PointerEventsProxy_0 != null)
			{
				this.CompositeDisposable.SubscribeEvent(this.PointerEventsProxy_0.OnPointerEnter, new Action(this.method_34));
				this.CompositeDisposable.SubscribeEvent(this.PointerEventsProxy_0.OnPointerExit, new Action(this.method_35));
			}
			if (@class.filterPanel == null)
			{
				return this;
			}
			this.method_11();
			@class.filterPanel.CurrentFilterChanged += this.method_11;
			this.CompositeDisposable.AddDisposable(new Action(@class.method_7));
			return this;
		}

		// Token: 0x0600FF54 RID: 65364 RVA: 0x00224E50 File Offset: 0x00223050
		public override void Init(ResourceTypeStruct resourceType, bool isStub = false)
		{
			base.Init(resourceType, isStub);
			this.method_10();
		}

		// Token: 0x0600FF55 RID: 65365 RVA: 0x00224E60 File Offset: 0x00223060
		public void method_10()
		{
			if (this.ItemValue.text != this.CurrentItemValue)
			{
				this.ItemValue.text = this.CurrentItemValue;
			}
		}

		// Token: 0x0600FF56 RID: 65366 RVA: 0x00224E8B File Offset: 0x0022308B
		public void SetValueVisibility(bool visible)
		{
			this.ItemValue.gameObject.SetActive(visible);
		}

		// Token: 0x0600FF57 RID: 65367 RVA: 0x00224E9E File Offset: 0x0022309E
		public virtual void SetInscription(string inscription)
		{
			this.TextMeshProUGUI_0.text = inscription;
		}

		// Token: 0x0600FF58 RID: 65368 RVA: 0x00224EAC File Offset: 0x002230AC
		public virtual void SetInscriptionVisibility(bool visible)
		{
			this.TextMeshProUGUI_0.gameObject.SetActive(visible);
		}

		// Token: 0x0600FF59 RID: 65369 RVA: 0x0060A9FC File Offset: 0x00608BFC
		public override void OnClick(PointerEventData.InputButton button, Vector2 position, bool doubleClick)
		{
			if (button == PointerEventData.InputButton.Left && !doubleClick)
			{
				GClass3455 gclass = this.gclass3455_0;
				string text;
				if (gclass != null && gclass.IsActive(out text))
				{
					this.gclass3455_0.ToggleSelection();
					return;
				}
			}
			base.OnClick(button, position, doubleClick);
		}

		// Token: 0x0600FF5A RID: 65370 RVA: 0x00224EBF File Offset: 0x002230BF
		public virtual void ChangeSelectedStatus(bool selected)
		{
			if (this._missingLayout != null)
			{
				this._missingLayout.gameObject.SetActive(selected);
			}
		}

		// Token: 0x0600FF5B RID: 65371 RVA: 0x00224EE0 File Offset: 0x002230E0
		public void method_11()
		{
			base.IsFilteredOut.Value = !this.filterPanel_0.IsFilteredSingleItem(base.Item);
		}

		// Token: 0x0600FF5C RID: 65372 RVA: 0x0060AA3C File Offset: 0x00608C3C
		public void method_12(InventoryError error)
		{
			InteractionsHandlerClass.GClass1605 gclass = error as InteractionsHandlerClass.GClass1605;
			bool flag = gclass != null && gclass.ConflictingItem == base.Item;
			if (this.bool_5 == flag)
			{
				return;
			}
			this.bool_5 = flag;
			if (this.bool_5)
			{
				if (this.rectTransform_1 == null)
				{
					this.rectTransform_1 = (RectTransform)UnityEngine.Object.Instantiate<GameObject>(this._resizeRectPanelTemplate, base.transform, false).transform;
					this.rectTransform_1.gameObject.SetActive(this.bool_5);
				}
				this.rectTransform_1.sizeDelta = ItemViewFactory.GetCellPixelSize(((GClass3393)gclass.ConflictingItem.Parent).LocationInGrid.r.Rotate(gclass.NewSize));
				base.transform.SetAsLastSibling();
			}
			else if (this.rectTransform_1 != null)
			{
				UnityEngine.Object.Destroy(this.rectTransform_1.gameObject);
			}
			this.UpdateInfo();
		}

		// Token: 0x0600FF5D RID: 65373 RVA: 0x0060AB34 File Offset: 0x00608D34
		public void method_13(ItemContextClass dragItemContext)
		{
			GStruct153 gstruct;
			if (this.Container.CanAccept(dragItemContext, base.ItemContext, out gstruct))
			{
				CompoundItem compoundItem = base.Item as CompoundItem;
				if (compoundItem != null && compoundItem.Grids.Any<StashGridClass>())
				{
					this.SelectedColor = GridItemView.color_1;
				}
				else if (base.Item.StackMaxSize > 1)
				{
					this.SelectedColor = GridItemView.color_1;
				}
				else
				{
					this.SelectedColor = GridItemView.color_0;
				}
			}
			else
			{
				if (!base.CanInteract(dragItemContext))
				{
					this.method_14();
					return;
				}
				this.SelectedColor = GridItemView.color_0;
			}
			this.SelectedColor.a = 0.19607843f;
			this.HighlightedGlobally = true;
			base.UpdateColor();
		}

		// Token: 0x0600FF5E RID: 65374 RVA: 0x00224F01 File Offset: 0x00223101
		public void method_14()
		{
			this.SelectedColor = ItemView.DefaultSelectedColor;
			this.HighlightedGlobally = false;
			base.UpdateColor();
		}

		// Token: 0x0600FF5F RID: 65375 RVA: 0x0060ABE0 File Offset: 0x00608DE0
		public override void CheckAcceptHandler(ItemContextClass dragItemContext)
		{
			base.CheckAcceptHandler(dragItemContext);
			if (this.Container == null)
			{
				return;
			}
			if (!base.ItemContext.IsPreviewHighlightAvailable)
			{
				return;
			}
			if (dragItemContext == null)
			{
				this.method_14();
				return;
			}
			if (!base.Item.Equals(dragItemContext.Item) && !base.Item.IsChildOf(dragItemContext.Item))
			{
				this.method_13(dragItemContext);
				return;
			}
		}

		// Token: 0x0600FF60 RID: 65376 RVA: 0x00224F1B File Offset: 0x0022311B
		public void method_15(bool dragged)
		{
			this.Animator.SetDragState(dragged);
		}

		// Token: 0x0600FF61 RID: 65377 RVA: 0x00224F29 File Offset: 0x00223129
		public void method_16(PointerEventData eventData)
		{
			this.ItemUiContext.Tooltip.Close();
			this.ShowTooltip();
		}

		// Token: 0x0600FF62 RID: 65378 RVA: 0x0060AC44 File Offset: 0x00608E44
		public void method_17(PointerEventData eventData)
		{
			this.HideTooltip();
			this.ItemUiContext.Tooltip.Show(string.Concat(new string[]
			{
				"<color=#dd831a><b>",
				"Insured by".Localized(null),
				"</b></color> <color=white>",
				Singleton<BackendConfigSettingsClass>.Instance.TradersSettings[this.ItemClass.InsurerId].Nickname.Localized(null),
				"</color>"
			}), null, 0f, null);
		}

		// Token: 0x0600FF63 RID: 65379 RVA: 0x00224F41 File Offset: 0x00223141
		public void ChangeInsuredStatus(ItemClass item)
		{
			if (item.Id != this.ItemClass.Id)
			{
				return;
			}
			this.method_18(this.insuranceCompanyClass.Insured(base.Item.Id));
		}

		// Token: 0x0600FF64 RID: 65380 RVA: 0x00224F78 File Offset: 0x00223178
		public void method_18(bool enable)
		{
			if (this.InsuredItemBorder != null)
			{
				this.InsuredItemBorder.SetActive(enable);
			}
			if (base.InsuredIcon != null)
			{
				base.InsuredIcon.SetActive(enable);
			}
		}

		// Token: 0x0600FF65 RID: 65381 RVA: 0x0060ACE0 File Offset: 0x00608EE0
		public void ChangeRepairBuffStatus()
		{
			if (base.RepairBuffIcon == null)
			{
				return;
			}
			BuffComponent buffComponent;
			if (this.method_19(out buffComponent) && this.Examined)
			{
				base.RepairBuffIcon.sprite = EFTHardSettings.Instance.StaticIcons.GetAttributeIcon(buffComponent.BuffAttributeId);
				base.RepairBuffIcon.SetNativeSize();
				base.RepairBuffIcon.gameObject.SetActive(true);
				return;
			}
			base.RepairBuffIcon.gameObject.SetActive(false);
		}

		// Token: 0x0600FF66 RID: 65382 RVA: 0x00224FAE File Offset: 0x002231AE
		public bool method_19(out BuffComponent buff)
		{
			buff = null;
			buff = this.method_20().OrderBy(new Func<BuffComponent, int>(GridItemView.Class3348.class3348_0.method_0)).FirstOrDefault<BuffComponent>();
			return buff != null;
		}

		// Token: 0x0600FF67 RID: 65383 RVA: 0x00224FE9 File Offset: 0x002231E9
		public IEnumerable<BuffComponent> method_20()
		{
			GridItemView.Class3351 @class = new GridItemView.Class3351(-2);
			@class.gridItemView_0 = this;
			return @class;
		}

		// Token: 0x0600FF68 RID: 65384 RVA: 0x00224FF9 File Offset: 0x002231F9
		public void OnRefreshItem_1(GEventArgs18 eventArgs)
		{
			this.OnRefreshItem(eventArgs);
		}

		// Token: 0x0600FF69 RID: 65385 RVA: 0x0060AD64 File Offset: 0x00608F64
		public virtual void OnRefreshItem(GEventArgs18 eventArgs)
		{
			if (eventArgs.Item != base.Item)
			{
				return;
			}
			if (this.MainImage == null)
			{
				return;
			}
			this.ItemRotation = this.ItemRotation;
			base.IsBeingDragged.Value = false;
			this.UpdateInfo();
			if (eventArgs.RefreshIcon)
			{
				this.RefreshIcon();
			}
			this.method_21();
			this.UpdateRemoveError(true);
		}

		// Token: 0x0600FF6A RID: 65386 RVA: 0x0060ADC8 File Offset: 0x00608FC8
		public void method_21()
		{
			if (this._tagColor == null || this.TagName == null)
			{
				return;
			}
			TagComponent itemComponent = base.Item.GetItemComponent<TagComponent>();
			if (itemComponent == null)
			{
				this._tagColor.gameObject.SetActive(false);
				return;
			}
			string name = itemComponent.Name;
			if (!string.IsNullOrEmpty(name) && !string.IsNullOrEmpty(name.Trim()))
			{
				this._tagColor.gameObject.SetActive(true);
				this._tagColor.color = EditTagWindow.GetColor(itemComponent.Color);
				this.TagName.text = name;
				this.method_22().HandleExceptions();
				return;
			}
			this._tagColor.gameObject.SetActive(false);
		}

		// Token: 0x0600FF6B RID: 65387 RVA: 0x0060AE88 File Offset: 0x00609088
		public Task method_22()
		{
			GridItemView.Struct1228 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.gridItemView_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<GridItemView.Struct1228>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600FF6C RID: 65388 RVA: 0x00225002 File Offset: 0x00223202
		public void OnItemAdded_1(GEventArgs2 eventArgs)
		{
			this.OnItemAdded(eventArgs);
		}

		// Token: 0x0600FF6D RID: 65389 RVA: 0x0022500B File Offset: 0x0022320B
		public virtual void OnItemAdded(GEventArgs2 eventArgs)
		{
			if (eventArgs.Status != CommandStatus.Succeed)
			{
				return;
			}
			this.method_23(eventArgs.To);
			this.SetItemBinding(ItemView.GetBindingForItem(this.ItemController, base.Item));
		}

		// Token: 0x0600FF6E RID: 65390 RVA: 0x0022503A File Offset: 0x0022323A
		public void OnItemRemoved_1(GEventArgs3 eventArgs)
		{
			this.OnItemRemoved(eventArgs);
		}

		// Token: 0x0600FF6F RID: 65391 RVA: 0x00225043 File Offset: 0x00223243
		public virtual void OnItemRemoved(GEventArgs3 eventArgs)
		{
			if (eventArgs.Status == CommandStatus.Succeed)
			{
				this.method_23(eventArgs.From);
			}
			if (eventArgs.Item == base.Item && eventArgs.Status == CommandStatus.Succeed)
			{
				this.UpdateInfo();
			}
		}

		// Token: 0x0600FF70 RID: 65392 RVA: 0x00225077 File Offset: 0x00223277
		public void OnMagazineChange(MagazineItemClass magazine)
		{
			if (magazine == base.Item)
			{
				this.UpdateInfo();
			}
		}

		// Token: 0x0600FF71 RID: 65393 RVA: 0x00225088 File Offset: 0x00223288
		public void OnInventoryMagazineCheck(MagazineItemClass magazine, float speed, bool status)
		{
			if (magazine == base.Item)
			{
				base.SetInventoryCheckMagazineStatus(speed, status);
			}
		}

		// Token: 0x0600FF72 RID: 65394 RVA: 0x0022509B File Offset: 0x0022329B
		public void method_23([CanBeNull] ItemAddress location)
		{
			if (this == null)
			{
				return;
			}
			if (location.IsChildOf(base.Item, false))
			{
				this.RefreshIcon();
				this.UpdateInfo();
				this.method_21();
				this.method_28();
			}
		}

		// Token: 0x0600FF73 RID: 65395 RVA: 0x0060AECC File Offset: 0x006090CC
		public void OnUnbindItem(GEventArgs12 eventArgs)
		{
			if (eventArgs.Status == CommandStatus.Succeed && eventArgs.Item == base.Item)
			{
				this.SetItemBinding(null);
			}
		}

		// Token: 0x0600FF74 RID: 65396 RVA: 0x002250CE File Offset: 0x002232CE
		public void OnBindItem(GEventArgs11 eventArgs)
		{
			if (eventArgs.Status == CommandStatus.Succeed && eventArgs.Item == base.Item)
			{
				this.SetItemBinding(new EBoundItem?(eventArgs.Index));
			}
		}

		// Token: 0x0600FF75 RID: 65397 RVA: 0x002250F8 File Offset: 0x002232F8
		public void OnDrain(GEventArgs13 eventArgs)
		{
			if (eventArgs.Item == base.Item)
			{
				base.IsBeingDrained.Value = (eventArgs.Status == CommandStatus.Begin);
			}
		}

		// Token: 0x0600FF76 RID: 65398 RVA: 0x0060AF00 File Offset: 0x00609100
		public void method_24(GEventArgs6 eventArgs)
		{
			if (eventArgs.Item == base.Item)
			{
				base.SetBeingExaminedState(eventArgs);
			}
			if (eventArgs.Item.TemplateId != base.Item.TemplateId)
			{
				return;
			}
			if (this._wishlistView != null)
			{
				this._wishlistView.SetExamined(true);
			}
			this.UpdateStaticInfo();
			this.UpdateInfo();
		}

		// Token: 0x0600FF77 RID: 65399 RVA: 0x0022511C File Offset: 0x0022331C
		public void OnLoadMagazine(GEventArgs7 eventArgs)
		{
			if (eventArgs.TargetItem.GetRootMergedItem() == base.Item)
			{
				base.SetLoadMagazineStatus(eventArgs);
			}
			if (eventArgs.Item == base.Item)
			{
				base.SetLoadAmmoStatus(eventArgs);
			}
		}

		// Token: 0x0600FF78 RID: 65400 RVA: 0x0022514D File Offset: 0x0022334D
		public void OnUnloadMagazine(GEventArgs8 eventArgs)
		{
			if (eventArgs.FromItem == base.Item)
			{
				base.SetUnloadMagazineStatus(eventArgs);
			}
			if (eventArgs.TargetItem == base.Item)
			{
				base.SetLoadAmmoStatus(eventArgs);
			}
		}

		// Token: 0x0600FF79 RID: 65401 RVA: 0x0060AF68 File Offset: 0x00609168
		[CanBeNull]
		public virtual string GetErrorText()
		{
			Error error = base.RemoveError.Value;
			GInterface435 ginterface = base.ItemContext as GInterface435;
			if (ginterface != null && ginterface.HasMissingChildren)
			{
				error = ginterface.Error;
			}
			if (error == null)
			{
				return null;
			}
			if (error is InteractionsHandlerClass.GClass1606)
			{
				return "<sprite name=\"LockedIcon\"> " + this.method_26();
			}
			GClass1540 gclass = error as GClass1540;
			string str = (gclass != null) ? gclass.GetLocalizedDescription() : base.RemoveError.Value.ToString();
			return "<color=red>" + str + "</color>";
		}

		// Token: 0x0600FF7A RID: 65402 RVA: 0x0060AFF0 File Offset: 0x006091F0
		public void method_25(ArmorPlateItemClass armorPlate, GClass3125 armorSlot)
		{
			string errorText = this.GetErrorText();
			string text = GClass3132.FormatArmorPlateTooltip(armorPlate, armorSlot, errorText);
			this.ItemUiContext.Tooltip.Show(text, null, 0.6f, null);
		}

		// Token: 0x0600FF7B RID: 65403 RVA: 0x0060B038 File Offset: 0x00609238
		public virtual void ShowTooltip()
		{
			ArmorPlateItemClass armorPlateItemClass = base.Item as ArmorPlateItemClass;
			if (armorPlateItemClass != null)
			{
				GClass3391 gclass = base.Item.CurrentAddress as GClass3391;
				if (gclass != null)
				{
					GClass3125 gclass2 = gclass.Slot as GClass3125;
					if (gclass2 != null)
					{
						this.method_25(armorPlateItemClass, gclass2);
						return;
					}
				}
			}
			string errorText = this.GetErrorText();
			if (errorText != null)
			{
				this.ItemUiContext.Tooltip.Show(errorText, null, 0f, null);
				return;
			}
			Weapon weapon = base.Item as Weapon;
			if (weapon != null)
			{
				GInterface415 ginterface = this.ItemController as GInterface415;
				if (ginterface != null && ginterface.HasKnownMalfunction(weapon))
				{
					if (!ginterface.HasKnownMalfType(weapon))
					{
						this.ItemUiContext.Tooltip.Show("<color=red>" + GClass2541.GetLocalizedDescription(false) + "</color>", null, 0f, null);
						return;
					}
					this.ItemUiContext.Tooltip.Show("<color=red>" + GClass2540.GetLocalizedDescription(weapon.MalfState.State, false) + "</color>", null, 0f, null);
					return;
				}
				else if (!weapon.CompatibleAmmo)
				{
					MagazineItemClass currentMagazine = weapon.GetCurrentMagazine();
					this.ItemUiContext.Tooltip.Show("<color=red>" + string.Format("Ammo ({0}) is not compatible. Need: {1}".Localized(null) + "</color>", "<color=white>" + ((currentMagazine != null) ? currentMagazine.Cartridges.Last.Name.Localized(null) : string.Empty) + "</color>", "<color=white>" + weapon.AmmoCaliber + "</color>"), null, 0f, null);
					return;
				}
			}
			if (this.IsTeammateDogtag)
			{
				this.ItemUiContext.Tooltip.Show("You cannot take off a dogtag from a friend or group member".Localized(null), null, 0f, null);
				return;
			}
			string text = this.method_26();
			if (base.Item is RandomLootContainerItemClass && this.bool_6)
			{
				text = text + "\n\n<color=red>" + "UI/Inventory/CantUnpackInRaid".Localized(null) + "</color>";
			}
			this.ItemUiContext.Tooltip.Show(text, null, 0.6f, null);
		}

		// Token: 0x0600FF7C RID: 65404 RVA: 0x00225179 File Offset: 0x00223379
		public string method_26()
		{
			if (!this.Examined)
			{
				return "Unknown item".Localized(null);
			}
			return Singleton<ItemFactoryClass>.Instance.BriefItemName(base.Item, base.Item.Name.Localized(null));
		}

		// Token: 0x0600FF7D RID: 65405 RVA: 0x0060B2D4 File Offset: 0x006094D4
		public virtual void HideTooltip()
		{
			if (this.ItemUiContext.Tooltip.Displayed)
			{
				this.ItemUiContext.Tooltip.Close();
			}
			if (this.ItemUiContext.MultiLineTooltip.Displayed)
			{
				this.ItemUiContext.MultiLineTooltip.Close();
			}
		}

		// Token: 0x0600FF7E RID: 65406 RVA: 0x002251B0 File Offset: 0x002233B0
		public override void OnPointerEnter(PointerEventData eventData)
		{
			base.OnPointerEnter(eventData);
			if (!base.IsSearched)
			{
				return;
			}
			this.ShowTooltip();
		}

		// Token: 0x0600FF7F RID: 65407 RVA: 0x002251C8 File Offset: 0x002233C8
		public override void OnPointerExit(PointerEventData eventData)
		{
			base.ItemContext.InventoryError = null;
			base.OnPointerExit(eventData);
			this.HideTooltip();
		}

		// Token: 0x0600FF80 RID: 65408 RVA: 0x002251E3 File Offset: 0x002233E3
		public override void UpdateStaticInfo()
		{
			base.UpdateStaticInfo();
			this.SetInscription(string.Empty);
			this.SetInscriptionVisibility(false);
			this.ItemViewStats.SetStaticInfo(base.Item, this.Examined);
		}

		// Token: 0x0600FF81 RID: 65409 RVA: 0x0060B328 File Offset: 0x00609528
		public static string GetStackColor(Item item)
		{
			string result = "#b6c1c7";
			if (!(item is MoneyItemClass))
			{
				if (item is AmmoItemClass)
				{
					result = "#dadabc";
				}
			}
			else
			{
				result = "#8db500";
			}
			return result;
		}

		// Token: 0x0600FF82 RID: 65410 RVA: 0x0060B35C File Offset: 0x0060955C
		public string method_27(ItemAddress itemAddress)
		{
			GClass3391 gclass = itemAddress as GClass3391;
			if (gclass != null)
			{
				GClass3125 gclass2 = gclass.Slot as GClass3125;
				if (gclass2 != null && base.Item is ArmorPlateItemClass)
				{
					return gclass2.LocalizedName();
				}
			}
			return base.Item.ShortName.Localized(null);
		}

		// Token: 0x0600FF83 RID: 65411 RVA: 0x0060B3A8 File Offset: 0x006095A8
		public override void UpdateInfo()
		{
			if (base.Item == null)
			{
				return;
			}
			ItemAddress currentAddress = base.Item.CurrentAddress;
			base.IsSearched = (!(((currentAddress != null) ? currentAddress.Container : null) is GInterface215) || this.ItemController.SearchController.IsItemKnown(base.Item, null));
			if (!base.IsSearched)
			{
				for (int i = 0; i < base.transform.childCount; i++)
				{
					base.transform.GetChild(i).gameObject.SetActive(false);
				}
				this._unsearchedBackground.gameObject.SetActive(true);
				return;
			}
			if (this._unsearchedBackground != null)
			{
				this._unsearchedBackground.gameObject.SetActive(false);
			}
			if (this._pinBackground != null)
			{
				this._pinBackground.gameObject.SetActive(base.Item.PinLockState > EItemPinLockState.Free);
			}
			if (this._lockIcon != null)
			{
				this._lockIcon.gameObject.SetActive(base.Item.PinLockState == EItemPinLockState.Locked);
			}
			bool flag = base.ItemContext.HasViewComponent(EItemViewComponent.ResourceInfo);
			MedKitComponent itemComponent = base.Item.GetItemComponent<MedKitComponent>();
			FoodDrinkComponent itemComponent2 = base.Item.GetItemComponent<FoodDrinkComponent>();
			DogtagComponent itemComponent3 = base.Item.GetItemComponent<DogtagComponent>();
			ResourceComponent itemComponent4 = base.Item.GetItemComponent<ResourceComponent>();
			KeyComponent itemComponent5 = base.Item.GetItemComponent<KeyComponent>();
			SideEffectComponent itemComponent6 = base.Item.GetItemComponent<SideEffectComponent>();
			RepairKitsItemClass repairKitsItemClass = base.Item as RepairKitsItemClass;
			RepairableComponent[] array = base.Item.GetItemComponentsInChildren(true).ToArray<RepairableComponent>();
			bool examined = this.Examined;
			ArmorComponent armorComponent;
			ArmorHolderComponent armorHolderComponent;
			bool flag2 = array.Any<RepairableComponent>() && (base.Item.TryGetItemComponent<ArmorComponent>(out armorComponent) || base.Item.TryGetItemComponent<ArmorHolderComponent>(out armorHolderComponent));
			float num = 0f;
			float num2 = 0f;
			this.bool_7 = this.method_36();
			this.method_28();
			this.UpdateItemValue(string.Empty);
			this.SetCountValue();
			base.SetQuestItemViewPanel();
			LockableComponent itemComponent7 = base.Item.GetItemComponent<LockableComponent>();
			this._lockedIcon.gameObject.SetActive(itemComponent7 != null && itemComponent7.Locked);
			TogglableComponent togglableComponent = base.ItemContext.HasViewComponent(EItemViewComponent.TogglableComponent) ? base.Item.GetItemComponent<TogglableComponent>() : null;
			this._togglableIcon.gameObject.SetActive(togglableComponent != null);
			if (togglableComponent != null)
			{
				this._togglableIcon.sprite = (togglableComponent.On ? EFTHardSettings.Instance.StaticIcons.TogglableOn : EFTHardSettings.Instance.StaticIcons.TogglableOff);
			}
			if (ItemViewFactory.IsSecureContainer(base.Item) && !base.IsBeingExamined.Value)
			{
				this._secureIcon.gameObject.SetActive(true);
				this._lockedIcon.gameObject.SetActive(false);
			}
			else
			{
				this._secureIcon.gameObject.SetActive(false);
			}
			Weapon weapon = base.Item as Weapon;
			if (weapon != null)
			{
				MagazineItemClass currentMagazine = weapon.GetCurrentMagazine();
				bool flag3 = currentMagazine != null && currentMagazine.IsAmmoCompatible(weapon.Chambers);
				weapon.CompatibleAmmo = (flag3 || currentMagazine == null);
				string inscription = examined ? weapon.AmmoCaliber : "?";
				this.SetInscription(inscription);
				int num3 = 0;
				int num4 = 0;
				GridItemView.EItemValueFormat format = GridItemView.EItemValueFormat.TwoValues;
				string color = "red";
				if (currentMagazine != null)
				{
					num3 = currentMagazine.Count;
					num4 = currentMagazine.MaxCount;
				}
				else if (weapon.ReloadMode == Weapon.EReloadMode.OnlyBarrel)
				{
					num3 = weapon.Chambers.Select(new Func<Slot, Item>(GridItemView.Class3348.class3348_0.method_1)).OfType<AmmoItemClass>().Count<AmmoItemClass>();
					num4 = weapon.Chambers.Length;
				}
				if (num4 > 0)
				{
					color = (((float)num3 / (float)num4 < 0.15f) ? "red" : "#dadabc");
					format = GridItemView.EItemValueFormat.Other;
				}
				this.SetItemValue(format, examined, color, num3, num4, null);
			}
			else if (flag2)
			{
				foreach (RepairableComponent repairableComponent in array)
				{
					num += repairableComponent.Durability;
					num2 += repairableComponent.MaxDurability;
				}
				if (num2 > Mathf.Epsilon)
				{
					this.SetItemValue(GridItemView.EItemValueFormat.TwoValues, examined, (num <= 0f) ? "#ff0000" : "#ffffff", Mathf.Round(num), Mathf.Round(num2), null);
				}
			}
			else if (itemComponent6 != null && itemComponent6.Value.Positive())
			{
				this.SetItemValue(GridItemView.EItemValueFormat.TwoValues, examined, (itemComponent6.Value / itemComponent6.MaxResource < 0.15f) ? "red" : "#009225", (int)itemComponent6.Value, itemComponent6.MaxResource, "#009225");
			}
			else
			{
				MagazineItemClass magazineItemClass = base.Item as MagazineItemClass;
				if (magazineItemClass != null)
				{
					this.SetItemValue(GridItemView.EItemValueFormat.TwoValues, examined, "#dadabc", magazineItemClass.Count, magazineItemClass.MaxCount, null);
				}
				else
				{
					AmmoBox ammoBox = base.Item as AmmoBox;
					if (ammoBox != null)
					{
						this.SetItemValue(GridItemView.EItemValueFormat.TwoValues, examined, "#dadabc", ammoBox.Count, ammoBox.MaxCount, null);
					}
					else if (itemComponent != null)
					{
						this.SetItemValue(GridItemView.EItemValueFormat.TwoValues, examined, "#ff5335", Mathf.RoundToInt(itemComponent.HpResource), Mathf.RoundToInt((float)itemComponent.MaxHpResource), null);
					}
					else if (itemComponent2 != null && itemComponent2.MaxResource > 1f)
					{
						this.SetItemValue(GridItemView.EItemValueFormat.TwoValues, examined, "#ff5335", Mathf.RoundToInt(itemComponent2.HpPercent), Mathf.RoundToInt(itemComponent2.MaxResource), null);
					}
					else if (itemComponent3 != null)
					{
						int level = itemComponent3.Level;
						string inscription2 = (level > 0) ? level.ToString() : string.Empty;
						this.SetInscription(inscription2);
					}
					else if (itemComponent4 != null && itemComponent4.MaxResource > 0f)
					{
						this.SetItemValue(GridItemView.EItemValueFormat.TwoValues, examined, "#dadabc", (int)itemComponent4.Value, itemComponent4.MaxResource, null);
					}
					else if (itemComponent5 != null)
					{
						int maximumNumberOfUsage = itemComponent5.Template.MaximumNumberOfUsage;
						if (maximumNumberOfUsage > 0)
						{
							int num5 = maximumNumberOfUsage - itemComponent5.NumberOfUsages;
							this.SetItemValue(GridItemView.EItemValueFormat.TwoValues, examined, "#ff5335", Mathf.RoundToInt((float)num5), Mathf.RoundToInt((float)maximumNumberOfUsage), null);
						}
					}
					else if (repairKitsItemClass != null)
					{
						float resource = repairKitsItemClass.Resource;
						float num6 = (float)repairKitsItemClass.MaxRepairResource / 2f;
						this.SetItemValue(GridItemView.EItemValueFormat.TwoValues, examined, (Math.Ceiling((double)resource) <= 0.0) ? "#ff0000" : "#ffffff", (resource > num6) ? Math.Floor((double)resource) : Math.Ceiling((double)resource), repairKitsItemClass.MaxRepairResource, null);
					}
				}
			}
			CompoundItem compoundItem = base.Item as CompoundItem;
			bool flag4;
			if (compoundItem == null || !compoundItem.MissingVitalParts.Any<Slot>())
			{
				Weapon weapon2 = base.Item as Weapon;
				if (weapon2 == null || weapon2.CompatibleAmmo)
				{
					flag4 = this.method_33(base.Item);
					goto IL_734;
				}
			}
			flag4 = true;
			IL_734:
			bool flag5 = flag4;
			if (!base.IsBeingLoadedAmmo.Value && !base.IsBeingLoadedMagazine.Value && !base.IsBeingUnloadedMagazine.Value)
			{
				if (!examined)
				{
					this.MainImage.color = new Color(0f, 0f, 0f, 0.75f);
					this.BackgroundColor = new Color32(0, 0, 0, 100);
				}
				else if (!flag5 && !this.bool_5 && !this.IsConflicting)
				{
					BuffComponent buffComponent;
					if (this.method_19(out buffComponent) && buffComponent.IsActive)
					{
						this.MainImage.color = Color.white;
						this.BackgroundColor = new Color32(209, 153, 45, 32);
					}
					else
					{
						this.MainImage.color = Color.white;
						this.BackgroundColor = this.OriginalBackgroundColor;
					}
					this.ChangeRepairBuffStatus();
				}
				else
				{
					this.MainImage.color = Color.red;
					this.BackgroundColor = new Color32(83, 0, 0, 63);
				}
			}
			this.Animator.SetExaminedState(examined);
			this.SetValueVisibility(this.CurrentItemValue.Length > 0 && flag);
			this.SetInscriptionVisibility(!this.BottomPanel.ItemInscription.text.IsNullOrEmpty());
			if (!base.IsBeingLoadedMagazine.Value && !base.IsBeingUnloadedMagazine.Value)
			{
				base.UpdateColor();
				return;
			}
		}

		// Token: 0x0600FF84 RID: 65412 RVA: 0x00225214 File Offset: 0x00223414
		public void method_28()
		{
			if (base.Item == null)
			{
				return;
			}
			this.Caption.text = this.method_29(base.Item.CurrentAddress);
		}

		// Token: 0x0600FF85 RID: 65413 RVA: 0x0060BC60 File Offset: 0x00609E60
		public string method_29(ItemAddress nextAddress)
		{
			string text = string.Empty;
			if (base.Item == null)
			{
				return text;
			}
			DogtagComponent itemComponent = base.Item.GetItemComponent<DogtagComponent>();
			if (itemComponent != null && !string.IsNullOrEmpty(itemComponent.Nickname))
			{
				text = (this.Examined ? itemComponent.Nickname.SubstringIfNecessary(20) : "???");
			}
			else
			{
				text = (this.Examined ? Singleton<ItemFactoryClass>.Instance.BriefItemName(base.Item, this.method_27(nextAddress)) : "???");
			}
			return "<color=#b6c1c7> " + text + " </color>";
		}

		// Token: 0x0600FF86 RID: 65414 RVA: 0x0060BCF0 File Offset: 0x00609EF0
		public virtual void SetCountValue()
		{
			if (base.Item.UnlimitedCount)
			{
				this.SetItemValue(GridItemView.EItemValueFormat.OneValue, true, GridItemView.GetStackColor(base.Item), "A LOT".Localized(null), null, null);
				return;
			}
			if (base.Item.StackObjectsCount != 1)
			{
				this.SetItemValue(GridItemView.EItemValueFormat.OneValue, true, GridItemView.GetStackColor(base.Item), base.Item.StackObjectsCount, null, null);
			}
		}

		// Token: 0x0600FF87 RID: 65415 RVA: 0x0060BD60 File Offset: 0x00609F60
		public bool method_30(Item item, out Weapon weapon)
		{
			Weapon weapon2 = item as Weapon;
			if (weapon2 != null)
			{
				weapon = weapon2;
				return true;
			}
			MagazineItemClass magazineItemClass = item as MagazineItemClass;
			if (magazineItemClass != null)
			{
				weapon = (magazineItemClass.GetRootItem() as Weapon);
				return weapon != null;
			}
			AmmoItemClass ammoItemClass = item as AmmoItemClass;
			if (ammoItemClass == null)
			{
				weapon = null;
				return false;
			}
			ItemAddress currentAddress = ammoItemClass.CurrentAddress;
			weapon = (((currentAddress != null) ? currentAddress.GetRootItem() : null) as Weapon);
			return weapon != null;
		}

		// Token: 0x0600FF88 RID: 65416 RVA: 0x0060BDC8 File Offset: 0x00609FC8
		public bool method_31(MagazineItemClass magazine, GInterface415 malfunctionController)
		{
			Weapon weapon = magazine.GetRootItem() as Weapon;
			return weapon != null && weapon.MalfState.State == Weapon.EMalfunctionState.Feed && malfunctionController.HasKnownMalfunction(weapon);
		}

		// Token: 0x0600FF89 RID: 65417 RVA: 0x0060BE00 File Offset: 0x0060A000
		public bool method_32(AmmoItemClass ammo, GInterface415 malfunctionController)
		{
			ItemAddress currentAddress = ammo.CurrentAddress;
			Weapon weapon = ((currentAddress != null) ? currentAddress.GetRootItem() : null) as Weapon;
			return weapon != null && weapon.MalfState.State != Weapon.EMalfunctionState.None && malfunctionController.HasKnownMalfunction(weapon);
		}

		// Token: 0x0600FF8A RID: 65418 RVA: 0x0060BE40 File Offset: 0x0060A040
		public bool method_33(Item item)
		{
			GInterface415 ginterface = this.ItemController as GInterface415;
			if (ginterface == null)
			{
				return false;
			}
			Weapon weapon = item as Weapon;
			if (weapon != null)
			{
				return ginterface.HasKnownMalfunction(weapon);
			}
			MagazineItemClass magazineItemClass = item as MagazineItemClass;
			if (magazineItemClass == null)
			{
				AmmoItemClass ammoItemClass = item as AmmoItemClass;
				return ammoItemClass != null && this.method_32(ammoItemClass, ginterface);
			}
			return this.method_31(magazineItemClass, ginterface);
		}

		// Token: 0x0600FF8B RID: 65419 RVA: 0x0060BE98 File Offset: 0x0060A098
		public virtual void SetItemValue(GridItemView.EItemValueFormat format, bool display, string color, object arg1, [CanBeNull] object arg2 = null, [CanBeNull] string color2 = null)
		{
			if (base.Item is Weapon && arg2 != null && (int)arg2 == 0)
			{
				this.UpdateItemValue(string.Empty);
				return;
			}
			if (!display)
			{
				arg1 = "?";
				arg2 = "?";
			}
			else
			{
				Player.PlayerInventoryController playerInventoryController = this.ItemController as Player.PlayerInventoryController;
				if (playerInventoryController != null)
				{
					MagazineItemClass currentMagazine = base.Item.GetCurrentMagazine();
					if (currentMagazine != null && !base.Item.UnlimitedCount)
					{
						Profile profile = playerInventoryController.Profile;
						int skill = Mathf.Max(new int[]
						{
							profile.MagDrillsMastering,
							profile.CheckedMagazineSkillLevel(currentMagazine.Id),
							currentMagazine.CheckOverride
						});
						this.UpdateItemValue(currentMagazine.GetAmmoCountByLevel((int)arg1, (int)arg2, skill, color, playerInventoryController.CheckedMagazine(currentMagazine), playerInventoryController.IsItemEquipped(base.Item), this.ValueFormat));
						return;
					}
				}
			}
			switch (format)
			{
			case GridItemView.EItemValueFormat.OneValue:
				this.UpdateItemValue(string.Format("<color={0}>{1}</color>", color, arg1));
				return;
			case GridItemView.EItemValueFormat.TwoValues:
				this.UpdateItemValue(string.Format("<color={0}>{1}</color><color={2}>/{3}</color>", new object[]
				{
					color,
					arg1,
					color2 ?? color,
					arg2
				}));
				return;
			case GridItemView.EItemValueFormat.Other:
				this.UpdateItemValue(string.Format(this.ValueFormat, arg1, arg2, color));
				return;
			default:
				throw new ArgumentOutOfRangeException("format", format, null);
			}
		}

		// Token: 0x0600FF8C RID: 65420 RVA: 0x0022523B File Offset: 0x0022343B
		public void UpdateItemValue(string newValue)
		{
			this.CurrentItemValue = newValue;
		}

		// Token: 0x0600FF8D RID: 65421 RVA: 0x0060C000 File Offset: 0x0060A200
		public void method_34()
		{
			if (!this.bool_7)
			{
				return;
			}
			GClass3843 multiLineInfo = new GClass3843(base.Item as CompoundItem, false);
			ItemUiContext.Instance.Tooltip.Close();
			ItemUiContext.Instance.MultiLineTooltip.Show(multiLineInfo);
		}

		// Token: 0x0600FF8E RID: 65422 RVA: 0x00225244 File Offset: 0x00223444
		public void method_35()
		{
			if (!this.bool_7)
			{
				return;
			}
			ItemUiContext.Instance.MultiLineTooltip.Close();
		}

		// Token: 0x0600FF8F RID: 65423 RVA: 0x0060C048 File Offset: 0x0060A248
		public bool method_36()
		{
			ArmorHolderComponent armorHolderComponent;
			return this.Examined && base.Item.TryGetItemComponent<ArmorHolderComponent>(out armorHolderComponent) && armorHolderComponent.ArmorPlates.Any<ArmorPlateItemClass>();
		}

		// Token: 0x0600FF90 RID: 65424 RVA: 0x0022525E File Offset: 0x0022345E
		public override void UpdateInfoVisibility(bool isVisible)
		{
			base.UpdateInfoVisibility(isVisible);
			this._infoPanel.gameObject.SetActive(isVisible);
		}

		// Token: 0x0600FF91 RID: 65425 RVA: 0x00225278 File Offset: 0x00223478
		public virtual void SetItemBinding(EBoundItem? slotName)
		{
			if (this._bindPanel == null)
			{
				return;
			}
			if (slotName != null)
			{
				this._bindPanel.Show(slotName.Value);
				return;
			}
			this._bindPanel.Hide();
		}

		// Token: 0x0600FF92 RID: 65426 RVA: 0x002252B0 File Offset: 0x002234B0
		public override void ValidateWishlistView()
		{
			if (this._wishlistView != null)
			{
				this._wishlistView.Show(this.gclass2067_0, base.Item.TemplateId, this.Examined);
			}
		}

		// Token: 0x0600FF93 RID: 65427 RVA: 0x0060C07C File Offset: 0x0060A27C
		public void AddCustomObjectToInfoPanel(RectTransform customObject, Vector2 anchoredPosition)
		{
			GridItemView.Class3349 @class = new GridItemView.Class3349();
			@class.customObject = customObject;
			@class.customObject.SetParent(this._infoPanel, false);
			@class.customObject.anchoredPosition = anchoredPosition;
			this.CompositeDisposable.AddDisposable(new Action(@class.method_0));
		}

		// Token: 0x0600FF94 RID: 65428 RVA: 0x0060C0CC File Offset: 0x0060A2CC
		public override void Kill()
		{
			this.method_14();
			if (this.ItemUiContext != null)
			{
				if (this.ItemUiContext.Tooltip != null)
				{
					this.ItemUiContext.Tooltip.Close();
				}
				if (this.ItemUiContext.MultiLineTooltip != null)
				{
					this.ItemUiContext.MultiLineTooltip.Close();
				}
			}
			this.gclass3455_0 = null;
			base.Kill();
		}

		// Token: 0x0400C3DE RID: 50142
		private const float float_2 = 40f;

		// Token: 0x0400C3DF RID: 50143
		private const float float_3 = 12f;

		// Token: 0x0400C3E0 RID: 50144
		private static Color color_0 = Color.green;

		// Token: 0x0400C3E1 RID: 50145
		private static Color color_1 = Color.yellow;

		// Token: 0x0400C3E2 RID: 50146
		protected const int OVERLAP_LENGTH = 6;

		// Token: 0x0400C3E3 RID: 50147
		[SerializeField]
		private Image _unsearchedBackground;

		// Token: 0x0400C3E4 RID: 50148
		[SerializeField]
		private Image _secureIcon;

		// Token: 0x0400C3E5 RID: 50149
		[SerializeField]
		private Image _lockedIcon;

		// Token: 0x0400C3E6 RID: 50150
		[SerializeField]
		private Image _togglableIcon;

		// Token: 0x0400C3E7 RID: 50151
		[SerializeField]
		private Image _tagColor;

		// Token: 0x0400C3E8 RID: 50152
		[SerializeField]
		private Image _missingLayout;

		// Token: 0x0400C3E9 RID: 50153
		[SerializeField]
		protected TextMeshProUGUI Caption;

		// Token: 0x0400C3EA RID: 50154
		[SerializeField]
		private TextMeshProUGUI TagName;

		// Token: 0x0400C3EB RID: 50155
		[SerializeField]
		private BindPanel _bindPanel;

		// Token: 0x0400C3EC RID: 50156
		[SerializeField]
		private RectTransform _infoPanel;

		// Token: 0x0400C3ED RID: 50157
		[SerializeField]
		private GameObject _resizeRectPanelTemplate;

		// Token: 0x0400C3EE RID: 50158
		[SerializeField]
		private WishlistGridView _wishlistView;

		// Token: 0x0400C3EF RID: 50159
		[SerializeField]
		private GameObject _pinBackground;

		// Token: 0x0400C3F0 RID: 50160
		[SerializeField]
		private GameObject _lockIcon;

		// Token: 0x0400C3F1 RID: 50161
		public const float TOOLTIP_DELAY = 0.6f;

		// Token: 0x0400C3F2 RID: 50162
		private RectTransform rectTransform_1;

		// Token: 0x0400C3F3 RID: 50163
		private FilterPanel filterPanel_0;

		// Token: 0x0400C3F4 RID: 50164
		private InsuranceCompanyClass insuranceCompanyClass;

		// Token: 0x0400C3F5 RID: 50165
		private bool bool_5;

		// Token: 0x0400C3F6 RID: 50166
		private bool bool_6;

		// Token: 0x0400C3F7 RID: 50167
		private bool bool_7;

		// Token: 0x0400C3F8 RID: 50168
		private GClass3455 gclass3455_0;

		// Token: 0x0400C3F9 RID: 50169
		private GClass2067 gclass2067_0;

		// Token: 0x0400C3FA RID: 50170
		private string string_0 = string.Empty;

		// Token: 0x02003776 RID: 14198
		public enum EItemValueFormat
		{
			// Token: 0x040120BA RID: 73914
			OneValue,
			// Token: 0x040120BB RID: 73915
			TwoValues,
			// Token: 0x040120BC RID: 73916
			Other
		}

		// Token: 0x02003777 RID: 14199
		[CompilerGenerated]
		[Serializable]
		public class Class3348
		{
			// Token: 0x060154EB RID: 87275 RVA: 0x0025FB23 File Offset: 0x0025DD23
			public int method_0(BuffComponent subBuff)
			{
				if (subBuff.Rarity != EBuffRarity.Rare)
				{
					return 1;
				}
				return -1;
			}

			// Token: 0x060154EC RID: 87276 RVA: 0x0025FB31 File Offset: 0x0025DD31
			public Item method_1(Slot x)
			{
				return x.ContainedItem;
			}

			// Token: 0x040120BD RID: 73917
			public static readonly GridItemView.Class3348 class3348_0 = new GridItemView.Class3348();

			// Token: 0x040120BE RID: 73918
			public static Func<BuffComponent, int> func_0;

			// Token: 0x040120BF RID: 73919
			public static Func<Slot, Item> func_1;
		}

		// Token: 0x02003778 RID: 14200
		[CompilerGenerated]
		public class Class3349
		{
			// Token: 0x060154EE RID: 87278 RVA: 0x0025FB41 File Offset: 0x0025DD41
			public void method_0()
			{
				UnityEngine.Object.Destroy(this.customObject.gameObject);
			}

			// Token: 0x040120C0 RID: 73920
			public RectTransform customObject;
		}

		// Token: 0x02003779 RID: 14201
		[CompilerGenerated]
		public class Class3350
		{
			// Token: 0x060154F0 RID: 87280 RVA: 0x007125EC File Offset: 0x007107EC
			public void method_0()
			{
				this.gridItemView_0.HoverTrigger.OnHoverStart -= this.gridItemView_0.method_17;
				this.gridItemView_0.HoverTrigger.OnHoverEnd -= this.gridItemView_0.method_16;
			}

			// Token: 0x060154F1 RID: 87281 RVA: 0x0025FB5B File Offset: 0x0025DD5B
			public void method_1()
			{
				this.gridItemView_0.ItemContext.OnInventoryError -= this.gridItemView_0.method_12;
			}

			// Token: 0x060154F2 RID: 87282 RVA: 0x0025FB7E File Offset: 0x0025DD7E
			public void method_2()
			{
				this.weapon.MalfState.OnStateChanged -= this.gridItemView_0.UpdateInfo;
			}

			// Token: 0x060154F3 RID: 87283 RVA: 0x0025FBA2 File Offset: 0x0025DDA2
			public void method_3()
			{
				this.gridItemView_0.ItemOwner.UnregisterView(this.gridItemView_0);
			}

			// Token: 0x060154F4 RID: 87284 RVA: 0x0025FBBA File Offset: 0x0025DDBA
			public void method_4()
			{
				this.gridItemView_0.ItemController.UnregisterView(this.gridItemView_0);
			}

			// Token: 0x060154F5 RID: 87285 RVA: 0x0025FBD2 File Offset: 0x0025DDD2
			public void method_5()
			{
				this.gridItemView_0.ItemController.ExamineEvent -= this.gridItemView_0.method_24;
			}

			// Token: 0x060154F6 RID: 87286 RVA: 0x0025FBF5 File Offset: 0x0025DDF5
			public void method_6()
			{
				this.selectableContext.OnSelected -= this.gridItemView_0.ChangeSelectedStatus;
			}

			// Token: 0x060154F7 RID: 87287 RVA: 0x0025FC14 File Offset: 0x0025DE14
			public void method_7()
			{
				this.filterPanel.CurrentFilterChanged -= this.gridItemView_0.method_11;
			}

			// Token: 0x040120C1 RID: 73921
			public GridItemView gridItemView_0;

			// Token: 0x040120C2 RID: 73922
			public Weapon weapon;

			// Token: 0x040120C3 RID: 73923
			public GClass3455 selectableContext;

			// Token: 0x040120C4 RID: 73924
			public FilterPanel filterPanel;
		}
	}
}
