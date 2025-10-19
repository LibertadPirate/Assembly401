using System;
using Audio.AudioCulling;
using UnityEngine;

// Token: 0x02000B19 RID: 2841
public interface GInterface94
{
	// Token: 0x17000D13 RID: 3347
	// (get) Token: 0x06005A1F RID: 23071
	EAudibleState CurrentAudibleState { get; }

	// Token: 0x17000D14 RID: 3348
	// (get) Token: 0x06005A20 RID: 23072
	Vector3 CurrentPosition { get; }

	// Token: 0x17000D15 RID: 3349
	// (get) Token: 0x06005A21 RID: 23073
	float SqrMaxDistance { get; }

	// Token: 0x14000108 RID: 264
	// (add) Token: 0x06005A22 RID: 23074
	// (remove) Token: 0x06005A23 RID: 23075
	event Action<EAudibleState> AudibleStateChanged;

	// Token: 0x06005A24 RID: 23076
	void ChangeAudibleState(EAudibleState state);
}
