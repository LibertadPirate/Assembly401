using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001E41 RID: 7745
	[UsedImplicitly]
	public class InventoryClothingSelectionPanel : UIElement
	{
		// Token: 0x0600EDDB RID: 60891 RVA: 0x00217727 File Offset: 0x00215927
		public void Show(List<GClass3682> upperSuites, GClass3682 selectedUpperSuite, List<GClass3682> lowerSuites, GClass3682 selectedLowerSuite, bool isInMatching, Action<GClass3682> onSuiteSelected)
		{
			this.UI.Dispose();
			base.ShowGameObject();
			this.action_0 = onSuiteSelected;
			this.method_0(this._upperButtonDropDown, upperSuites, selectedUpperSuite, isInMatching);
			this.method_0(this._lowerButtonDropDown, lowerSuites, selectedLowerSuite, isInMatching);
		}

		// Token: 0x0600EDDC RID: 60892 RVA: 0x005C830C File Offset: 0x005C650C
		public void method_0(DropDownBox dropdownBox, List<GClass3682> suites, GClass3682 currentSuite, bool isInMatching)
		{
			InventoryClothingSelectionPanel.Class2909 @class = new InventoryClothingSelectionPanel.Class2909();
			@class.inventoryClothingSelectionPanel_0 = this;
			@class.suites = suites;
			dropdownBox.Show(@class.suites.Select(new Func<GClass3682, string>(InventoryClothingSelectionPanel.Class2908.class2908_0.method_0)), null);
			dropdownBox.UpdateValue(Mathf.Max(@class.suites.IndexOf(currentSuite), 0), true, null, null);
			dropdownBox.Interactable = !isInMatching;
			if (isInMatching)
			{
				dropdownBox.SetDisabledTooltip("UnavailableDuringMatching".Localized(null), false);
			}
			this.UI.SubscribeEvent<int>(dropdownBox.OnValueChanged, new Action<int>(@class.method_0));
			this.UI.AddDisposable<DropDownBox>(dropdownBox);
		}

		// Token: 0x0400B4EA RID: 46314
		[SerializeField]
		private DropDownBox _upperButtonDropDown;

		// Token: 0x0400B4EB RID: 46315
		[SerializeField]
		private DropDownBox _lowerButtonDropDown;

		// Token: 0x0400B4EC RID: 46316
		private Action<GClass3682> action_0;

		// Token: 0x020034D5 RID: 13525
		[CompilerGenerated]
		[Serializable]
		public class Class2908
		{
			// Token: 0x06014CCA RID: 85194 RVA: 0x00259D45 File Offset: 0x00257F45
			public string method_0(GClass3682 x)
			{
				return x.NameLocalizationKey.Localized(null);
			}

			// Token: 0x040117D3 RID: 71635
			public static readonly InventoryClothingSelectionPanel.Class2908 class2908_0 = new InventoryClothingSelectionPanel.Class2908();

			// Token: 0x040117D4 RID: 71636
			public static Func<GClass3682, string> func_0;
		}

		// Token: 0x020034D6 RID: 13526
		[CompilerGenerated]
		public class Class2909
		{
			// Token: 0x06014CCC RID: 85196 RVA: 0x00259D5B File Offset: 0x00257F5B
			public void method_0(int index)
			{
				Action<GClass3682> action_ = this.inventoryClothingSelectionPanel_0.action_0;
				if (action_ == null)
				{
					return;
				}
				action_(this.suites[index]);
			}

			// Token: 0x040117D5 RID: 71637
			public InventoryClothingSelectionPanel inventoryClothingSelectionPanel_0;

			// Token: 0x040117D6 RID: 71638
			public List<GClass3682> suites;
		}
	}
}
