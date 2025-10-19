using System;

// Token: 0x0200151F RID: 5407
public interface GInterface268 : IDisposable
{
	// Token: 0x0600AC0C RID: 44044
	void PlayInteractionSound(bool hasSpecialItem = false);

	// Token: 0x0600AC0D RID: 44045
	void StopInteractionSound(bool interactionSuccess, bool hasSpecialItem = false);
}
