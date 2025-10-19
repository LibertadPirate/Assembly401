using System;

// Token: 0x0200010B RID: 267
[Serializable]
public class IntFloat
{
	// Token: 0x06000729 RID: 1833 RVA: 0x0017A32E File Offset: 0x0017852E
	public IntFloat(int index, float val)
	{
		this.Index = index;
		this.Value = val;
	}

	// Token: 0x0400065E RID: 1630
	public int Index;

	// Token: 0x0400065F RID: 1631
	public float Value;
}
