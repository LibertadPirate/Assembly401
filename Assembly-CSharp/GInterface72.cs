using System;
using UnityEngine;

// Token: 0x02000A44 RID: 2628
public interface GInterface72
{
	// Token: 0x17000C48 RID: 3144
	// (get) Token: 0x060054D5 RID: 21717
	bool IsPositionTracked { get; }

	// Token: 0x17000C49 RID: 3145
	// (get) Token: 0x060054D6 RID: 21718
	Vector3 Position { get; }

	// Token: 0x060054D7 RID: 21719
	void StartTracking(Transform tracker, Vector3 positionOffset = default(Vector3));

	// Token: 0x060054D8 RID: 21720
	void StopTracking();

	// Token: 0x060054D9 RID: 21721
	void UpdatePosition();
}
