using System;
using UnityEngine;

// Token: 0x020008F0 RID: 2288
[Serializable]
public class PixelationUtilities
{
	// Token: 0x04004011 RID: 16401
	public GClass979.PixelationMode Mode;

	// Token: 0x04004012 RID: 16402
	public Shader PixelationShader;

	// Token: 0x04004013 RID: 16403
	[Range(2f, 2048f)]
	public float BlockCount = 256f;

	// Token: 0x04004014 RID: 16404
	[Range(0f, 1f)]
	public float Alpha = 1f;

	// Token: 0x04004015 RID: 16405
	public Texture PixelationMask;
}
