using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

// Token: 0x02000CE1 RID: 3297
public class GClass1337
{
	// Token: 0x0600660C RID: 26124 RVA: 0x001BC51B File Offset: 0x001BA71B
	public GClass1337(GInterface125 layerProcessor, List<AnimationClipPlayable> playables, List<AnimationClip> allClips)
	{
		this.Ginterface125_0 = layerProcessor;
		this.List_1 = playables;
		this.List_0 = allClips;
	}

	// Token: 0x0600660D RID: 26125 RVA: 0x00421EFC File Offset: 0x004200FC
	public void BlendClips(bool isInTransition, bool isTransitionWasInterrupted, float startTranNormalizedOffset, List<int> nextStateNodeIndexes, List<GStruct141> nodes, float stateSpeed, float nextStateSpeed)
	{
		AnimationMixerPlayable mixer = this.Ginterface125_0.Mixer;
		double time = mixer.GetTime<AnimationMixerPlayable>();
		double previousTime = mixer.GetPreviousTime<AnimationMixerPlayable>();
		double num = time - previousTime;
		float num2 = this.method_1(isInTransition, nextStateNodeIndexes, nodes, true) / stateSpeed;
		this.method_0(isInTransition, isTransitionWasInterrupted, startTranNormalizedOffset);
		if (num2 > Mathf.Epsilon)
		{
			this.Double_0 += num / (double)num2;
		}
		if (isInTransition)
		{
			float num3 = this.method_1(isInTransition, nextStateNodeIndexes, nodes, false) / nextStateSpeed;
			if (num3 > Mathf.Epsilon)
			{
				this.Double_1 += num / (double)num3;
			}
		}
		for (int i = 0; i < nodes.Count; i++)
		{
			int clipIndex = nodes[i].ClipIndex;
			if (isInTransition && nextStateNodeIndexes.IndexOf(clipIndex) != -1)
			{
				this.List_1[clipIndex].SetTime(this.Double_1 * (double)this.List_0[clipIndex].length);
			}
			else
			{
				this.List_1[clipIndex].SetTime(this.Double_0 * (double)this.List_0[clipIndex].length);
			}
		}
	}

	// Token: 0x0600660E RID: 26126 RVA: 0x00422018 File Offset: 0x00420218
	public void method_0(bool isInTransition, bool isTransitionWasInterrupted, float startTranNormalizedOffset)
	{
		if (isTransitionWasInterrupted)
		{
			this.Double_0 = this.Double_1;
			this.Double_1 = (double)startTranNormalizedOffset;
		}
		else if (this.Bool_0 != isInTransition)
		{
			this.Int_0++;
			if (isInTransition)
			{
				if (this.Int_0 % 2 == 1)
				{
					this.Double_0 = (double)startTranNormalizedOffset;
				}
				else
				{
					this.Double_1 = (double)startTranNormalizedOffset;
				}
			}
			else
			{
				this.Double_0 = this.Double_1;
				this.Double_1 = (double)startTranNormalizedOffset;
			}
		}
		this.Bool_0 = isInTransition;
	}

	// Token: 0x0600660F RID: 26127 RVA: 0x00422094 File Offset: 0x00420294
	public float method_1(bool isInTransition, List<int> nextStateNodeIndexes, List<GStruct141> nodes, bool calcOnlyCurrentStateWeights = true)
	{
		float num = 0f;
		int count = nodes.Count;
		for (int i = 0; i < count; i++)
		{
			GStruct141 gstruct = nodes[i];
			bool flag;
			if ((!(flag = (isInTransition && nextStateNodeIndexes.IndexOf(gstruct.ClipIndex) != -1)) && calcOnlyCurrentStateWeights) || (flag && !calcOnlyCurrentStateWeights))
			{
				num += gstruct.RawWeight;
			}
		}
		float num2 = 1f / num;
		float num3 = 0f;
		for (int j = 0; j < count; j++)
		{
			GStruct141 gstruct2 = nodes[j];
			bool flag2;
			if ((!(flag2 = (isInTransition && nextStateNodeIndexes.IndexOf(gstruct2.ClipIndex) != -1)) && calcOnlyCurrentStateWeights) || (flag2 && !calcOnlyCurrentStateWeights))
			{
				num3 += this.List_0[gstruct2.ClipIndex].length * gstruct2.RawWeight * num2 / gstruct2.TimeScale;
			}
		}
		return num3;
	}

	// Token: 0x040059A7 RID: 22951
	[NonSerialized]
	public double Double_0;

	// Token: 0x040059A8 RID: 22952
	[NonSerialized]
	public double Double_1;

	// Token: 0x040059A9 RID: 22953
	[NonSerialized]
	public GInterface123 Ginterface123_0;

	// Token: 0x040059AA RID: 22954
	[NonSerialized]
	public GInterface125 Ginterface125_0;

	// Token: 0x040059AB RID: 22955
	[NonSerialized]
	public List<AnimationClip> List_0;

	// Token: 0x040059AC RID: 22956
	[NonSerialized]
	public List<AnimationClipPlayable> List_1;

	// Token: 0x040059AD RID: 22957
	[NonSerialized]
	public int Int_0 = 1;

	// Token: 0x040059AE RID: 22958
	[NonSerialized]
	public bool Bool_0;
}
