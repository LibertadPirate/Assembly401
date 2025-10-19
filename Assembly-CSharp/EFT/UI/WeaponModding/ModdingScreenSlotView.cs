using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.WeaponModding
{
	// Token: 0x02001FD2 RID: 8146
	public class ModdingScreenSlotView : UIElement
	{
		// Token: 0x170029E6 RID: 10726
		// (get) Token: 0x0600FB1C RID: 64284 RVA: 0x002219A5 File Offset: 0x0021FBA5
		// (set) Token: 0x0600FB1D RID: 64285 RVA: 0x002219AD File Offset: 0x0021FBAD
		public Color Color { get; set; }

		// Token: 0x170029E7 RID: 10727
		// (get) Token: 0x0600FB1E RID: 64286 RVA: 0x002219B6 File Offset: 0x0021FBB6
		public bool Boolean_0
		{
			get
			{
				return this.compoundItem_0.MissingVitalParts.Contains(this.slot_0);
			}
		}

		// Token: 0x170029E8 RID: 10728
		// (get) Token: 0x0600FB1F RID: 64287 RVA: 0x002219CE File Offset: 0x0021FBCE
		// (set) Token: 0x0600FB20 RID: 64288 RVA: 0x002219D6 File Offset: 0x0021FBD6
		public EModClass EModClass_0 { get; set; }

		// Token: 0x170029E9 RID: 10729
		// (get) Token: 0x0600FB21 RID: 64289 RVA: 0x002219DF File Offset: 0x0021FBDF
		// (set) Token: 0x0600FB22 RID: 64290 RVA: 0x002219E7 File Offset: 0x0021FBE7
		public string String_0 { get; set; }

		// Token: 0x0600FB23 RID: 64291 RVA: 0x005FAC0C File Offset: 0x005F8E0C
		public void Start()
		{
			this.sprite_1 = CacheResourcesPopAbstractClass.Pop<Sprite>("button_mod_dropdown_close");
			this.sprite_0 = CacheResourcesPopAbstractClass.Pop<Sprite>("button_mod_dropdown_open");
			HoverTrigger orAddComponent = this._tooltipHoverArea.gameObject.GetOrAddComponent<HoverTrigger>();
			orAddComponent.OnHoverStart += this.method_2;
			orAddComponent.OnHoverEnd += this.method_1;
			this._dropDownButton.onClick.AddListener(new UnityAction(this.method_3));
		}

		// Token: 0x0600FB24 RID: 64292 RVA: 0x005FAC88 File Offset: 0x005F8E88
		public void Show(GClass3456 itemContext, GInterface481 moddingScreen, Slot slot, CompoundItem item, DropDownMenu menu, Transform modBone, InventoryController inventoryController, ItemUiContext itemUiContext)
		{
			base.ShowGameObject();
			this.slot_0 = slot;
			this.gclass3456_0 = itemContext.CreateModdingChild(slot.ParentItem, slot);
			this.UI.AddDisposable<GClass3456>(this.gclass3456_0);
			this.dropDownMenu_0 = menu;
			this.inventoryController_0 = inventoryController;
			this.transform_0 = modBone;
			this.ginterface481_0 = moddingScreen;
			this.compoundItem_0 = item;
			this.itemUiContext_0 = itemUiContext;
			this.simpleTooltip_0 = this.itemUiContext_0.Tooltip;
			this.dropDownMenu_0.OnMenuOpen += this.method_5;
			this.dropDownMenu_0.OnMenuClosed += this.method_4;
			this._lineRenderer.useWorldSpace = true;
			EWeaponModType modType = EWeaponModType.mod_tactical;
			try
			{
				modType = (EWeaponModType)Enum.Parse(typeof(EWeaponModType), slot.ID);
			}
			catch
			{
			}
			this.EModClass_0 = (this.compoundItem_0.VitalParts.Contains(this.slot_0) ? EModClass.Master : ItemViewFactory.GetSlotModClass(modType));
			bool flag = this.EModClass_0 == EModClass.Gear || this.EModClass_0 == EModClass.Master;
			this._boneNamePanel.gameObject.SetActive(flag);
			if (flag)
			{
				this.String_0 = ItemViewFactory.GetModSlotName(modType).Localized(null).ToUpper();
				this._boneName.text = this.String_0;
			}
			this.method_8(slot);
			Item containedItem = slot.ContainedItem;
			if (containedItem == null)
			{
				EmptyItemView emptyItemView = UnityEngine.Object.Instantiate<EmptyItemView>(this._emptyItemViewTemplate, this._moddingItemContainer, false);
				emptyItemView.Show(this.gclass3456_0);
				emptyItemView.Interactable = false;
				this.UI.AddDisposable<EmptyItemView>(emptyItemView);
			}
			else
			{
				this.method_0(this.gclass3456_0, containedItem, this.inventoryController_0, this._moddingItemContainer);
			}
			this.method_7();
			this.SetLockedStatus(item.VitalParts.Contains(slot) && this.inventoryController_0.IsItemEquipped(item));
			this._lockedFade.gameObject.SetActive(slot.Locked);
			this._lockedBlockCanvasGroup.interactable = !slot.Locked;
		}

		// Token: 0x0600FB25 RID: 64293 RVA: 0x005FAEA0 File Offset: 0x005F90A0
		public void method_0(GClass3455 itemContext, Item item, TraderControllerClass itemController, Transform container)
		{
			ModdingScreenSlotView.Class3267 @class = new ModdingScreenSlotView.Class3267();
			@class.itemView = this.itemUiContext_0.CreateItemView(item, itemContext, ItemRotation.Horizontal, itemController, null, null, null, false, false);
			Transform transform = @class.itemView.transform;
			transform.localPosition = Vector3.zero;
			transform.rotation = Quaternion.identity;
			transform.localScale = Vector3.one;
			transform.SetParent(container, false);
			this.UI.AddDisposable(new Action(@class.method_0));
		}

		// Token: 0x0600FB26 RID: 64294 RVA: 0x005FAF18 File Offset: 0x005F9118
		public void method_1(PointerEventData pointerData)
		{
			if (this.bool_0)
			{
				this.simpleTooltip_0.Close();
				return;
			}
			if (!this.dropDownMenu_0.Open || this.gclass3456_0 != this.dropDownMenu_0.ItemContext)
			{
				this._dropDownButton.gameObject.SetActive(false);
			}
			this.ginterface481_0.HideModHighlight(true);
		}

		// Token: 0x0600FB27 RID: 64295 RVA: 0x005FAF78 File Offset: 0x005F9178
		public void method_2(PointerEventData pointerData)
		{
			GClass3391 gclass = this.compoundItem_0.CurrentAddress as GClass3391;
			if (gclass != null && gclass.Slot.Locked)
			{
				return;
			}
			if (this.bool_0)
			{
				this.simpleTooltip_0.Show("Vital mod weapon in hands".Localized(null), null, 0f, null);
				return;
			}
			this._dropDownButton.gameObject.SetActive(true);
			this.ginterface481_0.HighlightMod(this.transform_0, this.Color, true);
			base.transform.SetAsLastSibling();
		}

		// Token: 0x0600FB28 RID: 64296 RVA: 0x005FB014 File Offset: 0x005F9214
		public void method_3()
		{
			if (this.dropDownMenu_0.Open)
			{
				this.dropDownMenu_0.Close();
				if (this.gclass3456_0 == this.dropDownMenu_0.ItemContext)
				{
					return;
				}
			}
			this.dropDownMenu_0.Show(this.gclass3456_0, this, this.inventoryController_0);
		}

		// Token: 0x0600FB29 RID: 64297 RVA: 0x005FB068 File Offset: 0x005F9268
		public void SetLockedStatus(bool locked)
		{
			this.bool_0 = locked;
			this._canvasGroup.alpha = (this.bool_0 ? 0.3f : 1f);
			this._canvasGroup.blocksRaycasts = !this.bool_0;
			this._canvasGroup.interactable = !this.bool_0;
		}

		// Token: 0x0600FB2A RID: 64298 RVA: 0x002219F0 File Offset: 0x0021FBF0
		public void method_4(ModdingScreenSlotView slotView)
		{
			if (slotView != this)
			{
				return;
			}
			this.method_6(false);
		}

		// Token: 0x0600FB2B RID: 64299 RVA: 0x00221A03 File Offset: 0x0021FC03
		public void method_5(ModdingScreenSlotView slotView)
		{
			this.method_6(slotView == this);
			if (slotView != this)
			{
				this._dropDownButton.gameObject.SetActive(false);
			}
		}

		// Token: 0x0600FB2C RID: 64300 RVA: 0x00221A2C File Offset: 0x0021FC2C
		public void method_6(bool isOpen)
		{
			this._dropDownButton.image.sprite = (isOpen ? this.sprite_0 : this.sprite_1);
		}

		// Token: 0x0600FB2D RID: 64301 RVA: 0x005FB0C4 File Offset: 0x005F92C4
		public void method_7()
		{
			switch (this.EModClass_0)
			{
			case EModClass.Functional:
				this.Color = (this.Boolean_0 ? new Color32(214, 53, 53, byte.MaxValue) : new Color32(242, 242, 242, byte.MaxValue));
				break;
			case EModClass.Master:
				this.Color = (this.Boolean_0 ? new Color32(214, 53, 53, byte.MaxValue) : new Color32(16, 93, 165, byte.MaxValue));
				break;
			case EModClass.Gear:
				this.Color = (this.Boolean_0 ? new Color32(214, 53, 53, byte.MaxValue) : new Color32(167, 249, 142, byte.MaxValue));
				break;
			}
			this._boneNameBackground.color = (this.Boolean_0 ? new Color32(179, 27, 27, 220) : Color.black);
			this._boneName.color = (this.Boolean_0 ? Color.black : Color.white);
			this._lineRenderer.startColor = this.Color;
			this._lineRenderer.endColor = this.Color;
			string str = "";
			switch (this.EModClass_0)
			{
			case EModClass.None:
			case EModClass.All:
			case EModClass.Auxiliary:
				goto IL_1EB;
			case EModClass.Functional:
				str = ((this.slot_0.ContainedItem != null) ? "icon_mod_tactical_big_installed" : "icon_mod_tactical_big_nomod");
				goto IL_1EB;
			case EModClass.Master:
				str = ((this.slot_0.ContainedItem != null) ? "icon_mod_vital_big_installed" : "icon_mod_vital_big_nomod");
				goto IL_1EB;
			case EModClass.Gear:
				str = ((this.slot_0.ContainedItem != null) ? "icon_mod_gear_big_installed" : "icon_mod_gear_big_nomod");
				goto IL_1EB;
			}
			throw new ArgumentOutOfRangeException();
			IL_1EB:
			this._boneIcon.sprite = CacheResourcesPopAbstractClass.Pop<Sprite>("Modding Screen Icons/" + str);
			this._boneIcon.SetNativeSize();
		}

		// Token: 0x0600FB2E RID: 64302 RVA: 0x005FB2E4 File Offset: 0x005F94E4
		public void CheckVisibility(EModClass visibleClasses)
		{
			bool flag = (visibleClasses & this.EModClass_0) > EModClass.None;
			base.gameObject.SetActive(flag);
			if (!flag && this.dropDownMenu_0.Open)
			{
				if (this.dropDownMenu_0.Open)
				{
					this.dropDownMenu_0.Close();
				}
				this._dropDownButton.gameObject.SetActive(false);
				return;
			}
		}

		// Token: 0x0600FB2F RID: 64303 RVA: 0x005FB344 File Offset: 0x005F9544
		public void SetBoneScreenPosition(Vector2 boneScreenPosition)
		{
			this._boneIcon.rectTransform.anchoredPosition = boneScreenPosition;
			Vector3 position = this.ginterface481_0.ScreenToWorldPoint(this._boneIcon.transform.TransformPoint(Vector3.zero));
			position.z += 1f;
			this._lineRenderer.SetPosition(0, position);
		}

		// Token: 0x0600FB30 RID: 64304 RVA: 0x005FB3A0 File Offset: 0x005F95A0
		public void SetSlotScreenPosition(Vector2 slotScreenPosition)
		{
			this._slotCircleIcon.anchoredPosition = slotScreenPosition;
			Vector3 position = this.ginterface481_0.ScreenToWorldPoint(this._slotCircleIcon.transform.TransformPoint(Vector3.zero));
			position.z += 1f;
			this._lineRenderer.SetPosition(1, position);
		}

		// Token: 0x0600FB31 RID: 64305 RVA: 0x00221A4F File Offset: 0x0021FC4F
		public void SetDebugValue(string debugValue)
		{
			this.DebugText.text = debugValue;
		}

		// Token: 0x0600FB32 RID: 64306 RVA: 0x005FB3F8 File Offset: 0x005F95F8
		public void method_8(Slot slot)
		{
			ModdingScreenSlotView.Class3268 @class = new ModdingScreenSlotView.Class3268();
			MongoID[] filters = slot.Filters.SelectMany(new Func<ItemFilter, IEnumerable<MongoID>>(ModdingScreenSlotView.Class3266.class3266_0.method_0)).ToArray<MongoID>();
			MongoID[] filters2 = slot.Filters.Where(new Func<ItemFilter, bool>(ModdingScreenSlotView.Class3266.class3266_0.method_1)).SelectMany(new Func<ItemFilter, IEnumerable<MongoID>>(ModdingScreenSlotView.Class3266.class3266_0.method_2)).ToArray<MongoID>();
			ItemFactoryClass instance = Singleton<ItemFactoryClass>.Instance;
			IEnumerable<Type> filterTypes = instance.GetFilterTypes(filters);
			@class.excludeTypes = instance.GetFilterTypes(filters2);
			foreach (Sprite sprite in filterTypes.Where(new Func<Type, bool>(@class.method_0)).Select(new Func<Type, Sprite>(ItemViewFactory.LoadModIconSprite)).Where(new Func<Sprite, bool>(ModdingScreenSlotView.Class3266.class3266_0.method_3)).Distinct<Sprite>())
			{
				Image image = UnityEngine.Object.Instantiate<Image>(CacheResourcesPopAbstractClass.Pop<Image>("Prefabs/UGUI/filter_icon"), this._filtersContainer, false);
				image.sprite = sprite;
				image.SetNativeSize();
			}
		}

		// Token: 0x0600FB33 RID: 64307 RVA: 0x005FB554 File Offset: 0x005F9754
		public void method_9()
		{
			for (int i = this._filtersContainer.childCount - 1; i >= 0; i--)
			{
				UnityEngine.Object.DestroyImmediate(this._filtersContainer.GetChild(i).gameObject);
			}
		}

		// Token: 0x0600FB34 RID: 64308 RVA: 0x00221A5D File Offset: 0x0021FC5D
		public override void Close()
		{
			this.method_9();
			this.dropDownMenu_0.OnMenuOpen -= this.method_5;
			this.dropDownMenu_0.OnMenuClosed -= this.method_4;
			base.Close();
		}

		// Token: 0x0400C112 RID: 49426
		[SerializeField]
		private Transform _filtersContainer;

		// Token: 0x0400C113 RID: 49427
		[SerializeField]
		private Image _boneIcon;

		// Token: 0x0400C114 RID: 49428
		[SerializeField]
		private RectTransform _slotCircleIcon;

		// Token: 0x0400C115 RID: 49429
		[SerializeField]
		private LineRenderer _lineRenderer;

		// Token: 0x0400C116 RID: 49430
		[SerializeField]
		private GameObject _boneNamePanel;

		// Token: 0x0400C117 RID: 49431
		[SerializeField]
		private TextMeshProUGUI _boneName;

		// Token: 0x0400C118 RID: 49432
		[SerializeField]
		private CanvasGroup _lockedBlockCanvasGroup;

		// Token: 0x0400C119 RID: 49433
		[SerializeField]
		private Transform _lockedFade;

		// Token: 0x0400C11A RID: 49434
		[SerializeField]
		private Image _boneNameBackground;

		// Token: 0x0400C11B RID: 49435
		[SerializeField]
		private Button _dropDownButton;

		// Token: 0x0400C11C RID: 49436
		[SerializeField]
		private RectTransform _tooltipHoverArea;

		// Token: 0x0400C11D RID: 49437
		[SerializeField]
		private RectTransform _moddingItemContainer;

		// Token: 0x0400C11E RID: 49438
		[SerializeField]
		private CanvasGroup _canvasGroup;

		// Token: 0x0400C11F RID: 49439
		[SerializeField]
		private EmptyItemView _emptyItemViewTemplate;

		// Token: 0x0400C120 RID: 49440
		public RectTransform MenuAnchor;

		// Token: 0x0400C121 RID: 49441
		public TextMeshProUGUI DebugText;

		// Token: 0x0400C122 RID: 49442
		private CompoundItem compoundItem_0;

		// Token: 0x0400C123 RID: 49443
		private DropDownMenu dropDownMenu_0;

		// Token: 0x0400C124 RID: 49444
		private InventoryController inventoryController_0;

		// Token: 0x0400C125 RID: 49445
		private Transform transform_0;

		// Token: 0x0400C126 RID: 49446
		private GInterface481 ginterface481_0;

		// Token: 0x0400C127 RID: 49447
		private SimpleTooltip simpleTooltip_0;

		// Token: 0x0400C128 RID: 49448
		private bool bool_0;

		// Token: 0x0400C129 RID: 49449
		private Sprite sprite_0;

		// Token: 0x0400C12A RID: 49450
		private Sprite sprite_1;

		// Token: 0x0400C12B RID: 49451
		private ItemUiContext itemUiContext_0;

		// Token: 0x0400C12C RID: 49452
		private GClass3456 gclass3456_0;

		// Token: 0x0400C12D RID: 49453
		private Slot slot_0;

		// Token: 0x0400C12E RID: 49454
		[CompilerGenerated]
		private Color color_0;

		// Token: 0x0400C12F RID: 49455
		[CompilerGenerated]
		private EModClass emodClass_0;

		// Token: 0x0400C130 RID: 49456
		[CompilerGenerated]
		private string string_0;

		// Token: 0x020036FD RID: 14077
		[CompilerGenerated]
		[Serializable]
		public class Class3266
		{
			// Token: 0x0601536C RID: 86892 RVA: 0x0025E7E1 File Offset: 0x0025C9E1
			public IEnumerable<MongoID> method_0(ItemFilter x)
			{
				return x.Filter;
			}

			// Token: 0x0601536D RID: 86893 RVA: 0x0025E7E9 File Offset: 0x0025C9E9
			public bool method_1(ItemFilter f)
			{
				return f.ExcludedFilter != null;
			}

			// Token: 0x0601536E RID: 86894 RVA: 0x0025E7F4 File Offset: 0x0025C9F4
			public IEnumerable<MongoID> method_2(ItemFilter x)
			{
				return x.ExcludedFilter;
			}

			// Token: 0x0601536F RID: 86895 RVA: 0x0025E7FC File Offset: 0x0025C9FC
			public bool method_3(Sprite sprite)
			{
				return sprite != null;
			}

			// Token: 0x04011F13 RID: 73491
			public static readonly ModdingScreenSlotView.Class3266 class3266_0 = new ModdingScreenSlotView.Class3266();

			// Token: 0x04011F14 RID: 73492
			public static Func<ItemFilter, IEnumerable<MongoID>> func_0;

			// Token: 0x04011F15 RID: 73493
			public static Func<ItemFilter, bool> func_1;

			// Token: 0x04011F16 RID: 73494
			public static Func<ItemFilter, IEnumerable<MongoID>> func_2;

			// Token: 0x04011F17 RID: 73495
			public static Func<Sprite, bool> func_3;
		}

		// Token: 0x020036FE RID: 14078
		[CompilerGenerated]
		public class Class3267
		{
			// Token: 0x06015371 RID: 86897 RVA: 0x0025E80D File Offset: 0x0025CA0D
			public void method_0()
			{
				this.itemView.Kill();
			}

			// Token: 0x04011F18 RID: 73496
			public ItemView itemView;
		}

		// Token: 0x020036FF RID: 14079
		[CompilerGenerated]
		public class Class3268
		{
			// Token: 0x06015373 RID: 86899 RVA: 0x0070E520 File Offset: 0x0070C720
			public bool method_0(Type t)
			{
				ModdingScreenSlotView.Class3269 @class = new ModdingScreenSlotView.Class3269();
				@class.t = t;
				return this.excludeTypes.All(new Func<Type, bool>(@class.method_0));
			}

			// Token: 0x04011F19 RID: 73497
			public IEnumerable<Type> excludeTypes;
		}

		// Token: 0x02003700 RID: 14080
		[CompilerGenerated]
		public class Class3269
		{
			// Token: 0x06015375 RID: 86901 RVA: 0x0025E82A File Offset: 0x0025CA2A
			public bool method_0(Type excludeType)
			{
				return excludeType != this.t;
			}

			// Token: 0x04011F1A RID: 73498
			public Type t;
		}
	}
}
