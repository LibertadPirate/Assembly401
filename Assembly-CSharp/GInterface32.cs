using System;

// Token: 0x020006CB RID: 1739
public interface GInterface32<T> where T : GInterface31
{
	// Token: 0x060039C6 RID: 14790
	void Register(T component);

	// Token: 0x060039C7 RID: 14791
	void Unregister(T component);
}
