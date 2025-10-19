using System;
using UnityEngine;
using UnityEngine.Playables;

// Token: 0x02000CDD RID: 3293
public interface GInterface123
{
	// Token: 0x17000E47 RID: 3655
	// (get) Token: 0x060065E9 RID: 26089
	IAnimator FastAnimator { get; }

	// Token: 0x17000E48 RID: 3656
	// (get) Token: 0x060065EA RID: 26090
	PlayableGraph Graph { get; }

	// Token: 0x17000E49 RID: 3657
	// (get) Token: 0x060065EB RID: 26091
	int LayersCount { get; }

	// Token: 0x17000E4A RID: 3658
	// (get) Token: 0x060065EC RID: 26092
	bool ManualUpdateMode { get; }

	// Token: 0x060065ED RID: 26093
	void Play();

	// Token: 0x060065EE RID: 26094
	void Stop();

	// Token: 0x060065EF RID: 26095
	void Process(bool isVisible, float dt);

	// Token: 0x060065F0 RID: 26096
	void SetLayerWeight(int layerIndex, float weight);

	// Token: 0x060065F1 RID: 26097
	float GetLayerWeight(int layerIndex);

	// Token: 0x060065F2 RID: 26098
	void RaiseImmediateTransitionHappened(int layerIndex);

	// Token: 0x060065F3 RID: 26099
	void SetCuller(GInterface124 culler);

	// Token: 0x060065F4 RID: 26100
	GInterface125 GetLayerProcessor(int layerIndex);

	// Token: 0x060065F5 RID: 26101
	AnimationClip GetClipByIndex(int layerIndex, int clipIndex);
}
