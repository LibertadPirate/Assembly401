using System;
using System.Collections.Generic;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DE1 RID: 3553
	[Serializable]
	public class InteractionEffector
	{
		// Token: 0x17000F6D RID: 3949
		// (get) Token: 0x06006DDB RID: 28123 RVA: 0x001C145A File Offset: 0x001BF65A
		// (set) Token: 0x06006DDC RID: 28124 RVA: 0x001C1462 File Offset: 0x001BF662
		public FullBodyBipedEffector effectorType { get; set; }

		// Token: 0x17000F6E RID: 3950
		// (get) Token: 0x06006DDD RID: 28125 RVA: 0x001C146B File Offset: 0x001BF66B
		// (set) Token: 0x06006DDE RID: 28126 RVA: 0x001C1473 File Offset: 0x001BF673
		public bool isPaused { get; set; }

		// Token: 0x17000F6F RID: 3951
		// (get) Token: 0x06006DDF RID: 28127 RVA: 0x001C147C File Offset: 0x001BF67C
		// (set) Token: 0x06006DE0 RID: 28128 RVA: 0x001C1484 File Offset: 0x001BF684
		public InteractionObject interactionObject { get; set; }

		// Token: 0x17000F70 RID: 3952
		// (get) Token: 0x06006DE1 RID: 28129 RVA: 0x001C148D File Offset: 0x001BF68D
		public bool inInteraction
		{
			get
			{
				return this.interactionObject != null;
			}
		}

		// Token: 0x06006DE2 RID: 28130 RVA: 0x001C149B File Offset: 0x001BF69B
		public InteractionEffector(FullBodyBipedEffector effectorType)
		{
			this.effectorType = effectorType;
		}

		// Token: 0x06006DE3 RID: 28131 RVA: 0x00440418 File Offset: 0x0043E618
		public void Initiate(InteractionSystem interactionSystem)
		{
			this.InteractionSystem = interactionSystem;
			if (this.Effector == null)
			{
				this.Effector = interactionSystem.ik.solver.GetEffector(this.effectorType);
				this.Poser = this.Effector.bone.GetComponent<Poser>();
			}
			this.method_0();
		}

		// Token: 0x06006DE4 RID: 28132 RVA: 0x0044046C File Offset: 0x0043E66C
		public void method_0()
		{
			this.DefaultPositionWeight = this.InteractionSystem.ik.solver.GetEffector(this.effectorType).positionWeight;
			this.DefaultRotationWeight = this.InteractionSystem.ik.solver.GetEffector(this.effectorType).rotationWeight;
			this.DefaultPull = this.InteractionSystem.ik.solver.GetChain(this.effectorType).pull;
			this.DefaultReach = this.InteractionSystem.ik.solver.GetChain(this.effectorType).reach;
			this.DefaultPush = this.InteractionSystem.ik.solver.GetChain(this.effectorType).push;
			this.DefaultPushParent = this.InteractionSystem.ik.solver.GetChain(this.effectorType).pushParent;
		}

		// Token: 0x06006DE5 RID: 28133 RVA: 0x00440560 File Offset: 0x0043E760
		public bool ResetToDefaults(float speed)
		{
			if (this.inInteraction)
			{
				return false;
			}
			if (this.isPaused)
			{
				return false;
			}
			if (this.Defaults)
			{
				return false;
			}
			this.ResetTimer = Mathf.Clamp(this.ResetTimer -= Time.deltaTime * speed, 0f, 1f);
			if (this.Effector.isEndEffector)
			{
				if (this.PullUsed)
				{
					this.InteractionSystem.ik.solver.GetChain(this.effectorType).pull = Mathf.Lerp(this.DefaultPull, this.InteractionSystem.ik.solver.GetChain(this.effectorType).pull, this.ResetTimer);
				}
				if (this.ReachUsed)
				{
					this.InteractionSystem.ik.solver.GetChain(this.effectorType).reach = Mathf.Lerp(this.DefaultReach, this.InteractionSystem.ik.solver.GetChain(this.effectorType).reach, this.ResetTimer);
				}
				if (this.PushUsed)
				{
					this.InteractionSystem.ik.solver.GetChain(this.effectorType).push = Mathf.Lerp(this.DefaultPush, this.InteractionSystem.ik.solver.GetChain(this.effectorType).push, this.ResetTimer);
				}
				if (this.PushParentUsed)
				{
					this.InteractionSystem.ik.solver.GetChain(this.effectorType).pushParent = Mathf.Lerp(this.DefaultPushParent, this.InteractionSystem.ik.solver.GetChain(this.effectorType).pushParent, this.ResetTimer);
				}
			}
			if (this.PositionWeightUsed)
			{
				this.Effector.positionWeight = Mathf.Lerp(this.DefaultPositionWeight, this.Effector.positionWeight, this.ResetTimer);
			}
			if (this.RotationWeightUsed)
			{
				this.Effector.rotationWeight = Mathf.Lerp(this.DefaultRotationWeight, this.Effector.rotationWeight, this.ResetTimer);
			}
			if (this.ResetTimer <= 0f)
			{
				this.PullUsed = false;
				this.ReachUsed = false;
				this.PushUsed = false;
				this.PushParentUsed = false;
				this.PositionWeightUsed = false;
				this.RotationWeightUsed = false;
				this.Defaults = true;
			}
			return true;
		}

		// Token: 0x06006DE6 RID: 28134 RVA: 0x004407C8 File Offset: 0x0043E9C8
		public bool Pause()
		{
			if (!this.inInteraction)
			{
				return false;
			}
			this.isPaused = true;
			this.PausePositionRelative = this.Target.InverseTransformPoint(this.Effector.position);
			this.PauseRotationRelative = Quaternion.Inverse(this.Target.rotation) * this.Effector.rotation;
			if (this.InteractionSystem.OnInteractionPause != null)
			{
				this.InteractionSystem.OnInteractionPause(this.effectorType, this.interactionObject);
			}
			return true;
		}

		// Token: 0x06006DE7 RID: 28135 RVA: 0x001C14B5 File Offset: 0x001BF6B5
		public bool Resume()
		{
			if (!this.inInteraction)
			{
				return false;
			}
			this.isPaused = false;
			if (this.InteractionSystem.OnInteractionResume != null)
			{
				this.InteractionSystem.OnInteractionResume(this.effectorType, this.interactionObject);
			}
			return true;
		}

		// Token: 0x06006DE8 RID: 28136 RVA: 0x00440854 File Offset: 0x0043EA54
		public bool Start(InteractionObject interactionObject, string tag, float fadeInTime, bool interrupt)
		{
			if (!this.inInteraction)
			{
				this.Effector.position = this.Effector.bone.position;
				this.Effector.rotation = this.Effector.bone.rotation;
			}
			else if (!interrupt)
			{
				return false;
			}
			this.Target = interactionObject.GetTarget(this.effectorType, tag);
			if (this.Target == null)
			{
				return false;
			}
			this.InteractionTarget = this.Target.GetComponent<InteractionTarget>();
			this.interactionObject = interactionObject;
			if (this.InteractionSystem.OnInteractionStart != null)
			{
				this.InteractionSystem.OnInteractionStart(this.effectorType, interactionObject);
			}
			interactionObject.OnStartInteraction(this.InteractionSystem);
			this.Triggered.Clear();
			for (int i = 0; i < interactionObject.events.Length; i++)
			{
				this.Triggered.Add(false);
			}
			if (this.Poser != null)
			{
				if (this.Poser.poseRoot == null)
				{
					this.Poser.weight = 0f;
				}
				if (this.InteractionTarget != null)
				{
					this.Poser.poseRoot = this.Target.transform;
				}
				else
				{
					this.Poser.poseRoot = null;
				}
				this.Poser.AutoMapping();
			}
			this.PositionWeightUsed = interactionObject.CurveUsed(InteractionObject.WeightCurve.Type.PositionWeight);
			this.RotationWeightUsed = interactionObject.CurveUsed(InteractionObject.WeightCurve.Type.RotationWeight);
			this.PullUsed = interactionObject.CurveUsed(InteractionObject.WeightCurve.Type.Pull);
			this.ReachUsed = interactionObject.CurveUsed(InteractionObject.WeightCurve.Type.Reach);
			this.PushUsed = interactionObject.CurveUsed(InteractionObject.WeightCurve.Type.Push);
			this.PushParentUsed = interactionObject.CurveUsed(InteractionObject.WeightCurve.Type.PushParent);
			this.method_0();
			this.Timer = 0f;
			this.Weight = 0f;
			this.FadeInSpeed = ((fadeInTime > 0f) ? (1f / fadeInTime) : 1000f);
			this.Length = interactionObject.length;
			this.isPaused = false;
			this.PickedUp = false;
			this.PickUpPosition = Vector3.zero;
			this.PickUpRotation = Quaternion.identity;
			if (this.InteractionTarget != null)
			{
				this.InteractionTarget.RotateTo(this.Effector.bone.position);
			}
			this.Started = true;
			return true;
		}

		// Token: 0x06006DE9 RID: 28137 RVA: 0x00440A94 File Offset: 0x0043EC94
		public void Update(Transform root, float speed)
		{
			if (!this.inInteraction)
			{
				if (this.Started)
				{
					this.isPaused = false;
					this.PickedUp = false;
					this.Defaults = false;
					this.ResetTimer = 1f;
					this.Started = false;
				}
				return;
			}
			if (this.InteractionTarget != null && !this.InteractionTarget.rotateOnce)
			{
				this.InteractionTarget.RotateTo(this.Effector.bone.position);
			}
			if (this.isPaused)
			{
				this.Effector.position = this.Target.TransformPoint(this.PausePositionRelative);
				this.Effector.rotation = this.Target.rotation * this.PauseRotationRelative;
				this.interactionObject.Apply(this.InteractionSystem.ik.solver, this.effectorType, this.InteractionTarget, this.Timer, this.Weight);
				return;
			}
			this.Timer += Time.deltaTime * speed * ((this.InteractionTarget != null) ? this.InteractionTarget.interactionSpeedMlp : 1f);
			this.Weight = Mathf.Clamp(this.Weight + Time.deltaTime * this.FadeInSpeed * speed, 0f, 1f);
			bool flag = false;
			bool flag2 = false;
			this.method_1(true, out flag, out flag2);
			Vector3 b = this.PickedUp ? this.PickUpPosition : this.Target.position;
			Quaternion b2 = this.PickedUp ? this.PickUpRotation : this.Target.rotation;
			this.Effector.position = Vector3.Lerp(this.Effector.bone.position, b, this.Weight);
			this.Effector.rotation = Quaternion.Lerp(this.Effector.bone.rotation, b2, this.Weight);
			this.interactionObject.Apply(this.InteractionSystem.ik.solver, this.effectorType, this.InteractionTarget, this.Timer, this.Weight);
			if (flag)
			{
				this.method_2(root);
			}
			if (flag2)
			{
				this.Pause();
			}
			float value = this.interactionObject.GetValue(InteractionObject.WeightCurve.Type.PoserWeight, this.InteractionTarget, this.Timer);
			if (this.Poser != null)
			{
				this.Poser.weight = Mathf.Lerp(this.Poser.weight, value, this.Weight);
			}
			else if (value > 0f)
			{
				GClass1465.Log(string.Concat(new string[]
				{
					"InteractionObject ",
					this.interactionObject.name,
					" has a curve/multipler for Poser Weight, but the bone of effector ",
					this.effectorType.ToString(),
					" has no HandPoser/GenericPoser attached."
				}), this.Effector.bone, false);
			}
			if (this.Timer >= this.Length)
			{
				this.Stop();
			}
		}

		// Token: 0x17000F71 RID: 3953
		// (get) Token: 0x06006DEA RID: 28138 RVA: 0x001C14F2 File Offset: 0x001BF6F2
		public float progress
		{
			get
			{
				if (!this.inInteraction)
				{
					return 0f;
				}
				if (this.Length == 0f)
				{
					return 0f;
				}
				return this.Timer / this.Length;
			}
		}

		// Token: 0x06006DEB RID: 28139 RVA: 0x00440D8C File Offset: 0x0043EF8C
		public void method_1(bool checkTime, out bool pickUp, out bool pause)
		{
			pickUp = false;
			pause = false;
			for (int i = 0; i < this.Triggered.Count; i++)
			{
				if (!this.Triggered[i] && (!checkTime || this.interactionObject.events[i].time < this.Timer))
				{
					this.interactionObject.events[i].Activate(this.Effector.bone);
					if (this.interactionObject.events[i].pickUp)
					{
						if (this.Timer >= this.interactionObject.events[i].time)
						{
							this.Timer = this.interactionObject.events[i].time;
						}
						pickUp = true;
					}
					if (this.interactionObject.events[i].pause)
					{
						if (this.Timer >= this.interactionObject.events[i].time)
						{
							this.Timer = this.interactionObject.events[i].time;
						}
						pause = true;
					}
					if (this.InteractionSystem.OnInteractionEvent != null)
					{
						this.InteractionSystem.OnInteractionEvent(this.effectorType, this.interactionObject, this.interactionObject.events[i]);
					}
					this.Triggered[i] = true;
				}
			}
		}

		// Token: 0x06006DEC RID: 28140 RVA: 0x00440EE0 File Offset: 0x0043F0E0
		public void method_2(Transform root)
		{
			this.PickUpPosition = this.Effector.position;
			this.PickUpRotation = this.Effector.rotation;
			this.PickUpOnPostFBBIK = true;
			this.PickedUp = true;
			Rigidbody component = this.interactionObject.targetsRoot.GetComponent<Rigidbody>();
			if (component != null)
			{
				if (!component.isKinematic)
				{
					component.isKinematic = true;
				}
				if (root.GetComponent<Collider>() != null)
				{
					foreach (Collider collider in this.interactionObject.targetsRoot.GetComponentsInChildren<Collider>())
					{
						if (!collider.isTrigger)
						{
							Physics.IgnoreCollision(root.GetComponent<Collider>(), collider);
						}
					}
				}
			}
			if (this.InteractionSystem.OnInteractionPickUp != null)
			{
				this.InteractionSystem.OnInteractionPickUp(this.effectorType, this.interactionObject);
			}
		}

		// Token: 0x06006DED RID: 28141 RVA: 0x00440FB4 File Offset: 0x0043F1B4
		public bool Stop()
		{
			if (!this.inInteraction)
			{
				return false;
			}
			bool flag = false;
			bool flag2 = false;
			this.method_1(false, out flag, out flag2);
			if (this.InteractionSystem.OnInteractionStop != null)
			{
				this.InteractionSystem.OnInteractionStop(this.effectorType, this.interactionObject);
			}
			if (this.InteractionTarget != null)
			{
				this.InteractionTarget.ResetRotation();
			}
			this.interactionObject = null;
			this.Weight = 0f;
			this.Timer = 0f;
			this.isPaused = false;
			this.Target = null;
			this.Defaults = false;
			this.ResetTimer = 1f;
			if (this.Poser != null && !this.PickedUp)
			{
				this.Poser.weight = 0f;
			}
			this.PickedUp = false;
			this.Started = false;
			return true;
		}

		// Token: 0x06006DEE RID: 28142 RVA: 0x00441090 File Offset: 0x0043F290
		public void OnPostFBBIK()
		{
			if (!this.inInteraction)
			{
				return;
			}
			float num = this.interactionObject.GetValue(InteractionObject.WeightCurve.Type.RotateBoneWeight, this.InteractionTarget, this.Timer) * this.Weight;
			if (num > 0f)
			{
				Quaternion b = this.PickedUp ? this.PickUpRotation : this.Effector.rotation;
				Quaternion rhs = Quaternion.Slerp(this.Effector.bone.rotation, b, num * num);
				this.Effector.bone.localRotation = Quaternion.Inverse(this.Effector.bone.parent.rotation) * rhs;
			}
			if (this.PickUpOnPostFBBIK)
			{
				Vector3 position = this.Effector.bone.position;
				this.Effector.bone.position = this.PickUpPosition;
				this.interactionObject.targetsRoot.parent = this.Effector.bone;
				this.Effector.bone.position = position;
				this.PickUpOnPostFBBIK = false;
			}
		}

		// Token: 0x04006026 RID: 24614
		[NonSerialized]
		public Poser Poser;

		// Token: 0x04006027 RID: 24615
		[NonSerialized]
		public IKEffector Effector;

		// Token: 0x04006028 RID: 24616
		[NonSerialized]
		public float Timer;

		// Token: 0x04006029 RID: 24617
		[NonSerialized]
		public float Length;

		// Token: 0x0400602A RID: 24618
		[NonSerialized]
		public float Weight;

		// Token: 0x0400602B RID: 24619
		[NonSerialized]
		public float FadeInSpeed;

		// Token: 0x0400602C RID: 24620
		[NonSerialized]
		public float DefaultPositionWeight;

		// Token: 0x0400602D RID: 24621
		[NonSerialized]
		public float DefaultRotationWeight;

		// Token: 0x0400602E RID: 24622
		[NonSerialized]
		public float DefaultPull;

		// Token: 0x0400602F RID: 24623
		[NonSerialized]
		public float DefaultReach;

		// Token: 0x04006030 RID: 24624
		[NonSerialized]
		public float DefaultPush;

		// Token: 0x04006031 RID: 24625
		[NonSerialized]
		public float DefaultPushParent;

		// Token: 0x04006032 RID: 24626
		[NonSerialized]
		public float ResetTimer;

		// Token: 0x04006033 RID: 24627
		[NonSerialized]
		public bool PositionWeightUsed;

		// Token: 0x04006034 RID: 24628
		[NonSerialized]
		public bool RotationWeightUsed;

		// Token: 0x04006035 RID: 24629
		[NonSerialized]
		public bool PullUsed;

		// Token: 0x04006036 RID: 24630
		[NonSerialized]
		public bool ReachUsed;

		// Token: 0x04006037 RID: 24631
		[NonSerialized]
		public bool PushUsed;

		// Token: 0x04006038 RID: 24632
		[NonSerialized]
		public bool PushParentUsed;

		// Token: 0x04006039 RID: 24633
		[NonSerialized]
		public bool PickedUp;

		// Token: 0x0400603A RID: 24634
		[NonSerialized]
		public bool Defaults;

		// Token: 0x0400603B RID: 24635
		[NonSerialized]
		public bool PickUpOnPostFBBIK;

		// Token: 0x0400603C RID: 24636
		[NonSerialized]
		public Vector3 PickUpPosition;

		// Token: 0x0400603D RID: 24637
		[NonSerialized]
		public Vector3 PausePositionRelative;

		// Token: 0x0400603E RID: 24638
		[NonSerialized]
		public Quaternion PickUpRotation;

		// Token: 0x0400603F RID: 24639
		[NonSerialized]
		public Quaternion PauseRotationRelative;

		// Token: 0x04006040 RID: 24640
		[NonSerialized]
		public InteractionTarget InteractionTarget;

		// Token: 0x04006041 RID: 24641
		[NonSerialized]
		public Transform Target;

		// Token: 0x04006042 RID: 24642
		[NonSerialized]
		public List<bool> Triggered = new List<bool>();

		// Token: 0x04006043 RID: 24643
		[NonSerialized]
		public InteractionSystem InteractionSystem;

		// Token: 0x04006044 RID: 24644
		[NonSerialized]
		public bool Started;
	}
}
