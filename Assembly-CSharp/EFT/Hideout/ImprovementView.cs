using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.UI;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.Hideout
{
	// Token: 0x020013C3 RID: 5059
	public class ImprovementView : UIElement
	{
		// Token: 0x170017E9 RID: 6121
		// (get) Token: 0x0600A1F9 RID: 41465 RVA: 0x001E399A File Offset: 0x001E1B9A
		// (set) Token: 0x0600A1FA RID: 41466 RVA: 0x001E39A2 File Offset: 0x001E1BA2
		public InventoryController InventoryController_0 { get; set; }

		// Token: 0x170017EA RID: 6122
		// (get) Token: 0x0600A1FB RID: 41467 RVA: 0x001E39AB File Offset: 0x001E1BAB
		// (set) Token: 0x0600A1FC RID: 41468 RVA: 0x001E39B3 File Offset: 0x001E1BB3
		public ItemUiContext ItemUiContext_0 { get; set; }

		// Token: 0x170017EB RID: 6123
		// (get) Token: 0x0600A1FD RID: 41469 RVA: 0x001E39BC File Offset: 0x001E1BBC
		// (set) Token: 0x0600A1FE RID: 41470 RVA: 0x001E39C4 File Offset: 0x001E1BC4
		public AreaData AreaData_0 { get; set; }

		// Token: 0x0600A1FF RID: 41471 RVA: 0x004E75A4 File Offset: 0x004E57A4
		public void Show(ItemUiContext itemUiContext, InventoryController inventoryController, GClass2427 improvement, AreaData area)
		{
			ImprovementView.Class1929 @class = new ImprovementView.Class1929();
			@class.improvementView_0 = this;
			@class.area = area;
			this.ItemUiContext_0 = itemUiContext;
			this.InventoryController_0 = inventoryController;
			this.AreaData_0 = @class.area;
			this.gclass2427_0 = improvement;
			this._startButton.OnClick.AddListener(new UnityAction(this.method_5));
			this.UI.AddDisposable(@class.area.ImprovementsUpdated.Subscribe(new Action(@class.method_0)));
			this.gclass3822_0 = this.UI.AddViewList<Requirement, ItemRequirementPanel>(improvement.Requirements, this._requiredItemTemplate, this._requiredItemsContainer, new Action<Requirement, ItemRequirementPanel>(@class.method_1));
			this.method_0();
			this.ShowGameObject();
		}

		// Token: 0x0600A200 RID: 41472 RVA: 0x004E7668 File Offset: 0x004E5868
		public void method_0()
		{
			this.method_1();
			this.method_2();
			if (this.gclass2427_0.Waiting)
			{
				this.method_6();
			}
			if (this.gclass2427_0.Processing)
			{
				this.method_7();
			}
			if (this.gclass2427_0.Completed)
			{
				this.method_8();
			}
		}

		// Token: 0x0600A201 RID: 41473 RVA: 0x004E76BC File Offset: 0x004E58BC
		public void method_1()
		{
			bool interactable;
			string tooltip = (interactable = this.method_3()) ? string.Empty : "hideout/Requirements are not fulfilled";
			this._startButton.SetDisabledTooltip(tooltip, false);
			this._startButton.Interactable = interactable;
		}

		// Token: 0x0600A202 RID: 41474 RVA: 0x004E76FC File Offset: 0x004E58FC
		public void method_2()
		{
			string text = TimeSpan.FromSeconds((double)this.gclass2427_0.ImprovementTime).TimeLeftShortFormat('\n');
			this._expectedTime.SetMonospaceText(text, true);
		}

		// Token: 0x0600A203 RID: 41475 RVA: 0x001E39CD File Offset: 0x001E1BCD
		public new void ShowGameObject()
		{
			base.gameObject.SetActive(true);
		}

		// Token: 0x0600A204 RID: 41476 RVA: 0x001E39DB File Offset: 0x001E1BDB
		public bool method_3()
		{
			return this.gclass2427_0.Requirements.All(new Func<Requirement, bool>(ImprovementView.Class1928.class1928_0.method_0));
		}

		// Token: 0x0600A205 RID: 41477 RVA: 0x004E7730 File Offset: 0x004E5930
		public void UpdateView()
		{
			if (this == null)
			{
				return;
			}
			this.method_0();
			if (this.gclass3822_0 == null)
			{
				return;
			}
			foreach (KeyValuePair<Requirement, ItemRequirementPanel> keyValuePair in this.gclass3822_0)
			{
				Requirement requirement;
				ItemRequirementPanel itemRequirementPanel;
				keyValuePair.Deconstruct(out requirement, out itemRequirementPanel);
				Requirement requirement2 = requirement;
				itemRequirementPanel.Show(this.ItemUiContext_0, this.InventoryController_0, requirement2, this.AreaData_0.Template.Type, false);
			}
		}

		// Token: 0x0600A206 RID: 41478 RVA: 0x004E77C4 File Offset: 0x004E59C4
		public void Update()
		{
			DateTime utcNow = EFTDateTimeClass.UtcNow;
			if ((utcNow - this.dateTime_0).TotalSeconds < 1.0)
			{
				return;
			}
			this.dateTime_0 = utcNow;
			this.method_4();
		}

		// Token: 0x0600A207 RID: 41479 RVA: 0x004E7804 File Offset: 0x004E5A04
		public void method_4()
		{
			if (this.gclass2427_0.Completed)
			{
				this._status.SetMonospaceText(ImprovementView.string_1.Localized(null), true);
			}
			if (this.gclass2427_0.Processing)
			{
				float f = (float)this.gclass2427_0.TimePassed() / (float)this.gclass2427_0.ImprovementTime * 100f;
				this._status.SetMonospaceText(ImprovementView.string_0.Localized(null) + " (" + this.gclass2427_0.TimeLeft().ToTimeString() + ")", true);
				this._percentageText.SetMonospaceText(string.Format("{0}%", Mathf.FloorToInt(f)), true);
			}
		}

		// Token: 0x0600A208 RID: 41480 RVA: 0x001E3A0C File Offset: 0x001E1C0C
		public void method_5()
		{
			if (!this.method_3())
			{
				return;
			}
			Singleton<HideoutClass>.Instance.StartImprovement(this.gclass2427_0, this.AreaData_0.Template.Type).HandleExceptions();
		}

		// Token: 0x0600A209 RID: 41481 RVA: 0x001E3A3C File Offset: 0x001E1C3C
		public void method_6()
		{
			this._startButton.gameObject.SetActive(true);
			this._percentagePanel.SetActive(false);
			this._expectedTimePanel.SetActive(true);
			this._status.gameObject.SetActive(false);
		}

		// Token: 0x0600A20A RID: 41482 RVA: 0x001E3A78 File Offset: 0x001E1C78
		public void method_7()
		{
			this._startButton.gameObject.SetActive(false);
			this._percentagePanel.SetActive(true);
			this._expectedTimePanel.SetActive(false);
			this._status.gameObject.SetActive(true);
		}

		// Token: 0x0600A20B RID: 41483 RVA: 0x001E3AB4 File Offset: 0x001E1CB4
		public void method_8()
		{
			this._startButton.gameObject.SetActive(false);
			this._percentagePanel.SetActive(false);
			this._expectedTimePanel.SetActive(false);
			this._status.gameObject.SetActive(true);
		}

		// Token: 0x040083F5 RID: 33781
		[Space]
		[SerializeField]
		private DefaultUIButton _startButton;

		// Token: 0x040083F6 RID: 33782
		[Space]
		[SerializeField]
		private GameObject _percentagePanel;

		// Token: 0x040083F7 RID: 33783
		[SerializeField]
		private TextMeshProUGUI _percentageText;

		// Token: 0x040083F8 RID: 33784
		[SerializeField]
		private GameObject _expectedTimePanel;

		// Token: 0x040083F9 RID: 33785
		[SerializeField]
		private TextMeshProUGUI _expectedTime;

		// Token: 0x040083FA RID: 33786
		[Space]
		[SerializeField]
		private TextMeshProUGUI _status;

		// Token: 0x040083FB RID: 33787
		[Space]
		[SerializeField]
		private ItemRequirementPanel _requiredItemTemplate;

		// Token: 0x040083FC RID: 33788
		[SerializeField]
		private Transform _requiredItemsContainer;

		// Token: 0x040083FD RID: 33789
		[CompilerGenerated]
		private InventoryController inventoryController_0;

		// Token: 0x040083FE RID: 33790
		[CompilerGenerated]
		private ItemUiContext itemUiContext_0;

		// Token: 0x040083FF RID: 33791
		[CompilerGenerated]
		private AreaData areaData_0;

		// Token: 0x04008400 RID: 33792
		protected const string REQUIREMENTS_NOT_FULFILLED = "hideout/Requirements are not fulfilled";

		// Token: 0x04008401 RID: 33793
		private const int int_0 = 1;

		// Token: 0x04008402 RID: 33794
		private DateTime dateTime_0;

		// Token: 0x04008403 RID: 33795
		private static readonly string string_0 = "hideout/Improvement is established";

		// Token: 0x04008404 RID: 33796
		private static readonly string string_1 = "hideout/Improvement completed";

		// Token: 0x04008405 RID: 33797
		private GClass3822<Requirement, ItemRequirementPanel> gclass3822_0;

		// Token: 0x04008406 RID: 33798
		private bool bool_0;

		// Token: 0x04008407 RID: 33799
		private bool bool_1;

		// Token: 0x04008408 RID: 33800
		private GClass2427 gclass2427_0;

		// Token: 0x02002D8E RID: 11662
		[CompilerGenerated]
		[Serializable]
		public class Class1928
		{
			// Token: 0x060133DA RID: 78810 RVA: 0x00248E5C File Offset: 0x0024705C
			public bool method_0(Requirement v)
			{
				return v.Fulfilled;
			}

			// Token: 0x0400FE1A RID: 65050
			public static readonly ImprovementView.Class1928 class1928_0 = new ImprovementView.Class1928();

			// Token: 0x0400FE1B RID: 65051
			public static Func<Requirement, bool> func_0;
		}

		// Token: 0x02002D8F RID: 11663
		[CompilerGenerated]
		public class Class1929
		{
			// Token: 0x060133DC RID: 78812 RVA: 0x00248E6C File Offset: 0x0024706C
			public void method_0()
			{
				this.improvementView_0.UpdateView();
			}

			// Token: 0x060133DD RID: 78813 RVA: 0x00248E79 File Offset: 0x00247079
			public void method_1(Requirement requirement, ItemRequirementPanel itemView)
			{
				itemView.Show(this.improvementView_0.ItemUiContext_0, this.improvementView_0.InventoryController_0, requirement, this.area.Template.Type, false);
			}

			// Token: 0x0400FE1C RID: 65052
			public ImprovementView improvementView_0;

			// Token: 0x0400FE1D RID: 65053
			public AreaData area;
		}
	}
}
