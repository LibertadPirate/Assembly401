using System;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x020000BA RID: 186
[Serializable]
public class TOD_ReflectionParameters
{
	// Token: 0x040003C8 RID: 968
	[Tooltip("Reflection probe mode.")]
	public TOD_ReflectionType Mode;

	// Token: 0x040003C9 RID: 969
	[Tooltip("Clear flags to use for the reflection.")]
	public ReflectionProbeClearFlags ClearFlags = ReflectionProbeClearFlags.Skybox;

	// Token: 0x040003CA RID: 970
	[Tooltip("Layers to include in the reflection.")]
	public LayerMask CullingMask = 0;

	// Token: 0x040003CB RID: 971
	[Tooltip("Time slicing behaviour to spread out rendering cost over multiple frames.")]
	public ReflectionProbeTimeSlicingMode TimeSlicing;

	// Token: 0x040003CC RID: 972
	[Tooltip("Refresh interval of the reflection cubemap in seconds.")]
	[GAttribute0(0f)]
	public float UpdateInterval = 1f;
}
