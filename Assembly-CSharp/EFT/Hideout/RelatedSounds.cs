using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x02001446 RID: 5190
	[Serializable]
	public class RelatedSounds
	{
		// Token: 0x0600A677 RID: 42615 RVA: 0x001E6838 File Offset: 0x001E4A38
		public List<AudioClip> GetSounds(params EAreaActivityType[] soundTypes)
		{
			return soundTypes.Select(new Func<EAreaActivityType, AudioClip>(this.GetSound)).ToList<AudioClip>();
		}

		// Token: 0x0600A678 RID: 42616 RVA: 0x004F4BE8 File Offset: 0x004F2DE8
		public AudioClip GetSound(EAreaActivityType soundType)
		{
			AudioClip result;
			if (this.Data.TryGetValue(soundType, out result))
			{
				return result;
			}
			AudioClip result2;
			if (!this.FallbackSounds.TryGetValue(soundType, out result2))
			{
				return null;
			}
			return result2;
		}

		// Token: 0x040086AE RID: 34478
		public Dictionary<EAreaActivityType, AudioClip> Data = new Dictionary<EAreaActivityType, AudioClip>();

		// Token: 0x040086AF RID: 34479
		public AudioSequence WorkingSequence;

		// Token: 0x040086B0 RID: 34480
		[NonSerialized]
		public Dictionary<EAreaActivityType, AudioClip> FallbackSounds;
	}
}
