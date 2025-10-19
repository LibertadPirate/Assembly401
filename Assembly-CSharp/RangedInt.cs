using System;
using UnityEngine;

// Token: 0x0200090C RID: 2316
[Serializable]
public class RangedInt
{
	// Token: 0x17000AF1 RID: 2801
	// (get) Token: 0x06004AE6 RID: 19174 RVA: 0x001A9949 File Offset: 0x001A7B49
	public int Min
	{
		get
		{
			return this.min;
		}
	}

	// Token: 0x17000AF2 RID: 2802
	// (get) Token: 0x06004AE7 RID: 19175 RVA: 0x001A9951 File Offset: 0x001A7B51
	public int Max
	{
		get
		{
			return this.max;
		}
	}

	// Token: 0x06004AE8 RID: 19176 RVA: 0x001A9959 File Offset: 0x001A7B59
	public RangedInt(int min, int max)
	{
		this.min = min;
		this.max = max;
	}

	// Token: 0x06004AE9 RID: 19177 RVA: 0x001A997E File Offset: 0x001A7B7E
	public int Random()
	{
		return UnityEngine.Random.Range(this.min, this.max);
	}

	// Token: 0x06004AEA RID: 19178 RVA: 0x001A9991 File Offset: 0x001A7B91
	public int Clamp(int input)
	{
		return Mathf.Clamp(input, this.min, this.max);
	}

	// Token: 0x0400417A RID: 16762
	[SerializeField]
	public int min = 1;

	// Token: 0x0400417B RID: 16763
	[SerializeField]
	public int max = 10;
}
