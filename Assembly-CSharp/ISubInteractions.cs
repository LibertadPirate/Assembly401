using System;

// Token: 0x02001E12 RID: 7698
public interface ISubInteractions
{
	// Token: 0x0600EC58 RID: 60504
	void SetSubInteractions<T>(ItemInfoInteractionsAbstractClass<T> contextInteractions) where T : struct, Enum;
}
