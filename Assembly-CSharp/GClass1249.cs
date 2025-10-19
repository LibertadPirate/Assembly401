using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Koenigz.PerfectCulling;
using Koenigz.PerfectCulling.EFT;

// Token: 0x02000C19 RID: 3097
public abstract class GClass1249
{
	// Token: 0x06005F94 RID: 24468 RVA: 0x003FD8AC File Offset: 0x003FBAAC
	public static GClass1252 Compress(this CullingGroupData data)
	{
		if (data.Indices != null && data.Indices.Length != 0)
		{
			List<int> list = new List<int>();
			ushort[] indices = data.Indices;
			Array.Sort<ushort>(indices);
			GClass1249.smethod_0((int)indices[0], list);
			for (int i = 1; i < indices.Length; i++)
			{
				GClass1249.smethod_0((int)(indices[i] - indices[i - 1]), list);
			}
			GClass1232 gclass = new GClass1232();
			gclass.Reset();
			for (int j = 0; j < list.Count; j++)
			{
				int num;
				if (list[j] <= 1)
				{
					num = 0;
				}
				else if (list[j] <= 3)
				{
					num = 1;
				}
				else if (list[j] <= 7)
				{
					num = 2;
				}
				else
				{
					if (list[j] > 15)
					{
						throw new Exception("Hmm");
					}
					num = 3;
				}
				gclass.Write((uint)num, 2);
				gclass.Write((uint)list[j], (int)PerfectCullingVolumeBakeData.BITS[num]);
			}
			gclass.Flush();
			byte[] array = new byte[gclass.Length];
			Array.Copy(gclass.Buffer, array, gclass.Length);
			return new GClass1252
			{
				numIndices = (ushort)list.Count,
				compressedIndexArray = array
			};
		}
		return new GClass1252
		{
			numIndices = 0,
			compressedIndexArray = null
		};
	}

	// Token: 0x06005F95 RID: 24469 RVA: 0x001B7D19 File Offset: 0x001B5F19
	[CompilerGenerated]
	public static void smethod_0(int value, List<int> values)
	{
		while (value >= 15)
		{
			values.Add(15);
			value -= 15;
		}
		values.Add(value);
	}
}
