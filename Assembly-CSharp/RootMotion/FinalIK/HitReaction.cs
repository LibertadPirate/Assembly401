using System;
using System.Collections.Generic;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DF2 RID: 3570
	public class HitReaction : OffsetModifier
	{
		// Token: 0x06006EB2 RID: 28338 RVA: 0x00444264 File Offset: 0x00442464
		public override void OnModifyOffset()
		{
			HitReaction.HitPointEffector[] array = this.effectorHitPoints;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Apply(this.ik.solver, this.weight);
			}
			HitReaction.HitPointBone[] array2 = this.boneHitPoints;
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i].Apply(this.ik.solver, this.weight);
			}
			foreach (HitReaction.HitPoint hitPoint in this.Recoil)
			{
				hitPoint.Apply(this.ik.solver, this.weight);
			}
		}

		// Token: 0x06006EB3 RID: 28339 RVA: 0x001C1D05 File Offset: 0x001BFF05
		public override void Start()
		{
			base.Start();
			this.Recoil.Clear();
			this.Recoil.AddRange(this.effectorHitPointsRecoil);
			this.Recoil.AddRange(this.boneHitPointsRecoil);
		}

		// Token: 0x06006EB4 RID: 28340 RVA: 0x00444324 File Offset: 0x00442524
		public void Hit(EBodyPartColliderType colliderType, EBodyPart bodyPart, Vector3 force, Vector3 point, bool any = false)
		{
			if (this.ik == null)
			{
				Debug.LogError("No IK assigned in HitReaction");
				return;
			}
			if (any)
			{
				this.effectorHitPoints[UnityEngine.Random.Range(0, this.effectorHitPoints.Length)].Hit(force, point);
				return;
			}
			HitReaction.HitPointEffector[] array = this.effectorHitPoints;
			int i = 0;
			IL_AB:
			while (i < array.Length)
			{
				HitReaction.HitPointEffector hitPointEffector = array[i];
				EBodyPart[] bodyParts = hitPointEffector.bodyParts;
				for (int j = 0; j < bodyParts.Length; j++)
				{
					if (bodyParts[j] == bodyPart)
					{
						hitPointEffector.Hit(force, point);
						IL_77:
						EBodyPartColliderType[] colliderTypes = hitPointEffector.colliderTypes;
						for (j = 0; j < colliderTypes.Length; j++)
						{
							if (colliderTypes[j] == colliderType)
							{
								hitPointEffector.Hit(force, point);
								IL_A7:
								i++;
								goto IL_AB;
							}
						}
						goto IL_A7;
					}
				}
				goto IL_77;
			}
			HitReaction.HitPointBone[] array2 = this.boneHitPoints;
			i = 0;
			IL_128:
			while (i < array2.Length)
			{
				HitReaction.HitPointBone hitPointBone = array2[i];
				EBodyPart[] bodyParts = hitPointBone.bodyParts;
				for (int j = 0; j < bodyParts.Length; j++)
				{
					if (bodyParts[j] == bodyPart)
					{
						hitPointBone.Hit(force, point);
						IL_F2:
						EBodyPartColliderType[] colliderTypes = hitPointBone.colliderTypes;
						for (j = 0; j < colliderTypes.Length; j++)
						{
							if (colliderTypes[j] == colliderType)
							{
								hitPointBone.Hit(force, point);
								IL_124:
								i++;
								goto IL_128;
							}
						}
						goto IL_124;
					}
				}
				goto IL_F2;
			}
		}

		// Token: 0x040060AB RID: 24747
		public List<HitReaction.HitPoint> Recoil = new List<HitReaction.HitPoint>();

		// Token: 0x040060AC RID: 24748
		[SerializeField]
		private HitReaction.HitPointEffector[] effectorHitPointsRecoil;

		// Token: 0x040060AD RID: 24749
		[SerializeField]
		private HitReaction.HitPointBone[] boneHitPointsRecoil;

		// Token: 0x040060AE RID: 24750
		[Tooltip("Hit points for the FBBIK effectors")]
		public HitReaction.HitPointEffector[] effectorHitPoints;

		// Token: 0x040060AF RID: 24751
		[Tooltip(" Hit points for bones without an effector, such as the head")]
		public HitReaction.HitPointBone[] boneHitPoints;

		// Token: 0x020027C8 RID: 10184
		[Serializable]
		public abstract class HitPoint
		{
			// Token: 0x17002EA4 RID: 11940
			// (get) Token: 0x06011DB6 RID: 73142 RVA: 0x0023A1C9 File Offset: 0x002383C9
			// (set) Token: 0x06011DB7 RID: 73143 RVA: 0x0023A1D1 File Offset: 0x002383D1
			public float crossFader { get; set; }

			// Token: 0x17002EA5 RID: 11941
			// (get) Token: 0x06011DB8 RID: 73144 RVA: 0x0023A1DA File Offset: 0x002383DA
			// (set) Token: 0x06011DB9 RID: 73145 RVA: 0x0023A1E2 File Offset: 0x002383E2
			public float timer { get; set; }

			// Token: 0x17002EA6 RID: 11942
			// (get) Token: 0x06011DBA RID: 73146 RVA: 0x0023A1EB File Offset: 0x002383EB
			// (set) Token: 0x06011DBB RID: 73147 RVA: 0x0023A1F3 File Offset: 0x002383F3
			public Vector3 force { get; set; }

			// Token: 0x17002EA7 RID: 11943
			// (get) Token: 0x06011DBC RID: 73148 RVA: 0x0023A1FC File Offset: 0x002383FC
			// (set) Token: 0x06011DBD RID: 73149 RVA: 0x0023A204 File Offset: 0x00238404
			public Vector3 point { get; set; }

			// Token: 0x06011DBE RID: 73150 RVA: 0x00675D34 File Offset: 0x00673F34
			public void Hit(Vector3 force, Vector3 point)
			{
				if (this.Length == 0f)
				{
					this.Length = this.GetLength();
				}
				if (this.Length <= 0f)
				{
					Debug.LogError("Hit Point WeightCurve length is zero.");
					return;
				}
				if (this.timer < 1f)
				{
					this.crossFader = 0f;
				}
				this.CrossFadeSpeed = ((this.crossFadeTime > 0f) ? (1f / this.crossFadeTime) : 0f);
				this.CrossFadeStart();
				this.timer = 0f;
				this.force = force;
				this.point = point;
			}

			// Token: 0x06011DBF RID: 73151 RVA: 0x00675DD0 File Offset: 0x00673FD0
			public void Apply(IKSolverFullBodyBiped solver, float weight)
			{
				float num = Time.time - this.LastTime;
				this.LastTime = Time.time;
				if (this.timer >= this.Length)
				{
					return;
				}
				this.timer = Mathf.Clamp(this.timer + num, 0f, this.Length);
				if (this.CrossFadeSpeed > 0f)
				{
					this.crossFader = Mathf.Clamp(this.crossFader + num * this.CrossFadeSpeed, 0f, 1f);
				}
				else
				{
					this.crossFader = 1f;
				}
				this.OnApply(solver, weight);
			}

			// Token: 0x06011DC0 RID: 73152
			public abstract float GetLength();

			// Token: 0x06011DC1 RID: 73153
			public abstract void CrossFadeStart();

			// Token: 0x06011DC2 RID: 73154
			public abstract void OnApply(IKSolverFullBodyBiped solver, float weight);

			// Token: 0x06011DC3 RID: 73155 RVA: 0x0023A20D File Offset: 0x0023840D
			public HitPoint()
			{
			}

			// Token: 0x0400E69C RID: 59036
			[Tooltip("Just for visual clarity, not used at all")]
			public string name;

			// Token: 0x0400E69D RID: 59037
			[Tooltip("Linking this hit point to a collider")]
			public Collider collider;

			// Token: 0x0400E69E RID: 59038
			public EBodyPartColliderType[] colliderTypes;

			// Token: 0x0400E69F RID: 59039
			public EBodyPart[] bodyParts;

			// Token: 0x0400E6A0 RID: 59040
			[Tooltip("Only used if this hit point gets hit when already processing another hit")]
			[SerializeField]
			public float crossFadeTime = 0.1f;

			// Token: 0x0400E6A5 RID: 59045
			[NonSerialized]
			public float Length;

			// Token: 0x0400E6A6 RID: 59046
			[NonSerialized]
			public float CrossFadeSpeed;

			// Token: 0x0400E6A7 RID: 59047
			[NonSerialized]
			public float LastTime;
		}

		// Token: 0x020027C9 RID: 10185
		[Serializable]
		public class HitPointEffector : HitReaction.HitPoint
		{
			// Token: 0x06011DC4 RID: 73156 RVA: 0x00675E68 File Offset: 0x00674068
			public override float GetLength()
			{
				int length = this.offsetInForceDirection.length;
				float num = (length > 0) ? this.offsetInForceDirection[length - 1].time : 0f;
				int length2 = this.offsetInUpDirection.length;
				float min = (length2 > 0) ? this.offsetInUpDirection[length2 - 1].time : 0f;
				return Mathf.Clamp(num, min, num);
			}

			// Token: 0x06011DC5 RID: 73157 RVA: 0x00675EDC File Offset: 0x006740DC
			public override void CrossFadeStart()
			{
				HitReaction.HitPointEffector.EffectorLink[] array = this.effectorLinks;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].CrossFadeStart();
				}
			}

			// Token: 0x06011DC6 RID: 73158 RVA: 0x00675F08 File Offset: 0x00674108
			public override void OnApply(IKSolverFullBodyBiped solver, float weight)
			{
				Vector3 a = solver.GetRoot().up * base.force.magnitude;
				Vector3 vector = this.offsetInForceDirection.Evaluate(base.timer) * base.force + this.offsetInUpDirection.Evaluate(base.timer) * a;
				vector *= weight;
				HitReaction.HitPointEffector.EffectorLink[] array = this.effectorLinks;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].Apply(solver, vector, base.crossFader);
				}
			}

			// Token: 0x0400E6A8 RID: 59048
			[Tooltip("Offset magnitude in the direction of the hit force")]
			public AnimationCurve offsetInForceDirection;

			// Token: 0x0400E6A9 RID: 59049
			[Tooltip("Offset magnitude in the direction of character.up")]
			public AnimationCurve offsetInUpDirection;

			// Token: 0x0400E6AA RID: 59050
			[Tooltip("Linking this offset to the FBBIK effectors")]
			public HitReaction.HitPointEffector.EffectorLink[] effectorLinks;

			// Token: 0x0200397B RID: 14715
			[Serializable]
			public class EffectorLink
			{
				// Token: 0x06015AA9 RID: 88745 RVA: 0x00723138 File Offset: 0x00721338
				public void Apply(IKSolverFullBodyBiped solver, Vector3 offset, float crossFader)
				{
					this.Current = Vector3.Lerp(this.LastValue, offset * this.weight, crossFader);
					solver.GetEffector(this.effector).positionOffset += this.Current;
				}

				// Token: 0x06015AAA RID: 88746 RVA: 0x00263E5A File Offset: 0x0026205A
				public void CrossFadeStart()
				{
					this.LastValue = this.Current;
				}

				// Token: 0x040127AE RID: 75694
				[Tooltip("The FBBIK effector type")]
				public FullBodyBipedEffector effector;

				// Token: 0x040127AF RID: 75695
				[Tooltip("The weight of this effector (could also be negative)")]
				public float weight;

				// Token: 0x040127B0 RID: 75696
				[NonSerialized]
				public Vector3 LastValue;

				// Token: 0x040127B1 RID: 75697
				[NonSerialized]
				public Vector3 Current;
			}
		}

		// Token: 0x020027CA RID: 10186
		[Serializable]
		public class HitPointBone : HitReaction.HitPoint
		{
			// Token: 0x06011DC8 RID: 73160 RVA: 0x0023A228 File Offset: 0x00238428
			public override float GetLength()
			{
				if (this.aroundCenterOfMass.keys.Length == 0)
				{
					return 0f;
				}
				return this.aroundCenterOfMass.keys[this.aroundCenterOfMass.length - 1].time;
			}

			// Token: 0x06011DC9 RID: 73161 RVA: 0x00675FA0 File Offset: 0x006741A0
			public override void CrossFadeStart()
			{
				HitReaction.HitPointBone.BoneLink[] array = this.boneLinks;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].CrossFadeStart();
				}
			}

			// Token: 0x06011DCA RID: 73162 RVA: 0x00675FCC File Offset: 0x006741CC
			public override void OnApply(IKSolverFullBodyBiped solver, float weight)
			{
				if (this.Rigidbody == null)
				{
					this.Rigidbody = this.collider.GetComponent<Rigidbody>();
				}
				if (this.Rigidbody != null)
				{
					Vector3 axis = Vector3.Cross(base.force, base.point - this.Rigidbody.worldCenterOfMass);
					Quaternion offset = Quaternion.AngleAxis(this.aroundCenterOfMass.Evaluate(base.timer) * weight, axis);
					HitReaction.HitPointBone.BoneLink[] array = this.boneLinks;
					for (int i = 0; i < array.Length; i++)
					{
						array[i].Apply(solver, offset, base.crossFader);
					}
				}
			}

			// Token: 0x0400E6AB RID: 59051
			[Tooltip("The angle to rotate the bone around it's rigidbody's world center of mass")]
			public AnimationCurve aroundCenterOfMass;

			// Token: 0x0400E6AC RID: 59052
			[Tooltip("Linking this hit point to bone(s)")]
			public HitReaction.HitPointBone.BoneLink[] boneLinks;

			// Token: 0x0400E6AD RID: 59053
			[NonSerialized]
			public Rigidbody Rigidbody;

			// Token: 0x0200397C RID: 14716
			[Serializable]
			public class BoneLink
			{
				// Token: 0x06015AAC RID: 88748 RVA: 0x00723188 File Offset: 0x00721388
				public void Apply(IKSolverFullBodyBiped solver, Quaternion offset, float crossFader)
				{
					this.Current = Quaternion.Lerp(this.LastValue, Quaternion.Lerp(Quaternion.identity, offset, this.weight), crossFader);
					this.bone.rotation = this.Current * this.bone.rotation;
				}

				// Token: 0x06015AAD RID: 88749 RVA: 0x00263E70 File Offset: 0x00262070
				public void CrossFadeStart()
				{
					this.LastValue = this.Current;
				}

				// Token: 0x040127B2 RID: 75698
				[Tooltip("Reference to the bone that this hit point rotates")]
				public Transform bone;

				// Token: 0x040127B3 RID: 75699
				[Tooltip("Weight of rotating the bone")]
				[Range(0f, 1f)]
				public float weight;

				// Token: 0x040127B4 RID: 75700
				[NonSerialized]
				public Quaternion LastValue;

				// Token: 0x040127B5 RID: 75701
				[NonSerialized]
				public Quaternion Current;
			}
		}
	}
}
