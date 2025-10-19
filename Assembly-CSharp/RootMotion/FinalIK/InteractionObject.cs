using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DE3 RID: 3555
	[HelpURL("https://www.youtube.com/watch?v=r5jiZnsDH3M")]
	[AddComponentMenu("Scripts/RootMotion.FinalIK/Interaction System/Interaction Object")]
	public class InteractionObject : MonoBehaviour
	{
		// Token: 0x06006DF4 RID: 28148 RVA: 0x001C1540 File Offset: 0x001BF740
		[ContextMenu("TUTORIAL VIDEO (PART 1: BASICS)")]
		public void method_0()
		{
			Application.OpenURL("https://www.youtube.com/watch?v=r5jiZnsDH3M");
		}

		// Token: 0x06006DF5 RID: 28149 RVA: 0x001C154C File Offset: 0x001BF74C
		[ContextMenu("TUTORIAL VIDEO (PART 2: PICKING UP...)")]
		public void method_1()
		{
			Application.OpenURL("https://www.youtube.com/watch?v=eP9-zycoHLk");
		}

		// Token: 0x06006DF6 RID: 28150 RVA: 0x001C1558 File Offset: 0x001BF758
		[ContextMenu("TUTORIAL VIDEO (PART 3: ANIMATION)")]
		public void method_2()
		{
			Application.OpenURL("https://www.youtube.com/watch?v=sQfB2RcT1T4&index=14&list=PLVxSIA1OaTOu8Nos3CalXbJ2DrKnntMv6");
		}

		// Token: 0x06006DF7 RID: 28151 RVA: 0x001C1564 File Offset: 0x001BF764
		[ContextMenu("TUTORIAL VIDEO (PART 4: TRIGGERS)")]
		public void method_3()
		{
			Application.OpenURL("https://www.youtube.com/watch?v=-TDZpNjt2mk&index=15&list=PLVxSIA1OaTOu8Nos3CalXbJ2DrKnntMv6");
		}

		// Token: 0x06006DF8 RID: 28152 RVA: 0x001C1570 File Offset: 0x001BF770
		[ContextMenu("Support Group")]
		public void method_4()
		{
			Application.OpenURL("https://groups.google.com/forum/#!forum/final-ik");
		}

		// Token: 0x06006DF9 RID: 28153 RVA: 0x001C157C File Offset: 0x001BF77C
		[ContextMenu("Asset Store Thread")]
		public void method_5()
		{
			Application.OpenURL("http://forum.unity3d.com/threads/final-ik-full-body-ik-aim-look-at-fabrik-ccd-ik-1-0-released.222685/");
		}

		// Token: 0x17000F72 RID: 3954
		// (get) Token: 0x06006DFA RID: 28154 RVA: 0x001C1588 File Offset: 0x001BF788
		// (set) Token: 0x06006DFB RID: 28155 RVA: 0x001C1590 File Offset: 0x001BF790
		public float length { get; set; }

		// Token: 0x17000F73 RID: 3955
		// (get) Token: 0x06006DFC RID: 28156 RVA: 0x001C1599 File Offset: 0x001BF799
		// (set) Token: 0x06006DFD RID: 28157 RVA: 0x001C15A1 File Offset: 0x001BF7A1
		public InteractionSystem lastUsedInteractionSystem { get; set; }

		// Token: 0x06006DFE RID: 28158 RVA: 0x00441450 File Offset: 0x0043F650
		public void Initiate()
		{
			for (int i = 0; i < this.weightCurves.Length; i++)
			{
				if (this.weightCurves[i].curve.length > 0)
				{
					float time = this.weightCurves[i].curve.keys[this.weightCurves[i].curve.length - 1].time;
					this.length = Mathf.Clamp(this.length, time, this.length);
				}
			}
			for (int j = 0; j < this.events.Length; j++)
			{
				this.length = Mathf.Clamp(this.length, this.events[j].time, this.length);
			}
			this.targets = this.targetsRoot.GetComponentsInChildren<InteractionTarget>();
		}

		// Token: 0x17000F74 RID: 3956
		// (get) Token: 0x06006DFF RID: 28159 RVA: 0x001C15AA File Offset: 0x001BF7AA
		public Transform lookAtTarget
		{
			get
			{
				if (this.otherLookAtTarget != null)
				{
					return this.otherLookAtTarget;
				}
				return base.transform;
			}
		}

		// Token: 0x06006E00 RID: 28160 RVA: 0x00441518 File Offset: 0x0043F718
		public InteractionTarget GetTarget(FullBodyBipedEffector effectorType, InteractionSystem interactionSystem)
		{
			if (!(interactionSystem.tag == string.Empty) && !(interactionSystem.tag == ""))
			{
				foreach (InteractionTarget interactionTarget in this.targets)
				{
					if (interactionTarget.effectorType == effectorType && interactionTarget.tag == interactionSystem.tag)
					{
						return interactionTarget;
					}
				}
				return null;
			}
			foreach (InteractionTarget interactionTarget2 in this.targets)
			{
				if (interactionTarget2.effectorType == effectorType)
				{
					return interactionTarget2;
				}
			}
			return null;
		}

		// Token: 0x06006E01 RID: 28161 RVA: 0x004415AC File Offset: 0x0043F7AC
		public bool CurveUsed(InteractionObject.WeightCurve.Type type)
		{
			InteractionObject.WeightCurve[] array = this.weightCurves;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].type == type)
				{
					return true;
				}
			}
			InteractionObject.Multiplier[] array2 = this.multipliers;
			for (int i = 0; i < array2.Length; i++)
			{
				if (array2[i].result == type)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06006E02 RID: 28162 RVA: 0x001C15C7 File Offset: 0x001BF7C7
		public InteractionTarget[] GetTargets()
		{
			return this.targets;
		}

		// Token: 0x06006E03 RID: 28163 RVA: 0x00441604 File Offset: 0x0043F804
		public Transform GetTarget(FullBodyBipedEffector effectorType, string tag)
		{
			if (!(tag == string.Empty) && !(tag == ""))
			{
				for (int i = 0; i < this.targets.Length; i++)
				{
					if (this.targets[i].effectorType == effectorType && this.targets[i].tag == tag)
					{
						return this.targets[i].transform;
					}
				}
				return base.transform;
			}
			return this.method_7(effectorType);
		}

		// Token: 0x06006E04 RID: 28164 RVA: 0x001C15CF File Offset: 0x001BF7CF
		public void OnStartInteraction(InteractionSystem interactionSystem)
		{
			this.lastUsedInteractionSystem = interactionSystem;
		}

		// Token: 0x06006E05 RID: 28165 RVA: 0x00441680 File Offset: 0x0043F880
		public void Apply(IKSolverFullBodyBiped solver, FullBodyBipedEffector effector, InteractionTarget target, float timer, float weight)
		{
			for (int i = 0; i < this.weightCurves.Length; i++)
			{
				float num = (target == null) ? 1f : target.GetValue(this.weightCurves[i].type);
				this.method_6(solver, effector, this.weightCurves[i].type, this.weightCurves[i].GetValue(timer), weight * num);
			}
			for (int j = 0; j < this.multipliers.Length; j++)
			{
				if (this.multipliers[j].curve == this.multipliers[j].result && !GClass1465.logged)
				{
					GClass1465.Log("InteractionObject Multiplier 'Curve' " + this.multipliers[j].curve.ToString() + "and 'Result' are the same.", base.transform, false);
				}
				int num2 = this.method_8(this.multipliers[j].curve);
				if (num2 != -1)
				{
					float num3 = (target == null) ? 1f : target.GetValue(this.multipliers[j].result);
					this.method_6(solver, effector, this.multipliers[j].result, this.multipliers[j].GetValue(this.weightCurves[num2], timer), weight * num3);
				}
				else if (!GClass1465.logged)
				{
					GClass1465.Log("InteractionObject Multiplier curve " + this.multipliers[j].curve.ToString() + "does not exist.", base.transform, false);
				}
			}
		}

		// Token: 0x06006E06 RID: 28166 RVA: 0x00441808 File Offset: 0x0043FA08
		public float GetValue(InteractionObject.WeightCurve.Type weightCurveType, InteractionTarget target, float timer)
		{
			int num = this.method_8(weightCurveType);
			if (num != -1)
			{
				float num2 = (target == null) ? 1f : target.GetValue(weightCurveType);
				return this.weightCurves[num].GetValue(timer) * num2;
			}
			for (int i = 0; i < this.multipliers.Length; i++)
			{
				if (this.multipliers[i].result == weightCurveType)
				{
					int num3 = this.method_8(this.multipliers[i].curve);
					if (num3 != -1)
					{
						float num4 = (target == null) ? 1f : target.GetValue(this.multipliers[i].result);
						return this.multipliers[i].GetValue(this.weightCurves[num3], timer) * num4;
					}
				}
			}
			return 0f;
		}

		// Token: 0x17000F75 RID: 3957
		// (get) Token: 0x06006E07 RID: 28167 RVA: 0x001C15D8 File Offset: 0x001BF7D8
		public Transform targetsRoot
		{
			get
			{
				if (this.otherTargetsRoot != null)
				{
					return this.otherTargetsRoot;
				}
				return base.transform;
			}
		}

		// Token: 0x06006E08 RID: 28168 RVA: 0x001C15F5 File Offset: 0x001BF7F5
		public void Awake()
		{
			this.Initiate();
		}

		// Token: 0x06006E09 RID: 28169 RVA: 0x004418CC File Offset: 0x0043FACC
		public void method_6(IKSolverFullBodyBiped solver, FullBodyBipedEffector effector, InteractionObject.WeightCurve.Type type, float value, float weight)
		{
			switch (type)
			{
			case InteractionObject.WeightCurve.Type.PositionWeight:
				solver.GetEffector(effector).positionWeight = Mathf.Lerp(solver.GetEffector(effector).positionWeight, value, weight);
				return;
			case InteractionObject.WeightCurve.Type.RotationWeight:
				solver.GetEffector(effector).rotationWeight = Mathf.Lerp(solver.GetEffector(effector).rotationWeight, value, weight);
				return;
			case InteractionObject.WeightCurve.Type.PositionOffsetX:
				solver.GetEffector(effector).position += ((this.positionOffsetSpace != null) ? this.positionOffsetSpace.rotation : solver.GetRoot().rotation) * Vector3.right * value * weight;
				return;
			case InteractionObject.WeightCurve.Type.PositionOffsetY:
				solver.GetEffector(effector).position += ((this.positionOffsetSpace != null) ? this.positionOffsetSpace.rotation : solver.GetRoot().rotation) * Vector3.up * value * weight;
				return;
			case InteractionObject.WeightCurve.Type.PositionOffsetZ:
				solver.GetEffector(effector).position += ((this.positionOffsetSpace != null) ? this.positionOffsetSpace.rotation : solver.GetRoot().rotation) * Vector3.forward * value * weight;
				return;
			case InteractionObject.WeightCurve.Type.Pull:
				solver.GetChain(effector).pull = Mathf.Lerp(solver.GetChain(effector).pull, value, weight);
				return;
			case InteractionObject.WeightCurve.Type.Reach:
				solver.GetChain(effector).reach = Mathf.Lerp(solver.GetChain(effector).reach, value, weight);
				return;
			case InteractionObject.WeightCurve.Type.RotateBoneWeight:
				return;
			case InteractionObject.WeightCurve.Type.Push:
				solver.GetChain(effector).push = Mathf.Lerp(solver.GetChain(effector).push, value, weight);
				return;
			case InteractionObject.WeightCurve.Type.PushParent:
				solver.GetChain(effector).pushParent = Mathf.Lerp(solver.GetChain(effector).pushParent, value, weight);
				return;
			default:
				return;
			}
		}

		// Token: 0x06006E0A RID: 28170 RVA: 0x00441AD8 File Offset: 0x0043FCD8
		public Transform method_7(FullBodyBipedEffector effectorType)
		{
			for (int i = 0; i < this.targets.Length; i++)
			{
				if (this.targets[i].effectorType == effectorType)
				{
					return this.targets[i].transform;
				}
			}
			return base.transform;
		}

		// Token: 0x06006E0B RID: 28171 RVA: 0x00441B20 File Offset: 0x0043FD20
		public int method_8(InteractionObject.WeightCurve.Type weightCurveType)
		{
			for (int i = 0; i < this.weightCurves.Length; i++)
			{
				if (this.weightCurves[i].type == weightCurveType)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06006E0C RID: 28172 RVA: 0x00441B58 File Offset: 0x0043FD58
		public int method_9(InteractionObject.WeightCurve.Type weightCurveType)
		{
			for (int i = 0; i < this.multipliers.Length; i++)
			{
				if (this.multipliers[i].result == weightCurveType)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06006E0D RID: 28173 RVA: 0x001C15FD File Offset: 0x001BF7FD
		[ContextMenu("User Manual")]
		public void method_10()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/page10.html");
		}

		// Token: 0x06006E0E RID: 28174 RVA: 0x001C1609 File Offset: 0x001BF809
		[ContextMenu("Scrpt Reference")]
		public void method_11()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_interaction_object.html");
		}

		// Token: 0x0400604D RID: 24653
		[Tooltip("If the Interaction System has a 'Look At' LookAtIK component assigned, will use it to make the character look at the specified Transform. If unassigned, will look at this GameObject.")]
		public Transform otherLookAtTarget;

		// Token: 0x0400604E RID: 24654
		[Tooltip("The root Transform of the InteractionTargets. If null, will use this GameObject. GetComponentsInChildren<InteractionTarget>() will be used at initiation to find all InteractionTargets associated with this InteractionObject.")]
		public Transform otherTargetsRoot;

		// Token: 0x0400604F RID: 24655
		[Tooltip("If assigned, all PositionOffset channels will be applied in the rotation space of this Transform. If not, they will be in the rotation space of the character.")]
		public Transform positionOffsetSpace;

		// Token: 0x04006050 RID: 24656
		public InteractionObject.WeightCurve[] weightCurves;

		// Token: 0x04006051 RID: 24657
		public InteractionObject.Multiplier[] multipliers;

		// Token: 0x04006052 RID: 24658
		public InteractionObject.InteractionEvent[] events;

		// Token: 0x04006055 RID: 24661
		private InteractionTarget[] targets = new InteractionTarget[0];

		// Token: 0x020027B5 RID: 10165
		[Serializable]
		public class InteractionEvent
		{
			// Token: 0x06011D7A RID: 73082 RVA: 0x006750C0 File Offset: 0x006732C0
			public void Activate(Transform t)
			{
				InteractionObject.AnimatorEvent[] array = this.animations;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].Activate(this.pickUp);
				}
				InteractionObject.Message[] array2 = this.messages;
				for (int i = 0; i < array2.Length; i++)
				{
					array2[i].Send(t);
				}
			}

			// Token: 0x0400E64B RID: 58955
			[Tooltip("The time of the event since interaction start.")]
			public float time;

			// Token: 0x0400E64C RID: 58956
			[Tooltip("If true, the interaction will be paused on this event. The interaction can be resumed by InteractionSystem.ResumeInteraction() or InteractionSystem.ResumeAll;")]
			public bool pause;

			// Token: 0x0400E64D RID: 58957
			[Tooltip("If true, the object will be parented to the effector bone on this event. Note that picking up like this can be done by only a single effector at a time. If you wish to pick up an object with both hands, see the Interaction PickUp2Handed demo scene.")]
			public bool pickUp;

			// Token: 0x0400E64E RID: 58958
			[Tooltip("The animations called on this event.")]
			public InteractionObject.AnimatorEvent[] animations;

			// Token: 0x0400E64F RID: 58959
			[Tooltip("The messages sent on this event using GameObject.SendMessage().")]
			public InteractionObject.Message[] messages;
		}

		// Token: 0x020027B6 RID: 10166
		[Serializable]
		public class Message
		{
			// Token: 0x06011D7C RID: 73084 RVA: 0x00675110 File Offset: 0x00673310
			public void Send(Transform t)
			{
				if (this.recipient == null)
				{
					return;
				}
				if (!(this.function == string.Empty) && !(this.function == ""))
				{
					this.recipient.SendMessage(this.function, t, SendMessageOptions.RequireReceiver);
					return;
				}
			}

			// Token: 0x0400E650 RID: 58960
			[Tooltip("The name of the function called.")]
			public string function;

			// Token: 0x0400E651 RID: 58961
			[Tooltip("The recipient game object.")]
			public GameObject recipient;

			// Token: 0x0400E652 RID: 58962
			[NonSerialized]
			public const string Empty = "";
		}

		// Token: 0x020027B7 RID: 10167
		[Serializable]
		public class AnimatorEvent
		{
			// Token: 0x06011D7E RID: 73086 RVA: 0x00675164 File Offset: 0x00673364
			public void Activate(bool pickUp)
			{
				if (this.animator != null)
				{
					if (pickUp)
					{
						this.animator.applyRootMotion = false;
					}
					this.method_0(this.animator);
				}
				if (this.animation != null)
				{
					this.method_1(this.animation);
				}
			}

			// Token: 0x06011D7F RID: 73087 RVA: 0x006751B4 File Offset: 0x006733B4
			public void method_0(Animator animator)
			{
				if (this.animationState == "")
				{
					return;
				}
				if (this.resetNormalizedTime)
				{
					animator.CrossFade(this.animationState, this.crossfadeTime, this.layer, 0f);
					return;
				}
				animator.CrossFade(this.animationState, this.crossfadeTime, this.layer);
			}

			// Token: 0x06011D80 RID: 73088 RVA: 0x00675214 File Offset: 0x00673414
			public void method_1(Animation animation)
			{
				if (this.animationState == "")
				{
					return;
				}
				if (this.resetNormalizedTime)
				{
					animation[this.animationState].normalizedTime = 0f;
				}
				animation[this.animationState].layer = this.layer;
				animation.CrossFade(this.animationState, this.crossfadeTime);
			}

			// Token: 0x0400E653 RID: 58963
			[Tooltip("The Animator component that will receive the AnimatorEvents.")]
			public Animator animator;

			// Token: 0x0400E654 RID: 58964
			[Tooltip("The Animation component that will receive the AnimatorEvents (Legacy).")]
			public Animation animation;

			// Token: 0x0400E655 RID: 58965
			[Tooltip("The name of the animation state.")]
			public string animationState;

			// Token: 0x0400E656 RID: 58966
			[Tooltip("The crossfading time.")]
			public float crossfadeTime = 0.3f;

			// Token: 0x0400E657 RID: 58967
			[Tooltip("The layer of the animation state (if using Legacy, the animation state will be forced to this layer).")]
			public int layer;

			// Token: 0x0400E658 RID: 58968
			[Tooltip("Should the animation always start from 0 normalized time?")]
			public bool resetNormalizedTime;

			// Token: 0x0400E659 RID: 58969
			[NonSerialized]
			public const string Empty = "";
		}

		// Token: 0x020027B8 RID: 10168
		[Serializable]
		public class WeightCurve
		{
			// Token: 0x06011D82 RID: 73090 RVA: 0x00239F1C File Offset: 0x0023811C
			public float GetValue(float timer)
			{
				return this.curve.Evaluate(timer);
			}

			// Token: 0x0400E65A RID: 58970
			[Tooltip("The type of the curve (InteractionObject.WeightCurve.Type).")]
			public InteractionObject.WeightCurve.Type type;

			// Token: 0x0400E65B RID: 58971
			[Tooltip("The weight curve.")]
			public AnimationCurve curve;

			// Token: 0x02003978 RID: 14712
			[Serializable]
			public enum Type
			{
				// Token: 0x0401279F RID: 75679
				PositionWeight,
				// Token: 0x040127A0 RID: 75680
				RotationWeight,
				// Token: 0x040127A1 RID: 75681
				PositionOffsetX,
				// Token: 0x040127A2 RID: 75682
				PositionOffsetY,
				// Token: 0x040127A3 RID: 75683
				PositionOffsetZ,
				// Token: 0x040127A4 RID: 75684
				Pull,
				// Token: 0x040127A5 RID: 75685
				Reach,
				// Token: 0x040127A6 RID: 75686
				RotateBoneWeight,
				// Token: 0x040127A7 RID: 75687
				Push,
				// Token: 0x040127A8 RID: 75688
				PushParent,
				// Token: 0x040127A9 RID: 75689
				PoserWeight
			}
		}

		// Token: 0x020027B9 RID: 10169
		[Serializable]
		public class Multiplier
		{
			// Token: 0x06011D84 RID: 73092 RVA: 0x00239F32 File Offset: 0x00238132
			public float GetValue(InteractionObject.WeightCurve weightCurve, float timer)
			{
				return weightCurve.GetValue(timer) * this.multiplier;
			}

			// Token: 0x0400E65C RID: 58972
			[Tooltip("The curve type to multiply.")]
			public InteractionObject.WeightCurve.Type curve;

			// Token: 0x0400E65D RID: 58973
			[Tooltip("The multiplier of the curve's value.")]
			public float multiplier = 1f;

			// Token: 0x0400E65E RID: 58974
			[Tooltip("The resulting value will be applied to this channel.")]
			public InteractionObject.WeightCurve.Type result;
		}
	}
}
