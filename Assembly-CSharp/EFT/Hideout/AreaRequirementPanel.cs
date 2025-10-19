using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.UI;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x02001433 RID: 5171
	public class AreaRequirementPanel : AreaPanel, GInterface258, GInterface489, IDisposable
	{
		// Token: 0x0600A622 RID: 42530 RVA: 0x004F44F0 File Offset: 0x004F26F0
		public void Show(ItemUiContext itemUiContext, InventoryController inventoryController, Requirement requirement, EAreaType areaType, bool ignoreFulfillment)
		{
			this.areaRequirement_0 = (AreaRequirement)requirement;
			AreaData areaData = this.areaRequirement_0.AreaData;
			if (areaData == null)
			{
				Debug.LogError(string.Format("Type {0} has not been found", this.areaRequirement_0.AreaType));
				return;
			}
			if (areaData.Template.Type == this.areaRequirement_0.AreaType && areaData.CurrentLevel >= this.areaRequirement_0.RequiredLevel)
			{
				this.Close();
				return;
			}
			this.Init(areaData, new Action<AreaPanel>(AreaRequirementPanel.Class2000.class2000_0.method_0));
			if (base.AreaIconCreated == null)
			{
				base.AreaIconCreated = UnityEngine.Object.Instantiate<AreaRequirementIcon>(base.AreaIcon as AreaRequirementIcon, base.Container);
			}
			((AreaRequirementIcon)base.AreaIconCreated).Show(base.Data, this.areaRequirement_0);
			this.UI.AddDisposable(new Action(this.method_3));
		}

		// Token: 0x0600A623 RID: 42531 RVA: 0x004F45F0 File Offset: 0x004F27F0
		public override void SetInfo()
		{
			if (this == null)
			{
				return;
			}
			bool fulfilled = this.areaRequirement_0.Fulfilled;
			base.AreaName.text = base.Data.Template.Name;
			base.AreaName.color = (fulfilled ? this._fulfilledColor : this._failedColor);
			this._fulfilledStatus.Show(fulfilled);
		}

		// Token: 0x0600A624 RID: 42532 RVA: 0x001E63B4 File Offset: 0x001E45B4
		public override void Close()
		{
			this._fulfilledStatus.Close();
			base.Close();
		}

		// Token: 0x0600A626 RID: 42534 RVA: 0x001E63CF File Offset: 0x001E45CF
		[CompilerGenerated]
		public void method_3()
		{
			base.AreaIconCreated.Close();
			UnityEngine.Object.Destroy(base.AreaIconCreated.gameObject);
			base.AreaIconCreated = null;
		}

		// Token: 0x04008680 RID: 34432
		[SerializeField]
		private Color _fulfilledColor;

		// Token: 0x04008681 RID: 34433
		[SerializeField]
		private Color _failedColor;

		// Token: 0x04008682 RID: 34434
		[SerializeField]
		private RequirementFulfilledStatus _fulfilledStatus;

		// Token: 0x04008683 RID: 34435
		private AreaRequirement areaRequirement_0;

		// Token: 0x02002E08 RID: 11784
		[CompilerGenerated]
		[Serializable]
		public class Class2000
		{
			// Token: 0x0601355B RID: 79195 RVA: 0x006C1328 File Offset: 0x006BF528
			public void method_0(AreaPanel arg)
			{
				GClass2447 areaBehaviour = arg.Data.Template.AreaBehaviour;
				HideoutController hideoutController = (areaBehaviour != null) ? areaBehaviour.Controller : null;
				if (hideoutController != null)
				{
					hideoutController.Select(arg.Data, true);
				}
			}

			// Token: 0x0401000F RID: 65551
			public static readonly AreaRequirementPanel.Class2000 class2000_0 = new AreaRequirementPanel.Class2000();

			// Token: 0x04010010 RID: 65552
			public static Action<AreaPanel> action_0;
		}
	}
}
