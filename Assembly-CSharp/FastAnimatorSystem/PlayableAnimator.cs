using System;
using System.Collections.Generic;
using AnimationSystem.RootMotionTable;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace FastAnimatorSystem
{
	// Token: 0x02000CE0 RID: 3296
	public class PlayableAnimator : MonoBehaviour, GInterface123
	{
		// Token: 0x17000E4C RID: 3660
		// (get) Token: 0x060065F9 RID: 26105 RVA: 0x001BC3F5 File Offset: 0x001BA5F5
		public bool Initialized
		{
			get
			{
				return this.bool_0;
			}
		}

		// Token: 0x17000E4D RID: 3661
		// (get) Token: 0x060065FA RID: 26106 RVA: 0x001BC3FD File Offset: 0x001BA5FD
		public bool ManualUpdateMode
		{
			get
			{
				return this.bool_1;
			}
		}

		// Token: 0x17000E4E RID: 3662
		// (get) Token: 0x060065FB RID: 26107 RVA: 0x001BC405 File Offset: 0x001BA605
		public IAnimator FastAnimator
		{
			get
			{
				return this.ianimator_0;
			}
		}

		// Token: 0x17000E4F RID: 3663
		// (get) Token: 0x060065FC RID: 26108 RVA: 0x001BC40D File Offset: 0x001BA60D
		public PlayableGraph Graph
		{
			get
			{
				return this.playableGraph_0;
			}
		}

		// Token: 0x17000E50 RID: 3664
		// (get) Token: 0x060065FD RID: 26109 RVA: 0x001BC415 File Offset: 0x001BA615
		public int LayersCount
		{
			get
			{
				return this.ianimator_0.layerCount;
			}
		}

		// Token: 0x060065FE RID: 26110 RVA: 0x00421C14 File Offset: 0x0041FE14
		public void Init(IAnimator animator, GInterface134 parametersCache, RootMotionBlendTable rootMotionBlendTable, CharacterClipsKeeper clipsKeeper, bool manualUpdate)
		{
			this.bool_0 = true;
			this.ianimator_0 = animator;
			this.playableGraph_0 = PlayableGraph.Create();
			this.animationPlayableOutput_0 = AnimationPlayableOutput.Create(this.playableGraph_0, "Animation", base.GetComponent<Animator>());
			this.list_1 = new List<AnimationClip>[this.LayersCount];
			this.list_0 = new List<GClass1338>();
			this.bool_1 = manualUpdate;
			this.playableGraph_0.SetTimeUpdateMode(DirectorUpdateMode.GameTime);
			for (int i = 0; i < this.ianimator_0.layerCount; i++)
			{
				this.list_1[i] = new List<AnimationClip>(clipsKeeper.Clips[i].clips.Length);
				for (int j = 0; j < clipsKeeper.Clips[i].clips.Length; j++)
				{
					this.list_1[i].Add(clipsKeeper.Clips[i].clips[j].clip);
				}
			}
			for (int k = 0; k < this.ianimator_0.layerCount; k++)
			{
				this.list_0.Add(new GClass1338(k, this, parametersCache, rootMotionBlendTable, clipsKeeper, this.list_1[k]));
			}
			this.method_0();
		}

		// Token: 0x060065FF RID: 26111 RVA: 0x001BC422 File Offset: 0x001BA622
		public void Play()
		{
			if (!this.bool_1)
			{
				this.playableGraph_0.Play();
			}
		}

		// Token: 0x06006600 RID: 26112 RVA: 0x001BC437 File Offset: 0x001BA637
		public void Stop()
		{
			if (!this.bool_1)
			{
				this.playableGraph_0.Stop();
			}
		}

		// Token: 0x06006601 RID: 26113 RVA: 0x00421D40 File Offset: 0x0041FF40
		public void Process(bool isVisible, float dt)
		{
			if (!this.ginterface124_0.ProcessAnimator(isVisible))
			{
				return;
			}
			for (int i = 0; i < this.list_0.Count; i++)
			{
				if (this.animationLayerMixerPlayable_0.GetInputWeight(i) > Mathf.Epsilon)
				{
					this.list_0[i].Process(dt);
				}
			}
			if (this.bool_1)
			{
				this.playableGraph_0.Evaluate(dt);
			}
			if (this.ginterface124_0.IsImportantParameterChanged && !isVisible)
			{
				if (!this.bool_1)
				{
					this.playableGraph_0.Evaluate(dt);
				}
				this.ginterface124_0.IsImportantParameterChanged = false;
			}
		}

		// Token: 0x06006602 RID: 26114 RVA: 0x001BC44C File Offset: 0x001BA64C
		public void SetLayerWeight(int layerIndex, float weight)
		{
			this.animationLayerMixerPlayable_0.SetInputWeight(layerIndex, weight);
		}

		// Token: 0x06006603 RID: 26115 RVA: 0x001BC45B File Offset: 0x001BA65B
		public float GetLayerWeight(int layerIndex)
		{
			if (layerIndex >= 0 && layerIndex < this.list_0.Count)
			{
				return this.animationLayerMixerPlayable_0.GetInputWeight(layerIndex);
			}
			return -1f;
		}

		// Token: 0x06006604 RID: 26116 RVA: 0x001BC481 File Offset: 0x001BA681
		public void RaiseImmediateTransitionHappened(int layerIndex)
		{
			this.list_0[layerIndex].RaiseImmediateTransitionHappened();
		}

		// Token: 0x06006605 RID: 26117 RVA: 0x001BC494 File Offset: 0x001BA694
		public void SetCuller(GInterface124 culler)
		{
			this.ginterface124_0 = culler;
		}

		// Token: 0x06006606 RID: 26118 RVA: 0x001BC49D File Offset: 0x001BA69D
		public GInterface125 GetLayerProcessor(int layerIndex)
		{
			if (layerIndex >= 0 && layerIndex < this.list_0.Count)
			{
				return this.list_0[layerIndex];
			}
			return null;
		}

		// Token: 0x06006607 RID: 26119 RVA: 0x001BC4BF File Offset: 0x001BA6BF
		public AnimationClip GetClipByIndex(int layerIndex, int clipIndex)
		{
			if (layerIndex >= 0 && layerIndex < this.list_1.Length && clipIndex >= 0 && clipIndex < this.list_1[layerIndex].Count)
			{
				return this.list_1[layerIndex][clipIndex];
			}
			return null;
		}

		// Token: 0x06006608 RID: 26120 RVA: 0x00421DDC File Offset: 0x0041FFDC
		public void method_0()
		{
			this.animationLayerMixerPlayable_0 = AnimationLayerMixerPlayable.Create(this.playableGraph_0, this.list_0.Count);
			uint num = 0U;
			while ((ulong)num < (ulong)((long)this.initialLayerInfo.Length))
			{
				if (this.initialLayerInfo[(int)num].avatarMask != null)
				{
					this.animationLayerMixerPlayable_0.SetLayerMaskFromAvatarMask(num, this.initialLayerInfo[(int)num].avatarMask);
				}
				this.animationLayerMixerPlayable_0.SetLayerAdditive(num, this.initialLayerInfo[(int)num].isAdditive);
				num += 1U;
			}
			for (int i = 0; i < this.list_0.Count; i++)
			{
				this.playableGraph_0.Connect<AnimationMixerPlayable, AnimationLayerMixerPlayable>(this.list_0[i].Mixer, 0, this.animationLayerMixerPlayable_0, this.list_0[i].LayerIndex);
				float weight = (i < this.initialLayerInfo.Length) ? this.initialLayerInfo[i].weight : 0f;
				this.animationLayerMixerPlayable_0.SetInputWeight(i, weight);
			}
			this.animationPlayableOutput_0.SetSourcePlayable(this.animationLayerMixerPlayable_0);
		}

		// Token: 0x06006609 RID: 26121 RVA: 0x001BC4F4 File Offset: 0x001BA6F4
		public void OnAnimatorMove()
		{
		}

		// Token: 0x0600660A RID: 26122 RVA: 0x001BC4F6 File Offset: 0x001BA6F6
		public void OnDestroy()
		{
			this.ginterface124_0 = null;
			if (!this.bool_0)
			{
				return;
			}
			this.playableGraph_0.Destroy();
		}

		// Token: 0x0400599C RID: 22940
		public Animator outputAnimator;

		// Token: 0x0400599D RID: 22941
		public InitialLayerInfo[] initialLayerInfo;

		// Token: 0x0400599E RID: 22942
		private bool bool_0;

		// Token: 0x0400599F RID: 22943
		private PlayableGraph playableGraph_0;

		// Token: 0x040059A0 RID: 22944
		private List<GClass1338> list_0;

		// Token: 0x040059A1 RID: 22945
		private List<AnimationClip>[] list_1;

		// Token: 0x040059A2 RID: 22946
		private AnimationPlayableOutput animationPlayableOutput_0;

		// Token: 0x040059A3 RID: 22947
		private AnimationLayerMixerPlayable animationLayerMixerPlayable_0;

		// Token: 0x040059A4 RID: 22948
		private IAnimator ianimator_0;

		// Token: 0x040059A5 RID: 22949
		private GInterface124 ginterface124_0;

		// Token: 0x040059A6 RID: 22950
		private bool bool_1;
	}
}
