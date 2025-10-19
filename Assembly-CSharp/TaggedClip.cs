using System;
using UnityEngine;

// Token: 0x02000669 RID: 1641
[Serializable]
public class TaggedClip
{
	// Token: 0x04002B9D RID: 11165
	public AudioClip Clip;

	// Token: 0x04002B9E RID: 11166
	public int Mask;

	// Token: 0x04002B9F RID: 11167
	public float Volume;

	// Token: 0x04002BA0 RID: 11168
	public int Falloff;

	// Token: 0x04002BA1 RID: 11169
	public int NetId;

	// Token: 0x04002BA2 RID: 11170
	public float Length;

	// Token: 0x04002BA3 RID: 11171
	[NonSerialized]
	public bool Exclude;
}
