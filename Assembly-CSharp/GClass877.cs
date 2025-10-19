using System;
using UnityEngine;

// Token: 0x020006F1 RID: 1777
public abstract class GClass877
{
	// Token: 0x02002444 RID: 9284
	public struct GStruct57
	{
		// Token: 0x060113C9 RID: 70601 RVA: 0x006545A0 File Offset: 0x006527A0
		public Hash128 ComputeHash()
		{
			Hash128 result = Hash128.Compute("h");
			result.Append(this.vertCount);
			result.Append<Vector3>(this.verts);
			result.Append(this.indCount);
			result.Append<int>(this.indices);
			result.Append(this.colorCount);
			result.Append<Color>(this.colors);
			return result;
		}

		// Token: 0x060113CA RID: 70602 RVA: 0x00654608 File Offset: 0x00652808
		public override string ToString()
		{
			return string.Format("vc={0} - {1} ic={2} - {3} cc={4} - {5}", new object[]
			{
				this.vertCount,
				Hash128.Compute<Vector3>(this.verts),
				this.indCount,
				Hash128.Compute<int>(this.indices),
				this.colorCount,
				Hash128.Compute<Color>(this.colors)
			});
		}

		// Token: 0x0400D70A RID: 55050
		public int vertCount;

		// Token: 0x0400D70B RID: 55051
		public Vector3[] verts;

		// Token: 0x0400D70C RID: 55052
		public int indCount;

		// Token: 0x0400D70D RID: 55053
		public int[] indices;

		// Token: 0x0400D70E RID: 55054
		public int colorCount;

		// Token: 0x0400D70F RID: 55055
		public Color[] colors;
	}

	// Token: 0x02002445 RID: 9285
	public struct GStruct58
	{
		// Token: 0x0400D710 RID: 55056
		public Vector3 boundsCenter;

		// Token: 0x0400D711 RID: 55057
		public Vector3 boundsSize;

		// Token: 0x0400D712 RID: 55058
		public Matrix4x4 mat4x4;
	}

	// Token: 0x02002446 RID: 9286
	public struct GStruct59
	{
		// Token: 0x060113CB RID: 70603 RVA: 0x00654688 File Offset: 0x00652888
		public Hash128 ComputeHash()
		{
			Hash128 result = this.meshData.ComputeHash();
			result.Append<GClass877.GStruct58>(this.transformations);
			return result;
		}

		// Token: 0x0400D713 RID: 55059
		public GClass877.GStruct57 meshData;

		// Token: 0x0400D714 RID: 55060
		public int transformationCount;

		// Token: 0x0400D715 RID: 55061
		public GClass877.GStruct58[] transformations;

		// Token: 0x0400D716 RID: 55062
		public int renderMode;

		// Token: 0x02003944 RID: 14660
		public enum NativeMeshRenderMode
		{
			// Token: 0x040126CA RID: 75466
			TriangleFill,
			// Token: 0x040126CB RID: 75467
			Wireframe
		}
	}

	// Token: 0x02002447 RID: 9287
	public class GClass878
	{
		// Token: 0x0400D717 RID: 55063
		public string NativeLibPath;

		// Token: 0x0400D718 RID: 55064
		public Vector3[] SamplingPositions;

		// Token: 0x0400D719 RID: 55065
		public GClass877.GStruct59[] NativeMeshRenderers;
	}
}
