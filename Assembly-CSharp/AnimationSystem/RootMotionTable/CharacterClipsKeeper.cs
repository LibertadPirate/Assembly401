using System;
using UnityEngine;

namespace AnimationSystem.RootMotionTable
{
	// Token: 0x02000D6D RID: 3437
	public class CharacterClipsKeeper : ScriptableObject
	{
		// Token: 0x0600697B RID: 27003 RVA: 0x0042A0C4 File Offset: 0x004282C4
		public int GetClipIndex(int layerIndex, AnimationClip clip)
		{
			CharacterClipsKeeper.AnimationClipData[] clips = this.Clips[layerIndex].clips;
			for (int i = 0; i < clips.Length; i++)
			{
				if (clips[i].clip.Equals(clip))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x04005CF7 RID: 23799
		public CharacterClipsKeeper.LayerData[] Clips;

		// Token: 0x02002783 RID: 10115
		[Serializable]
		public struct LayerData
		{
			// Token: 0x0400E575 RID: 58741
			public CharacterClipsKeeper.AnimationClipData[] clips;
		}

		// Token: 0x02002784 RID: 10116
		[Serializable]
		public struct AnimationClipData
		{
			// Token: 0x0400E576 RID: 58742
			public AnimationClip clip;

			// Token: 0x0400E577 RID: 58743
			public RootMotionBlendTable.ParameterRelatedCurve[] parameterRelatedCurves;
		}
	}
}
