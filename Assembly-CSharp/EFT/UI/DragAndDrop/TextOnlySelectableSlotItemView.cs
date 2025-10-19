using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI.DragAndDrop
{
	// Token: 0x02002035 RID: 8245
	public class TextOnlySelectableSlotItemView : SelectableSlotItemView
	{
		// Token: 0x17002A8A RID: 10890
		// (get) Token: 0x0601007D RID: 65661 RVA: 0x00225DE4 File Offset: 0x00223FE4
		public override string ValueFormat
		{
			get
			{
				return "<color={2}>{0}</color>/{1}";
			}
		}

		// Token: 0x0601007E RID: 65662 RVA: 0x0060ED80 File Offset: 0x0060CF80
		public new static TextOnlySelectableSlotItemView Create(Item item, ItemContextAbstractClass sourceContext, TraderControllerClass itemController, IItemOwner itemOwner, ItemUiContext itemUiContext, SkillManager skills, InsuranceCompanyClass insurance)
		{
			TextOnlySelectableSlotItemView textOnlySelectableSlotItemView = ItemViewFactory.CreateFromPool<TextOnlySelectableSlotItemView>("slot_text_selectable_layout").method_42(item, sourceContext, ItemRotation.Horizontal, itemController, itemOwner, itemUiContext, skills, insurance);
			textOnlySelectableSlotItemView.Init();
			return textOnlySelectableSlotItemView;
		}

		// Token: 0x0601007F RID: 65663 RVA: 0x0060EDB0 File Offset: 0x0060CFB0
		public TextOnlySelectableSlotItemView method_42(Item item, ItemContextAbstractClass sourceContext, ItemRotation rotation, TraderControllerClass itemController, IItemOwner itemOwner, ItemUiContext itemUiContext, SkillManager skills, InsuranceCompanyClass insurance)
		{
			base.NewSelectableSlotItemView(item, sourceContext, rotation, itemController, itemOwner, itemUiContext, skills, insurance);
			return this;
		}

		// Token: 0x17002A8B RID: 10891
		// (get) Token: 0x06010080 RID: 65664 RVA: 0x00225DEB File Offset: 0x00223FEB
		// (set) Token: 0x06010081 RID: 65665 RVA: 0x00225DF3 File Offset: 0x00223FF3
		public override ItemRotation ItemRotation
		{
			get
			{
				return this._itemRotation;
			}
			set
			{
				this._itemRotation = value;
			}
		}

		// Token: 0x06010082 RID: 65666 RVA: 0x00225DFC File Offset: 0x00223FFC
		public override void UpdateStaticInfo()
		{
			this.BackgroundColor = this._backgroundColor;
			this.OriginalBackgroundColor = this.BackgroundColor;
			base.UpdateColor();
			this.Animator.Init(this.OriginalBackgroundColor);
		}

		// Token: 0x06010083 RID: 65667 RVA: 0x00225E2D File Offset: 0x0022402D
		public override void UpdateScale()
		{
		}

		// Token: 0x06010084 RID: 65668 RVA: 0x00225E2F File Offset: 0x0022402F
		public override void OnBeingExaminedChanged(bool isBeingExamined)
		{
		}

		// Token: 0x06010085 RID: 65669 RVA: 0x00225E31 File Offset: 0x00224031
		public override void RefreshIcon()
		{
		}

		// Token: 0x06010086 RID: 65670 RVA: 0x0060EDD4 File Offset: 0x0060CFD4
		public override void UpdateInfo()
		{
			Weapon weapon = base.Item as Weapon;
			bool flag = base.ItemContext.HasViewComponent(EItemViewComponent.ResourceInfo);
			IEnumerable<RepairableComponent> itemComponentsInChildren = base.Item.GetItemComponentsInChildren(true);
			ArmorComponent armorComponent;
			ArmorHolderComponent armorHolderComponent;
			bool flag2 = itemComponentsInChildren.Any<RepairableComponent>() && (base.Item.TryGetItemComponent<ArmorComponent>(out armorComponent) || base.Item.TryGetItemComponent<ArmorHolderComponent>(out armorHolderComponent));
			float num = 0f;
			float num2 = 0f;
			ResourceComponent resourceComponent = flag ? base.Item.GetItemComponent<ResourceComponent>() : null;
			SideEffectComponent sideEffectComponent = flag ? base.Item.GetItemComponent<SideEffectComponent>() : null;
			bool examined = this.Examined;
			this.Caption.text = Singleton<ItemFactoryClass>.Instance.BriefItemName(base.Item, base.Item.LocalizedName());
			this.SetCountValue();
			base.UpdateItemValue(string.Empty);
			if (weapon != null)
			{
				MagazineItemClass currentMagazine = weapon.GetCurrentMagazine();
				bool flag3 = currentMagazine != null && currentMagazine.IsAmmoCompatible(weapon.Chambers);
				weapon.CompatibleAmmo = (flag3 || currentMagazine == null);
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
					num3 = weapon.Chambers.Select(new Func<Slot, Item>(TextOnlySelectableSlotItemView.Class3360.class3360_0.method_0)).OfType<AmmoItemClass>().Count<AmmoItemClass>();
					num4 = weapon.Chambers.Length;
				}
				if (num4 > 0)
				{
					color = (((float)num3 / (float)num4 < 0.15f) ? "red" : "#dadabc");
					format = GridItemView.EItemValueFormat.Other;
				}
				this.SetItemValue(format, examined, color, num3, num4, null);
			}
			else if (sideEffectComponent != null && sideEffectComponent.Value.Positive())
			{
				this.SetItemValue(GridItemView.EItemValueFormat.TwoValues, examined, (sideEffectComponent.Value / sideEffectComponent.MaxResource < 0.15f) ? "red" : "#009225", (int)sideEffectComponent.Value, sideEffectComponent.MaxResource, "#009225");
			}
			else if (flag2)
			{
				foreach (RepairableComponent repairableComponent in itemComponentsInChildren)
				{
					num += repairableComponent.Durability;
					num2 += repairableComponent.MaxDurability;
				}
				if (num2 > Mathf.Epsilon)
				{
					this.SetItemValue(GridItemView.EItemValueFormat.TwoValues, examined, (num <= 0f) ? "#ff0000" : "#ffffff", Math.Round((double)num, 1), Math.Round((double)num2, 1), null);
				}
			}
			else if (resourceComponent != null && resourceComponent.MaxResource > 0f)
			{
				this.SetItemValue(GridItemView.EItemValueFormat.TwoValues, examined, "#dadabc", (int)resourceComponent.Value, resourceComponent.MaxResource, null);
			}
			base.SetValueVisibility(base.CurrentItemValue.Length > 0 && flag);
		}

		// Token: 0x06010087 RID: 65671 RVA: 0x0060F0E0 File Offset: 0x0060D2E0
		public override void OnPointerEnter(PointerEventData eventData)
		{
			if (!string.IsNullOrEmpty(this._tooltipText))
			{
				this.ItemUiContext.Tooltip.Show(this._tooltipText.SetColor(Color.red), null, 0f, null);
				return;
			}
			this.ItemUiContext.RegisterCurrentItemContext(base.ItemContext);
			base.Highlight(true);
		}

		// Token: 0x02003785 RID: 14213
		[CompilerGenerated]
		[Serializable]
		public class Class3360
		{
			// Token: 0x0601551F RID: 87327 RVA: 0x0025FE2C File Offset: 0x0025E02C
			public Item method_0(Slot x)
			{
				return x.ContainedItem;
			}

			// Token: 0x040120E3 RID: 73955
			public static readonly TextOnlySelectableSlotItemView.Class3360 class3360_0 = new TextOnlySelectableSlotItemView.Class3360();

			// Token: 0x040120E4 RID: 73956
			public static Func<Slot, Item> func_0;
		}
	}
}
