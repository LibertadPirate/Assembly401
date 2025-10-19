using System;
using UnityEngine;

// Token: 0x02000980 RID: 2432
public class Class707
{
	// Token: 0x06004FDB RID: 20443 RVA: 0x001AD2BF File Offset: 0x001AB4BF
	public void method_0(ref ComputeBuffer buf)
	{
		ComputeBuffer computeBuffer = buf;
		if (computeBuffer != null)
		{
			computeBuffer.Release();
		}
		buf = null;
	}

	// Token: 0x06004FDC RID: 20444 RVA: 0x003C55F4 File Offset: 0x003C37F4
	public void Release()
	{
		this.method_0(ref this._texturesOffsetsBuffer);
		this.method_0(ref this._allVerticesBuffer);
		this.method_0(ref this._verticesIDsForeground);
		this.method_0(ref this._verticesIDsBackground);
		this.method_0(ref this._allTransformsBuffer);
		this.method_0(ref this._allBoundsBuffer);
		this.method_0(ref this._allTrianglesBuffer);
		this.method_0(ref this._argsBuffer);
		this.method_0(ref this._verticesInstances);
		this.method_0(ref this._verticesLocalOffsets);
		this.method_0(ref this._instancesMeshesIndices);
		this.method_0(ref this._instanceIdToStartVertexId);
		this.method_0(ref this._meshesOffsets);
		this.method_0(ref this._meshesVerticesCounts);
		this.method_0(ref this._lightsProperties);
		this.method_0(ref this._materialsProperties);
		this.method_0(ref this._instancesEnable);
	}

	// Token: 0x0400467D RID: 18045
	public ComputeBuffer _texturesOffsetsBuffer;

	// Token: 0x0400467E RID: 18046
	public ComputeBuffer _allVerticesBuffer;

	// Token: 0x0400467F RID: 18047
	public ComputeBuffer _verticesIDsForeground;

	// Token: 0x04004680 RID: 18048
	public ComputeBuffer _verticesIDsBackground;

	// Token: 0x04004681 RID: 18049
	public ComputeBuffer _allTransformsBuffer;

	// Token: 0x04004682 RID: 18050
	public ComputeBuffer _allBoundsBuffer;

	// Token: 0x04004683 RID: 18051
	public ComputeBuffer _allTrianglesBuffer;

	// Token: 0x04004684 RID: 18052
	public ComputeBuffer _argsBuffer;

	// Token: 0x04004685 RID: 18053
	public ComputeBuffer _verticesInstances;

	// Token: 0x04004686 RID: 18054
	public ComputeBuffer _verticesLocalOffsets;

	// Token: 0x04004687 RID: 18055
	public ComputeBuffer _instancesMeshesIndices;

	// Token: 0x04004688 RID: 18056
	public ComputeBuffer _instanceIdToStartVertexId;

	// Token: 0x04004689 RID: 18057
	public ComputeBuffer _meshesOffsets;

	// Token: 0x0400468A RID: 18058
	public ComputeBuffer _meshesVerticesCounts;

	// Token: 0x0400468B RID: 18059
	public ComputeBuffer _lightsProperties;

	// Token: 0x0400468C RID: 18060
	public ComputeBuffer _materialsProperties;

	// Token: 0x0400468D RID: 18061
	public ComputeBuffer _instancesEnable;

	// Token: 0x020025FC RID: 9724
	public struct Struct179
	{
		// Token: 0x0400DED0 RID: 57040
		public int first;

		// Token: 0x0400DED1 RID: 57041
		public int second;
	}
}
