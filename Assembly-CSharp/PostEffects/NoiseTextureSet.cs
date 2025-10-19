using System;
using UnityEngine;

namespace PostEffects
{
	// Token: 0x020009C9 RID: 2505
	public class NoiseTextureSet : ScriptableObject
	{
		// Token: 0x0600521E RID: 21022 RVA: 0x001AEC94 File Offset: 0x001ACE94
		public Texture2D GetTexture()
		{
			return this.GetTexture(Time.frameCount);
		}

		// Token: 0x0600521F RID: 21023 RVA: 0x001AECA1 File Offset: 0x001ACEA1
		public Texture2D GetTexture(int frameCount)
		{
			return this._textures[frameCount % this._textures.Length];
		}

		// Token: 0x0400488B RID: 18571
		[SerializeField]
		private Texture2D[] _textures;
	}
}
