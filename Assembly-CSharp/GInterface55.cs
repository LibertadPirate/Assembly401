using System;
using UnityEngine;

// Token: 0x0200094C RID: 2380
public interface GInterface55
{
	// Token: 0x06004D1E RID: 19742
	void CustomUpdate();

	// Token: 0x06004D1F RID: 19743
	void Register();

	// Token: 0x17000B4C RID: 2892
	// (get) Token: 0x06004D20 RID: 19744
	float Radius { get; }

	// Token: 0x17000B4D RID: 2893
	// (get) Token: 0x06004D21 RID: 19745
	Vector3 Position { get; }

	// Token: 0x17000B4E RID: 2894
	// (get) Token: 0x06004D22 RID: 19746
	Vector3 ClearTransformPosition { get; }

	// Token: 0x17000B4F RID: 2895
	// (get) Token: 0x06004D23 RID: 19747
	Vector3 SafeMultithreadedPosition { get; }

	// Token: 0x17000B50 RID: 2896
	// (get) Token: 0x06004D24 RID: 19748
	bool IsAutocullVisible { get; }

	// Token: 0x17000B51 RID: 2897
	// (get) Token: 0x06004D25 RID: 19749
	int Index { get; }

	// Token: 0x17000B52 RID: 2898
	// (get) Token: 0x06004D26 RID: 19750
	float CullDistanceSqr { get; }

	// Token: 0x17000B53 RID: 2899
	// (get) Token: 0x06004D27 RID: 19751
	// (set) Token: 0x06004D28 RID: 19752
	bool CullByDistanceOnly { get; set; }

	// Token: 0x06004D29 RID: 19753
	void SetVisibility(bool isVisible);

	// Token: 0x17000B54 RID: 2900
	// (get) Token: 0x06004D2A RID: 19754
	// (set) Token: 0x06004D2B RID: 19755
	float SqrCameraDistance { get; set; }

	// Token: 0x17000B55 RID: 2901
	// (get) Token: 0x06004D2C RID: 19756
	bool IsVisible { get; }

	// Token: 0x17000B56 RID: 2902
	// (get) Token: 0x06004D2D RID: 19757
	// (set) Token: 0x06004D2E RID: 19758
	bool IsVisibleByCamera { get; set; }
}
