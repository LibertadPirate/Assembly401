using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x02001429 RID: 5161
	[Serializable]
	public class HideoutCustomizationIcons : SerializedScriptableObject
	{
		// Token: 0x0600A5B6 RID: 42422 RVA: 0x004F26E0 File Offset: 0x004F08E0
		public Sprite GetSprite(string id)
		{
			if (this._allSprites.IsNullOrEmpty<KeyValuePair<string, Sprite>>())
			{
				this._allSprites.AddRange(this.Areas);
				this._allSprites.AddRange(this.Floors);
				this._allSprites.AddRange(this.Walls);
				this._allSprites.AddRange(this.Ceilings);
				this._allSprites.AddRange(this.ShootingRangeMarks);
			}
			return this._allSprites.GetValueOrDefault(id);
		}

		// Token: 0x04008628 RID: 34344
		public Dictionary<string, Sprite> Areas = new Dictionary<string, Sprite>();

		// Token: 0x04008629 RID: 34345
		public Dictionary<string, Sprite> Floors = new Dictionary<string, Sprite>();

		// Token: 0x0400862A RID: 34346
		public Dictionary<string, Sprite> Walls = new Dictionary<string, Sprite>();

		// Token: 0x0400862B RID: 34347
		public Dictionary<string, Sprite> Ceilings = new Dictionary<string, Sprite>();

		// Token: 0x0400862C RID: 34348
		public Dictionary<string, Sprite> ShootingRangeMarks = new Dictionary<string, Sprite>();

		// Token: 0x0400862D RID: 34349
		public Dictionary<string, Texture> ShootingRangeMarkTextures = new Dictionary<string, Texture>();

		// Token: 0x0400862E RID: 34350
		private Dictionary<string, Sprite> _allSprites = new Dictionary<string, Sprite>();
	}
}
