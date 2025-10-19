using System;
using UnityEngine;

// Token: 0x02001473 RID: 5235
public interface GInterface260 : IDisposable
{
	// Token: 0x0600A7E5 RID: 42981
	void Move(Vector3 direction);

	// Token: 0x0600A7E6 RID: 42982
	void Rotate();

	// Token: 0x0600A7E7 RID: 42983
	void MoveAccordingMousePosition();

	// Token: 0x0600A7E8 RID: 42984
	void SetPosition(object position);
}
