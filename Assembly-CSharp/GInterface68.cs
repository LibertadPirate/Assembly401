using System;
using Audio;

// Token: 0x02000A3E RID: 2622
public interface GInterface68
{
	// Token: 0x060054C6 RID: 21702
	void Log(EAudioLogLevel level, string message);

	// Token: 0x060054C7 RID: 21703
	void SetLogLevel(EAudioLogLevel levelMask);

	// Token: 0x060054C8 RID: 21704
	EAudioLogLevel GetCurrentLogLevelMask();
}
