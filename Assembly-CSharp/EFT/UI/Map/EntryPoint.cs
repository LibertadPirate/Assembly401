using System;
using UnityEngine;

namespace EFT.UI.Map
{
	// Token: 0x020020CA RID: 8394
	[Serializable]
	public class EntryPoint
	{
		// Token: 0x14000456 RID: 1110
		// (add) Token: 0x0601069E RID: 67230 RVA: 0x0062B028 File Offset: 0x00629228
		// (remove) Token: 0x0601069F RID: 67231 RVA: 0x0062B060 File Offset: 0x00629260
		public event Action<EntryPoint> OnDisable;

		// Token: 0x060106A0 RID: 67232 RVA: 0x0022AAEA File Offset: 0x00228CEA
		public void Disable()
		{
			if (this.OnDisable != null)
			{
				this.OnDisable(this);
			}
		}

		// Token: 0x0400CA44 RID: 51780
		[NonSerialized]
		public int Index;

		// Token: 0x0400CA45 RID: 51781
		public string Name;

		// Token: 0x0400CA46 RID: 51782
		public Vector2 PositionOnMap;

		// Token: 0x0400CA47 RID: 51783
		public bool IsActive = true;

		// Token: 0x0400CA48 RID: 51784
		public bool Locked;

		// Token: 0x0400CA49 RID: 51785
		public string[] OpenExtractionPoints;

		// Token: 0x0400CA4A RID: 51786
		public bool ShowRadius;

		// Token: 0x0400CA4B RID: 51787
		public float Radius = 1f;

		// Token: 0x0400CA4C RID: 51788
		public Color32 MainColor;
	}
}
