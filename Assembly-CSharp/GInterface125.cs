using System;
using System.Collections.Generic;
using UnityEngine.Animations;

// Token: 0x02000CE2 RID: 3298
public interface GInterface125
{
	// Token: 0x17000E51 RID: 3665
	// (get) Token: 0x06006610 RID: 26128
	int NodesCount { get; }

	// Token: 0x17000E52 RID: 3666
	// (get) Token: 0x06006611 RID: 26129
	int LayerIndex { get; }

	// Token: 0x17000E53 RID: 3667
	// (get) Token: 0x06006612 RID: 26130
	AnimationMixerPlayable Mixer { get; }

	// Token: 0x06006613 RID: 26131
	void EnableProfiling(bool val);

	// Token: 0x06006614 RID: 26132
	List<GStruct141> GetLastProcessedActiveNodes();

	// Token: 0x06006615 RID: 26133
	bool IsNextStateClip(int clipIndex);

	// Token: 0x06006616 RID: 26134
	float GetNodeTime(int clipIndex);

	// Token: 0x06006617 RID: 26135
	float GetNodePreviousTime(int clipIndex);

	// Token: 0x06006618 RID: 26136
	void RaiseImmediateTransitionHappened();
}
