using System;
using UnityEngine;

// Token: 0x02000D27 RID: 3367
public class GClass1378
{
	// Token: 0x060068B6 RID: 26806 RVA: 0x001BDBA9 File Offset: 0x001BBDA9
	public GClass1378(float xMin, float xMax, float xResolution, float yMin, float yMax, float yResolution, float zMin, float zMax, float zResolution, bool checkBounds = false)
	{
		this.FloatQuantizerStruct = new FloatQuantizerStruct(xMin, xMax, xResolution, checkBounds);
		this.FloatQuantizerStruct_1 = new FloatQuantizerStruct(yMin, yMax, yResolution, checkBounds);
		this.FloatQuantizerStruct_2 = new FloatQuantizerStruct(zMin, zMax, zResolution, checkBounds);
	}

	// Token: 0x060068B7 RID: 26807 RVA: 0x00428A38 File Offset: 0x00426C38
	public Vector3 Write(GInterface131 bitWriterStream, Vector3 value)
	{
		return new Vector3
		{
			x = this.FloatQuantizerStruct.Write(bitWriterStream, value.x),
			y = this.FloatQuantizerStruct_1.Write(bitWriterStream, value.y),
			z = this.FloatQuantizerStruct_2.Write(bitWriterStream, value.z)
		};
	}

	// Token: 0x060068B8 RID: 26808 RVA: 0x001BDBE7 File Offset: 0x001BBDE7
	public void Read(IDataReader bitReaderStream, out Vector3 value)
	{
		this.FloatQuantizerStruct.Read(bitReaderStream, out value.x);
		this.FloatQuantizerStruct_1.Read(bitReaderStream, out value.y);
		this.FloatQuantizerStruct_2.Read(bitReaderStream, out value.z);
	}

	// Token: 0x060068B9 RID: 26809 RVA: 0x00428A9C File Offset: 0x00426C9C
	public override string ToString()
	{
		return string.Format("{0}: {1}, {2}: {3}, {4}: {5}", new object[]
		{
			"_xFloatQuantizer",
			this.FloatQuantizerStruct,
			"_yFloatQuantizer",
			this.FloatQuantizerStruct_1,
			"_zFloatQuantizer",
			this.FloatQuantizerStruct_2
		});
	}

	// Token: 0x060068BA RID: 26810 RVA: 0x00428AFC File Offset: 0x00426CFC
	public Bounds GetBounds()
	{
		return new Bounds
		{
			min = new Vector3(this.FloatQuantizerStruct.Min, this.FloatQuantizerStruct_1.Min, this.FloatQuantizerStruct_2.Min),
			max = new Vector3(this.FloatQuantizerStruct.Max, this.FloatQuantizerStruct_1.Max, this.FloatQuantizerStruct_2.Max)
		};
	}

	// Token: 0x04005BB1 RID: 23473
	[NonSerialized]
	public FloatQuantizerStruct FloatQuantizerStruct;

	// Token: 0x04005BB2 RID: 23474
	[NonSerialized]
	public FloatQuantizerStruct FloatQuantizerStruct_1;

	// Token: 0x04005BB3 RID: 23475
	[NonSerialized]
	public FloatQuantizerStruct FloatQuantizerStruct_2;
}
