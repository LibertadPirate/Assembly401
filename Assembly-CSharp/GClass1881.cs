using System;
using System.Collections.Generic;

// Token: 0x02000FF1 RID: 4081
public class GClass1881<T> : Dictionary<float, T>
{
	// Token: 0x06007E78 RID: 32376 RVA: 0x00470874 File Offset: 0x0046EA74
	public GClass1881(params KeyValuePair<T, float>[] items)
	{
		float num = 0f;
		foreach (KeyValuePair<T, float> keyValuePair in items)
		{
			if (keyValuePair.Value > 0f)
			{
				num += keyValuePair.Value;
				base.Add(num, keyValuePair.Key);
			}
		}
		this.Float_0 = num;
	}

	// Token: 0x06007E79 RID: 32377 RVA: 0x004708D4 File Offset: 0x0046EAD4
	public T Random()
	{
		float num = GClass856.Random(0f, this.Float_0);
		foreach (float num2 in base.Keys)
		{
			if (num2 >= num)
			{
				return base[num2];
			}
		}
		return default(T);
	}

	// Token: 0x06007E7A RID: 32378 RVA: 0x0047094C File Offset: 0x0046EB4C
	public override string ToString()
	{
		string text = "";
		foreach (KeyValuePair<float, T> keyValuePair in this)
		{
			string[] array = new string[6];
			array[0] = text;
			array[1] = "{K:";
			array[2] = keyValuePair.Key.ToString();
			array[3] = "  v:";
			int num = 4;
			T value = keyValuePair.Value;
			array[num] = value.ToString();
			array[5] = "}";
			text = string.Concat(array);
		}
		return text;
	}

	// Token: 0x04006B2A RID: 27434
	[NonSerialized]
	public float Float_0;
}
