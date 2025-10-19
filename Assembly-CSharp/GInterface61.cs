using System;

// Token: 0x020009F3 RID: 2547
public interface GInterface61
{
	// Token: 0x06005304 RID: 21252
	void Initialize();

	// Token: 0x06005305 RID: 21253
	void Release(bool allowFadeOut = false, Action onCompleted = null);
}
