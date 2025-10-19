using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI.Ragfair
{
	// Token: 0x02002084 RID: 8324
	public class CancellableFilterPanel : UIElement
	{
		// Token: 0x060103B3 RID: 66483 RVA: 0x002288FC File Offset: 0x00226AFC
		public void Awake()
		{
			this._cancelButton.onClick.AddListener(new UnityAction(this.method_0));
		}

		// Token: 0x060103B4 RID: 66484 RVA: 0x0061CE10 File Offset: 0x0061B010
		public void Show(RagFairClass ragFair, GClass3940 filter)
		{
			this.ragFairClass = ragFair;
			this.gclass3940_0 = filter;
			base.ShowGameObject();
			this._filterNameLabel.text = ("ragfair/" + filter.Type.ToString()).Localized(null) + " " + filter.Name;
		}

		// Token: 0x060103B6 RID: 66486 RVA: 0x00228922 File Offset: 0x00226B22
		[CompilerGenerated]
		public void method_0()
		{
			this.ragFairClass.RemoveCancellableFilter(this.gclass3940_0, true);
		}

		// Token: 0x0400C756 RID: 51030
		[SerializeField]
		private TextMeshProUGUI _filterNameLabel;

		// Token: 0x0400C757 RID: 51031
		[SerializeField]
		private Button _cancelButton;

		// Token: 0x0400C758 RID: 51032
		private RagFairClass ragFairClass;

		// Token: 0x0400C759 RID: 51033
		private GClass3940 gclass3940_0;

		// Token: 0x0400C75A RID: 51034
		private GClass3942 gclass3942_0;
	}
}
