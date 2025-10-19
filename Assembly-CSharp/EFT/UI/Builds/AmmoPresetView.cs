using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Diz.Binding;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.Builds
{
	// Token: 0x020020C6 RID: 8390
	[UsedImplicitly]
	public class AmmoPresetView : UIElement, ItemSelectionCell.GInterface478, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler, IPointerUpHandler, IPointerDownHandler
	{
		// Token: 0x17002B60 RID: 11104
		// (get) Token: 0x06010655 RID: 67157 RVA: 0x0022A783 File Offset: 0x00228983
		public GInterface152<MagazineBuildPresetClass.GClass2578> OnItemSelected
		{
			get
			{
				return this.gclass1626_0;
			}
		}

		// Token: 0x17002B61 RID: 11105
		// (get) Token: 0x06010656 RID: 67158 RVA: 0x0022A78B File Offset: 0x0022898B
		public GInterface152<MagazineBuildPresetClass.GClass2578> OnCountChanged
		{
			get
			{
				return this.gclass1626_1;
			}
		}

		// Token: 0x17002B62 RID: 11106
		// (get) Token: 0x06010657 RID: 67159 RVA: 0x0022A793 File Offset: 0x00228993
		public IBindableEvent OnMoveUp
		{
			get
			{
				return this.bindableEvent_0;
			}
		}

		// Token: 0x17002B63 RID: 11107
		// (get) Token: 0x06010658 RID: 67160 RVA: 0x0022A79B File Offset: 0x0022899B
		public IBindableEvent OnMoveDown
		{
			get
			{
				return this.bindableEvent_1;
			}
		}

		// Token: 0x06010659 RID: 67161 RVA: 0x00629F0C File Offset: 0x0062810C
		public void Show(MagazineBuildPresetClass preset, int ammoIndex, MagazineBuildClass storage, IEnumerable<Item> availableAmmo)
		{
			this.UI.Dispose();
			this.UI.SubscribeEvent<string>(this._countInputField.onValueChanged, new UnityAction<string>(this.method_5));
			this.UI.SubscribeEvent(this._decrementButton.onClick, new UnityAction(this.method_6));
			this.UI.SubscribeEvent(this._incrementButton.onClick, new UnityAction(this.method_7));
			this.UI.SubscribeEvent(this._moveUpButton.onClick, new UnityAction(this.method_2));
			this.UI.SubscribeEvent(this._moveDownButton.onClick, new UnityAction(this.method_3));
			this.method_0(preset.Items[ammoIndex]);
			this.ienumerable_0 = availableAmmo;
			int num = 5 - preset.TopCount - preset.BottomCount;
			bool flag = (ammoIndex < 4 || preset.TopCount == 0) & (preset.BottomCount != 0 || ammoIndex != 0 || num > 1);
			this._moveUpButton.interactable = flag;
			this._moveUpLocker.SetUnlockStatus(flag, true);
			bool flag2 = (ammoIndex > 0 || preset.BottomCount == 0) & (preset.TopCount != 0 || ammoIndex != 4 || num > 1);
			this._moveDownButton.interactable = flag2;
			this._moveDownLocker.SetUnlockStatus(flag2, true);
			this.item_0 = ((this.gclass2578_0 != null) ? storage.GetAmmoByTemplate(this.gclass2578_0.TemplateId) : null);
			this._ammoSelector.Show(this.item_0, this);
			this.UI.AddDisposable<ItemSelectionCell>(this._ammoSelector);
			this.UI.AddDisposable<CompositeDisposableClass>(this.compositeDisposableClass);
			MagazineBuildPresetClass.GClass2578 gclass = this.gclass2578_0;
			this.method_8((int)((gclass != null) ? gclass.Count : 0));
			if (ammoIndex < preset.BottomCount)
			{
				this._compositionImage.sprite = this._bottomIcon;
			}
			else if (ammoIndex >= 5 - preset.TopCount)
			{
				this._compositionImage.sprite = this._topIcon;
			}
			else
			{
				this._compositionImage.sprite = this._loopIcon;
			}
			base.ShowGameObject();
		}

		// Token: 0x0601065A RID: 67162 RVA: 0x0062A138 File Offset: 0x00628338
		public void method_0(MagazineBuildPresetClass.GClass2578 item)
		{
			this.compositeDisposableClass.Dispose();
			this.gclass2578_0 = item;
			bool flag = this.gclass2578_0 != null;
			this._ammoSelectedBack.SetActive(flag);
			this._compositionImage.color = this._compositionImage.color.SetAlpha(flag ? 1f : 0.25f);
			this._ammoName.text = (flag ? string.Format("{0} Name", this.gclass2578_0.TemplateId).Localized(null) : string.Empty);
			if (!flag)
			{
				return;
			}
			this.gclass2578_0.OnCountChanged += this.method_1;
			this.compositeDisposableClass.AddDisposable(new Action(this.method_9));
		}

		// Token: 0x0601065B RID: 67163 RVA: 0x0022A7A3 File Offset: 0x002289A3
		public void method_1()
		{
			this.gclass1626_1.Invoke(this.gclass2578_0);
		}

		// Token: 0x0601065C RID: 67164 RVA: 0x0022A7B6 File Offset: 0x002289B6
		public void method_2()
		{
			this.bindableEvent_0.Invoke();
		}

		// Token: 0x0601065D RID: 67165 RVA: 0x0022A7C3 File Offset: 0x002289C3
		public void method_3()
		{
			this.bindableEvent_1.Invoke();
		}

		// Token: 0x0601065E RID: 67166 RVA: 0x0022A7D0 File Offset: 0x002289D0
		public void method_4(bool hover)
		{
			if (this.bool_0 == hover)
			{
				return;
			}
			this.bool_0 = hover;
			this._hoverObject.SetActive(this.bool_0);
		}

		// Token: 0x0601065F RID: 67167 RVA: 0x0022A7F4 File Offset: 0x002289F4
		public void OnPointerUp(PointerEventData eventData)
		{
		}

		// Token: 0x06010660 RID: 67168 RVA: 0x0022A7F6 File Offset: 0x002289F6
		public void OnPointerDown(PointerEventData eventData)
		{
		}

		// Token: 0x06010661 RID: 67169 RVA: 0x0062A200 File Offset: 0x00628400
		public void OnPointerClick(PointerEventData eventData)
		{
			if (eventData.button != PointerEventData.InputButton.Right)
			{
				return;
			}
			if (this.gclass2578_0 == null)
			{
				return;
			}
			GClass3453 itemContext = new GClass3453(this.item_0, EItemViewType.Handbook);
			ItemUiContext.Instance.ShowContextMenu(itemContext, eventData.position);
		}

		// Token: 0x06010662 RID: 67170 RVA: 0x0022A7F8 File Offset: 0x002289F8
		public void OnPointerEnter(PointerEventData eventData)
		{
			this.method_4(true);
		}

		// Token: 0x06010663 RID: 67171 RVA: 0x0022A801 File Offset: 0x00228A01
		public void OnPointerExit(PointerEventData eventData)
		{
			this.method_4(false);
		}

		// Token: 0x06010664 RID: 67172 RVA: 0x0022A80A File Offset: 0x00228A0A
		[UsedImplicitly]
		public void OnDisable()
		{
			this.method_4(false);
		}

		// Token: 0x06010665 RID: 67173 RVA: 0x0022A813 File Offset: 0x00228A13
		public bool CanSelect(Item item)
		{
			return true;
		}

		// Token: 0x06010666 RID: 67174 RVA: 0x0062A240 File Offset: 0x00628440
		public void ItemSelectionHandler(Item selectedItem)
		{
			MagazineBuildPresetClass.GClass2578 gclass = (selectedItem != null) ? new MagazineBuildPresetClass.GClass2578(selectedItem.TemplateId, 1) : null;
			this.method_0(gclass);
			this.gclass1626_0.Invoke(gclass);
		}

		// Token: 0x06010667 RID: 67175 RVA: 0x0022A816 File Offset: 0x00228A16
		public IEnumerable<Item> GetAvailableItems()
		{
			return this.ienumerable_0;
		}

		// Token: 0x06010668 RID: 67176 RVA: 0x0062A274 File Offset: 0x00628474
		public void method_5(string newCountText)
		{
			ushort newCount;
			try
			{
				newCount = Convert.ToUInt16(newCountText);
			}
			catch (Exception)
			{
				MagazineBuildPresetClass.GClass2578 gclass = this.gclass2578_0;
				newCount = ((gclass != null) ? gclass.Count : 0);
			}
			this.method_8((int)newCount);
		}

		// Token: 0x06010669 RID: 67177 RVA: 0x0022A81E File Offset: 0x00228A1E
		public void method_6()
		{
			if (this.gclass2578_0 != null)
			{
				this.method_8((int)(this.gclass2578_0.Count - 1));
			}
		}

		// Token: 0x0601066A RID: 67178 RVA: 0x0022A83B File Offset: 0x00228A3B
		public void method_7()
		{
			if (this.gclass2578_0 != null)
			{
				this.method_8((int)(this.gclass2578_0.Count + 1));
			}
		}

		// Token: 0x0601066B RID: 67179 RVA: 0x0062A2B8 File Offset: 0x006284B8
		public void method_8(int newCount)
		{
			bool flag = this.gclass2578_0 != null;
			this._countContainer.alpha = (flag ? 1f : 0f);
			this._countContainer.blocksRaycasts = flag;
			this._countContainer.interactable = flag;
			if (!flag)
			{
				return;
			}
			if (Convert.ToUInt16(newCount) > 0)
			{
				this.gclass2578_0.SetCount(newCount);
			}
			ushort count = this.gclass2578_0.Count;
			this._countInputField.text = count.ToString();
			bool flag2 = count <= 1;
			this._decrementButton.interactable = !flag2;
			this._decrementLocker.SetUnlockStatus(!flag2, true);
			bool flag3 = count >= 999;
			this._incrementButton.interactable = !flag3;
			this._incrementLocker.SetUnlockStatus(!flag3, true);
		}

		// Token: 0x0601066C RID: 67180 RVA: 0x0022A858 File Offset: 0x00228A58
		public override void Close()
		{
			this.gclass2578_0 = null;
			this.ienumerable_0 = null;
			base.Close();
		}

		// Token: 0x0601066E RID: 67182 RVA: 0x0022A8AD File Offset: 0x00228AAD
		[CompilerGenerated]
		public void method_9()
		{
			this.gclass2578_0.OnCountChanged -= this.method_1;
		}

		// Token: 0x0400CA0A RID: 51722
		private readonly OnEventClass<MagazineBuildPresetClass.GClass2578> gclass1626_0 = new OnEventClass<MagazineBuildPresetClass.GClass2578>();

		// Token: 0x0400CA0B RID: 51723
		private readonly OnEventClass<MagazineBuildPresetClass.GClass2578> gclass1626_1 = new OnEventClass<MagazineBuildPresetClass.GClass2578>();

		// Token: 0x0400CA0C RID: 51724
		private readonly BindableEvent bindableEvent_0 = new BindableEvent();

		// Token: 0x0400CA0D RID: 51725
		private readonly BindableEvent bindableEvent_1 = new BindableEvent();

		// Token: 0x0400CA0E RID: 51726
		[SerializeField]
		private Sprite _topIcon;

		// Token: 0x0400CA0F RID: 51727
		[SerializeField]
		private Sprite _loopIcon;

		// Token: 0x0400CA10 RID: 51728
		[SerializeField]
		private Sprite _bottomIcon;

		// Token: 0x0400CA11 RID: 51729
		[SerializeField]
		private Image _compositionImage;

		// Token: 0x0400CA12 RID: 51730
		[SerializeField]
		private GameObject _hoverObject;

		// Token: 0x0400CA13 RID: 51731
		[SerializeField]
		private GameObject _ammoSelectedBack;

		// Token: 0x0400CA14 RID: 51732
		[SerializeField]
		private TMP_InputField _countInputField;

		// Token: 0x0400CA15 RID: 51733
		[SerializeField]
		private Button _decrementButton;

		// Token: 0x0400CA16 RID: 51734
		[SerializeField]
		private CanvasGroup _decrementLocker;

		// Token: 0x0400CA17 RID: 51735
		[SerializeField]
		private Button _incrementButton;

		// Token: 0x0400CA18 RID: 51736
		[SerializeField]
		private CanvasGroup _incrementLocker;

		// Token: 0x0400CA19 RID: 51737
		[SerializeField]
		private ItemSelectionCell _ammoSelector;

		// Token: 0x0400CA1A RID: 51738
		[SerializeField]
		private TMP_Text _ammoName;

		// Token: 0x0400CA1B RID: 51739
		[SerializeField]
		private CanvasGroup _countContainer;

		// Token: 0x0400CA1C RID: 51740
		[SerializeField]
		private Button _moveUpButton;

		// Token: 0x0400CA1D RID: 51741
		[SerializeField]
		private CanvasGroup _moveUpLocker;

		// Token: 0x0400CA1E RID: 51742
		[SerializeField]
		private Button _moveDownButton;

		// Token: 0x0400CA1F RID: 51743
		[SerializeField]
		private CanvasGroup _moveDownLocker;

		// Token: 0x0400CA20 RID: 51744
		[CanBeNull]
		private MagazineBuildPresetClass.GClass2578 gclass2578_0;

		// Token: 0x0400CA21 RID: 51745
		[CanBeNull]
		private Item item_0;

		// Token: 0x0400CA22 RID: 51746
		private IEnumerable<Item> ienumerable_0;

		// Token: 0x0400CA23 RID: 51747
		private bool bool_0;

		// Token: 0x0400CA24 RID: 51748
		private CompositeDisposableClass compositeDisposableClass = new CompositeDisposableClass();
	}
}
