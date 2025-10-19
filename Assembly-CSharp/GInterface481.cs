using System;
using UnityEngine;

// Token: 0x02001E5E RID: 7774
public interface GInterface481
{
	// Token: 0x0600EFA0 RID: 61344
	void HideModHighlight(bool overriding = false);

	// Token: 0x0600EFA1 RID: 61345
	void HighlightMod(Transform modTransform, Color color, bool overriding = false);

	// Token: 0x0600EFA2 RID: 61346
	Vector3 ScreenToWorldPoint(Vector3 position);
}
