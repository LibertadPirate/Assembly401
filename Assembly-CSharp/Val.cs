using System;

// Token: 0x02000765 RID: 1893
[Serializable]
public class Val
{
	// Token: 0x04003335 RID: 13109
	public Val.Source From;

	// Token: 0x04003336 RID: 13110
	public Target To;

	// Token: 0x04003337 RID: 13111
	public ComponentType Component;

	// Token: 0x04003338 RID: 13112
	public float Intensity;

	// Token: 0x020024A8 RID: 9384
	public enum Source
	{
		// Token: 0x0400D8D1 RID: 55505
		MouseXVel,
		// Token: 0x0400D8D2 RID: 55506
		MouseXAcc,
		// Token: 0x0400D8D3 RID: 55507
		MouseYVel,
		// Token: 0x0400D8D4 RID: 55508
		MouseYAcc,
		// Token: 0x0400D8D5 RID: 55509
		MoveXVel,
		// Token: 0x0400D8D6 RID: 55510
		MoveYVel,
		// Token: 0x0400D8D7 RID: 55511
		MoveZVel,
		// Token: 0x0400D8D8 RID: 55512
		MoveXAcc,
		// Token: 0x0400D8D9 RID: 55513
		MoveYAcc,
		// Token: 0x0400D8DA RID: 55514
		MoveZAcc
	}
}
