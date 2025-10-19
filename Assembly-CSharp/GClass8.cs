using System;

// Token: 0x020000D3 RID: 211
public abstract class GClass8
{
	// Token: 0x0600057E RID: 1406 RVA: 0x00179190 File Offset: 0x00177390
	public static void Shuffle<T>(T[] array)
	{
		new Random().Shuffle(array);
	}

	// Token: 0x0600057F RID: 1407 RVA: 0x0027DDBC File Offset: 0x0027BFBC
	public static void Shuffle<T>(this Random rng, T[] array)
	{
		int i = array.Length;
		while (i > 1)
		{
			int num = rng.Next(i--);
			int num2 = i;
			int num3 = num;
			T t = array[num];
			T t2 = array[i];
			array[num2] = t;
			array[num3] = t2;
		}
	}
}
