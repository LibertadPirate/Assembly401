using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x02001416 RID: 5142
	public class AreaSubstrateSettings : SerializedScriptableObject
	{
		// Token: 0x170018AD RID: 6317
		// (get) Token: 0x0600A535 RID: 42293 RVA: 0x001E5B09 File Offset: 0x001E3D09
		public Dictionary<EPanelType, GInterface257> Panels
		{
			get
			{
				return this._areaRelatedPanels;
			}
		}

		// Token: 0x170018AE RID: 6318
		// (get) Token: 0x0600A536 RID: 42294 RVA: 0x001E5B11 File Offset: 0x001E3D11
		public Dictionary<EAreaStatus, PanelVisibilitySettings> VisibilitySettings
		{
			get
			{
				return this._panelsVisibilitySettings;
			}
		}

		// Token: 0x040085BC RID: 34236
		[SerializeField]
		private Dictionary<EPanelType, GInterface257> _areaRelatedPanels;

		// Token: 0x040085BD RID: 34237
		[SerializeField]
		private Dictionary<EAreaStatus, PanelVisibilitySettings> _panelsVisibilitySettings;
	}
}
