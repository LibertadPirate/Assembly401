using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.DragAndDrop
{
	// Token: 0x0200200C RID: 8204
	public class ModSlotView : SlotView, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		// Token: 0x0600FE49 RID: 65097 RVA: 0x00606890 File Offset: 0x00604A90
		public void SetLocked(KeyValuePair<EModLockedState, ModSlotView.GStruct448> lockedState, Slot slot, Item item)
		{
			this.gstruct448_0 = lockedState.Value;
			this.SetActiveCamora(item, lockedState.Key);
			switch (lockedState.Key)
			{
			case EModLockedState.Unlocked:
				this.method_12(false);
				this.method_13(false, slot);
				return;
			case EModLockedState.TraderLock:
			case EModLockedState.RaidLock:
				this.method_13(true, slot);
				return;
			case EModLockedState.ChamberUnchecked:
				this.method_12(true);
				this.method_13(true, slot);
				this.SlotBackImage.gameObject.SetActive(true);
				this._slotName.gameObject.SetActive(true);
				if (this.itemView_0 != null)
				{
					this.itemView_0.gameObject.SetActive(false);
					return;
				}
				return;
			default:
				throw new ArgumentOutOfRangeException("lockedState", lockedState, null);
			}
		}

		// Token: 0x0600FE4A RID: 65098 RVA: 0x00606954 File Offset: 0x00604B54
		public void SetActiveCamora(Item item, EModLockedState lockedState)
		{
			Weapon weapon = item as Weapon;
			if (!(weapon is RevolverItemClass))
			{
				this.ActiveCamoraImage.gameObject.SetActive(false);
				return;
			}
			CylinderMagazineItemClass cylinderMagazineItemClass = weapon.GetCurrentMagazine() as CylinderMagazineItemClass;
			bool active = cylinderMagazineItemClass != null && base.Slot == cylinderMagazineItemClass.GetActiveCamoraSlot(GClass2340.InRaid);
			this.ActiveCamoraImage.gameObject.SetActive(active);
			this.ActiveCamoraImage.transform.SetAsLastSibling();
		}

		// Token: 0x0600FE4B RID: 65099 RVA: 0x006069CC File Offset: 0x00604BCC
		public void method_12(bool value)
		{
			if (this._uncheckedChamberSprite == null)
			{
				return;
			}
			if (value)
			{
				this.SlotBackImage.sprite = this._uncheckedChamberSprite;
			}
			else if (this.CachedSprite != null)
			{
				this.SlotBackImage.sprite = this.CachedSprite;
			}
			this.SlotBackImage.SetNativeSize();
		}

		// Token: 0x0600FE4C RID: 65100 RVA: 0x00606A28 File Offset: 0x00604C28
		public void method_13(bool locked, Slot slot)
		{
			this.bool_1 = locked;
			float num = 0.5f;
			float num2 = 1f;
			float alpha = this.bool_1 ? num : num2;
			this._canvasGroup.alpha = alpha;
			this._canvasGroup.blocksRaycasts = !this.bool_1;
			this._canvasGroup.interactable = !this.bool_1;
		}

		// Token: 0x0600FE4D RID: 65101 RVA: 0x00606A8C File Offset: 0x00604C8C
		public override ItemView CreateItemViewKernel(Item item, IItemOwner itemOwner)
		{
			return this.ItemUiContext.CreateItemView(item, base.ParentItemContext, ItemRotation.Horizontal, this.ItemController, itemOwner, null, null, true, false);
		}

		// Token: 0x0600FE4E RID: 65102 RVA: 0x00606AB8 File Offset: 0x00604CB8
		public void Show(Slot slot, ItemContextAbstractClass parentItemContext, TraderControllerClass inventoryController, ItemUiContext itemUiContext)
		{
			Sprite sprite = (parentItemContext.Item is LauncherItemClass) ? CacheResourcesPopAbstractClass.Pop<Sprite>("Slots/grenade_patron_in_weapon") : CacheResourcesPopAbstractClass.Pop<Sprite>("Slots/" + slot.Name);
			if (sprite == null && slot is GClass3125)
			{
				sprite = CacheResourcesPopAbstractClass.Pop<Sprite>("Slots/armor_plate");
			}
			if (sprite == null)
			{
				Debug.LogError("Icon " + slot.ID + " is null, trying to find: " + slot.Name);
			}
			else
			{
				base.SetSlotBackImage(sprite);
			}
			bool flag = slot.ContainedItem == null;
			this._slotName.text = slot.Name.Localized(null).ToUpper();
			this._slotName.gameObject.SetActive(flag);
			if (flag)
			{
				this.method_14(slot);
			}
			this.Show(slot, parentItemContext, inventoryController, itemUiContext, null, null, false);
		}

		// Token: 0x0600FE4F RID: 65103 RVA: 0x00224101 File Offset: 0x00222301
		public override void SetupItemView(Item item)
		{
			base.ScaleItem(((RectTransform)base.transform).sizeDelta);
			base.SetSlotGraphics(true, false);
			this.FullBorder.transform.SetAsLastSibling();
		}

		// Token: 0x0600FE50 RID: 65104 RVA: 0x00606B94 File Offset: 0x00604D94
		public void method_14(Slot slot)
		{
			ModSlotView.Class3339 @class = new ModSlotView.Class3339();
			MongoID[] filters = slot.Filters.SelectMany(new Func<ItemFilter, IEnumerable<MongoID>>(ModSlotView.Class3338.class3338_0.method_0)).ToArray<MongoID>();
			MongoID[] filters2 = slot.Filters.Where(new Func<ItemFilter, bool>(ModSlotView.Class3338.class3338_0.method_1)).SelectMany(new Func<ItemFilter, IEnumerable<MongoID>>(ModSlotView.Class3338.class3338_0.method_2)).ToArray<MongoID>();
			ItemFactoryClass instance = Singleton<ItemFactoryClass>.Instance;
			IEnumerable<Type> filterTypes = instance.GetFilterTypes(filters);
			@class.excludeTypes = instance.GetFilterTypes(filters2);
			foreach (Sprite sprite in filterTypes.Where(new Func<Type, bool>(@class.method_0)).Select(new Func<Type, Sprite>(ItemViewFactory.LoadModIconSprite)).Where(new Func<Sprite, bool>(ModSlotView.Class3338.class3338_0.method_3)).Distinct<Sprite>())
			{
				Image image = UnityEngine.Object.Instantiate<Image>(CacheResourcesPopAbstractClass.Pop<Image>("Prefabs/UGUI/filter_icon"), this._filtersGroup, false);
				image.sprite = sprite;
				image.SetNativeSize();
			}
		}

		// Token: 0x0600FE51 RID: 65105 RVA: 0x00606CF0 File Offset: 0x00604EF0
		public void OnPointerEnter([NotNull] PointerEventData eventData)
		{
			GClass3125 armorSlot;
			ArmorPlateItemClass armorPlate;
			if (this.method_15(out armorSlot, out armorPlate))
			{
				this.ItemUiContext.Tooltip.Show(GClass3132.FormatArmorPlateTooltip(armorPlate, armorSlot, this.gstruct448_0.Error), null, 0.6f, null);
				return;
			}
			string text = this.gstruct448_0.ToString();
			if (!this.bool_1)
			{
				return;
			}
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			this.ItemUiContext.Tooltip.Show(text, null, 0.6f, null);
		}

		// Token: 0x0600FE52 RID: 65106 RVA: 0x00606D94 File Offset: 0x00604F94
		public bool method_15(out GClass3125 outArmorSlot, out ArmorPlateItemClass outArmorPlate)
		{
			outArmorSlot = null;
			outArmorPlate = null;
			GClass3125 gclass = base.Slot as GClass3125;
			if (gclass == null)
			{
				return false;
			}
			if (!gclass.Items.Any<Item>())
			{
				return false;
			}
			ArmorPlateItemClass armorPlateItemClass = gclass.Items.First<Item>() as ArmorPlateItemClass;
			if (armorPlateItemClass == null)
			{
				return false;
			}
			outArmorPlate = armorPlateItemClass;
			outArmorSlot = gclass;
			return true;
		}

		// Token: 0x0600FE53 RID: 65107 RVA: 0x00224131 File Offset: 0x00222331
		public void OnPointerExit([NotNull] PointerEventData eventData)
		{
			this.ItemUiContext.Tooltip.Close();
		}

		// Token: 0x0400C34E RID: 49998
		[SerializeField]
		private CanvasGroup _canvasGroup;

		// Token: 0x0400C34F RID: 49999
		[SerializeField]
		private TextMeshProUGUI _slotName;

		// Token: 0x0400C350 RID: 50000
		[SerializeField]
		private RectTransform _filtersGroup;

		// Token: 0x0400C351 RID: 50001
		[SerializeField]
		private Sprite _uncheckedChamberSprite;

		// Token: 0x0400C352 RID: 50002
		private ModSlotView.GStruct448 gstruct448_0;

		// Token: 0x0400C353 RID: 50003
		private bool bool_1;

		// Token: 0x02003766 RID: 14182
		public struct GStruct448
		{
			// Token: 0x060154BD RID: 87229 RVA: 0x0025F8EA File Offset: 0x0025DAEA
			public override string ToString()
			{
				if (this.Error == null)
				{
					this.Error = string.Empty;
				}
				if (this.ItemName == null)
				{
					this.ItemName = string.Empty;
				}
				return this.Error + "\n\n" + this.ItemName;
			}

			// Token: 0x04012085 RID: 73861
			public string Error;

			// Token: 0x04012086 RID: 73862
			public string ItemName;
		}

		// Token: 0x02003767 RID: 14183
		[CompilerGenerated]
		[Serializable]
		public class Class3338
		{
			// Token: 0x060154C0 RID: 87232 RVA: 0x0025F93C File Offset: 0x0025DB3C
			public IEnumerable<MongoID> method_0(ItemFilter x)
			{
				return x.Filter;
			}

			// Token: 0x060154C1 RID: 87233 RVA: 0x0025F944 File Offset: 0x0025DB44
			public bool method_1(ItemFilter x)
			{
				return x.ExcludedFilter != null;
			}

			// Token: 0x060154C2 RID: 87234 RVA: 0x0025F94F File Offset: 0x0025DB4F
			public IEnumerable<MongoID> method_2(ItemFilter x)
			{
				return x.ExcludedFilter;
			}

			// Token: 0x060154C3 RID: 87235 RVA: 0x0025F957 File Offset: 0x0025DB57
			public bool method_3(Sprite sprite)
			{
				return sprite != null;
			}

			// Token: 0x04012087 RID: 73863
			public static readonly ModSlotView.Class3338 class3338_0 = new ModSlotView.Class3338();

			// Token: 0x04012088 RID: 73864
			public static Func<ItemFilter, IEnumerable<MongoID>> func_0;

			// Token: 0x04012089 RID: 73865
			public static Func<ItemFilter, bool> func_1;

			// Token: 0x0401208A RID: 73866
			public static Func<ItemFilter, IEnumerable<MongoID>> func_2;

			// Token: 0x0401208B RID: 73867
			public static Func<Sprite, bool> func_3;
		}

		// Token: 0x02003768 RID: 14184
		[CompilerGenerated]
		public class Class3339
		{
			// Token: 0x060154C5 RID: 87237 RVA: 0x00711BF4 File Offset: 0x0070FDF4
			public bool method_0(Type t)
			{
				ModSlotView.Class3340 @class = new ModSlotView.Class3340();
				@class.t = t;
				return this.excludeTypes.All(new Func<Type, bool>(@class.method_0));
			}

			// Token: 0x0401208C RID: 73868
			public IEnumerable<Type> excludeTypes;
		}

		// Token: 0x02003769 RID: 14185
		[CompilerGenerated]
		public class Class3340
		{
			// Token: 0x060154C7 RID: 87239 RVA: 0x0025F970 File Offset: 0x0025DB70
			public bool method_0(Type excludedType)
			{
				return excludedType != this.t;
			}

			// Token: 0x0401208D RID: 73869
			public Type t;
		}
	}
}
