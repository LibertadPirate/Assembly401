using System;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UI
{
	// Token: 0x02001D7D RID: 7549
	public class AssembleModPanel : UIElement, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler
	{
		// Token: 0x0600E743 RID: 59203 RVA: 0x005AF9C0 File Offset: 0x005ADBC0
		public void Show(EntityNodeClass node, Item item, TraderControllerClass itemController, ItemUiContext itemUiContext, InsuranceCompanyClass insuranceCompany)
		{
			AssembleModPanel.Class2758 @class = new AssembleModPanel.Class2758();
			@class.itemController = itemController;
			@class.assembleModPanel_0 = this;
			this.entityNodeClass = node;
			this.item_0 = item;
			this.traderControllerClass = @class.itemController;
			base.ShowGameObject();
			this._itemView.Show(item, ItemRotation.Horizontal, @class.itemController, itemUiContext, insuranceCompany);
			this.method_1();
			@class.itemController.ExamineEvent += this.method_0;
			this.UI.AddDisposable(new Action(@class.method_0));
			this._itemCategory.text = string.Join(" > ", this.entityNodeClass.Category.Select(new Func<string, string>(AssembleModPanel.Class2757.class2757_0.method_0)).ToArray<string>());
		}

		// Token: 0x0600E744 RID: 59204 RVA: 0x002120B3 File Offset: 0x002102B3
		public void method_0(GEventArgs6 args)
		{
			this.method_1();
		}

		// Token: 0x0600E745 RID: 59205 RVA: 0x005AFA98 File Offset: 0x005ADC98
		public void method_1()
		{
			string text = this.traderControllerClass.Examined(this.item_0) ? Singleton<ItemFactoryClass>.Instance.BriefItemName(this.item_0, this.item_0.Name.Localized(null)) : "Unknown item".Localized(null);
			text = text.SubstringIfNecessary(50);
			string text2 = string.Format("<b>{0}</b> <color=#9AA3A8FF>({1})</color>", text, this.item_0.StackObjectsCount);
			MedKitComponent itemComponent = this.item_0.GetItemComponent<MedKitComponent>();
			if (itemComponent != null)
			{
				text2 += string.Format("  <sprite=1><size=14><color={1}>{0}</color>/{2}", itemComponent.HpResource, "#dc7730", itemComponent.MaxHpResource);
			}
			else
			{
				RepairableComponent[] array = this.item_0.GetItemComponentsInChildren(true).ToArray<RepairableComponent>();
				if (array.Length != 0)
				{
					double num = Math.Round((double)array.Sum(new Func<RepairableComponent, float>(AssembleModPanel.Class2757.class2757_0.method_1)), 1);
					double num2 = Math.Round((double)array.Sum(new Func<RepairableComponent, float>(AssembleModPanel.Class2757.class2757_0.method_2)), 1);
					string arg = (num * 100.0 / num2 <= 10.0) ? "#d80000" : "#9AA3A8FF";
					text2 += string.Format("  <sprite=0><size=14><color={1}>{0}</color>/{2}", num, arg, num2);
				}
			}
			this._itemName.text = text2;
		}

		// Token: 0x0600E746 RID: 59206 RVA: 0x002120BB File Offset: 0x002102BB
		public void OnPointerEnter([NotNull] PointerEventData eventData)
		{
		}

		// Token: 0x0600E747 RID: 59207 RVA: 0x002120BD File Offset: 0x002102BD
		public void OnPointerExit([NotNull] PointerEventData eventData)
		{
		}

		// Token: 0x0600E748 RID: 59208 RVA: 0x002120BF File Offset: 0x002102BF
		public void OnPointerClick([NotNull] PointerEventData eventData)
		{
		}

		// Token: 0x0600E749 RID: 59209 RVA: 0x002120C1 File Offset: 0x002102C1
		public override void Close()
		{
			this._itemView.Kill();
			base.Close();
		}

		// Token: 0x0400AF14 RID: 44820
		private const int int_0 = 50;

		// Token: 0x0400AF15 RID: 44821
		private const int int_1 = 10;

		// Token: 0x0400AF16 RID: 44822
		[SerializeField]
		private AssembleBuildItemView _itemView;

		// Token: 0x0400AF17 RID: 44823
		[SerializeField]
		private TextMeshProUGUI _itemName;

		// Token: 0x0400AF18 RID: 44824
		[SerializeField]
		private TextMeshProUGUI _itemCategory;

		// Token: 0x0400AF19 RID: 44825
		private EntityNodeClass entityNodeClass;

		// Token: 0x0400AF1A RID: 44826
		private Item item_0;

		// Token: 0x0400AF1B RID: 44827
		private TraderControllerClass traderControllerClass;

		// Token: 0x020033C9 RID: 13257
		[CompilerGenerated]
		[Serializable]
		public class Class2757
		{
			// Token: 0x06014968 RID: 84328 RVA: 0x0025786C File Offset: 0x00255A6C
			public string method_0(string x)
			{
				return x.Localized(null);
			}

			// Token: 0x06014969 RID: 84329 RVA: 0x00257875 File Offset: 0x00255A75
			public float method_1(RepairableComponent x)
			{
				return x.Durability;
			}

			// Token: 0x0601496A RID: 84330 RVA: 0x0025787D File Offset: 0x00255A7D
			public float method_2(RepairableComponent x)
			{
				return x.MaxDurability;
			}

			// Token: 0x04011413 RID: 70675
			public static readonly AssembleModPanel.Class2757 class2757_0 = new AssembleModPanel.Class2757();

			// Token: 0x04011414 RID: 70676
			public static Func<string, string> func_0;

			// Token: 0x04011415 RID: 70677
			public static Func<RepairableComponent, float> func_1;

			// Token: 0x04011416 RID: 70678
			public static Func<RepairableComponent, float> func_2;
		}

		// Token: 0x020033CA RID: 13258
		[CompilerGenerated]
		public class Class2758
		{
			// Token: 0x0601496C RID: 84332 RVA: 0x0025788D File Offset: 0x00255A8D
			public void method_0()
			{
				this.itemController.ExamineEvent -= this.assembleModPanel_0.method_0;
			}

			// Token: 0x04011417 RID: 70679
			public TraderControllerClass itemController;

			// Token: 0x04011418 RID: 70680
			public AssembleModPanel assembleModPanel_0;
		}
	}
}
