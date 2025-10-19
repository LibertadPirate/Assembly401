using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI.Ragfair
{
	// Token: 0x0200209F RID: 8351
	public class OfferItemDescription : UIElement
	{
		// Token: 0x06010493 RID: 66707 RVA: 0x00620CD4 File Offset: 0x0061EED4
		public void Show(HandbookClass handbook, Offer offer, bool expanded, InventoryController inventoryController, ItemUiContext itemUiContext, InsuranceCompanyClass insuranceCompany)
		{
			OfferItemDescription.Class3456 @class = new OfferItemDescription.Class3456();
			@class.offerItemDescription_0 = this;
			@class.offer = offer;
			this.method_9();
			this.offer_0 = @class.offer;
			this.bool_0 = expanded;
			this.itemUiContext_0 = itemUiContext;
			this.inventoryController_0 = inventoryController;
			this.inventoryController_0.ExamineEvent += this.method_0;
			this.UI.AddDisposable(new Action(@class.method_0));
			this.simpleTooltip_0 = itemUiContext.Tooltip;
			if (this.simpleTooltip_0.gameObject.activeSelf)
			{
				this.simpleTooltip_0.Close();
			}
			base.ShowGameObject();
			this.entityNodeClass = handbook.StructuredItems[@class.offer.Item.TemplateId];
			if (this.entityNodeClass == null)
			{
				GClass854.LogRagfair("<color=red>Item with name (" + @class.offer.Item.Name.Localized(null) + ") is null!</color>");
				return;
			}
			this._hoverTrigger.enabled = !this.bool_0;
			if (!this.bool_0)
			{
				this._hoverTrigger.Init(new Action<PointerEventData>(@class.method_1), new Action<PointerEventData>(@class.method_2));
			}
			this.inventoryController_0.ExamineEvent += this.method_5;
			this.method_1();
			this._offerItemView.Show(@class.offer, @class.offer.Item, ItemRotation.Horizontal, this.bool_0, this.inventoryController_0, this.inventoryController_0, this.itemUiContext_0, insuranceCompany);
			if (expanded)
			{
				this.gclass3753_0 = this.itemUiContext_0.GetItemContextInteractions(this._offerItemView.ItemContext, new Action(OfferItemDescription.Class3455.class3455_0.method_0));
				this._offerContextMenu.Show<EItemInfoButton>(this.gclass3753_0, null, null, @class.offer.Item, null, false);
				return;
			}
			this._offerContextMenu.Close();
			this.method_6();
		}

		// Token: 0x06010494 RID: 66708 RVA: 0x00620ED8 File Offset: 0x0061F0D8
		public void method_0(GEventArgs6 args)
		{
			if (this.entityNodeClass == null)
			{
				return;
			}
			if (this.gclass3753_0 == null)
			{
				return;
			}
			if (this.entityNodeClass.Data.Item.TemplateId == args.Item.TemplateId)
			{
				ContextInteractionsAbstractClass.RequestRedrawForItem(args.Item.TemplateId);
			}
		}

		// Token: 0x06010495 RID: 66709 RVA: 0x00620F34 File Offset: 0x0061F134
		public void method_1()
		{
			Item item = this.offer_0.Item;
			this._offerItemName.text = (this.inventoryController_0.Examined(item) ? Singleton<ItemFactoryClass>.Instance.BriefItemName(item, this.offer_0.Name.Localized(null)) : "Unknown item".Localized(null));
			string text = this.offer_0.TotalItemCount.ToString();
			if (this.offer_0.SellInOnePiece && this.offer_0.Quantity > 1)
			{
				text = string.Concat(new string[]
				{
					"<b><color=#EDEBD6>",
					text,
					"</color> - ",
					"ragfair/pack".Localized(null),
					"</b>"
				});
			}
			else
			{
				text = "ragfair/TOTAL:".Localized(null) + " <color=#EDEBD6>" + text + "</color>";
			}
			this._offerStackCount.text = text;
			this._itemCategory.text = string.Join(" > ", this.entityNodeClass.Category.Select(new Func<string, string>(OfferItemDescription.Class3455.class3455_0.method_1)).ToArray<string>());
			bool flag = this.offer_0.BuyRestrictionMax > 0;
			this._offersCount.gameObject.SetActive(flag);
			this.method_8();
			if (this.offer_0.NotAvailable)
			{
				return;
			}
			if (flag)
			{
				this._offersCount.text = string.Format("({0} {1})", "UI/FleaMarket/items_left_available".Localized(null), this.offer_0.CurrentItemCount);
			}
			List<RepairableComponent> source = item.GetItemComponentsInChildren(true).ToList<RepairableComponent>();
			if (source.Any<RepairableComponent>())
			{
				float num = (float)Math.Round((double)source.Sum(new Func<RepairableComponent, float>(OfferItemDescription.Class3455.class3455_0.method_2)), 1);
				float num2 = (float)Math.Round((double)source.Sum(new Func<RepairableComponent, float>(OfferItemDescription.Class3455.class3455_0.method_3)), 1);
				string textColor = (num * 100f / num2 <= 10f) ? "#d80000" : "#9AA3A8";
				PointerEventsProxy pointerEventsProxy = this.method_7(EItemAttributeId.Durability, num, num2, textColor);
				if (pointerEventsProxy && item is CompoundItem)
				{
					this.UI.SubscribeEvent(pointerEventsProxy.OnPointerEnter, new Action(this.method_2));
					this.UI.SubscribeEvent(pointerEventsProxy.OnPointerExit, new Action(this.method_4));
				}
			}
			ArmorHolderComponent armorHolderComponent;
			if (item.TryGetItemComponent<ArmorHolderComponent>(out armorHolderComponent) && armorHolderComponent.MoveAbleArmorSlots.Any<GClass3125>())
			{
				string textColor2 = "#9AA3A8";
				PointerEventsProxy pointerEventsProxy2 = this.method_7(EItemAttributeId.ArmorPlate, (float)armorHolderComponent.MoveAbleArmorPlates.Count<ArmorPlateItemClass>(), (float)armorHolderComponent.MoveAbleArmorSlots.Count<GClass3125>(), textColor2);
				if (pointerEventsProxy2 && item is CompoundItem)
				{
					this.UI.SubscribeEvent(pointerEventsProxy2.OnPointerEnter, new Action(this.method_3));
					this.UI.SubscribeEvent(pointerEventsProxy2.OnPointerExit, new Action(this.method_4));
				}
			}
			MedKitComponent medKitComponent;
			if (item.TryGetItemComponent<MedKitComponent>(out medKitComponent))
			{
				string textColor3 = (medKitComponent.HpResource < (float)medKitComponent.MaxHpResource) ? "#d80000" : "#9AA3A8";
				this.method_7(EItemAttributeId.HpResource, medKitComponent.HpResource, (float)medKitComponent.MaxHpResource, textColor3);
			}
			FoodDrinkComponent foodDrinkComponent;
			if (item.TryGetItemComponent<FoodDrinkComponent>(out foodDrinkComponent))
			{
				string textColor4 = (foodDrinkComponent.HpPercent < foodDrinkComponent.MaxResource) ? "#d80000" : "#9AA3A8";
				this.method_7(EItemAttributeId.FoodResource, foodDrinkComponent.HpPercent, foodDrinkComponent.MaxResource, textColor4);
			}
			ResourceComponent resourceComponent;
			if (item.TryGetItemComponent<ResourceComponent>(out resourceComponent))
			{
				string textColor5 = (resourceComponent.Value < resourceComponent.MaxResource) ? "#d80000" : "#9AA3A8";
				this.method_7(EItemAttributeId.FuelResource, resourceComponent.Value, resourceComponent.MaxResource, textColor5);
			}
			SideEffectComponent sideEffectComponent;
			if (item.TryGetItemComponent<SideEffectComponent>(out sideEffectComponent))
			{
				string textColor6 = (sideEffectComponent.Value < sideEffectComponent.MaxResource) ? "#d80000" : "#009225";
				this.method_7(EItemAttributeId.PoisonedWeapon, sideEffectComponent.Value, sideEffectComponent.MaxResource, textColor6);
			}
			KeyComponent keyComponent;
			if (item.TryGetItemComponent<KeyComponent>(out keyComponent))
			{
				int num3 = keyComponent.Template.MaximumNumberOfUsage - keyComponent.NumberOfUsages;
				string textColor7 = ((1f - (float)num3 / (float)keyComponent.Template.MaximumNumberOfUsage) * 100f > 10f) ? "#d80000" : "#9AA3A8";
				this.method_7(EItemAttributeId.Durability, (float)num3, (float)keyComponent.Template.MaximumNumberOfUsage, textColor7);
			}
			RepairKitsItemClass repairKitsItemClass = item as RepairKitsItemClass;
			if (repairKitsItemClass != null)
			{
				float resource = repairKitsItemClass.Resource;
				int maxRepairResource = repairKitsItemClass.MaxRepairResource;
				string textColor8 = (resource < (float)maxRepairResource) ? "#d80000" : "#9AA3A8";
				this.method_7(EItemAttributeId.RepairResource, resource, (float)maxRepairResource, textColor8);
			}
		}

		// Token: 0x06010496 RID: 66710 RVA: 0x00621410 File Offset: 0x0061F610
		public void method_2()
		{
			CompoundItem compoundItem = this.offer_0.Item as CompoundItem;
			ArmorHolderComponent armorHolderComponent;
			if (compoundItem != null && this.offer_0.Item.TryGetItemComponent<ArmorHolderComponent>(out armorHolderComponent))
			{
				this.itemUiContext_0.MultiLineTooltip.Show(new GClass3843(compoundItem, false));
			}
		}

		// Token: 0x06010497 RID: 66711 RVA: 0x0062145C File Offset: 0x0061F65C
		public void method_3()
		{
			CompoundItem compoundItem = this.offer_0.Item as CompoundItem;
			if (compoundItem != null)
			{
				this.itemUiContext_0.MultiLineTooltip.Show(new GClass3843(compoundItem, true));
			}
		}

		// Token: 0x06010498 RID: 66712 RVA: 0x002292E4 File Offset: 0x002274E4
		public void method_4()
		{
			this.itemUiContext_0.MultiLineTooltip.Close();
		}

		// Token: 0x06010499 RID: 66713 RVA: 0x002292F6 File Offset: 0x002274F6
		public void method_5(GEventArgs6 eventArgs)
		{
			if (eventArgs.Item.TemplateId == this.offer_0.Item.TemplateId)
			{
				this.method_1();
			}
		}

		// Token: 0x0601049A RID: 66714 RVA: 0x00229320 File Offset: 0x00227520
		public void UpdateItemStackCountLabel()
		{
			this._offerItemView.UpdateInfo();
			this.method_1();
		}

		// Token: 0x0601049B RID: 66715 RVA: 0x00229333 File Offset: 0x00227533
		public void method_6()
		{
			this.gclass3753_0 = null;
		}

		// Token: 0x0601049C RID: 66716 RVA: 0x00621494 File Offset: 0x0061F694
		public PointerEventsProxy method_7(EItemAttributeId iconType, float value, float maxValue, string textColor)
		{
			if (maxValue <= 1f)
			{
				return null;
			}
			OfferViewResourceCounter offerViewResourceCounter = UnityEngine.Object.Instantiate<OfferViewResourceCounter>(this._resourceCounterTemplate, this._resourceCountersContainer, false);
			this.list_0.Add(offerViewResourceCounter);
			Sprite attributeIcon = EFTHardSettings.Instance.StaticIcons.GetAttributeIcon(iconType);
			string resource = string.Format("<color={0}>{1}</color>/{2}", textColor, Mathf.FloorToInt(value), Mathf.RoundToInt(maxValue));
			PointerEventsProxy result;
			offerViewResourceCounter.Show(attributeIcon, resource, out result);
			return result;
		}

		// Token: 0x0601049D RID: 66717 RVA: 0x00621510 File Offset: 0x0061F710
		public void method_8()
		{
			foreach (OfferViewResourceCounter offerViewResourceCounter in this.list_0)
			{
				UnityEngine.Object.Destroy(offerViewResourceCounter.gameObject);
			}
			this.list_0.Clear();
		}

		// Token: 0x0601049E RID: 66718 RVA: 0x00621574 File Offset: 0x0061F774
		public void method_9()
		{
			this.UI.Dispose();
			this.method_6();
			this.method_8();
			if (this.simpleTooltip_0 != null && this.simpleTooltip_0.gameObject.activeSelf)
			{
				this.simpleTooltip_0.Close();
			}
			if (this.inventoryController_0 != null)
			{
				this.inventoryController_0.ExamineEvent -= this.method_5;
			}
			this._offerItemView.IsStub = true;
			this._offerItemView.Kill();
		}

		// Token: 0x0601049F RID: 66719 RVA: 0x0022933C File Offset: 0x0022753C
		public override void Close()
		{
			this.method_9();
			base.Close();
		}

		// Token: 0x0400C857 RID: 51287
		[SerializeField]
		private HoverTrigger _hoverTrigger;

		// Token: 0x0400C858 RID: 51288
		[SerializeField]
		private TextMeshProUGUI _offerItemName;

		// Token: 0x0400C859 RID: 51289
		[SerializeField]
		private TextMeshProUGUI _offerStackCount;

		// Token: 0x0400C85A RID: 51290
		[SerializeField]
		private TextMeshProUGUI _offersCount;

		// Token: 0x0400C85B RID: 51291
		[SerializeField]
		private TextMeshProUGUI _itemCategory;

		// Token: 0x0400C85C RID: 51292
		[SerializeField]
		private InteractionButtonsContainer _offerContextMenu;

		// Token: 0x0400C85D RID: 51293
		[SerializeField]
		private RagfairOfferItemView _offerItemView;

		// Token: 0x0400C85E RID: 51294
		[SerializeField]
		private Transform _resourceCountersContainer;

		// Token: 0x0400C85F RID: 51295
		[SerializeField]
		private OfferViewResourceCounter _resourceCounterTemplate;

		// Token: 0x0400C860 RID: 51296
		private const int int_0 = 10;

		// Token: 0x0400C861 RID: 51297
		private Offer offer_0;

		// Token: 0x0400C862 RID: 51298
		private ItemUiContext itemUiContext_0;

		// Token: 0x0400C863 RID: 51299
		private InventoryController inventoryController_0;

		// Token: 0x0400C864 RID: 51300
		private EntityNodeClass entityNodeClass;

		// Token: 0x0400C865 RID: 51301
		private ItemInfoInteractionsAbstractClass<EItemInfoButton> gclass3753_0;

		// Token: 0x0400C866 RID: 51302
		private SimpleTooltip simpleTooltip_0;

		// Token: 0x0400C867 RID: 51303
		private bool bool_0;

		// Token: 0x0400C868 RID: 51304
		private List<OfferViewResourceCounter> list_0 = new List<OfferViewResourceCounter>();

		// Token: 0x020037FC RID: 14332
		[CompilerGenerated]
		[Serializable]
		public class Class3455
		{
			// Token: 0x06015682 RID: 87682 RVA: 0x00260EAB File Offset: 0x0025F0AB
			public void method_0()
			{
			}

			// Token: 0x06015683 RID: 87683 RVA: 0x00260EAD File Offset: 0x0025F0AD
			public string method_1(string x)
			{
				return x.Localized(null);
			}

			// Token: 0x06015684 RID: 87684 RVA: 0x00260EB6 File Offset: 0x0025F0B6
			public float method_2(RepairableComponent x)
			{
				return x.Durability;
			}

			// Token: 0x06015685 RID: 87685 RVA: 0x00260EBE File Offset: 0x0025F0BE
			public float method_3(RepairableComponent x)
			{
				return x.MaxDurability;
			}

			// Token: 0x04012261 RID: 74337
			public static readonly OfferItemDescription.Class3455 class3455_0 = new OfferItemDescription.Class3455();

			// Token: 0x04012262 RID: 74338
			public static Action action_0;

			// Token: 0x04012263 RID: 74339
			public static Func<string, string> func_0;

			// Token: 0x04012264 RID: 74340
			public static Func<RepairableComponent, float> func_1;

			// Token: 0x04012265 RID: 74341
			public static Func<RepairableComponent, float> func_2;
		}

		// Token: 0x020037FD RID: 14333
		[CompilerGenerated]
		public class Class3456
		{
			// Token: 0x06015687 RID: 87687 RVA: 0x00260ECE File Offset: 0x0025F0CE
			public void method_0()
			{
				this.offerItemDescription_0.inventoryController_0.ExamineEvent -= this.offerItemDescription_0.method_0;
			}

			// Token: 0x06015688 RID: 87688 RVA: 0x00714A24 File Offset: 0x00712C24
			public void method_1(PointerEventData arg)
			{
				InventoryController inventoryController_ = this.offerItemDescription_0.inventoryController_0;
				bool flag = inventoryController_ == null || inventoryController_.Examined(this.offer.Item);
				this.offerItemDescription_0.simpleTooltip_0.Show((flag ? this.offer.Name : "Unknown item").Localized(null), null, 0f, null);
			}

			// Token: 0x06015689 RID: 87689 RVA: 0x00260EF1 File Offset: 0x0025F0F1
			public void method_2(PointerEventData arg)
			{
				this.offerItemDescription_0.simpleTooltip_0.Close();
			}

			// Token: 0x04012266 RID: 74342
			public OfferItemDescription offerItemDescription_0;

			// Token: 0x04012267 RID: 74343
			public Offer offer;
		}
	}
}
