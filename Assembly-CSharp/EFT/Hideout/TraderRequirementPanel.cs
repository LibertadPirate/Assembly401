using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.UI;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.Hideout
{
	// Token: 0x0200144C RID: 5196
	public class TraderRequirementPanel : UIElement, GInterface258, GInterface489, IDisposable
	{
		// Token: 0x0600A694 RID: 42644 RVA: 0x001E696A File Offset: 0x001E4B6A
		public void Awake()
		{
			HoverTrigger orAddComponent = this._traderRequirementIcon.GetOrAddComponent<HoverTrigger>();
			this.simpleTooltip_0 = ItemUiContext.Instance.Tooltip;
			orAddComponent.OnHoverStart += this.method_0;
			orAddComponent.OnHoverEnd += this.method_1;
		}

		// Token: 0x0600A695 RID: 42645 RVA: 0x004F4EBC File Offset: 0x004F30BC
		public void Show(ItemUiContext itemUiContext, InventoryController inventoryController, Requirement requirement, EAreaType areaType, bool ignoreFulfillment)
		{
			TraderRequirementPanel.Class2009 @class = new TraderRequirementPanel.Class2009();
			@class.traderRequirementPanel_0 = this;
			@class.ignoreFulfillment = ignoreFulfillment;
			this.gclass2455_0 = (GClass2455)requirement;
			if (this.gclass2455_0.Trader != null)
			{
				this._traderRequirementIcon.Show(this.gclass2455_0);
			}
			base.ShowGameObject();
			this.UI.AddDisposable(requirement.OnFulfillmentChange.Bind(new Action(@class.method_0)));
		}

		// Token: 0x0600A696 RID: 42646 RVA: 0x001E69AA File Offset: 0x001E4BAA
		public override void Close()
		{
			this._traderRequirementIcon.Close();
			this._fulfilledStatus.Close();
			if (this.simpleTooltip_0 != null)
			{
				this.simpleTooltip_0.Close();
			}
			base.Close();
		}

		// Token: 0x0600A698 RID: 42648 RVA: 0x004F4F30 File Offset: 0x004F3130
		[CompilerGenerated]
		public void method_0(PointerEventData eventData)
		{
			string arg = this.gclass2455_0.Trader.Settings.Nickname.Localized(null);
			string text = string.Empty;
			GClass2455 gclass = this.gclass2455_0;
			TraderLoyaltyRequirement traderLoyaltyRequirement = gclass as TraderLoyaltyRequirement;
			if (traderLoyaltyRequirement == null)
			{
				if (gclass is TraderUnlockRequirement)
				{
					text = string.Format("Required <b>{0}</b> to be unlocked".Localized(null), arg);
				}
			}
			else
			{
				text = string.Format("Required <b>{0}</b>, level <b>{1}</b>".Localized(null), arg, traderLoyaltyRequirement.LoyaltyLevel);
			}
			this.simpleTooltip_0.Show(text, null, 0f, null);
		}

		// Token: 0x0600A699 RID: 42649 RVA: 0x001E69E9 File Offset: 0x001E4BE9
		[CompilerGenerated]
		public void method_1(PointerEventData eventData)
		{
			this.simpleTooltip_0.Close();
		}

		// Token: 0x040086CC RID: 34508
		private const string string_0 = "Required <b>{0}</b>, level <b>{1}</b>";

		// Token: 0x040086CD RID: 34509
		private const string string_1 = "Required <b>{0}</b> to be unlocked";

		// Token: 0x040086CE RID: 34510
		[SerializeField]
		private TraderRequirementIcon _traderRequirementIcon;

		// Token: 0x040086CF RID: 34511
		[SerializeField]
		private RequirementFulfilledStatus _fulfilledStatus;

		// Token: 0x040086D0 RID: 34512
		private GClass2455 gclass2455_0;

		// Token: 0x040086D1 RID: 34513
		private SimpleTooltip simpleTooltip_0;

		// Token: 0x02002E13 RID: 11795
		[CompilerGenerated]
		public class Class2009
		{
			// Token: 0x0601357B RID: 79227 RVA: 0x0024A1B3 File Offset: 0x002483B3
			public void method_0()
			{
				this.traderRequirementPanel_0._fulfilledStatus.Show(this.traderRequirementPanel_0.gclass2455_0.Fulfilled);
				this.traderRequirementPanel_0._fulfilledStatus.gameObject.SetActive(!this.ignoreFulfillment);
			}

			// Token: 0x0401002F RID: 65583
			public TraderRequirementPanel traderRequirementPanel_0;

			// Token: 0x04010030 RID: 65584
			public bool ignoreFulfillment;
		}
	}
}
