using System;
using AnimationSystem.RootMotionTable;
using UnityEngine;

namespace FastAnimatorSystem.TestAnimatorEnvironment
{
	// Token: 0x02000CEF RID: 3311
	public class TestAnimatorSkeleton : MonoBehaviour
	{
		// Token: 0x17000E6B RID: 3691
		// (get) Token: 0x060066B6 RID: 26294 RVA: 0x001BCB1B File Offset: 0x001BAD1B
		public IAnimator Animator
		{
			get
			{
				return this.ianimator_0;
			}
		}

		// Token: 0x060066B7 RID: 26295 RVA: 0x004252B8 File Offset: 0x004234B8
		public void Init()
		{
			if (this.playableAnimator != null)
			{
				this.playableAnimator.enabled = (this.useFastAnimator && this.usePlayableWithFast);
			}
			if (this.useFastAnimator)
			{
				this.blendTable.LoadNodes();
				FastAnimatorControllerClass fastAnimatorController = GClass1346.Deserialize(this.fastAnimatorJson.bytes);
				this.ianimator_0 = GClass1445.CreateAnimator(fastAnimatorController, this.blendTable._loadedNodes, base.transform, this.playableAnimator);
				if (this.usePlayableWithFast)
				{
					FastAnimatorProcessorClass fastAnimatorProcessorClass = this.ianimator_0 as FastAnimatorProcessorClass;
					this.playableAnimator.Init(this.ianimator_0, fastAnimatorProcessorClass.GetParametersCache(), this.blendTable, this.clipsKeeper, true);
					this.playableAnimator.SetCuller(new GClass1340(this.playableAnimator));
					this.playableAnimator.Play();
					for (int i = 0; i < this.playableAnimator.initialLayerInfo.Length; i++)
					{
						fastAnimatorProcessorClass.SetLayerWeight(i, this.playableAnimator.initialLayerInfo[i].weight);
					}
					return;
				}
			}
			else
			{
				this.ianimator_0 = GClass1445.CreateAnimator(this.animator);
				this.ianimator_0.runtimeAnimatorController = this.originalAnimatorController;
			}
		}

		// Token: 0x17000E6C RID: 3692
		// (get) Token: 0x060066B8 RID: 26296 RVA: 0x001BCB23 File Offset: 0x001BAD23
		// (set) Token: 0x060066B9 RID: 26297 RVA: 0x001BCB2B File Offset: 0x001BAD2B
		public Vector3 LastDelta
		{
			get
			{
				return this.vector3_0;
			}
			set
			{
				this.vector3_0 = value;
			}
		}

		// Token: 0x060066BA RID: 26298 RVA: 0x004253F0 File Offset: 0x004235F0
		public void Process(float dt)
		{
			if (this.useFastAnimator)
			{
				this.ianimator_0.Update(dt);
				if (this.usePlayableWithFast)
				{
					this.playableAnimator.Process(this.isVisible, dt);
				}
				if (this.applyDeltaPosition)
				{
					Vector3 deltaPosition = this.ianimator_0.deltaPosition;
					Vector3 b = base.transform.rotation * deltaPosition;
					base.transform.position += b;
					this.vector3_0 = b;
					return;
				}
			}
			else if (this.applyDeltaPosition)
			{
				Vector3 deltaPosition2 = this.ianimator_0.deltaPosition;
				base.transform.position += deltaPosition2;
				this.vector3_0 = deltaPosition2;
			}
		}

		// Token: 0x060066BB RID: 26299 RVA: 0x001BCB34 File Offset: 0x001BAD34
		public void method_0(string val)
		{
		}

		// Token: 0x060066BC RID: 26300 RVA: 0x001BCB36 File Offset: 0x001BAD36
		public AnimatorStateInfoWrapper GetCurrentState()
		{
			return this.ianimator_0.GetCurrentAnimatorStateInfo(0);
		}

		// Token: 0x060066BD RID: 26301 RVA: 0x001BCB44 File Offset: 0x001BAD44
		public AnimatorStateInfoWrapper GetNextState()
		{
			return this.ianimator_0.GetNextAnimatorStateInfo(0);
		}

		// Token: 0x060066BE RID: 26302 RVA: 0x001BCB52 File Offset: 0x001BAD52
		public Vector3 GetDeltaPosition()
		{
			return this.vector3_0;
		}

		// Token: 0x04005A33 RID: 23091
		public Animator animator;

		// Token: 0x04005A34 RID: 23092
		public RuntimeAnimatorController originalAnimatorController;

		// Token: 0x04005A35 RID: 23093
		public TextAsset fastAnimatorJson;

		// Token: 0x04005A36 RID: 23094
		public RootMotionBlendTable blendTable;

		// Token: 0x04005A37 RID: 23095
		public CharacterClipsKeeper clipsKeeper;

		// Token: 0x04005A38 RID: 23096
		public Camera cam;

		// Token: 0x04005A39 RID: 23097
		public PlayableAnimator playableAnimator;

		// Token: 0x04005A3A RID: 23098
		public bool useFastAnimator;

		// Token: 0x04005A3B RID: 23099
		public bool usePlayableWithFast;

		// Token: 0x04005A3C RID: 23100
		public float speedMult = 1f;

		// Token: 0x04005A3D RID: 23101
		public Vector3 rotateAroundVec;

		// Token: 0x04005A3E RID: 23102
		public bool applyDeltaPosition = true;

		// Token: 0x04005A3F RID: 23103
		public bool isVisible = true;

		// Token: 0x04005A40 RID: 23104
		private Vector3 vector3_0 = Vector3.zero;

		// Token: 0x04005A41 RID: 23105
		private IAnimator ianimator_0;

		// Token: 0x04005A42 RID: 23106
		private int int_0 = -1;
	}
}
