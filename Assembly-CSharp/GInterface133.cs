using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000D74 RID: 3444
public interface GInterface133
{
	// Token: 0x17000EFB RID: 3835
	// (get) Token: 0x060069D9 RID: 27097
	string Name { get; }

	// Token: 0x17000EFC RID: 3836
	// (get) Token: 0x060069DA RID: 27098
	int ParameterXHash { get; }

	// Token: 0x17000EFD RID: 3837
	// (get) Token: 0x060069DB RID: 27099
	int ParameterYHash { get; }

	// Token: 0x17000EFE RID: 3838
	// (get) Token: 0x060069DC RID: 27100
	float MaxClipTime { get; }

	// Token: 0x17000EFF RID: 3839
	// (get) Token: 0x060069DD RID: 27101
	bool IsLooping { get; }

	// Token: 0x17000F00 RID: 3840
	// (get) Token: 0x060069DE RID: 27102
	Vector3 PosMotion { get; }

	// Token: 0x17000F01 RID: 3841
	// (get) Token: 0x060069DF RID: 27103
	Quaternion PosRotation { get; }

	// Token: 0x060069E0 RID: 27104
	Vector3 ComputeRootPosition(float deltaTime, float stateNormalizedTime, GInterface134 parametersCache);

	// Token: 0x060069E1 RID: 27105
	Quaternion ComputeDeltaRotation(float deltaTime, GInterface134 parametersCache);

	// Token: 0x060069E2 RID: 27106
	float ComputeClipTime(GInterface134 parametersCache);

	// Token: 0x060069E3 RID: 27107
	void ComputeActiveClips(List<GStruct141> nodes, GInterface134 parametersCache);
}
