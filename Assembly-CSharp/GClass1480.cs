using System;

// Token: 0x02000E23 RID: 3619
public abstract class GClass1480
{
	// Token: 0x06007017 RID: 28695 RVA: 0x00449D54 File Offset: 0x00447F54
	static GClass1480()
	{
		for (uint num = 0U; num < 256U; num += 1U)
		{
			uint num2 = num;
			for (int i = 0; i < 16; i++)
			{
				for (int j = 0; j < 8; j++)
				{
					num2 = (((num2 & 1U) == 1U) ? (2197175160U ^ num2 >> 1) : (num2 >> 1));
				}
				GClass1480.Uint_1[(int)(checked((IntPtr)(unchecked((long)(i * 256) + (long)((ulong)num)))))] = num2;
			}
		}
	}

	// Token: 0x06007018 RID: 28696 RVA: 0x00449DC4 File Offset: 0x00447FC4
	public static uint Compute(byte[] input, int offset, int length)
	{
		uint num = uint.MaxValue;
		while (length >= 16)
		{
			uint num2 = GClass1480.Uint_1[768 + (int)input[offset + 12]] ^ GClass1480.Uint_1[512 + (int)input[offset + 13]] ^ GClass1480.Uint_1[256 + (int)input[offset + 14]] ^ GClass1480.Uint_1[(int)input[offset + 15]];
			uint num3 = GClass1480.Uint_1[1792 + (int)input[offset + 8]] ^ GClass1480.Uint_1[1536 + (int)input[offset + 9]] ^ GClass1480.Uint_1[1280 + (int)input[offset + 10]] ^ GClass1480.Uint_1[1024 + (int)input[offset + 11]];
			uint num4 = GClass1480.Uint_1[2816 + (int)input[offset + 4]] ^ GClass1480.Uint_1[2560 + (int)input[offset + 5]] ^ GClass1480.Uint_1[2304 + (int)input[offset + 6]] ^ GClass1480.Uint_1[2048 + (int)input[offset + 7]];
			num = (GClass1480.Uint_1[3840 + (int)((byte)num ^ input[offset])] ^ GClass1480.Uint_1[3584 + (int)((byte)(num >> 8) ^ input[offset + 1])] ^ GClass1480.Uint_1[3328 + (int)((byte)(num >> 16) ^ input[offset + 2])] ^ GClass1480.Uint_1[(int)(3072U + (num >> 24 ^ (uint)input[offset + 3]))] ^ num4 ^ num3 ^ num2);
			offset += 16;
			length -= 16;
		}
		while (--length >= 0)
		{
			num = (GClass1480.Uint_1[(int)((byte)(num ^ (uint)input[offset++]))] ^ num >> 8);
		}
		return num ^ uint.MaxValue;
	}

	// Token: 0x040061FC RID: 25084
	public const int ChecksumSize = 4;

	// Token: 0x040061FD RID: 25085
	[NonSerialized]
	public const uint Uint_0 = 2197175160U;

	// Token: 0x040061FE RID: 25086
	[NonSerialized]
	public static uint[] Uint_1 = new uint[4096];
}
