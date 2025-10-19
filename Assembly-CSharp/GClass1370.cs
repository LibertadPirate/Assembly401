using System;
using UnityEngine;

// Token: 0x02000D15 RID: 3349
public abstract class GClass1370
{
	// Token: 0x06006833 RID: 26675 RVA: 0x001BDA48 File Offset: 0x001BBC48
	public static uint QuantizeFloatValue(this FloatQuantizerStruct floatQuantizer, float value)
	{
		return (uint)Mathf.FloorToInt(Mathf.Clamp((value - floatQuantizer.Min) / floatQuantizer.Delta, 0f, 1f) * (float)floatQuantizer.MaxIntegerValue + 0.5f);
	}

	// Token: 0x06006834 RID: 26676 RVA: 0x001BDA7B File Offset: 0x001BBC7B
	public static float DequantizeUIntValue(this FloatQuantizerStruct floatQuantizer, uint value)
	{
		return value / (float)floatQuantizer.MaxIntegerValue * floatQuantizer.Delta + floatQuantizer.Min;
	}

	// Token: 0x06006835 RID: 26677 RVA: 0x004286B8 File Offset: 0x004268B8
	public static float Write(this FloatQuantizerStruct floatQuantizer, GInterface131 bitWriterStream, float value)
	{
		uint value2 = floatQuantizer.QuantizeFloatValue(value);
		bitWriterStream.WriteBits(value2, floatQuantizer.BitsRequired);
		return floatQuantizer.DequantizeUIntValue(value2);
	}

	// Token: 0x06006836 RID: 26678 RVA: 0x001BDA96 File Offset: 0x001BBC96
	public static void Read(this FloatQuantizerStruct floatQuantizer, IDataReader bitReaderStream, out float value)
	{
		value = floatQuantizer.DequantizeUIntValue(bitReaderStream.ReadBits(floatQuantizer.BitsRequired));
	}
}
