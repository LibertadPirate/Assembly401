using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.UI;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.Hideout
{
	// Token: 0x0200144B RID: 5195
	public class SkillRequirementPanel : UIElement, GInterface258, GInterface489, IDisposable
	{
		// Token: 0x0600A691 RID: 42641 RVA: 0x004F4E34 File Offset: 0x004F3034
		public void Show(ItemUiContext itemUiContext, InventoryController inventoryController, Requirement requirement, EAreaType areaType, bool ignoreFulfillment)
		{
			SkillRequirementPanel.Class2008 @class = new SkillRequirementPanel.Class2008();
			@class.skillRequirementPanel_0 = this;
			@class.ignoreFulfillment = ignoreFulfillment;
			@class.skillRequirement = (SkillRequirement)requirement;
			base.ShowGameObject();
			this.simpleTooltip_0 = ItemUiContext.Instance.Tooltip;
			this._skillIcon.Show(@class.skillRequirement.FakeSkill, new Action<bool, PointerEventData>(@class.method_0));
			this.UI.AddDisposable(requirement.OnFulfillmentChange.Bind(new Action(@class.method_1)));
		}

		// Token: 0x0600A692 RID: 42642 RVA: 0x001E692B File Offset: 0x001E4B2B
		public override void Close()
		{
			this._fulfilledStatus.Close();
			this._skillIcon.Close();
			if (this.simpleTooltip_0 != null)
			{
				this.simpleTooltip_0.Close();
			}
			base.Close();
		}

		// Token: 0x040086C8 RID: 34504
		private const string string_0 = "Required skill <b>{0}</b>, level <b>{1}</b>";

		// Token: 0x040086C9 RID: 34505
		[SerializeField]
		private SkillRequirementIcon _skillIcon;

		// Token: 0x040086CA RID: 34506
		[SerializeField]
		private RequirementFulfilledStatus _fulfilledStatus;

		// Token: 0x040086CB RID: 34507
		private SimpleTooltip simpleTooltip_0;

		// Token: 0x02002E12 RID: 11794
		[CompilerGenerated]
		public class Class2008
		{
			// Token: 0x06013578 RID: 79224 RVA: 0x006C17AC File Offset: 0x006BF9AC
			public void method_0(bool hover, PointerEventData eventData)
			{
				if (hover)
				{
					string arg = this.skillRequirement.SkillName.Localized(null);
					int skillLevel = this.skillRequirement.SkillLevel;
					this.skillRequirementPanel_0.simpleTooltip_0.Show(string.Format("Required skill <b>{0}</b>, level <b>{1}</b>".Localized(null), arg, skillLevel), null, 0f, null);
					return;
				}
				this.skillRequirementPanel_0.simpleTooltip_0.Close();
			}

			// Token: 0x06013579 RID: 79225 RVA: 0x0024A170 File Offset: 0x00248370
			public void method_1()
			{
				this.skillRequirementPanel_0._fulfilledStatus.Show(this.skillRequirement.Fulfilled);
				this.skillRequirementPanel_0._fulfilledStatus.gameObject.SetActive(!this.ignoreFulfillment);
			}

			// Token: 0x0401002C RID: 65580
			public SkillRequirement skillRequirement;

			// Token: 0x0401002D RID: 65581
			public SkillRequirementPanel skillRequirementPanel_0;

			// Token: 0x0401002E RID: 65582
			public bool ignoreFulfillment;
		}
	}
}
