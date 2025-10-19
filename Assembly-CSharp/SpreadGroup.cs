using System;
using CommonAssets.Scripts.Audio;

// Token: 0x02000668 RID: 1640
[Serializable]
public class SpreadGroup
{
	// Token: 0x04002B99 RID: 11161
	public ELoudnessType LoudnessType = ELoudnessType.Normal;

	// Token: 0x04002B9A RID: 11162
	public int Falloff = 50;

	// Token: 0x04002B9B RID: 11163
	public float Volume = 1f;

	// Token: 0x04002B9C RID: 11164
	public TaggedClip[] Clips = Array.Empty<TaggedClip>();
}
