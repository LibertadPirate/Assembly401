using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using Diz.Binding;
using Diz.LanguageExtensions;
using EFT.AssetsManager;
using EFT.Communications;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.DragAndDrop
{
	// Token: 0x02002025 RID: 8229
	public abstract class ItemView : AssetPoolObject, IDragHandler, IEventSystemHandler, IBeginDragHandler, IEndDragHandler, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler, IPointerDownHandler, GInterface489, IDisposable
	{
		// Token: 0x17002A5C RID: 10844
		// (get) Token: 0x0600FFA1 RID: 65441 RVA: 0x00225371 File Offset: 0x00223571
		public QuestItemViewPanel QuestItemViewPanel_0
		{
			get
			{
				return this.BottomPanel.QuestsItemViewPanel;
			}
		}

		// Token: 0x17002A5D RID: 10845
		// (get) Token: 0x0600FFA2 RID: 65442 RVA: 0x0022537E File Offset: 0x0022357E
		public GameObject InsuredIcon
		{
			get
			{
				return this.BottomPanel.InsuredIcon;
			}
		}

		// Token: 0x17002A5E RID: 10846
		// (get) Token: 0x0600FFA3 RID: 65443 RVA: 0x0022538B File Offset: 0x0022358B
		public Image RepairBuffIcon
		{
			get
			{
				return this.BottomPanel.RepairBuffIcon;
			}
		}

		// Token: 0x17002A5F RID: 10847
		// (get) Token: 0x0600FFA4 RID: 65444 RVA: 0x00225398 File Offset: 0x00223598
		public HoverTrigger HoverTrigger
		{
			get
			{
				return this.BottomPanel.HoverTrigger;
			}
		}

		// Token: 0x17002A60 RID: 10848
		// (get) Token: 0x0600FFA5 RID: 65445 RVA: 0x002253A5 File Offset: 0x002235A5
		public BindableStateClass<bool> IsBeingDragged { get; } = new BindableStateClass<bool>();

		// Token: 0x17002A61 RID: 10849
		// (get) Token: 0x0600FFA6 RID: 65446 RVA: 0x002253AD File Offset: 0x002235AD
		public BindableStateClass<bool> IsBeingRemoved { get; } = new BindableStateClass<bool>();

		// Token: 0x17002A62 RID: 10850
		// (get) Token: 0x0600FFA7 RID: 65447 RVA: 0x002253B5 File Offset: 0x002235B5
		public BindableStateClass<bool> IsBeingAdded { get; } = new BindableStateClass<bool>();

		// Token: 0x17002A63 RID: 10851
		// (get) Token: 0x0600FFA8 RID: 65448 RVA: 0x002253BD File Offset: 0x002235BD
		public BindableStateClass<bool> IsBeingDrained { get; } = new BindableStateClass<bool>();

		// Token: 0x17002A64 RID: 10852
		// (get) Token: 0x0600FFA9 RID: 65449 RVA: 0x002253C5 File Offset: 0x002235C5
		public BindableStateClass<bool> IsFilteredOut { get; } = new BindableStateClass<bool>();

		// Token: 0x17002A65 RID: 10853
		// (get) Token: 0x0600FFAA RID: 65450 RVA: 0x002253CD File Offset: 0x002235CD
		public BindableStateClass<bool> IsDisabledDrag { get; } = new BindableStateClass<bool>();

		// Token: 0x17002A66 RID: 10854
		// (get) Token: 0x0600FFAB RID: 65451 RVA: 0x002253D5 File Offset: 0x002235D5
		public BindableStateClass<bool> IsBeingSearched { get; } = new BindableStateClass<bool>();

		// Token: 0x17002A67 RID: 10855
		// (get) Token: 0x0600FFAC RID: 65452 RVA: 0x002253DD File Offset: 0x002235DD
		public BindableStateClass<bool> IsBeingExamined { get; } = new BindableStateClass<bool>();

		// Token: 0x17002A68 RID: 10856
		// (get) Token: 0x0600FFAD RID: 65453 RVA: 0x002253E5 File Offset: 0x002235E5
		public BindableStateClass<bool> IsBeingLoadedMagazine { get; } = new BindableStateClass<bool>();

		// Token: 0x17002A69 RID: 10857
		// (get) Token: 0x0600FFAE RID: 65454 RVA: 0x002253ED File Offset: 0x002235ED
		public BindableStateClass<bool> IsBeingUnloadedMagazine { get; } = new BindableStateClass<bool>();

		// Token: 0x17002A6A RID: 10858
		// (get) Token: 0x0600FFAF RID: 65455 RVA: 0x002253F5 File Offset: 0x002235F5
		public BindableStateClass<bool> IsBeingLoadedAmmo { get; } = new BindableStateClass<bool>();

		// Token: 0x17002A6B RID: 10859
		// (get) Token: 0x0600FFB0 RID: 65456 RVA: 0x002253FD File Offset: 0x002235FD
		public BindableStateClass<Error> RemoveError { get; } = new BindableStateClass<Error>();

		// Token: 0x17002A6C RID: 10860
		// (get) Token: 0x0600FFB1 RID: 65457 RVA: 0x00225405 File Offset: 0x00223605
		public virtual bool PropagateClicks
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17002A6D RID: 10861
		// (get) Token: 0x0600FFB2 RID: 65458 RVA: 0x00225408 File Offset: 0x00223608
		public GameObject GameObject
		{
			get
			{
				return base.gameObject;
			}
		}

		// Token: 0x17002A6E RID: 10862
		// (get) Token: 0x0600FFB3 RID: 65459 RVA: 0x00225410 File Offset: 0x00223610
		public Transform Transform
		{
			get
			{
				return base.transform;
			}
		}

		// Token: 0x17002A6F RID: 10863
		// (get) Token: 0x0600FFB4 RID: 65460 RVA: 0x00225418 File Offset: 0x00223618
		// (set) Token: 0x0600FFB5 RID: 65461 RVA: 0x00225420 File Offset: 0x00223620
		public ItemContextAbstractClass ItemContext { get; set; }

		// Token: 0x17002A70 RID: 10864
		// (get) Token: 0x0600FFB6 RID: 65462 RVA: 0x00225429 File Offset: 0x00223629
		public bool BeingDragged
		{
			get
			{
				return this.IsBeingDragged.Value;
			}
		}

		// Token: 0x17002A71 RID: 10865
		// (set) Token: 0x0600FFB7 RID: 65463 RVA: 0x00225436 File Offset: 0x00223636
		public Color BorderColor
		{
			set
			{
				if (this._border == null)
				{
					return;
				}
				if (this.nullable_1 == null)
				{
					this.nullable_1 = new Color?(this._border.color);
				}
				this._border.color = value;
			}
		}

		// Token: 0x17002A72 RID: 10866
		// (get) Token: 0x0600FFB8 RID: 65464 RVA: 0x00225476 File Offset: 0x00223676
		// (set) Token: 0x0600FFB9 RID: 65465 RVA: 0x0022547E File Offset: 0x0022367E
		public Vector2? IconScale
		{
			get
			{
				return this.nullable_0;
			}
			set
			{
				this.nullable_0 = value;
				this.UpdateScale();
			}
		}

		// Token: 0x17002A73 RID: 10867
		// (get) Token: 0x0600FFBA RID: 65466 RVA: 0x0022548D File Offset: 0x0022368D
		// (set) Token: 0x0600FFBB RID: 65467 RVA: 0x00225495 File Offset: 0x00223695
		public Item Item { get; set; }

		// Token: 0x17002A74 RID: 10868
		// (get) Token: 0x0600FFBC RID: 65468 RVA: 0x0022549E File Offset: 0x0022369E
		// (set) Token: 0x0600FFBD RID: 65469 RVA: 0x002254A6 File Offset: 0x002236A6
		public bool IsSearched
		{
			get
			{
				return this.bool_3;
			}
			set
			{
				this.bool_3 = value;
				this.ItemContext.Searched = this.bool_3;
			}
		}

		// Token: 0x17002A75 RID: 10869
		// (get) Token: 0x0600FFBE RID: 65470
		public abstract bool IsInteractable { get; }

		// Token: 0x17002A76 RID: 10870
		// (get) Token: 0x0600FFBF RID: 65471 RVA: 0x002254C0 File Offset: 0x002236C0
		// (set) Token: 0x0600FFC0 RID: 65472 RVA: 0x0060C30C File Offset: 0x0060A50C
		public virtual ItemRotation ItemRotation
		{
			get
			{
				return this._itemRotation;
			}
			set
			{
				this._itemRotation = value;
				this.MainImage.transform.rotation = ((value == ItemRotation.Horizontal) ? ItemViewFactory.HorizontalRotation : ItemViewFactory.VerticalRotation);
				if (this.RectTransform.anchorMin == this.RectTransform.anchorMax)
				{
					this.RectTransform.sizeDelta = ItemViewFactory.GetCellPixelSize(this.Item.CalculateRotatedSize(this._itemRotation));
				}
			}
		}

		// Token: 0x17002A77 RID: 10871
		// (get) Token: 0x0600FFC1 RID: 65473 RVA: 0x002254C8 File Offset: 0x002236C8
		public RectTransform RectTransform
		{
			get
			{
				if (this.rectTransform_0 == null)
				{
					this.rectTransform_0 = (RectTransform)base.transform;
				}
				return this.rectTransform_0;
			}
		}

		// Token: 0x17002A78 RID: 10872
		// (get) Token: 0x0600FFC2 RID: 65474 RVA: 0x0060C384 File Offset: 0x0060A584
		public virtual IBindable<float> Transparency
		{
			get
			{
				ItemView.Class3353 @class = new ItemView.Class3353();
				@class.minAlpha = 0.6f;
				@class.maxAlpha = 1f;
				if (this.Item is ArmorPlateItemClass)
				{
					@class.minAlpha = 1f;
				}
				return GClass1641.Combine<bool, Error, float>(this.IsDisabledDrag, this.RemoveError, new Func<bool, Error, float>(@class.method_0));
			}
		}

		// Token: 0x17002A79 RID: 10873
		// (get) Token: 0x0600FFC3 RID: 65475 RVA: 0x002254EF File Offset: 0x002236EF
		public virtual bool Examined
		{
			get
			{
				return this.ItemController == null || this.ItemController.Examined(this.Item);
			}
		}

		// Token: 0x17002A7A RID: 10874
		// (get) Token: 0x0600FFC4 RID: 65476 RVA: 0x0022550C File Offset: 0x0022370C
		// (set) Token: 0x0600FFC5 RID: 65477 RVA: 0x00225514 File Offset: 0x00223714
		[CanBeNull]
		public DraggedItemView DraggedItemView { get; set; }

		// Token: 0x17002A7B RID: 10875
		// (get) Token: 0x0600FFC6 RID: 65478 RVA: 0x0022551D File Offset: 0x0022371D
		public ItemInfoInteractionsAbstractClass<EItemInfoButton> NewContextInteractions
		{
			get
			{
				return this.ItemUiContext.GetItemContextInteractions(this.ItemContext, null);
			}
		}

		// Token: 0x0600FFC7 RID: 65479 RVA: 0x0060C3E4 File Offset: 0x0060A5E4
		public void NewItemView(Item item, ItemContextAbstractClass sourceItemContext, ItemRotation rotation, TraderControllerClass itemController, global::IContainer container, IItemOwner itemOwner, [CanBeNull] ItemUiContext itemUiContext)
		{
			ItemView.Class3354 @class = new ItemView.Class3354();
			@class.itemView_0 = this;
			this.ItemController = itemController;
			this.ItemOwner = itemOwner;
			this.ItemUiContext = itemUiContext;
			this.Item = item;
			this.Container = container;
			this.ItemContext = this.CreateNewItemContext(sourceItemContext);
			this.RectTransform.anchorMin = new Vector2(0.5f, 0.5f);
			this.RectTransform.anchorMax = new Vector2(0.5f, 0.5f);
			this.IsKilled = false;
			this.ItemRotation = rotation;
			this.IsBeingExamined.Value = false;
			this.IsBeingLoadedMagazine.Value = false;
			this.IsBeingUnloadedMagazine.Value = false;
			this.IsBeingLoadedAmmo.Value = false;
			this.IsBeingSearched.Value = false;
			this.IsBeingDragged.Value = false;
			this.IsBeingDrained.Value = false;
			this.IsFilteredOut.Value = false;
			this.IsBeingRemoved.Value = false;
			this.IsBeingAdded.Value = false;
			this.HighlightedGlobally = false;
			this.bool_4 = false;
			this.IconScale = null;
			this.ItemContext.OnUpdate += this.UpdateInfo;
			this.ItemContext.OnDragStateChange += this.method_3;
			this.ItemContext.OnCheckAccept += this.CheckAcceptHandler;
			this.CompositeDisposable.AddDisposable(new Action(@class.method_0));
			this.ibindable_1 = GClass1641.Combine<bool, bool, bool>(this.IsBeingDragged, this.IsBeingRemoved, new Func<bool, bool, bool>(ItemView.Class3352.class3352_0.method_0));
			this.ibindable_0 = GClass1641.Combine<bool, bool, bool, bool, bool>(this.IsBeingAdded, this.IsBeingRemoved, this.IsBeingExamined, this.IsBeingLoadedAmmo, new Func<bool, bool, bool, bool, bool>(ItemView.Class3352.class3352_0.method_1));
			this.InitInteractiveBinding();
			this.CompositeDisposable.BindState<bool>(this.IsBeingDragged, new Action<bool>(this.Animator.SetDragState));
			this.CompositeDisposable.BindState<bool>(this.IsBeingDrained, new Action<bool>(@class.method_1));
			this.CompositeDisposable.BindState<bool>(this.IsBeingSearched, new Action<bool>(this.Animator.SetSearchedState));
			this.CompositeDisposable.BindState<bool>(this.IsBeingExamined, new Action<bool>(this.OnBeingExaminedChanged));
			this.CompositeDisposable.BindState<bool>(this.ibindable_1, new Action<bool>(this.UpdateInfoVisibility));
			this.CompositeDisposable.BindState<float>(this.Transparency, new Action<float>(@class.method_2));
			this.CompositeDisposable.BindState<bool>(this.IsInteractive, new Action<bool>(@class.method_3));
			this.CompositeDisposable.BindState<bool>(this.ibindable_0, new Action<bool>(this.Animator.SetBlinkingState));
			this.CompositeDisposable.BindState<bool>(this.IsFilteredOut, new Action<bool>(this.method_1));
			if (this._favoriteImage != null)
			{
				this._favoriteImage.gameObject.SetActive(false);
			}
			if (this._unFavoriteImage != null)
			{
				this._unFavoriteImage.gameObject.SetActive(false);
			}
			ItemContextAbstractClass itemContext = this.ItemContext;
			@class.favoriteContext = (itemContext as GInterface436);
			if (@class.favoriteContext != null)
			{
				this.CompositeDisposable.SubscribeEvent<Item>(@class.favoriteContext.FavoriteItems.OnFavoriteItemsChanged, new Action<Item>(@class.method_4));
				this.method_2(this.Item, @class.favoriteContext);
			}
			this.ItemUiContext == null;
		}

		// Token: 0x0600FFC8 RID: 65480 RVA: 0x00225531 File Offset: 0x00223731
		public void method_1(bool filterState)
		{
			if (this.BottomPanel.AlphaFakeObject != null)
			{
				this.BottomPanel.AlphaFakeObject.SetActive(filterState);
			}
		}

		// Token: 0x0600FFC9 RID: 65481 RVA: 0x0060C79C File Offset: 0x0060A99C
		public void method_2(Item item, GInterface436 favoriteComponent)
		{
			if (this._favoriteImage == null || this._unFavoriteImage == null || favoriteComponent == null)
			{
				return;
			}
			if (this.Item != item)
			{
				return;
			}
			bool flag;
			if (!favoriteComponent.ShouldSetFavoriteIcon(item, out flag))
			{
				return;
			}
			this._favoriteImage.gameObject.SetActive(flag);
			this._unFavoriteImage.gameObject.SetActive(!flag);
		}

		// Token: 0x0600FFCA RID: 65482 RVA: 0x0060C804 File Offset: 0x0060AA04
		public bool CanInteract(ItemContextClass dragItemContext)
		{
			ItemView.Class3355 @class = new ItemView.Class3355();
			Item item = this.Item;
			Item item2 = dragItemContext.Item;
			@class.repairKit = (item2 as RepairKitsItemClass);
			if (@class.repairKit == null)
			{
				return false;
			}
			if (!item.GetItemComponentsInChildren(true).Any(new Func<RepairableComponent, bool>(@class.method_0)))
			{
				return false;
			}
			GClass3391 gclass = item.CurrentAddress as GClass3391;
			if (gclass != null)
			{
				GClass3125 gclass2 = gclass.Slot as GClass3125;
				if (gclass2 != null && gclass2.Locked)
				{
					return false;
				}
			}
			GClass3462 itemContext = new GClass3462(this.ItemContext.CreateChild(item), @class.repairKit);
			return this.ItemUiContext.GetItemContextInteractions(itemContext, null).IsInteractionAvailable(EItemInfoButton.Repair).Succeed;
		}

		// Token: 0x0600FFCB RID: 65483 RVA: 0x00225557 File Offset: 0x00223757
		public void method_3(bool isBeingDragged)
		{
			this.IsBeingDragged.Value = isBeingDragged;
			if (!isBeingDragged)
			{
				this.Container.DragCancelled();
			}
		}

		// Token: 0x0600FFCC RID: 65484 RVA: 0x00225573 File Offset: 0x00223773
		public virtual void CheckAcceptHandler(ItemContextClass dragItemContext)
		{
			if (this.Container == null || this.Container.Equals(null))
			{
				this.Container = null;
				this.CompositeDisposable.Dispose();
			}
		}

		// Token: 0x0600FFCD RID: 65485 RVA: 0x0022559D File Offset: 0x0022379D
		public virtual ItemContextAbstractClass CreateNewItemContext(ItemContextAbstractClass sourceContext)
		{
			return sourceContext.CreateChild(this.Item);
		}

		// Token: 0x0600FFCE RID: 65486 RVA: 0x0060C8B8 File Offset: 0x0060AAB8
		public virtual void InitInteractiveBinding()
		{
			this.IsInteractive = GClass1641.Combine<bool, bool, bool, bool, bool, bool, bool, bool>(this.IsFilteredOut, this.IsBeingDragged, this.IsBeingAdded, this.IsBeingDrained, this.IsBeingRemoved, this.IsBeingSearched, this.IsBeingLoadedAmmo, new Func<bool, bool, bool, bool, bool, bool, bool, bool>(ItemView.Class3352.class3352_0.method_2));
		}

		// Token: 0x0600FFCF RID: 65487 RVA: 0x002255AB File Offset: 0x002237AB
		public void Rotate()
		{
			this.ItemRotation = (this._itemRotation + 1) % (ItemRotation)2;
		}

		// Token: 0x0600FFD0 RID: 65488 RVA: 0x002255BD File Offset: 0x002237BD
		public virtual void OnBeingExaminedChanged(bool isBeingExamined)
		{
		}

		// Token: 0x0600FFD1 RID: 65489 RVA: 0x0060C91C File Offset: 0x0060AB1C
		public virtual void UpdateRemoveError(bool ignoreMalfunctions = true)
		{
			if (this.Item.CurrentAddress == null)
			{
				this.RemoveError.Value = null;
				return;
			}
			if (this.ItemContext.Error != null)
			{
				this.RemoveError.Value = this.ItemContext.Error;
				return;
			}
			Error error = InteractionsHandlerClass.Remove(this.Item, this.ItemController, true).Error;
			InteractionsHandlerClass.GClass1591 gclass = error as InteractionsHandlerClass.GClass1591;
			if (gclass != null)
			{
				if (!ignoreMalfunctions)
				{
					GInterface415 ginterface = this.ItemController as GInterface415;
					if (ginterface != null && !ginterface.HasKnownMalfunction(gclass.Weapon))
					{
						ginterface.ExamineMalfunction(gclass.Weapon, false);
						goto IL_94;
					}
				}
				error = null;
			}
			IL_94:
			this.RemoveError.Value = error;
		}

		// Token: 0x0600FFD2 RID: 65490 RVA: 0x002255BF File Offset: 0x002237BF
		public virtual void UpdateInfoVisibility(bool isVisible)
		{
			if (this._border != null)
			{
				this._border.gameObject.SetActive(isVisible);
			}
			this.ColorPanel.gameObject.SetActive(isVisible);
		}

		// Token: 0x0600FFD3 RID: 65491 RVA: 0x002255F1 File Offset: 0x002237F1
		public void Init()
		{
			this.UpdateStaticInfo();
			this.UpdateInfo();
			this.method_5();
			this.method_6();
			this.SetQuestItemViewPanel();
			this.RegisterItemView();
			base.gameObject.SetActive(true);
		}

		// Token: 0x0600FFD4 RID: 65492 RVA: 0x0060C9CC File Offset: 0x0060ABCC
		public virtual void RegisterItemView()
		{
			if (!(this.ItemUiContext == null))
			{
				if (this.ItemContext.ViewType != EItemViewType.Empty)
				{
					this.ItemUiContext.RegisterView(this.ItemContext);
					this.CompositeDisposable.AddDisposable(new Action(this.method_9));
					return;
				}
			}
		}

		// Token: 0x0600FFD5 RID: 65493 RVA: 0x0060CA20 File Offset: 0x0060AC20
		public virtual void RefreshIcon()
		{
			if (this.action_0 != null)
			{
				this.action_0();
				this.action_0 = null;
			}
			this.gclass929_0 = ItemViewFactory.LoadItemIcon(this.Item, 1, false);
			this.action_0 = this.gclass929_0.Changed.Bind(new Action(this.method_4));
		}

		// Token: 0x0600FFD6 RID: 65494 RVA: 0x0060CA7C File Offset: 0x0060AC7C
		public virtual void UpdateStaticInfo()
		{
			this.RefreshIcon();
			this.BackgroundColor = this.Item.BackgroundColor.ToColor();
			this.BackgroundColor.a = 0.3019608f;
			this.UpdateColor();
			this.OriginalBackgroundColor = this.BackgroundColor;
			this.Animator.Init(this.OriginalBackgroundColor);
		}

		// Token: 0x0600FFD7 RID: 65495 RVA: 0x0060CAD8 File Offset: 0x0060ACD8
		public void SetQuestItemViewPanel()
		{
			if (this.QuestItemViewPanel_0 == null)
			{
				return;
			}
			InventoryController inventoryController = this.ItemController as InventoryController;
			if (inventoryController != null)
			{
				Profile profile = inventoryController.Profile as Profile;
				if (profile != null)
				{
					if (this.ItemContext.HasViewComponent(EItemViewComponent.QuestItem))
					{
						this.QuestItemViewPanel_0.Show(profile, this.Item, (this.ItemUiContext != null) ? this.ItemUiContext.Tooltip : null);
						return;
					}
					this.QuestItemViewPanel_0.HideGameObject();
					return;
				}
			}
			this.QuestItemViewPanel_0.HideGameObject();
		}

		// Token: 0x0600FFD8 RID: 65496 RVA: 0x0060CB68 File Offset: 0x0060AD68
		public void method_4()
		{
			if (!(base.gameObject == null) && !(this._iconLoader == null))
			{
				this._iconLoader.SetActive(this.gclass929_0.Sprite == null);
				this.MainImage.gameObject.SetActive(this.gclass929_0.Sprite != null && this.IsSearched);
				this.MainImage.sprite = this.gclass929_0.Sprite;
				this.MainImage.SetNativeSize();
				LayoutRebuilder.ForceRebuildLayoutImmediate(this.rectTransform_0);
				this.UpdateScale();
				return;
			}
		}

		// Token: 0x0600FFD9 RID: 65497 RVA: 0x00225623 File Offset: 0x00223823
		public virtual void UpdateInfo()
		{
		}

		// Token: 0x0600FFDA RID: 65498 RVA: 0x00225625 File Offset: 0x00223825
		public void method_5()
		{
			if (this.ItemController == null)
			{
				return;
			}
			this.IsTeammateDogtag = !this.ItemController.CanMoveDogtag(this.Item);
			this.IsDisabledDrag.Value = this.IsTeammateDogtag;
		}

		// Token: 0x0600FFDB RID: 65499 RVA: 0x0022565B File Offset: 0x0022385B
		public void method_6()
		{
			if (this.ItemController == null)
			{
				return;
			}
			this.IsDisabledDrag.Value = !this.ItemController.CanMoveCompoundItem(this.Item);
		}

		// Token: 0x0600FFDC RID: 65500 RVA: 0x00225685 File Offset: 0x00223885
		public virtual void OnPointerDown(PointerEventData eventData)
		{
			if (!this.method_7(eventData))
			{
				return;
			}
			this.UpdateRemoveError(false);
		}

		// Token: 0x0600FFDD RID: 65501 RVA: 0x0060CC10 File Offset: 0x0060AE10
		public virtual void OnBeginDrag([NotNull] PointerEventData eventData)
		{
			if (!this.method_7(eventData))
			{
				return;
			}
			Singleton<GUISounds>.Instance.PlayItemSound(this.Item.ItemSound, EInventorySoundType.pickup, false);
			this.IsBeingDragged.Value = true;
			this.DraggedItemView = DraggedItemView.Create(this.ItemContext, this.ItemRotation, this.Examined ? Color.white : new Color(0f, 0f, 0f, 0.85f), this.ItemUiContext);
			((RectTransform)this.DraggedItemView.transform).position = base.transform.position;
			this.Container.DragStarted();
		}

		// Token: 0x0600FFDE RID: 65502 RVA: 0x0060CCBC File Offset: 0x0060AEBC
		public bool method_7(PointerEventData eventData)
		{
			return eventData.button == PointerEventData.InputButton.Left && this.Container != null && this.Container.CanDrag(this.ItemContext) && this.IsSearched && !this.IsTeammateDogtag && this.RemoveError.Value == null && this.DraggedItemView == null;
		}

		// Token: 0x0600FFDF RID: 65503 RVA: 0x0060CD18 File Offset: 0x0060AF18
		public virtual void OnDrag([NotNull] PointerEventData eventData)
		{
			if (eventData.button != PointerEventData.InputButton.Left || this.DraggedItemView == null)
			{
				return;
			}
			this.pointerEventData_0 = eventData;
			this.DraggedItemView.OnDrag(eventData);
			if (!this.IsInteractable)
			{
				return;
			}
			GameObject pointerEnter = eventData.pointerEnter;
			ItemContextAbstractClass itemContextAbstractClass;
			if (pointerEnter == null)
			{
				itemContextAbstractClass = null;
			}
			else
			{
				ItemView componentInParent = pointerEnter.GetComponentInParent<ItemView>();
				itemContextAbstractClass = ((componentInParent != null) ? componentInParent.ItemContext : null);
			}
			ItemContextAbstractClass itemUnderCursor = itemContextAbstractClass;
			GameObject pointerEnter2 = eventData.pointerEnter;
			global::IContainer containerUnderCursor = (pointerEnter2 != null) ? pointerEnter2.GetComponentInParent<global::IContainer>() : null;
			this.DraggedItemView.UpdateTargetUnderCursor(containerUnderCursor, itemUnderCursor);
		}

		// Token: 0x0600FFE0 RID: 65504 RVA: 0x0060CD98 File Offset: 0x0060AF98
		public virtual void OnEndDrag([NotNull] PointerEventData eventData)
		{
			if (eventData.button != PointerEventData.InputButton.Left)
			{
				return;
			}
			GameObject pointerEnter = eventData.pointerEnter;
			ItemContextAbstractClass itemContextAbstractClass;
			if (pointerEnter == null)
			{
				itemContextAbstractClass = null;
			}
			else
			{
				ItemView componentInParent = pointerEnter.GetComponentInParent<ItemView>();
				itemContextAbstractClass = ((componentInParent != null) ? componentInParent.ItemContext : null);
			}
			ItemContextAbstractClass itemContextAbstractClass2 = itemContextAbstractClass;
			if (itemContextAbstractClass2 != null)
			{
				itemContextAbstractClass2.InventoryError = null;
			}
			this.pointerEventData_0 = null;
			if (this.DraggedItemView == null)
			{
				return;
			}
			ItemContextClass itemContext = this.DraggedItemView.ItemContext;
			this.DraggedItemView.Kill();
			UnityEngine.Object.DestroyImmediate(this.DraggedItemView.gameObject);
			this.DraggedItemView = null;
			this.method_8(itemContext, eventData);
		}

		// Token: 0x0600FFE1 RID: 65505 RVA: 0x00225698 File Offset: 0x00223898
		public void OnApplicationFocus(bool hasFocus)
		{
			if (!hasFocus && this.pointerEventData_0 != null)
			{
				this.OnEndDrag(this.pointerEventData_0);
			}
		}

		// Token: 0x0600FFE2 RID: 65506 RVA: 0x0060CE24 File Offset: 0x0060B024
		public void method_8(ItemContextClass dragItemContext, PointerEventData eventData)
		{
			ItemContextAbstractClass itemContextAbstractClass;
			if (!(eventData.pointerEnter == null))
			{
				ItemView componentInParent = eventData.pointerEnter.GetComponentInParent<ItemView>();
				itemContextAbstractClass = ((componentInParent != null) ? componentInParent.ItemContext : null);
			}
			else
			{
				itemContextAbstractClass = null;
			}
			ItemContextAbstractClass itemContextAbstractClass2 = itemContextAbstractClass;
			global::IContainer container = (eventData.pointerEnter == null) ? null : eventData.pointerEnter.GetComponentInParent<global::IContainer>();
			dragItemContext.DragCancelled();
			bool flag = container == this.Container;
			if (container != null)
			{
				bool flag2 = true;
				if (this.Container is SlotView)
				{
					flag2 = !flag;
				}
				else if (this.Container is QuickSlotView)
				{
					flag2 = (!flag && container is QuickSlotView);
				}
				GStruct153 gstruct;
				if (flag2 & container.CanAccept(dragItemContext, itemContextAbstractClass2, out gstruct))
				{
					container.AcceptItem(dragItemContext, itemContextAbstractClass2).HandleExceptions();
					return;
				}
			}
			if (itemContextAbstractClass2 != null)
			{
				RepairKitsItemClass repairKitsItemClass = dragItemContext.Item as RepairKitsItemClass;
				if (repairKitsItemClass != null)
				{
					GClass3462 itemContext = new GClass3462(itemContextAbstractClass2, repairKitsItemClass);
					this.ItemUiContext.GetItemContextInteractions(itemContext, null).ExecuteInteraction(EItemInfoButton.Repair);
				}
			}
		}

		// Token: 0x0600FFE3 RID: 65507 RVA: 0x0060CF10 File Offset: 0x0060B110
		public virtual void Update()
		{
			if (this.pointerEventData_0 != null && !Input.GetMouseButton(0))
			{
				this.OnEndDrag(this.pointerEventData_0);
			}
			if (!this.IsSearched)
			{
				return;
			}
			if (this.IsBeingDrained.Value)
			{
				this.UpdateInfo();
			}
			if (Math.Abs(this.float_1 - this._mainImageAlpha) <= 0.01f)
			{
				return;
			}
			this.float_1 = this._mainImageAlpha;
			Color color = this.MainImage.color;
			color.a = this._mainImageAlpha;
			this.MainImage.color = color;
		}

		// Token: 0x0600FFE4 RID: 65508 RVA: 0x002256B1 File Offset: 0x002238B1
		public virtual void OnPointerEnter([NotNull] PointerEventData eventData)
		{
			this.ItemUiContext.RegisterCurrentItemContext(this.ItemContext);
			this.Highlight(true);
		}

		// Token: 0x0600FFE5 RID: 65509 RVA: 0x002256CB File Offset: 0x002238CB
		public virtual void OnPointerExit([NotNull] PointerEventData eventData)
		{
			this.ItemUiContext.UnregisterCurrentItemContext(this.ItemContext);
			this.Highlight(false);
		}

		// Token: 0x0600FFE6 RID: 65510 RVA: 0x002256E5 File Offset: 0x002238E5
		public void Highlight(bool highlight)
		{
			this.bool_4 = highlight;
			this.UpdateColor();
		}

		// Token: 0x0600FFE7 RID: 65511 RVA: 0x002256F4 File Offset: 0x002238F4
		public void UpdateColor()
		{
			this.ColorPanel.color = ((this.bool_4 || this.HighlightedGlobally) ? this.SelectedColor : this.BackgroundColor);
		}

		// Token: 0x0600FFE8 RID: 65512 RVA: 0x0060CFA0 File Offset: 0x0060B1A0
		public void SetBeingExaminedState(GEventArgs6 activeEvent)
		{
			bool flag = activeEvent.Status == CommandStatus.Begin;
			this.IsBeingExamined.Value = flag;
			this.UpdateRemoveError(true);
			if (flag)
			{
				this.Animator.StartExamination(activeEvent.ExamineTime);
				return;
			}
			this.Animator.StopExamination();
		}

		// Token: 0x0600FFE9 RID: 65513 RVA: 0x0060CFEC File Offset: 0x0060B1EC
		public void SetLoadMagazineStatus(GEventArgs7 activeEvent)
		{
			bool flag = activeEvent.Status == CommandStatus.Begin;
			this.IsBeingLoadedMagazine.Value = flag;
			if (flag)
			{
				this.Animator.StartLoading(activeEvent.LoadTime, activeEvent.LoadCount, 0);
				return;
			}
			this.Animator.StopLoading();
		}

		// Token: 0x0600FFEA RID: 65514 RVA: 0x0060D038 File Offset: 0x0060B238
		public void SetUnloadMagazineStatus(GEventArgs8 activeEvent)
		{
			bool flag = activeEvent.Status == CommandStatus.Begin;
			this.IsBeingUnloadedMagazine.Value = flag;
			if (flag)
			{
				this.Animator.StartLoading(activeEvent.UnloadTime, activeEvent.UnloadCount, activeEvent.StartCount);
				return;
			}
			this.Animator.StopLoading();
		}

		// Token: 0x0600FFEB RID: 65515 RVA: 0x0022571F File Offset: 0x0022391F
		public void SetInventoryCheckMagazineStatus(float time, bool value)
		{
			this.IsBeingLoadedMagazine.Value = value;
			if (value)
			{
				this.Animator.StartLoading(time, 1, 0);
				return;
			}
			this.Animator.StopLoading();
		}

		// Token: 0x0600FFEC RID: 65516 RVA: 0x0022574A File Offset: 0x0022394A
		public void SetLoadAmmoStatus(GEventArgs1 activeEvent)
		{
			this.IsBeingLoadedAmmo.Value = (activeEvent.Status == CommandStatus.Begin);
		}

		// Token: 0x0600FFED RID: 65517 RVA: 0x0060D088 File Offset: 0x0060B288
		public void OnPointerClick(PointerEventData eventData)
		{
			bool flag = eventData.button == PointerEventData.InputButton.Left && eventData.clickCount % 2 == 0;
			this.OnClick(eventData.button, eventData.pressPosition, flag);
			if (this.PropagateClicks && !flag)
			{
				ExecuteEvents.ExecuteHierarchy<IPointerClickHandler>(base.transform.parent.gameObject, eventData, ExecuteEvents.pointerClickHandler);
			}
		}

		// Token: 0x0600FFEE RID: 65518 RVA: 0x0060D0E8 File Offset: 0x0060B2E8
		public virtual void OnClick(PointerEventData.InputButton button, Vector2 position, bool doubleClick)
		{
			if (this.ItemUiContext == null || !this.IsSearched)
			{
				return;
			}
			bool flag = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
			bool flag2 = Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt);
			bool flag3 = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
			ItemInfoInteractionsAbstractClass<EItemInfoButton> newContextInteractions = this.NewContextInteractions;
			switch (button)
			{
			case PointerEventData.InputButton.Left:
			{
				if (!flag && !flag3 && doubleClick)
				{
					bool flag4 = this.ItemController is Player.PlayerInventoryController;
					bool flag5;
					switch (Singleton<SharedGameSettingsClass>.Instance.Game.Settings.ItemQuickUseMode.Value)
					{
					case GClass1085.EItemQuickUseMode.Disabled:
						flag5 = false;
						break;
					case GClass1085.EItemQuickUseMode.InRaidOnly:
						flag5 = flag4;
						break;
					case GClass1085.EItemQuickUseMode.InRaidAndInLobby:
						flag5 = true;
						break;
					default:
						throw new ArgumentOutOfRangeException();
					}
					if ((this.Item is FoodDrinkItemClass || this.Item is MedsItemClass) && flag5)
					{
						if (!newContextInteractions.ExecuteInteraction(EItemInfoButton.Use))
						{
							newContextInteractions.ExecuteInteraction(EItemInfoButton.UseAll);
						}
						return;
					}
					if (newContextInteractions.ExecuteInteraction(this.Item.IsContainer ? EItemInfoButton.Open : EItemInfoButton.Inspect))
					{
						return;
					}
				}
				SimpleTooltip tooltip = this.ItemUiContext.Tooltip;
				if (!flag && !flag3)
				{
					if (flag2)
					{
						newContextInteractions.ExecuteInteraction(EItemInfoButton.Equip);
						if (tooltip != null)
						{
							tooltip.Close();
							return;
						}
					}
					else if (this.IsBeingLoadedMagazine.Value || this.IsBeingUnloadedMagazine.Value)
					{
						this.ItemController.StopProcesses();
					}
					return;
				}
				GStruct153 gstruct = flag ? this.ItemUiContext.QuickFindAppropriatePlace(this.ItemContext, this.ItemController, false, true, true) : this.ItemUiContext.QuickMoveToSortingTable(this.ItemContext, this.ItemController, true);
				if (gstruct.Failed || !this.ItemController.CanExecute(gstruct.Value))
				{
					return;
				}
				GInterface427 ginterface = gstruct.Value as GInterface427;
				if (ginterface != null && ginterface.ItemsDestroyRequired)
				{
					NotificationManagerClass.DisplayWarningNotification(new GClass1583(this.Item, ginterface.ItemsToDestroy).GetLocalizedDescription(), ENotificationDurationType.Default);
					return;
				}
				string itemSound = this.Item.ItemSound;
				this.ItemController.RunNetworkTransaction(gstruct.Value, null);
				if (tooltip != null)
				{
					tooltip.Close();
				}
				Singleton<GUISounds>.Instance.PlayItemSound(itemSound, EInventorySoundType.pickup, false);
				return;
			}
			case PointerEventData.InputButton.Right:
				this.ShowContextMenu(position);
				return;
			case PointerEventData.InputButton.Middle:
				if (!this.ExecuteMiddleClick())
				{
					newContextInteractions.ExecuteInteraction(EItemInfoButton.CheckMagazine);
				}
				return;
			default:
				return;
			}
		}

		// Token: 0x0600FFEF RID: 65519 RVA: 0x0060D370 File Offset: 0x0060B570
		public bool ExecuteMiddleClick()
		{
			if (this.Item.CurrentAddress == null)
			{
				return false;
			}
			ItemInfoInteractionsAbstractClass<EItemInfoButton> newContextInteractions = this.NewContextInteractions;
			return newContextInteractions.ExecuteInteraction(EItemInfoButton.Examine) || newContextInteractions.ExecuteInteraction(EItemInfoButton.Fold) || newContextInteractions.ExecuteInteraction(EItemInfoButton.Unfold) || newContextInteractions.ExecuteInteraction(EItemInfoButton.TurnOn) || newContextInteractions.ExecuteInteraction(EItemInfoButton.TurnOff);
		}

		// Token: 0x0600FFF0 RID: 65520 RVA: 0x00225760 File Offset: 0x00223960
		public void ShowContextMenu(Vector2 position)
		{
			this.ItemUiContext.ShowContextMenu(this.ItemContext, position);
		}

		// Token: 0x0600FFF1 RID: 65521 RVA: 0x0060D3C8 File Offset: 0x0060B5C8
		public virtual void UpdateScale()
		{
			if (!this.MainImage.gameObject.activeSelf)
			{
				return;
			}
			if (this.nullable_0 != null)
			{
				Vector2 sizeDelta = this.MainImage.rectTransform.sizeDelta;
				float num = this.nullable_0.Value.x / sizeDelta.x;
				float num2 = this.nullable_0.Value.y / sizeDelta.y;
				float num3 = (num <= 1f || num2 <= 1f) ? Mathf.Min(num, num2) : 1f;
				this.MainImage.rectTransform.localScale = new Vector3(num3, num3, 1f);
				return;
			}
			this.MainImage.rectTransform.localScale = Vector3.one;
		}

		// Token: 0x0600FFF2 RID: 65522 RVA: 0x00225774 File Offset: 0x00223974
		public virtual void ValidateWishlistView()
		{
		}

		// Token: 0x0600FFF3 RID: 65523 RVA: 0x0060D488 File Offset: 0x0060B688
		public static EBoundItem? GetBindingForItem([CanBeNull] TraderControllerClass itemController, Item item)
		{
			ItemView.Class3356 @class = new ItemView.Class3356();
			@class.item = item;
			InventoryController inventoryController = itemController as InventoryController;
			if (inventoryController == null)
			{
				return null;
			}
			EBoundItem eboundItem;
			Item item2;
			inventoryController.FastAccess.BoundItems.FirstOrDefault(new Func<KeyValuePair<EBoundItem, Item>, bool>(@class.method_0)).Deconstruct(out eboundItem, out item2);
			EBoundItem value = eboundItem;
			if (item2 != null)
			{
				return new EBoundItem?(value);
			}
			@class.address = (@class.item.CurrentAddress as GClass3391);
			if (@class.address == null)
			{
				return null;
			}
			Slot slot;
			inventoryController.FastAccess.BoundCells.FirstOrDefault(new Func<KeyValuePair<EBoundItem, Slot>, bool>(@class.method_1)).Deconstruct(out eboundItem, out slot);
			EBoundItem value2 = eboundItem;
			if (slot != null)
			{
				return new EBoundItem?(value2);
			}
			return null;
		}

		// Token: 0x0600FFF4 RID: 65524 RVA: 0x0060D558 File Offset: 0x0060B758
		public virtual void Kill()
		{
			base.gameObject.SetActive(false);
			if (this.nullable_1 != null)
			{
				this.BorderColor = this.nullable_1.Value;
			}
			this.CompositeDisposable.Dispose();
			this.Animator.Stop();
			Action action = this.action_0;
			if (action != null)
			{
				action();
			}
			this.action_0 = null;
			this.RemoveError.Value = null;
			if (this.DraggedItemView != null)
			{
				this.DraggedItemView.Kill();
				UnityEngine.Object.DestroyImmediate(this.DraggedItemView.gameObject);
				this.DraggedItemView = null;
			}
			if (this.ItemUiContext != null)
			{
				this.ItemUiContext.UnregisterCurrentItemContext(this.ItemContext);
				this.ItemUiContext = null;
			}
			ItemContextAbstractClass itemContext = this.ItemContext;
			if (itemContext != null)
			{
				itemContext.Dispose();
			}
			this.ItemContext = null;
			this.ItemController = null;
			this.ItemOwner = null;
			this.Container = null;
			this.Item = null;
			this.ReturnToPool();
			this.IsKilled = true;
		}

		// Token: 0x0600FFF5 RID: 65525 RVA: 0x00225776 File Offset: 0x00223976
		public void Dispose()
		{
			this.Kill();
		}

		// Token: 0x0600FFF6 RID: 65526 RVA: 0x0060D660 File Offset: 0x0060B860
		public ItemView()
		{
		}

		// Token: 0x0600FFF8 RID: 65528 RVA: 0x002257A0 File Offset: 0x002239A0
		[CompilerGenerated]
		public void method_9()
		{
			this.ItemUiContext.UnregisterView(this.ItemContext);
		}

		// Token: 0x0400C3FC RID: 50172
		protected const int HIGHLIGHT_ALPHA = 50;

		// Token: 0x0400C3FD RID: 50173
		protected const int BACKGROUND_ALPHA = 77;

		// Token: 0x0400C3FE RID: 50174
		private const float float_0 = 0.3f;

		// Token: 0x0400C3FF RID: 50175
		[SerializeField]
		protected ItemViewAnimation Animator;

		// Token: 0x0400C400 RID: 50176
		[SerializeField]
		protected Image MainImage;

		// Token: 0x0400C401 RID: 50177
		[SerializeField]
		protected Image ColorPanel;

		// Token: 0x0400C402 RID: 50178
		[SerializeField]
		protected Image _border;

		// Token: 0x0400C403 RID: 50179
		[SerializeField]
		private GameObject _drainLoader;

		// Token: 0x0400C404 RID: 50180
		[SerializeField]
		private GameObject _iconLoader;

		// Token: 0x0400C405 RID: 50181
		[SerializeField]
		protected CanvasGroup CanvasGroup;

		// Token: 0x0400C406 RID: 50182
		[SerializeField]
		protected GameObject InsuredItemBorder;

		// Token: 0x0400C407 RID: 50183
		[SerializeField]
		private float _mainImageAlpha;

		// Token: 0x0400C408 RID: 50184
		[SerializeField]
		private Image _favoriteImage;

		// Token: 0x0400C409 RID: 50185
		[SerializeField]
		private Image _unFavoriteImage;

		// Token: 0x0400C40A RID: 50186
		[SerializeField]
		protected ItemViewBottomPanel BottomPanel;

		// Token: 0x0400C40B RID: 50187
		public static readonly Color DefaultSelectedColor = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, 77);

		// Token: 0x0400C40C RID: 50188
		protected Color SelectedColor = ItemView.DefaultSelectedColor;

		// Token: 0x0400C40D RID: 50189
		[CompilerGenerated]
		private readonly BindableStateClass<bool> gclass1643_0;

		// Token: 0x0400C40E RID: 50190
		[CompilerGenerated]
		private readonly BindableStateClass<bool> gclass1643_1;

		// Token: 0x0400C40F RID: 50191
		[CompilerGenerated]
		private readonly BindableStateClass<bool> gclass1643_2;

		// Token: 0x0400C410 RID: 50192
		[CompilerGenerated]
		private readonly BindableStateClass<bool> gclass1643_3;

		// Token: 0x0400C411 RID: 50193
		[CompilerGenerated]
		private readonly BindableStateClass<bool> gclass1643_4;

		// Token: 0x0400C412 RID: 50194
		[CompilerGenerated]
		private readonly BindableStateClass<bool> gclass1643_5;

		// Token: 0x0400C413 RID: 50195
		[CompilerGenerated]
		private readonly BindableStateClass<bool> gclass1643_6;

		// Token: 0x0400C414 RID: 50196
		[CompilerGenerated]
		private readonly BindableStateClass<bool> gclass1643_7;

		// Token: 0x0400C415 RID: 50197
		[CompilerGenerated]
		private readonly BindableStateClass<bool> gclass1643_8;

		// Token: 0x0400C416 RID: 50198
		[CompilerGenerated]
		private readonly BindableStateClass<bool> gclass1643_9;

		// Token: 0x0400C417 RID: 50199
		[CompilerGenerated]
		private readonly BindableStateClass<bool> gclass1643_10;

		// Token: 0x0400C418 RID: 50200
		[CompilerGenerated]
		private readonly BindableStateClass<Error> gclass1643_11;

		// Token: 0x0400C419 RID: 50201
		public global::IContainer Container;

		// Token: 0x0400C41A RID: 50202
		private bool bool_3 = true;

		// Token: 0x0400C41B RID: 50203
		[NonSerialized]
		public bool IsConflicting;

		// Token: 0x0400C41C RID: 50204
		protected ItemUiContext ItemUiContext;

		// Token: 0x0400C41D RID: 50205
		private IBindable<bool> ibindable_0;

		// Token: 0x0400C41E RID: 50206
		private IBindable<bool> ibindable_1;

		// Token: 0x0400C41F RID: 50207
		protected IBindable<bool> IsInteractive;

		// Token: 0x0400C420 RID: 50208
		private bool bool_4;

		// Token: 0x0400C421 RID: 50209
		protected bool HighlightedGlobally;

		// Token: 0x0400C422 RID: 50210
		protected bool IsKilled;

		// Token: 0x0400C423 RID: 50211
		protected ItemRotation _itemRotation;

		// Token: 0x0400C424 RID: 50212
		protected Color OriginalBackgroundColor;

		// Token: 0x0400C425 RID: 50213
		protected Color BackgroundColor;

		// Token: 0x0400C426 RID: 50214
		protected TraderControllerClass ItemController;

		// Token: 0x0400C427 RID: 50215
		protected IItemOwner ItemOwner;

		// Token: 0x0400C428 RID: 50216
		protected bool IsTeammateDogtag;

		// Token: 0x0400C429 RID: 50217
		private float float_1;

		// Token: 0x0400C42A RID: 50218
		private RectTransform rectTransform_0;

		// Token: 0x0400C42B RID: 50219
		protected readonly CompositeDisposableClass CompositeDisposable = new CompositeDisposableClass();

		// Token: 0x0400C42C RID: 50220
		private GClass929 gclass929_0;

		// Token: 0x0400C42D RID: 50221
		private Vector2? nullable_0;

		// Token: 0x0400C42E RID: 50222
		private Action action_0;

		// Token: 0x0400C42F RID: 50223
		private PointerEventData pointerEventData_0;

		// Token: 0x0400C430 RID: 50224
		private Color? nullable_1;

		// Token: 0x0400C431 RID: 50225
		[CompilerGenerated]
		private ItemContextAbstractClass itemContextAbstractClass;

		// Token: 0x0400C432 RID: 50226
		[CompilerGenerated]
		private Item item_0;

		// Token: 0x0400C433 RID: 50227
		[CompilerGenerated]
		private DraggedItemView draggedItemView_0;

		// Token: 0x0200377C RID: 14204
		[CompilerGenerated]
		[Serializable]
		public class Class3352
		{
			// Token: 0x06015505 RID: 87301 RVA: 0x0025FCA9 File Offset: 0x0025DEA9
			public bool method_0(bool dragged, bool removed)
			{
				return !dragged && !removed;
			}

			// Token: 0x06015506 RID: 87302 RVA: 0x0025FCB4 File Offset: 0x0025DEB4
			public bool method_1(bool added, bool removed, bool examined, bool loaded)
			{
				return added || removed || examined || loaded;
			}

			// Token: 0x06015507 RID: 87303 RVA: 0x0025FCBE File Offset: 0x0025DEBE
			public bool method_2(bool filtered, bool dragged, bool added, bool drained, bool removed, bool searched, bool loadAmmo)
			{
				return !filtered && !dragged && !added && !drained && !removed && !searched && !loadAmmo;
			}

			// Token: 0x040120CE RID: 73934
			public static readonly ItemView.Class3352 class3352_0 = new ItemView.Class3352();

			// Token: 0x040120CF RID: 73935
			public static Func<bool, bool, bool> func_0;

			// Token: 0x040120D0 RID: 73936
			public static Func<bool, bool, bool, bool, bool> func_1;

			// Token: 0x040120D1 RID: 73937
			public static Func<bool, bool, bool, bool, bool, bool, bool, bool> func_2;
		}

		// Token: 0x0200377D RID: 14205
		[CompilerGenerated]
		public class Class3353
		{
			// Token: 0x06015509 RID: 87305 RVA: 0x0025FCE4 File Offset: 0x0025DEE4
			public float method_0(bool dragDisabled, Error removeError)
			{
				if (!dragDisabled && (removeError == null || removeError is Slot.GClass1576))
				{
					return this.maxAlpha;
				}
				return this.minAlpha;
			}

			// Token: 0x040120D2 RID: 73938
			public float minAlpha;

			// Token: 0x040120D3 RID: 73939
			public float maxAlpha;
		}

		// Token: 0x0200377E RID: 14206
		[CompilerGenerated]
		public class Class3354
		{
			// Token: 0x0601550B RID: 87307 RVA: 0x007128F8 File Offset: 0x00710AF8
			public void method_0()
			{
				this.itemView_0.ItemContext.OnUpdate -= this.itemView_0.UpdateInfo;
				this.itemView_0.ItemContext.OnDragStateChange -= this.itemView_0.method_3;
				this.itemView_0.ItemContext.OnCheckAccept -= this.itemView_0.CheckAcceptHandler;
			}

			// Token: 0x0601550C RID: 87308 RVA: 0x0025FD09 File Offset: 0x0025DF09
			public void method_1(bool drained)
			{
				this.itemView_0._drainLoader.SetActive(drained);
			}

			// Token: 0x0601550D RID: 87309 RVA: 0x0025FD1C File Offset: 0x0025DF1C
			public void method_2(float transparency)
			{
				this.itemView_0.CanvasGroup.alpha = transparency;
			}

			// Token: 0x0601550E RID: 87310 RVA: 0x0025FD2F File Offset: 0x0025DF2F
			public void method_3(bool isInteractive)
			{
				this.itemView_0.CanvasGroup.blocksRaycasts = isInteractive;
			}

			// Token: 0x0601550F RID: 87311 RVA: 0x0025FD42 File Offset: 0x0025DF42
			public void method_4(Item item1)
			{
				this.itemView_0.method_2(item1, this.favoriteContext);
			}

			// Token: 0x040120D4 RID: 73940
			public ItemView itemView_0;

			// Token: 0x040120D5 RID: 73941
			public GInterface436 favoriteContext;
		}

		// Token: 0x0200377F RID: 14207
		[CompilerGenerated]
		public class Class3355
		{
			// Token: 0x06015511 RID: 87313 RVA: 0x0025FD5E File Offset: 0x0025DF5E
			public bool method_0(RepairableComponent subRepairable)
			{
				return this.repairKit.CanRepair(subRepairable.Item);
			}

			// Token: 0x040120D6 RID: 73942
			public RepairKitsItemClass repairKit;
		}

		// Token: 0x02003780 RID: 14208
		[CompilerGenerated]
		public class Class3356
		{
			// Token: 0x06015513 RID: 87315 RVA: 0x0025FD79 File Offset: 0x0025DF79
			public bool method_0(KeyValuePair<EBoundItem, Item> pair)
			{
				return pair.Value == this.item;
			}

			// Token: 0x06015514 RID: 87316 RVA: 0x0025FD8A File Offset: 0x0025DF8A
			public bool method_1(KeyValuePair<EBoundItem, Slot> pair)
			{
				return pair.Value == this.address.Slot;
			}

			// Token: 0x040120D7 RID: 73943
			public Item item;

			// Token: 0x040120D8 RID: 73944
			public GClass3391 address;
		}
	}
}
