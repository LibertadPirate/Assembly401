using System;
using System.Collections.Generic;
using JsonType;
using UnityEngine;

namespace EFT.ItemGameSounds
{
	// Token: 0x02001523 RID: 5411
	public class ItemDropSounds : ScriptableObject
	{
		// Token: 0x0600AC25 RID: 44069 RVA: 0x00502260 File Offset: 0x00500460
		public SoundBank GetSoundBank(BaseBallistic.ESurfaceSound surfaceSound, EItemDropSoundType dropSoundType)
		{
			if (this.dictionary_0.Count != this.SurfaceSets.Length)
			{
				this.dictionary_0.Clear();
				foreach (ItemDropSurfaceSet itemDropSurfaceSet in this.SurfaceSets)
				{
					if (!this.dictionary_0.ContainsKey(itemDropSurfaceSet.Surface))
					{
						this.dictionary_0.Add(itemDropSurfaceSet.Surface, itemDropSurfaceSet);
					}
					else
					{
						Debug.LogError(itemDropSurfaceSet.Surface.ToString() + " surface sounds are duplicated");
					}
				}
			}
			if (!this.dictionary_0.ContainsKey(surfaceSound))
			{
				surfaceSound = this.DefaultSurfaceSound;
			}
			return this.dictionary_0[surfaceSound].GetBank(dropSoundType);
		}

		// Token: 0x04008A6C RID: 35436
		public AnimationCurve EnergyToVolumeCurve;

		// Token: 0x04008A6D RID: 35437
		public BaseBallistic.ESurfaceSound DefaultSurfaceSound;

		// Token: 0x04008A6E RID: 35438
		public ItemDropSurfaceSet[] SurfaceSets;

		// Token: 0x04008A6F RID: 35439
		private readonly Dictionary<BaseBallistic.ESurfaceSound, ItemDropSurfaceSet> dictionary_0 = new Dictionary<BaseBallistic.ESurfaceSound, ItemDropSurfaceSet>(GClass866<BaseBallistic.ESurfaceSound>.EqualityComparer);
	}
}
