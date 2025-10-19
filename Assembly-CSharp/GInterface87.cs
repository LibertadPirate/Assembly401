using System;

// Token: 0x02000AA2 RID: 2722
public interface GInterface87
{
	// Token: 0x0600576F RID: 22383
	void SetAudioSourceContainer(SourceContainerClass sourceContainer);

	// Token: 0x06005770 RID: 22384
	void UpdateOcclusionEffects(SourceContainerClass sourceContainer, bool updateImmediately = false);

	// Token: 0x06005771 RID: 22385
	void Dispose();
}
