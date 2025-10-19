using System;
using UnityEngine;

namespace EFT.Impostors
{
	// Token: 0x02001547 RID: 5447
	[Serializable]
	public struct ImpostorPropBlock
	{
		// Token: 0x17001A44 RID: 6724
		// (get) Token: 0x0600ACF9 RID: 44281 RVA: 0x001EAEAC File Offset: 0x001E90AC
		public static int Stride
		{
			get
			{
				return 80;
			}
		}

		// Token: 0x04008B59 RID: 35673
		public uint _Index;

		// Token: 0x04008B5A RID: 35674
		public float _Frames;

		// Token: 0x04008B5B RID: 35675
		public float _ImpostorSize;

		// Token: 0x04008B5C RID: 35676
		public float _TextureBias;

		// Token: 0x04008B5D RID: 35677
		public float _Parallax;

		// Token: 0x04008B5E RID: 35678
		public float _DepthSize;

		// Token: 0x04008B5F RID: 35679
		public float _ClipMask;

		// Token: 0x04008B60 RID: 35680
		public float _AI_ShadowBias;

		// Token: 0x04008B61 RID: 35681
		public float _AI_ShadowView;

		// Token: 0x04008B62 RID: 35682
		public float _Hemi;

		// Token: 0x04008B63 RID: 35683
		public Vector4 _Offset;

		// Token: 0x04008B64 RID: 35684
		public Vector4 _AI_SizeOffset;

		// Token: 0x04008B65 RID: 35685
		public Vector2 padding;
	}
}
