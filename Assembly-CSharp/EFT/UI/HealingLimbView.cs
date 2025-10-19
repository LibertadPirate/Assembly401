using System;
using EFT.UI.Health;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001D76 RID: 7542
	public class HealingLimbView : UIElement
	{
		// Token: 0x170027D0 RID: 10192
		// (get) Token: 0x0600E6DE RID: 59102 RVA: 0x00211AED File Offset: 0x0020FCED
		public BodyPartView BodyPartView
		{
			get
			{
				return this._bodyPartView;
			}
		}

		// Token: 0x0600E6DF RID: 59103 RVA: 0x00211AF5 File Offset: 0x0020FCF5
		public void SetBackgroundColor(Color color)
		{
			this._background.color = color;
		}

		// Token: 0x0400AEC9 RID: 44745
		[SerializeField]
		private BodyPartView _bodyPartView;

		// Token: 0x0400AECA RID: 44746
		[SerializeField]
		private Image _background;
	}
}
