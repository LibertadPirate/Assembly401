using System;
using BitPacking;
using UnityEngine;

// Token: 0x02000D20 RID: 3360
public class GClass1373
{
	// Token: 0x060068AA RID: 26794 RVA: 0x001BDAD0 File Offset: 0x001BBCD0
	public GClass1373(float resolution, BitPackingTag tag)
	{
		this.Float_0 = resolution;
		this.BitPackingTag_0 = tag;
	}

	// Token: 0x060068AB RID: 26795 RVA: 0x00428874 File Offset: 0x00426A74
	public void Write(GInterface131 writer, Quaternion quaternion)
	{
		quaternion.Normalize();
		int num = -1;
		float num2 = float.MinValue;
		for (int i = 0; i < 4; i++)
		{
			float num3 = Mathf.Abs(quaternion[i]);
			if (num3 > num2)
			{
				num2 = num3;
				num = i;
			}
		}
		writer.WriteLimitedInt32(num, 0, 3, BitPackingTag.QuaternionQuantizer);
		float num4 = (float)((quaternion[num] < 0f) ? -1 : 1);
		for (int j = 0; j < 4; j++)
		{
			if (j != num)
			{
				float value = quaternion[j] * num4;
				writer.WriteLimitedFloat(value, -1f, 1f, this.Float_0, this.BitPackingTag_0);
			}
		}
	}

	// Token: 0x060068AC RID: 26796 RVA: 0x00428918 File Offset: 0x00426B18
	public void Read(IDataReader reader, out Quaternion quaternion)
	{
		quaternion = Quaternion.identity;
		int num = reader.ReadLimitedInt32(0, 3);
		float num2 = 0f;
		for (int i = 0; i < 4; i++)
		{
			if (i != num)
			{
				float num3 = reader.ReadLimitedFloat(-1f, 1f, this.Float_0);
				quaternion[i] = num3;
				num2 += num3 * num3;
			}
		}
		quaternion[num] = Mathf.Sqrt(1f - num2);
	}

	// Token: 0x04005BA6 RID: 23462
	[NonSerialized]
	public float Float_0;

	// Token: 0x04005BA7 RID: 23463
	[NonSerialized]
	public BitPackingTag BitPackingTag_0;
}
