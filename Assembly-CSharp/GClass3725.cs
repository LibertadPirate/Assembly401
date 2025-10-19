using System;
using UnityEngine;

// Token: 0x02001D31 RID: 7473
public class GClass3725 : GInterface470
{
	// Token: 0x0600E4D5 RID: 58581 RVA: 0x005A6A4C File Offset: 0x005A4C4C
	public GClass3725(int randomsCount, int seed)
	{
		this.Int_0 = seed;
		this.Int_1 = randomsCount;
		this.Gclass3730_0 = new GClass3730(randomsCount, seed, 0);
		this.Gclass3727_0 = new GClass3727(randomsCount, seed, 0);
		this.Gclass3729_0 = new GClass3729(randomsCount, seed, 0);
		this.Gclass3731_0 = new GClass3731(randomsCount, seed, 0);
	}

	// Token: 0x0600E4D6 RID: 58582 RVA: 0x0021027F File Offset: 0x0020E47F
	public Quaternion GetRandomRotation(int random)
	{
		return this.Gclass3730_0.GetRandom(random);
	}

	// Token: 0x0600E4D7 RID: 58583 RVA: 0x0021028D File Offset: 0x0020E48D
	public float GetRandomFloat(int random)
	{
		return this.Gclass3727_0.GetRandom(random);
	}

	// Token: 0x0600E4D8 RID: 58584 RVA: 0x0021029B File Offset: 0x0020E49B
	public float GetNormalDistributedRandomFloat(int random, float mean, float stdDiviation)
	{
		return this.Gclass3731_0.GetNormalDistributedValue(random, mean, stdDiviation);
	}

	// Token: 0x0600E4D9 RID: 58585 RVA: 0x002102AB File Offset: 0x0020E4AB
	public Vector3 GetRandomDirection(int random)
	{
		return this.Gclass3729_0.GetRandom(random);
	}

	// Token: 0x0600E4DA RID: 58586 RVA: 0x002102B9 File Offset: 0x0020E4B9
	public override string ToString()
	{
		return string.Format("Random with seed: {0} capacity: {1}", this.Int_0, this.Int_1);
	}

	// Token: 0x0400ACC6 RID: 44230
	[NonSerialized]
	public GClass3730 Gclass3730_0;

	// Token: 0x0400ACC7 RID: 44231
	[NonSerialized]
	public GClass3727 Gclass3727_0;

	// Token: 0x0400ACC8 RID: 44232
	[NonSerialized]
	public GClass3729 Gclass3729_0;

	// Token: 0x0400ACC9 RID: 44233
	[NonSerialized]
	public GClass3731 Gclass3731_0;

	// Token: 0x0400ACCA RID: 44234
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400ACCB RID: 44235
	[NonSerialized]
	public int Int_1;
}
