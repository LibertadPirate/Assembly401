using System;
using UnityEngine;

namespace WindowsManagerUtilities
{
	// Token: 0x02000986 RID: 2438
	[Serializable]
	public struct MaterialParameters
	{
		// Token: 0x06004FE2 RID: 20450 RVA: 0x001AD2E8 File Offset: 0x001AB4E8
		public MaterialParameters(Material material, string mainTexName)
		{
			this = default(MaterialParameters);
			this.Init(material, mainTexName);
		}

		// Token: 0x06004FE3 RID: 20451 RVA: 0x003C58F4 File Offset: 0x003C3AF4
		public void Init(Material material, string mainTexName)
		{
			Color color = material.GetColor("_Color");
			float @float = material.GetFloat("_Smoothness");
			float float2 = material.GetFloat("_Metallic");
			float float3 = material.GetFloat("_AlphaOffset");
			float float4 = material.GetFloat("_DirtStrength");
			float float5 = material.GetFloat("_GlobalReflectionStrength");
			Vector2 textureOffset = material.GetTextureOffset(mainTexName);
			Vector2 textureScale = material.GetTextureScale(mainTexName);
			this.BakedParameters = new Vector4(float2, float3, float4, float5);
			this.MainColor = new Vector4(color.r, color.g, color.b, @float);
			this.MainTexTilingOffset = new Vector4(textureScale.x, textureScale.y, textureOffset.x, textureOffset.y);
			this.SpecTexTilingOffset = Vector4.zero;
		}

		// Token: 0x040046AB RID: 18091
		public Vector4 BakedParameters;

		// Token: 0x040046AC RID: 18092
		public Vector4 MainColor;

		// Token: 0x040046AD RID: 18093
		public Vector4 MainTexTilingOffset;

		// Token: 0x040046AE RID: 18094
		public Vector4 SpecTexTilingOffset;
	}
}
