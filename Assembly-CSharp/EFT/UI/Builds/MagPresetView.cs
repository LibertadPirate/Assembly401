using System;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;

namespace EFT.UI.Builds
{
	// Token: 0x020020C9 RID: 8393
	[UsedImplicitly]
	public class MagPresetView : BuildListView<GClass3749<MagazineBuildPresetClass>, MagazineBuildPresetClass>
	{
		// Token: 0x0601069B RID: 67227 RVA: 0x0022AAA1 File Offset: 0x00228CA1
		public new void Show(GClass3749<MagazineBuildPresetClass> presetWrapper)
		{
			base.Show(presetWrapper);
		}

		// Token: 0x0601069C RID: 67228 RVA: 0x0022AAAA File Offset: 0x00228CAA
		public override void SetSelectedVisual(bool selected)
		{
			this._caliberField.text = "(" + MagazineBuildClass.GetCaliberName(this.BuildWrapper.Build.Caliber) + ")";
			base.SetSelectedVisual(selected);
		}

		// Token: 0x0400CA43 RID: 51779
		[SerializeField]
		private TMP_Text _caliberField;
	}
}
