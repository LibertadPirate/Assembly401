using System;
using System.Collections.Generic;
using AnimationSystem.RootMotionTable;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

// Token: 0x02000CE3 RID: 3299
public class GClass1338 : GInterface125
{
	// Token: 0x17000E54 RID: 3668
	// (get) Token: 0x06006619 RID: 26137 RVA: 0x001BC53F File Offset: 0x001BA73F
	public int NodesCount
	{
		get
		{
			return this.List_2.Count;
		}
	}

	// Token: 0x17000E55 RID: 3669
	// (get) Token: 0x0600661A RID: 26138 RVA: 0x001BC54C File Offset: 0x001BA74C
	public int LayerIndex
	{
		get
		{
			return this.Int_0;
		}
	}

	// Token: 0x17000E56 RID: 3670
	// (get) Token: 0x0600661B RID: 26139 RVA: 0x001BC554 File Offset: 0x001BA754
	public AnimationMixerPlayable Mixer
	{
		get
		{
			return this.AnimationMixerPlayable_0;
		}
	}

	// Token: 0x0600661C RID: 26140 RVA: 0x00422180 File Offset: 0x00420380
	public GClass1338(int layerIndex, GInterface123 animator, GInterface134 parametersCache, RootMotionBlendTable rootMotionBlendTable, CharacterClipsKeeper clipsKeeper, List<AnimationClip> allClips)
	{
		this.Int_0 = layerIndex;
		this.Ginterface123_0 = animator;
		this.Ianimator_0 = this.Ginterface123_0.FastAnimator;
		this.Ginterface134_0 = parametersCache;
		this.RootMotionBlendTable_0 = rootMotionBlendTable;
		this.CharacterClipsKeeper_0 = clipsKeeper;
		this.List_2 = new List<AnimationClipPlayable>(clipsKeeper.Clips[layerIndex].clips.Length);
		this.LootStateClass = new LootStateClass(animator, this, this.List_2);
		this.Gclass1337_0 = new GClass1337(this, this.List_2, allClips);
		this.AnimationMixerPlayable_0 = this.method_3(allClips);
	}

	// Token: 0x0600661D RID: 26141 RVA: 0x0042226C File Offset: 0x0042046C
	public void Process(float dt)
	{
		AnimatorStateInfoWrapper currentAnimatorStateInfo = this.Ianimator_0.GetCurrentAnimatorStateInfo(this.Int_0);
		GClass1448 gclass;
		this.RootMotionBlendTable_0._loadedNodes.TryGetValue(currentAnimatorStateInfo.fullPathHash, out gclass);
		if (gclass == null)
		{
			return;
		}
		this.List_0.Clear();
		this.List_1.Clear();
		this.List_6.Clear();
		gclass.ComputeActiveClips(this.List_0, this.Ginterface134_0);
		bool flag = this.Ianimator_0.IsInTransition(this.Int_0);
		bool isTransitionWasInterrupted = false;
		float startTranNormalizedOffset = 0f;
		float nextStateSpeed = 1f;
		if (flag)
		{
			float transitionNormalizedTime = this.Ianimator_0.GetTransitionNormalizedTime(this.Int_0);
			AnimatorStateInfoWrapper nextAnimatorStateInfo = this.Ianimator_0.GetNextAnimatorStateInfo(this.Int_0);
			GClass1448 gclass2;
			this.RootMotionBlendTable_0._loadedNodes.TryGetValue(nextAnimatorStateInfo.fullPathHash, out gclass2);
			startTranNormalizedOffset = this.Ianimator_0.GetCurrentTransitionStartOffset(this.Int_0);
			nextStateSpeed = nextAnimatorStateInfo.speed;
			if (this.Int_2 != -1 && (this.Int_1 != currentAnimatorStateInfo.fullPathHash || this.Int_2 != nextAnimatorStateInfo.fullPathHash))
			{
				isTransitionWasInterrupted = true;
			}
			if (gclass2 != null)
			{
				gclass2.ComputeActiveClips(this.List_1, this.Ginterface134_0);
				bool flag2 = false;
				int i = 0;
				while (i < this.List_0.Count)
				{
					if (this.List_0[i].ClipIndex == this.List_1[0].ClipIndex)
					{
						flag2 = true;
						IL_171:
						if (!flag2)
						{
							int count = this.List_0.Count;
							this.List_0.AddRange(this.List_1);
							for (int j = 0; j < this.List_0.Count; j++)
							{
								GStruct141 gstruct = this.List_0[j];
								gstruct.Weight *= ((j < count) ? (1f - transitionNormalizedTime) : transitionNormalizedTime);
								this.List_0[j] = gstruct;
								if (j >= count)
								{
									this.List_6.Add(gstruct.ClipIndex);
								}
							}
							goto IL_203;
						}
						goto IL_203;
					}
					else
					{
						i++;
					}
				}
				goto IL_171;
			}
			IL_203:
			this.Int_2 = nextAnimatorStateInfo.fullPathHash;
		}
		else
		{
			this.Int_2 = -1;
		}
		if (this.Bool_1)
		{
			isTransitionWasInterrupted = true;
			this.Bool_1 = false;
		}
		this.method_0();
		this.Gclass1337_0.BlendClips(flag, isTransitionWasInterrupted, startTranNormalizedOffset, this.List_6, this.List_0, currentAnimatorStateInfo.speed, nextStateSpeed);
		this.method_1();
		this.LootStateClass.Process(this.List_0);
		this.Int_1 = currentAnimatorStateInfo.fullPathHash;
		if (this.Bool_0)
		{
			this.List_7.Clear();
			this.List_7.AddRange(this.List_0);
		}
	}

	// Token: 0x0600661E RID: 26142 RVA: 0x001BC55C File Offset: 0x001BA75C
	public void EnableProfiling(bool val)
	{
		this.Bool_0 = val;
		if (this.Bool_0)
		{
			this.List_7 = new List<GStruct141>();
		}
	}

	// Token: 0x0600661F RID: 26143 RVA: 0x001BC578 File Offset: 0x001BA778
	public List<GStruct141> GetLastProcessedActiveNodes()
	{
		return this.List_7;
	}

	// Token: 0x06006620 RID: 26144 RVA: 0x001BC580 File Offset: 0x001BA780
	public bool IsNextStateClip(int clipIndex)
	{
		return this.List_6.IndexOf(clipIndex) != -1;
	}

	// Token: 0x06006621 RID: 26145 RVA: 0x001BC594 File Offset: 0x001BA794
	public float GetNodeTime(int clipIndex)
	{
		return (float)this.List_2[clipIndex].GetTime<AnimationClipPlayable>();
	}

	// Token: 0x06006622 RID: 26146 RVA: 0x001BC5A8 File Offset: 0x001BA7A8
	public float GetNodePreviousTime(int clipIndex)
	{
		return (float)this.List_2[clipIndex].GetPreviousTime<AnimationClipPlayable>();
	}

	// Token: 0x06006623 RID: 26147 RVA: 0x001BC5BC File Offset: 0x001BA7BC
	public void RaiseImmediateTransitionHappened()
	{
		this.Bool_1 = true;
	}

	// Token: 0x06006624 RID: 26148 RVA: 0x00422514 File Offset: 0x00420714
	public void method_0()
	{
		for (int i = 0; i < this.List_0.Count; i++)
		{
			GStruct141 gstruct = this.List_0[i];
			int clipIndex = gstruct.ClipIndex;
			float weight = gstruct.Weight;
			for (int j = this.List_0.Count - 1; j >= 0; j--)
			{
				if (j != i && this.List_0[j].ClipIndex == clipIndex)
				{
					gstruct.Weight = weight + this.List_0[j].Weight;
					this.List_0[i] = gstruct;
					this.List_0.RemoveAt(j);
				}
			}
		}
	}

	// Token: 0x06006625 RID: 26149 RVA: 0x004225C4 File Offset: 0x004207C4
	public void method_1()
	{
		this.List_3.Clear();
		this.List_5.Clear();
		CharacterClipsKeeper.LayerData layerData = this.CharacterClipsKeeper_0.Clips[this.Int_0];
		for (int i = 0; i < this.List_0.Count; i++)
		{
			GStruct141 gstruct = this.List_0[i];
			int clipIndex = gstruct.ClipIndex;
			float weight = gstruct.Weight;
			RootMotionBlendTable.ParameterRelatedCurve[] parameterRelatedCurves = layerData.clips[clipIndex].parameterRelatedCurves;
			float time = (float)this.List_2[clipIndex].GetTime<AnimationClipPlayable>();
			foreach (RootMotionBlendTable.ParameterRelatedCurve parameterRelatedCurve in parameterRelatedCurves)
			{
				this.method_2(parameterRelatedCurve.parameterHash, parameterRelatedCurve.curve.Evaluate(time) * weight);
			}
		}
		for (int k = 0; k < this.List_4.Count; k++)
		{
			int num = this.List_4[k];
			if (this.List_3.IndexOf(num) == -1)
			{
				this.Ianimator_0.SetFloat(num, 0f);
			}
		}
		this.List_4.Clear();
		for (int l = 0; l < this.List_3.Count; l++)
		{
			int num2 = this.List_3[l];
			this.Ianimator_0.SetFloat(num2, this.List_5[l]);
			this.List_4.Add(num2);
		}
	}

	// Token: 0x06006626 RID: 26150 RVA: 0x00422738 File Offset: 0x00420938
	public void method_2(int parameterHash, float val)
	{
		for (int i = 0; i < this.List_3.Count; i++)
		{
			if (this.List_3[i] == parameterHash)
			{
				List<float> list_ = this.List_5;
				int index = i;
				list_[index] += val;
				return;
			}
		}
		this.List_3.Add(parameterHash);
		this.List_5.Add(val);
	}

	// Token: 0x06006627 RID: 26151 RVA: 0x004227A0 File Offset: 0x004209A0
	public AnimationMixerPlayable method_3(List<AnimationClip> clips)
	{
		AnimationMixerPlayable result = AnimationMixerPlayable.Create(this.Ginterface123_0.Graph, clips.Count);
		for (int i = 0; i < clips.Count; i++)
		{
			AnimationClipPlayable animationClipPlayable = AnimationClipPlayable.Create(this.Ginterface123_0.Graph, clips[i]);
			this.List_2.Add(animationClipPlayable);
			animationClipPlayable.SetSpeed(1.0);
		}
		return result;
	}

	// Token: 0x040059AF RID: 22959
	[NonSerialized]
	public int Int_0;

	// Token: 0x040059B0 RID: 22960
	[NonSerialized]
	public GInterface123 Ginterface123_0;

	// Token: 0x040059B1 RID: 22961
	[NonSerialized]
	public IAnimator Ianimator_0;

	// Token: 0x040059B2 RID: 22962
	[NonSerialized]
	public AnimationMixerPlayable AnimationMixerPlayable_0;

	// Token: 0x040059B3 RID: 22963
	[NonSerialized]
	public LootStateClass LootStateClass;

	// Token: 0x040059B4 RID: 22964
	[NonSerialized]
	public GClass1337 Gclass1337_0;

	// Token: 0x040059B5 RID: 22965
	[NonSerialized]
	public List<GStruct141> List_0 = new List<GStruct141>(32);

	// Token: 0x040059B6 RID: 22966
	[NonSerialized]
	public List<GStruct141> List_1 = new List<GStruct141>(32);

	// Token: 0x040059B7 RID: 22967
	[NonSerialized]
	public List<AnimationClipPlayable> List_2;

	// Token: 0x040059B8 RID: 22968
	[NonSerialized]
	public GInterface134 Ginterface134_0;

	// Token: 0x040059B9 RID: 22969
	[NonSerialized]
	public RootMotionBlendTable RootMotionBlendTable_0;

	// Token: 0x040059BA RID: 22970
	[NonSerialized]
	public CharacterClipsKeeper CharacterClipsKeeper_0;

	// Token: 0x040059BB RID: 22971
	[NonSerialized]
	public List<int> List_3 = new List<int>(30);

	// Token: 0x040059BC RID: 22972
	[NonSerialized]
	public List<int> List_4 = new List<int>(30);

	// Token: 0x040059BD RID: 22973
	[NonSerialized]
	public List<float> List_5 = new List<float>(30);

	// Token: 0x040059BE RID: 22974
	[NonSerialized]
	public List<int> List_6 = new List<int>(15);

	// Token: 0x040059BF RID: 22975
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040059C0 RID: 22976
	[NonSerialized]
	public List<GStruct141> List_7;

	// Token: 0x040059C1 RID: 22977
	[NonSerialized]
	public int Int_1;

	// Token: 0x040059C2 RID: 22978
	[NonSerialized]
	public int Int_2;

	// Token: 0x040059C3 RID: 22979
	[NonSerialized]
	public bool Bool_1;
}
