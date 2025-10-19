using System;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

// Token: 0x02001555 RID: 5461
public abstract class Class2112
{
	// Token: 0x0600AD68 RID: 44392 RVA: 0x00507234 File Offset: 0x00505434
	public static bool smethod_0(this Texture texture)
	{
		return texture != null && texture.height == 1024 && texture.width == 1024 && texture.anisoLevel == 1 && texture.dimension == TextureDimension.Tex2D && texture.filterMode == FilterMode.Bilinear && texture.graphicsFormat == GraphicsFormat.RGBA_DXT5_UNorm && texture.mipMapBias == 0f && texture.mipmapCount == 11 && texture.texelSize == new Vector2(0.0009765625f, 0.0009765625f) && texture.wrapMode == TextureWrapMode.Repeat && texture.wrapModeU == TextureWrapMode.Repeat && texture.wrapModeV == TextureWrapMode.Repeat && texture.wrapModeW == TextureWrapMode.Repeat;
	}

	// Token: 0x04008BB4 RID: 35764
	[NonSerialized]
	public const int Int_0 = 11;
}
