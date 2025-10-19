using System;

// Token: 0x02000E8B RID: 3723
public class Class1031 : Interface5
{
	// Token: 0x060072E4 RID: 29412 RVA: 0x001C527E File Offset: 0x001C347E
	public Class1031(Func<Struct263, bool> condition)
	{
		this.Func_0 = condition;
	}

	// Token: 0x060072E5 RID: 29413 RVA: 0x001C528D File Offset: 0x001C348D
	public bool CanExecute(Struct263 continuation)
	{
		return this.Func_0(continuation);
	}

	// Token: 0x060072E6 RID: 29414 RVA: 0x001C529B File Offset: 0x001C349B
	public void Execute(ref Struct263 continuation)
	{
		continuation.Execute();
	}

	// Token: 0x0400638E RID: 25486
	[NonSerialized]
	public Func<Struct263, bool> Func_0;
}
