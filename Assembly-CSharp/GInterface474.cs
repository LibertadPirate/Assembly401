using System;

// Token: 0x02001DAA RID: 7594
public interface GInterface474<in T> where T : Enum
{
	// Token: 0x0600E88C RID: 59532
	void TransitionToState(T state);

	// Token: 0x0600E88D RID: 59533
	void SetState(T state);

	// Token: 0x0600E88E RID: 59534
	void Stop();
}
