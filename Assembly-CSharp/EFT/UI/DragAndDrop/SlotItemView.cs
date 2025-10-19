using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.DragAndDrop
{
	// Token: 0x02002032 RID: 8242
	public class SlotItemView : GridItemView
	{
		// Token: 0x17002A89 RID: 10889
		// (get) Token: 0x06010061 RID: 65633 RVA: 0x00225D04 File Offset: 0x00223F04
		public override string ValueFormat
		{
			get
			{
				if (!this.bool_10)
				{
					return "<color={2}><size=30>{0}</size></color>/{1}";
				}
				return "<size=11><color={2}>{0}</color>/{1}</size>";
			}
		}

		// Token: 0x06010062 RID: 65634 RVA: 0x00225D19 File Offset: 0x00223F19
		public override void OnBeingExaminedChanged(bool isBeingExamined)
		{
			base.OnBeingExaminedChanged(isBeingExamined);
			this.bool_11 = isBeingExamined;
			this.method_37();
			this.method_38();
		}

		// Token: 0x06010063 RID: 65635 RVA: 0x0060E9A4 File Offset: 0x0060CBA4
		public void method_37()
		{
			bool active = this.bool_8 && base.Item is Weapon && !this.bool_11 && !this.bool_10;
			this._masteringSlider.gameObject.SetActive(active);
			this._masteringIcon.gameObject.SetActive(active);
			this._masteringLabel.gameObject.SetActive(active);
			if (this._masteringParent != null)
			{
				this._masteringParent.gameObject.SetActive(active);
			}
		}

		// Token: 0x06010064 RID: 65636 RVA: 0x0060EA30 File Offset: 0x0060CC30
		public void method_38()
		{
			this._durabilitySlider.ShowDurability = (this.bool_9 && (base.Item is Weapon || base.Item.GetItemComponent<KnifeComponent>() != null) && !this.bool_11 && !this.bool_10);
		}

		// Token: 0x06010065 RID: 65637 RVA: 0x0060EA80 File Offset: 0x0060CC80
		public static SlotItemView Create(Item item, ItemContextAbstractClass sourceContext, TraderControllerClass itemController, IItemOwner itemOwner, ItemUiContext itemUiContext, SkillManager skills, InsuranceCompanyClass insurance, GClass2067 wishlistStorage)
		{
			SlotItemView slotItemView = ItemViewFactory.CreateFromPool<SlotItemView>("slot_layout").NewSlotItemView(item, sourceContext, ItemRotation.Horizontal, itemController, itemOwner, itemUiContext, skills, insurance, wishlistStorage);
			slotItemView.Init();
			return slotItemView;
		}

		// Token: 0x06010066 RID: 65638 RVA: 0x0060EAB0 File Offset: 0x0060CCB0
		public SlotItemView NewSlotItemView(Item item, ItemContextAbstractClass sourceContext, ItemRotation rotation, TraderControllerClass itemController, IItemOwner itemOwner, ItemUiContext itemUiContext, SkillManager skills, InsuranceCompanyClass insurance, GClass2067 wishlistStorage)
		{
			this.bool_10 = false;
			base.NewGridItemView(item, sourceContext, rotation, itemController, itemOwner, null, null, itemUiContext, insurance, wishlistStorage);
			this.skillManager_0 = skills;
			this.bool_9 = sourceContext.HasViewComponent(EItemViewComponent.ResourceInfo);
			this.bool_8 = sourceContext.HasViewComponent(EItemViewComponent.WeaponSkill);
			this.OnBeingExaminedChanged(base.IsBeingExamined.Value);
			SlotItemView.smethod_3(base.RectTransform);
			return this;
		}

		// Token: 0x06010067 RID: 65639 RVA: 0x0060EB1C File Offset: 0x0060CD1C
		public void method_39(bool forcedRedraw)
		{
			bool flag = this.bool_10;
			GClass3391 gclass = base.Item.CurrentAddress as GClass3391;
			this.bool_10 = (gclass != null && gclass.IsSpecialSlotAddress());
			if (!forcedRedraw && flag == this.bool_10)
			{
				return;
			}
			this.method_38();
			this.method_37();
		}

		// Token: 0x06010068 RID: 65640 RVA: 0x00225D35 File Offset: 0x00223F35
		public override void OnItemAdded(GEventArgs2 eventArgs)
		{
			this.method_39(false);
			base.OnItemAdded(eventArgs);
			if (eventArgs.Status == CommandStatus.Succeed && eventArgs.Item == base.Item)
			{
				this.UpdateInfo();
			}
		}

		// Token: 0x06010069 RID: 65641 RVA: 0x0060EB6C File Offset: 0x0060CD6C
		public override void UpdateStaticInfo()
		{
			this.method_39(true);
			base.UpdateStaticInfo();
			bool active = base.ItemContext is GClass3454;
			if (this.BackgroundPattern)
			{
				this.BackgroundPattern.gameObject.SetActive(active);
			}
			if (this.BackgroundShadow)
			{
				this.BackgroundShadow.gameObject.SetActive(active);
			}
		}

		// Token: 0x0601006A RID: 65642 RVA: 0x0060EBD4 File Offset: 0x0060CDD4
		public override void UpdateInfo()
		{
			base.UpdateInfo();
			RepairableComponent itemComponent = base.Item.GetItemComponent<RepairableComponent>();
			if (itemComponent != null)
			{
				if (this.bool_9)
				{
					this._durabilitySlider.method_0(itemComponent, 10f);
					this.itemAttributeClass = base.Item.Attributes.Find(new Predicate<ItemAttributeClass>(SlotItemView.Class3358.class3358_0.method_0));
					this.itemAttributeClass.OnUpdate -= this.method_40;
					this.itemAttributeClass.OnUpdate += this.method_40;
				}
				if (this.bool_8 && this.skillManager_0 != null)
				{
					SlotItemView.Class3359 @class = new SlotItemView.Class3359();
					@class.mastered = this.skillManager_0.GetMastering(base.Item.TemplateId);
					MasterSkillClass mastered = @class.mastered;
					int num = (mastered != null) ? (mastered.Level + 1) : 1;
					GClass3378 gclass = new GClass3378(EItemAttributeId.Mastering)
					{
						Name = "WEAPON MASTERING (0" + num.ToString() + ")",
						Base = new Func<float>(@class.method_0)
					};
					this._masteringLabel.text = "0" + num.ToString();
					this._masteringSlider.value = gclass.Base();
				}
			}
		}

		// Token: 0x0601006B RID: 65643 RVA: 0x00225D62 File Offset: 0x00223F62
		public override void UpdateInfoVisibility(bool visible)
		{
			base.UpdateInfoVisibility(visible);
			if (this._border != null)
			{
				this._border.gameObject.SetActive(base.ItemContext is GClass3454);
			}
		}

		// Token: 0x0601006C RID: 65644 RVA: 0x00225D97 File Offset: 0x00223F97
		public void method_40()
		{
			this._durabilitySlider.method_1(this.itemAttributeClass.Base());
		}

		// Token: 0x0601006D RID: 65645 RVA: 0x0060ED30 File Offset: 0x0060CF30
		public static void smethod_3(RectTransform rectTransform)
		{
			rectTransform.anchorMin = Vector2.zero;
			rectTransform.anchorMax = Vector2.one;
			rectTransform.sizeDelta = new Vector2(0f, 0f);
			rectTransform.pivot = new Vector2(0f, 0f);
		}

		// Token: 0x0400C464 RID: 50276
		[SerializeField]
		protected Image BackgroundPattern;

		// Token: 0x0400C465 RID: 50277
		[SerializeField]
		protected Image BackgroundShadow;

		// Token: 0x0400C466 RID: 50278
		[SerializeField]
		private Slider _masteringSlider;

		// Token: 0x0400C467 RID: 50279
		[SerializeField]
		private Image _masteringIcon;

		// Token: 0x0400C468 RID: 50280
		[SerializeField]
		private DurabilitySlider _durabilitySlider;

		// Token: 0x0400C469 RID: 50281
		[SerializeField]
		private TextMeshProUGUI _masteringLabel;

		// Token: 0x0400C46A RID: 50282
		[SerializeField]
		private GameObject _masteringParent;

		// Token: 0x0400C46B RID: 50283
		private const float float_4 = 10f;

		// Token: 0x0400C46C RID: 50284
		private ItemAttributeClass itemAttributeClass;

		// Token: 0x0400C46D RID: 50285
		private bool bool_8;

		// Token: 0x0400C46E RID: 50286
		private bool bool_9;

		// Token: 0x0400C46F RID: 50287
		private SkillManager skillManager_0;

		// Token: 0x0400C470 RID: 50288
		private bool bool_10;

		// Token: 0x0400C471 RID: 50289
		private bool bool_11;

		// Token: 0x02003783 RID: 14211
		[CompilerGenerated]
		[Serializable]
		public class Class3358
		{
			// Token: 0x0601551A RID: 87322 RVA: 0x0025FDDC File Offset: 0x0025DFDC
			public bool method_0(ItemAttributeClass x)
			{
				return x.Id.Equals(EItemAttributeId.Durability);
			}

			// Token: 0x040120E0 RID: 73952
			public static readonly SlotItemView.Class3358 class3358_0 = new SlotItemView.Class3358();

			// Token: 0x040120E1 RID: 73953
			public static Predicate<ItemAttributeClass> predicate_0;
		}

		// Token: 0x02003784 RID: 14212
		[CompilerGenerated]
		public class Class3359
		{
			// Token: 0x0601551C RID: 87324 RVA: 0x0025FDF8 File Offset: 0x0025DFF8
			public float method_0()
			{
				return (float)((this.mastered != null) ? ((int)(this.mastered.LevelProgress * 100f)) : 0);
			}

			// Token: 0x040120E2 RID: 73954
			public MasterSkillClass mastered;
		}
	}
}
