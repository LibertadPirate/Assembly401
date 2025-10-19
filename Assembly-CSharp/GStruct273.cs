using System;

// Token: 0x020011CE RID: 4558
public struct GStruct273
{
	// Token: 0x06008F13 RID: 36627 RVA: 0x004A69C8 File Offset: 0x004A4BC8
	public override string ToString()
	{
		return string.Format("{0} :{1}, {2}: {3}, {4}: {5}", new object[]
		{
			"RealConditionalId",
			this.RealConditionalId,
			"ConditionalIdHash",
			this.ConditionalIdHash,
			"Conditions",
			this.Conditions.ToShortString()
		});
	}

	// Token: 0x040076BF RID: 30399
	[NonSerialized]
	public string RealConditionalId;

	// Token: 0x040076C0 RID: 30400
	public int ConditionalIdHash;

	// Token: 0x040076C1 RID: 30401
	public GStruct382<GStruct274> Conditions;
}
