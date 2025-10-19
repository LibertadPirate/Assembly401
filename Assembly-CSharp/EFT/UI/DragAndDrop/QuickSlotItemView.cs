using System;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.DragAndDrop
{
	// Token: 0x0200202B RID: 8235
	[UsedImplicitly]
	public class QuickSlotItemView : ItemView, GInterface186, GInterface179, IOnItemAdded, IOnItemRemoved
	{
		// Token: 0x06010019 RID: 65561 RVA: 0x00225917 File Offset: 0x00223B17
		public static QuickSlotItemView Create(Item item, EBoundItem boundIndex, InventoryController inventoryController, ItemUiContext itemUiContext)
		{
			QuickSlotItemView quickSlotItemView = ItemViewFactory.CreateFromPool<QuickSlotItemView>("quick_slot_layout").method_10(item, boundIndex, ItemRotation.Horizontal, inventoryController, itemUiContext);
			quickSlotItemView.Init();
			return quickSlotItemView;
		}

		// Token: 0x17002A7E RID: 10878
		// (get) Token: 0x0601001A RID: 65562 RVA: 0x00225933 File Offset: 0x00223B33
		public override bool IsInteractable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0601001B RID: 65563 RVA: 0x0060DCB8 File Offset: 0x0060BEB8
		public QuickSlotItemView method_10(Item item, EBoundItem boundIndex, ItemRotation rotation, InventoryController inventoryController, ItemUiContext itemUiContext)
		{
			this.eboundItem_0 = boundIndex;
			this.inventoryController_0 = inventoryController;
			base.NewItemView(item, new GClass3450(), rotation, this.inventoryController_0, null, this.inventoryController_0, itemUiContext);
			base.RectTransform.anchorMin = new Vector2(0f, 0f);
			base.RectTransform.anchorMax = new Vector2(1f, 1f);
			base.RectTransform.sizeDelta = new Vector2(0f, 0f);
			base.RectTransform.pivot = new Vector2(0.5f, 0.5f);
			string text;
			bool active;
			if ((active = QuickSlotItemView.smethod_3(item, out text)) || base.Item is CompoundItem)
			{
				this.inventoryController_0.RegisterView(this);
			}
			this._resourceValue.gameObject.SetActive(active);
			return this;
		}

		// Token: 0x0601001C RID: 65564 RVA: 0x0060DD90 File Offset: 0x0060BF90
		public override void UpdateScale()
		{
			if (!this.MainImage.gameObject.activeSelf)
			{
				return;
			}
			Quaternion quaternion;
			Vector3 localScale;
			if (base.IconScale != null)
			{
				quaternion = Quaternion.Euler(0f, 0f, 45f);
				Vector3 vector = quaternion * this.MainImage.rectTransform.rect.size;
				float val = base.IconScale.Value.x / Mathf.Abs(vector.x);
				float val2 = base.IconScale.Value.y / Mathf.Abs(vector.y);
				localScale = Vector3.one * Math.Min(val, val2);
			}
			else
			{
				localScale = Vector3.one;
				quaternion = Quaternion.identity;
			}
			Transform transform = this.MainImage.transform;
			transform.localRotation = quaternion;
			transform.localScale = localScale;
		}

		// Token: 0x0601001D RID: 65565 RVA: 0x0060DE7C File Offset: 0x0060C07C
		public override void OnEndDrag(PointerEventData eventData)
		{
			base.OnEndDrag(eventData);
			if (((eventData.pointerEnter == null) ? null : eventData.pointerEnter.GetComponentInParent<global::IContainer>()) != this.Container)
			{
				this.inventoryController_0.UnbindItem(this.eboundItem_0, null);
			}
		}

		// Token: 0x0601001E RID: 65566 RVA: 0x00225936 File Offset: 0x00223B36
		public void OnRefreshItem(GEventArgs18 args)
		{
			if (this.method_11(args.Item, args.Item.CurrentAddress))
			{
				this.method_12(args.RefreshIcon);
			}
		}

		// Token: 0x0601001F RID: 65567 RVA: 0x0022595D File Offset: 0x00223B5D
		public void OnItemAdded(GEventArgs2 args)
		{
			if (args.Status == CommandStatus.Succeed && this.method_11(args.Item, args.To))
			{
				this.method_12(true);
			}
		}

		// Token: 0x06010020 RID: 65568 RVA: 0x00225983 File Offset: 0x00223B83
		public void OnItemRemoved(GEventArgs3 args)
		{
			if (this.inventoryController_0 != null && args.Status == CommandStatus.Succeed && this.method_11(args.Item, args.From))
			{
				this.method_12(true);
			}
		}

		// Token: 0x06010021 RID: 65569 RVA: 0x0060DEC8 File Offset: 0x0060C0C8
		public override void UpdateInfo()
		{
			string text;
			if (QuickSlotItemView.smethod_3(base.Item, out text))
			{
				this._resourceValue.text = text;
			}
			Graphic mainImage = this.MainImage;
			Weapon weapon = base.Item as Weapon;
			Color color;
			if (weapon != null)
			{
				GInterface415 ginterface = this.inventoryController_0;
				if (ginterface != null && ginterface.HasKnownMalfunction(weapon))
				{
					color = Color.red;
					goto IL_4F;
				}
			}
			color = Color.white;
			IL_4F:
			mainImage.color = color;
		}

		// Token: 0x06010022 RID: 65570 RVA: 0x0060DF2C File Offset: 0x0060C12C
		public static bool smethod_3(Item item, out string text)
		{
			SideEffectComponent sideEffectComponent;
			if (item.TryGetItemComponent<SideEffectComponent>(out sideEffectComponent))
			{
				text = string.Concat(new string[]
				{
					"<color=#009225>",
					sideEffectComponent.Value.ToString("0.##"),
					"/",
					sideEffectComponent.MaxResource.ToString("0.##"),
					"</color>"
				});
				return true;
			}
			ResourceComponent resourceComponent;
			if (item.TryGetItemComponent<ResourceComponent>(out resourceComponent))
			{
				text = resourceComponent.Value.ToString("0.##") + "/" + resourceComponent.MaxResource.ToString("0.##");
				return true;
			}
			MedKitComponent medKitComponent;
			if (item.TryGetItemComponent<MedKitComponent>(out medKitComponent))
			{
				text = medKitComponent.HpResource.ToString("0") + "/" + medKitComponent.MaxHpResource.ToString("0");
				return true;
			}
			FoodDrinkComponent foodDrinkComponent;
			if (item.TryGetItemComponent<FoodDrinkComponent>(out foodDrinkComponent) && foodDrinkComponent.MaxResource > 1f)
			{
				text = foodDrinkComponent.HpPercent.ToString("0") + "/" + foodDrinkComponent.MaxResource.ToString("0");
				return true;
			}
			text = null;
			return false;
		}

		// Token: 0x06010023 RID: 65571 RVA: 0x002259B1 File Offset: 0x00223BB1
		public override void Kill()
		{
			base.Kill();
			InventoryController inventoryController = this.inventoryController_0;
			if (inventoryController != null)
			{
				inventoryController.UnregisterView(this);
			}
			this.inventoryController_0 = null;
		}

		// Token: 0x06010024 RID: 65572 RVA: 0x002259D2 File Offset: 0x00223BD2
		public bool method_11(Item item, ItemAddress address)
		{
			return item == base.Item || address.IsChildOf(base.Item, false);
		}

		// Token: 0x06010025 RID: 65573 RVA: 0x002259EC File Offset: 0x00223BEC
		public void method_12(bool refreshIcon = true)
		{
			base.SetQuestItemViewPanel();
			if (refreshIcon)
			{
				this.RefreshIcon();
			}
			this.UpdateInfo();
		}

		// Token: 0x06010026 RID: 65574 RVA: 0x00225A03 File Offset: 0x00223C03
		public override void RegisterItemView()
		{
		}

		// Token: 0x0400C449 RID: 50249
		[SerializeField]
		private TextMeshProUGUI _resourceValue;

		// Token: 0x0400C44A RID: 50250
		private EBoundItem eboundItem_0;

		// Token: 0x0400C44B RID: 50251
		private InventoryController inventoryController_0;
	}
}
