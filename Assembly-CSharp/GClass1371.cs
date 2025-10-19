using System;
using System.Text;

// Token: 0x02000D18 RID: 3352
public abstract class GClass1371
{
	// Token: 0x06006839 RID: 26681 RVA: 0x004287B0 File Offset: 0x004269B0
	public static string ToHexString(this byte[] bytes)
	{
		StringBuilder stringBuilder = new StringBuilder(bytes.Length * 2);
		foreach (byte b in bytes)
		{
			stringBuilder.Append("0123456789ABCDEF"[b >> 4]);
			stringBuilder.Append("0123456789ABCDEF"[(int)(b & 15)]);
		}
		return stringBuilder.ToString();
	}

	// Token: 0x0600683A RID: 26682 RVA: 0x0042880C File Offset: 0x00426A0C
	public static byte[] FromHexString(this string hex)
	{
		byte[] array = new byte[hex.Length / 2];
		int num = 0;
		int i = 0;
		while (i < hex.Length)
		{
			array[num] = (byte)(GClass1371.Int_0[(int)(char.ToUpper(hex[i]) - '0')] << 4 | GClass1371.Int_0[(int)(char.ToUpper(hex[i + 1]) - '0')]);
			i += 2;
			num++;
		}
		return array;
	}

	// Token: 0x04005BA1 RID: 23457
	[NonSerialized]
	public const string String_0 = "0123456789ABCDEF";

	// Token: 0x04005BA2 RID: 23458
	[NonSerialized]
	public static int[] Int_0 = new int[]
	{
		0,
		1,
		2,
		3,
		4,
		5,
		6,
		7,
		8,
		9,
		0,
		0,
		0,
		0,
		0,
		0,
		0,
		10,
		11,
		12,
		13,
		14,
		15
	};
}
