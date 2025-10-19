using System;
using AnimationEventSystem;
using UnityEngine;

// Token: 0x02000788 RID: 1928
[GAttribute18]
public class LActionState : StateMachineBehaviour, IStateBehaviour
{
	// Token: 0x170009F9 RID: 2553
	// (get) Token: 0x06003FFB RID: 16379 RVA: 0x001A23A3 File Offset: 0x001A05A3
	public LActionSetup Setup
	{
		get
		{
			return this.StaticData.GetLActionSetupById(this.LActionSetupId);
		}
	}

	// Token: 0x170009FA RID: 2554
	// (get) Token: 0x06003FFC RID: 16380 RVA: 0x001A23B6 File Offset: 0x001A05B6
	public LActionState.GClass915 GClass915_0
	{
		get
		{
			if (this.gclass915_0 == null)
			{
				this.gclass915_0 = new LActionState.GClass915(this.Setup);
			}
			return this.gclass915_0;
		}
	}

	// Token: 0x06003FFD RID: 16381 RVA: 0x001A23D7 File Offset: 0x001A05D7
	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		this.method_0(animator);
		this.GClass915_0.OnStateEnter(this.gclass1446_0, GClass1446.CreateAnimatorStateInfoWrapper(stateInfo), layerIndex);
	}

	// Token: 0x06003FFE RID: 16382 RVA: 0x001A23F8 File Offset: 0x001A05F8
	public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		this.method_0(animator);
		this.GClass915_0.OnStateUpdate(this.gclass1446_0, GClass1446.CreateAnimatorStateInfoWrapper(stateInfo), layerIndex);
	}

	// Token: 0x06003FFF RID: 16383 RVA: 0x001A2419 File Offset: 0x001A0619
	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		this.method_0(animator);
		this.GClass915_0.OnStateExit(this.gclass1446_0, GClass1446.CreateAnimatorStateInfoWrapper(stateInfo), layerIndex);
	}

	// Token: 0x06004000 RID: 16384 RVA: 0x001A243A File Offset: 0x001A063A
	public void method_0(Animator animator)
	{
		if (this.gclass1446_0 == null)
		{
			this.gclass1446_0 = GClass1446.Create();
		}
		this.gclass1446_0.SetAnimator(animator);
	}

	// Token: 0x0400341E RID: 13342
	private GClass1446 gclass1446_0;

	// Token: 0x0400341F RID: 13343
	public AnimatorControllerStaticData StaticData;

	// Token: 0x04003420 RID: 13344
	public int LActionSetupId = -1;

	// Token: 0x04003421 RID: 13345
	private LActionState.GClass915 gclass915_0;

	// Token: 0x020024BF RID: 9407
	public class GClass915
	{
		// Token: 0x0601154C RID: 70988 RVA: 0x002341E5 File Offset: 0x002323E5
		public GClass915(LActionSetup setup)
		{
			this.AnimationCurve_0 = setup.LayerWeight;
			this.Float_0 = setup.StartThreshold;
		}

		// Token: 0x0601154D RID: 70989 RVA: 0x00234217 File Offset: 0x00232417
		public GClass915(AnimationCurve layerWeight, float startTreshold)
		{
			this.AnimationCurve_0 = layerWeight;
			this.Float_0 = startTreshold;
		}

		// Token: 0x0601154E RID: 70990 RVA: 0x00658A58 File Offset: 0x00656C58
		public void OnStateEnter(IAnimator animator, AnimatorStateInfoWrapper stateInfo, int layerIndex)
		{
			this.Bool_0 = false;
			this.Bool_2 = false;
			if (this.Int_0 < 0)
			{
				this.Int_0 = animator.GetLayerIndex("LActions");
			}
			if (this.Int_0 < 0)
			{
				Debug.LogWarning("LActions not found");
			}
			this.Bool_1 = (this.AnimationCurve_0[0].value < this.AnimationCurve_0.keys[this.AnimationCurve_0.length - 1].value);
		}

		// Token: 0x0601154F RID: 70991 RVA: 0x00658AE0 File Offset: 0x00656CE0
		public void OnStateUpdate(IAnimator animator, AnimatorStateInfoWrapper stateInfo, int layerIndex)
		{
			if (this.Bool_0)
			{
				return;
			}
			int shortNameHash = animator.GetNextAnimatorStateInfo(0).shortNameHash;
			float num;
			if ((shortNameHash != 0 && shortNameHash != stateInfo.shortNameHash) || stateInfo.normalizedTime >= 1f)
			{
				this.Bool_0 = true;
				num = this.AnimationCurve_0[this.AnimationCurve_0.length - 1].value;
			}
			else
			{
				num = this.AnimationCurve_0.Evaluate(stateInfo.normalizedTime);
			}
			if (this.Bool_2)
			{
				return;
			}
			if (this.Bool_1 && num >= this.Float_0)
			{
				this.Bool_2 = true;
				WeaponAnimationSpeedControllerClass.TriggerHandReady(animator);
				return;
			}
			if (!this.Bool_1 && num <= this.Float_0)
			{
				this.Bool_2 = true;
				WeaponAnimationSpeedControllerClass.SetUseLeftHand(animator, false);
			}
		}

		// Token: 0x06011550 RID: 70992 RVA: 0x0023423F File Offset: 0x0023243F
		public void OnStateExit(IAnimator animator, AnimatorStateInfoWrapper stateInfo, int layerIndex)
		{
			if (this.Bool_1)
			{
				if (!this.Bool_2)
				{
					WeaponAnimationSpeedControllerClass.TriggerHandReady(animator);
				}
				return;
			}
			animator.SetLayerWeight(this.Int_0, 0f);
			WeaponAnimationSpeedControllerClass.SetUseLeftHand(animator, false);
		}

		// Token: 0x0400D94F RID: 55631
		[NonSerialized]
		public bool Bool_0;

		// Token: 0x0400D950 RID: 55632
		[NonSerialized]
		public bool Bool_1;

		// Token: 0x0400D951 RID: 55633
		[NonSerialized]
		public int Int_0 = -1;

		// Token: 0x0400D952 RID: 55634
		[NonSerialized]
		public bool Bool_2;

		// Token: 0x0400D953 RID: 55635
		[NonSerialized]
		public AnimationCurve AnimationCurve_0;

		// Token: 0x0400D954 RID: 55636
		[NonSerialized]
		public float Float_0 = 0.9f;
	}
}
