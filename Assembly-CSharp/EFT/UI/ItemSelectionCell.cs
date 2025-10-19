using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.HandBook;
using EFT.Hideout;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001E05 RID: 7685
	public class ItemSelectionCell : UIElement
	{
		// Token: 0x17002844 RID: 10308
		// (get) Token: 0x0600EBAD RID: 60333 RVA: 0x00215870 File Offset: 0x00213A70
		public virtual EContextPriorDirection Direction
		{
			get
			{
				return this._contextPriorDirection;
			}
		}

		// Token: 0x17002845 RID: 10309
		// (get) Token: 0x0600EBAE RID: 60334 RVA: 0x00215878 File Offset: 0x00213A78
		public virtual IEnumerable<Item> AvailableItems
		{
			get
			{
				return Singleton<HideoutClass>.Instance.GetAvailableItemsByFilter<Item>(this.ienumerable_0, new Func<Item, bool>(ItemSelectionCell.Class2861.class2861_0.method_0), false);
			}
		}

		// Token: 0x17002846 RID: 10310
		// (get) Token: 0x0600EBAF RID: 60335 RVA: 0x002158AA File Offset: 0x00213AAA
		// (set) Token: 0x0600EBB0 RID: 60336 RVA: 0x002158B2 File Offset: 0x00213AB2
		public IEnumerable<MongoID> SelectingItems
		{
			get
			{
				return this.ienumerable_0;
			}
			set
			{
				this.ienumerable_0 = value;
			}
		}

		// Token: 0x17002847 RID: 10311
		// (get) Token: 0x0600EBB1 RID: 60337 RVA: 0x002158BB File Offset: 0x00213ABB
		public Button DropdownButton
		{
			get
			{
				return this._dropdownButton;
			}
		}

		// Token: 0x0600EBB2 RID: 60338 RVA: 0x002158C3 File Offset: 0x00213AC3
		public virtual void Awake()
		{
			this._dropdownButton.onClick.AddListener(new UnityAction(this.method_2));
			this.bool_0 = false;
		}

		// Token: 0x0600EBB3 RID: 60339 RVA: 0x002158E8 File Offset: 0x00213AE8
		public void Show([CanBeNull] Item currentSelectedItem, ItemSelectionCell.GInterface478 selectionHandler)
		{
			this.Show(currentSelectedItem, new Func<Item, bool>(selectionHandler.CanSelect), new Action<Item>(selectionHandler.ItemSelectionHandler));
			this.func_1 = new Func<IEnumerable<Item>>(selectionHandler.GetAvailableItems);
		}

		// Token: 0x0600EBB4 RID: 60340 RVA: 0x0021591E File Offset: 0x00213B1E
		public void Show([CanBeNull] Item currentSelectedItem, Func<Item, bool> selectionChecker, Action<Item> selectionHandler)
		{
			base.ShowGameObject();
			this.func_0 = selectionChecker;
			this.action_0 = selectionHandler;
			this.func_1 = new Func<IEnumerable<Item>>(this.method_4);
			this.itemUiContext_0 = ItemUiContext.Instance;
			this.SetItem(currentSelectedItem);
		}

		// Token: 0x0600EBB5 RID: 60341 RVA: 0x00215958 File Offset: 0x00213B58
		public void Show([CanBeNull] Item currentSelectedItem, Func<Item, bool> selectionChecker, Action<Item> selectionHandler, IEnumerable<MongoID> filter)
		{
			this.SelectingItems = filter;
			this.Show(currentSelectedItem, selectionChecker, selectionHandler);
		}

		// Token: 0x0600EBB6 RID: 60342 RVA: 0x0021596B File Offset: 0x00213B6B
		public virtual void SetItem(Item item)
		{
			this.CurrentItem = item;
			this.method_1(item);
		}

		// Token: 0x0600EBB7 RID: 60343 RVA: 0x0021597B File Offset: 0x00213B7B
		public virtual void SetItemsSetAbility(bool canSet)
		{
			this._dropdownButton.interactable = canSet;
		}

		// Token: 0x0600EBB8 RID: 60344 RVA: 0x00215989 File Offset: 0x00213B89
		public void method_0(Item item)
		{
			if (item == this.CurrentItem)
			{
				return;
			}
			if (this.action_0 == null)
			{
				return;
			}
			if (!this.func_0(this.CurrentItem))
			{
				return;
			}
			this.SetItem(item);
			this.action_0(item);
		}

		// Token: 0x0600EBB9 RID: 60345 RVA: 0x005BEF18 File Offset: 0x005BD118
		public void method_1([CanBeNull] Item item)
		{
			if (this._selectedItemIcon.gameObject.activeSelf)
			{
				this._selectedItemIcon.Close();
			}
			MongoID? mongoID = (item != null) ? new MongoID?(item.TemplateId) : null;
			MongoID? mongoID2 = mongoID;
			if (!string.IsNullOrEmpty((mongoID2 != null) ? mongoID2.GetValueOrDefault() : null))
			{
				EntityIcon selectedItemIcon = this._selectedItemIcon;
				ItemFactoryClass instance = Singleton<ItemFactoryClass>.Instance;
				mongoID2 = mongoID;
				selectedItemIcon.Show(instance.GetPresetItem((mongoID2 != null) ? mongoID2.GetValueOrDefault() : null));
			}
			this._emptyIcon.SetActive(item == null);
		}

		// Token: 0x0600EBBA RID: 60346 RVA: 0x005BEFBC File Offset: 0x005BD1BC
		public void method_2()
		{
			ItemSelectionCell.Struct1045 @struct;
			@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
			@struct.itemSelectionCell_0 = this;
			@struct.int_0 = -1;
			@struct.asyncVoidMethodBuilder_0.Start<ItemSelectionCell.Struct1045>(ref @struct);
		}

		// Token: 0x0600EBBB RID: 60347 RVA: 0x002159C5 File Offset: 0x00213BC5
		public virtual string GetDetails(Item item)
		{
			return string.Empty;
		}

		// Token: 0x0600EBBC RID: 60348 RVA: 0x002159CC File Offset: 0x00213BCC
		public void method_3(bool isOpen)
		{
			this.bool_0 = isOpen;
			this._dropdownButton.image.sprite = (this.bool_0 ? this._closeButtonIcon : this._openButtonIcon);
		}

		// Token: 0x0600EBBD RID: 60349 RVA: 0x002159FB File Offset: 0x00213BFB
		public void Hide()
		{
			this.method_3(false);
		}

		// Token: 0x0600EBBE RID: 60350 RVA: 0x00215A04 File Offset: 0x00213C04
		public override void Close()
		{
			this.itemUiContext_0.CloseSelectItemMenu();
			this._selectedItemIcon.Close();
			this.bool_1 = false;
			base.Close();
		}

		// Token: 0x0600EBC0 RID: 60352 RVA: 0x00215A54 File Offset: 0x00213C54
		[CompilerGenerated]
		public IEnumerable<Item> method_4()
		{
			return this.AvailableItems;
		}

		// Token: 0x0400B358 RID: 45912
		private IEnumerable<MongoID> ienumerable_0;

		// Token: 0x0400B359 RID: 45913
		[SerializeField]
		private EntityIcon _selectedItemIcon;

		// Token: 0x0400B35A RID: 45914
		[SerializeField]
		private GameObject _emptyIcon;

		// Token: 0x0400B35B RID: 45915
		[SerializeField]
		private Button _dropdownButton;

		// Token: 0x0400B35C RID: 45916
		[SerializeField]
		private Sprite _closeButtonIcon;

		// Token: 0x0400B35D RID: 45917
		[SerializeField]
		private Sprite _openButtonIcon;

		// Token: 0x0400B35E RID: 45918
		[SerializeField]
		private SelectingItemView _itemViewPrefab;

		// Token: 0x0400B35F RID: 45919
		[SerializeField]
		private RectTransform _container;

		// Token: 0x0400B360 RID: 45920
		[SerializeField]
		private RectTransform _mainTransform;

		// Token: 0x0400B361 RID: 45921
		[SerializeField]
		private bool _showEmptyCell = true;

		// Token: 0x0400B362 RID: 45922
		[SerializeField]
		private Vector2 _contextMenuOffset = new Vector2(-5f, -5f);

		// Token: 0x0400B363 RID: 45923
		[SerializeField]
		private EContextPriorDirection _contextPriorDirection = EContextPriorDirection.LeftUpDown;

		// Token: 0x0400B364 RID: 45924
		protected Item CurrentItem;

		// Token: 0x0400B365 RID: 45925
		private Func<Item, bool> func_0;

		// Token: 0x0400B366 RID: 45926
		private Action<Item> action_0;

		// Token: 0x0400B367 RID: 45927
		private Func<IEnumerable<Item>> func_1;

		// Token: 0x0400B368 RID: 45928
		private bool bool_0;

		// Token: 0x0400B369 RID: 45929
		private bool bool_1;

		// Token: 0x0400B36A RID: 45930
		private ItemUiContext itemUiContext_0;

		// Token: 0x0200348A RID: 13450
		public interface GInterface478
		{
			// Token: 0x06014BEB RID: 84971
			bool CanSelect(Item item);

			// Token: 0x06014BEC RID: 84972
			void ItemSelectionHandler(Item selectedItem);

			// Token: 0x06014BED RID: 84973
			IEnumerable<Item> GetAvailableItems();
		}

		// Token: 0x0200348B RID: 13451
		// (Invoke) Token: 0x06014BEF RID: 84975
		public delegate bool GDelegate84(Item selectedItem, bool selected);

		// Token: 0x0200348C RID: 13452
		[CompilerGenerated]
		[Serializable]
		public class Class2861
		{
			// Token: 0x06014BF4 RID: 84980 RVA: 0x006FB1B8 File Offset: 0x006F93B8
			public bool method_0(Item item)
			{
				ResourceComponent resourceComponent;
				return !item.TryGetItemComponent<ResourceComponent>(out resourceComponent) || resourceComponent.Value.Positive();
			}

			// Token: 0x040116F9 RID: 71417
			public static readonly ItemSelectionCell.Class2861 class2861_0 = new ItemSelectionCell.Class2861();

			// Token: 0x040116FA RID: 71418
			public static Func<Item, bool> func_0;
		}
	}
}
