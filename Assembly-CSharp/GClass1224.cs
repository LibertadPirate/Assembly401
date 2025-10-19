using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000BC9 RID: 3017
public abstract class GClass1224
{
	// Token: 0x04005348 RID: 21320
	public const int MaxRenderers = 65535;

	// Token: 0x04005349 RID: 21321
	public const int SampleBatchCount = 2048;

	// Token: 0x0400534A RID: 21322
	public const int CamBakeLayer = 30;

	// Token: 0x0400534B RID: 21323
	public const bool SafetyChecks = true;

	// Token: 0x0400534C RID: 21324
	public static readonly HashSet<Type> SupportedRendererTypes = new HashSet<Type>
	{
		typeof(MeshRenderer),
		typeof(SkinnedMeshRenderer)
	};

	// Token: 0x0400534D RID: 21325
	public static Color ClearColor = Color.black;

	// Token: 0x0400534E RID: 21326
	public static bool AllowSceneReload = true;

	// Token: 0x0400534F RID: 21327
	public static bool EFTSceneBakeMode = true;

	// Token: 0x04005350 RID: 21328
	public static readonly string MultiSceneTempPath = "Assets/PerfectCulling_Temp.unity";

	// Token: 0x04005351 RID: 21329
	public static readonly string ResourcesFolder = "Perfect Culling";
}
