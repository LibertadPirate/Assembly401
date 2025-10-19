using System;

// Token: 0x02001AA8 RID: 6824
public class GClass3422 : GClass3421, GInterface433, IExecute, IRollback, IRaiseEvents
{
	// Token: 0x0600D06F RID: 53359 RVA: 0x0020100E File Offset: 0x001FF20E
	public GClass3422(GClass3421 result) : base(result)
	{
	}

	// Token: 0x0600D070 RID: 53360 RVA: 0x00201017 File Offset: 0x001FF217
	public override GStruct153 Execute()
	{
		base.Execute();
		return InteractionsHandlerClass.SplitToNowhere(this.Item_0, base.Count, this.TraderControllerClass, this.IIdGenerator, false);
	}
}
