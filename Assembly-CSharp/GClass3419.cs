using System;

// Token: 0x02001AA4 RID: 6820
public class GClass3419 : GClass3418, GInterface431, GInterface430, IRaiseEvents, IRollback
{
	// Token: 0x0600D064 RID: 53348 RVA: 0x00200F7D File Offset: 0x001FF17D
	public GClass3419(GInterface433 operationResult) : base(operationResult)
	{
	}

	// Token: 0x0600D065 RID: 53349 RVA: 0x00200F86 File Offset: 0x001FF186
	public static implicit operator GStruct153(GClass3419 loadMegResult)
	{
		return new GStruct153(loadMegResult);
	}
}
