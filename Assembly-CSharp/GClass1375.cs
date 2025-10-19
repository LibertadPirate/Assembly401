using System;
using UnityEngine;

// Token: 0x02000D24 RID: 3364
public class GClass1375
{
	// Token: 0x060068B1 RID: 26801 RVA: 0x001BDB58 File Offset: 0x001BBD58
	public GClass1375(float xMin, float xMax, float xResolution, float yMin, float yMax, float yResolution, bool checkBounds = false)
	{
		this.FloatQuantizerStruct = new FloatQuantizerStruct(xMin, xMax, xResolution, checkBounds);
		this.FloatQuantizerStruct_1 = new FloatQuantizerStruct(yMin, yMax, yResolution, checkBounds);
	}

	// Token: 0x060068B2 RID: 26802 RVA: 0x00428988 File Offset: 0x00426B88
	public Vector2 Write(GInterface131 bitWriterStream, Vector2 value)
	{
		return new Vector2
		{
			x = this.FloatQuantizerStruct.Write(bitWriterStream, value.x),
			y = this.FloatQuantizerStruct_1.Write(bitWriterStream, value.y)
		};
	}

	// Token: 0x060068B3 RID: 26803 RVA: 0x001BDB83 File Offset: 0x001BBD83
	public void Read(IDataReader bitReaderStream, out Vector2 value)
	{
		this.FloatQuantizerStruct.Read(bitReaderStream, out value.x);
		this.FloatQuantizerStruct_1.Read(bitReaderStream, out value.y);
	}

	// Token: 0x04005BAF RID: 23471
	[NonSerialized]
	public FloatQuantizerStruct FloatQuantizerStruct;

	// Token: 0x04005BB0 RID: 23472
	[NonSerialized]
	public FloatQuantizerStruct FloatQuantizerStruct_1;
}
