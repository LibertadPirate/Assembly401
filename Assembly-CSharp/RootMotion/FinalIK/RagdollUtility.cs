using System;
using System.Collections;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DE9 RID: 3561
	[RequireComponent(typeof(Animator))]
	public class RagdollUtility : MonoBehaviour
	{
		// Token: 0x06006E64 RID: 28260 RVA: 0x001C186C File Offset: 0x001BFA6C
		public void EnableRagdoll()
		{
			if (this.Boolean_0)
			{
				return;
			}
			base.StopAllCoroutines();
			this.bool_0 = true;
		}

		// Token: 0x06006E65 RID: 28261 RVA: 0x001C1884 File Offset: 0x001BFA84
		public void DisableRagdoll()
		{
			if (!this.Boolean_0)
			{
				return;
			}
			this.method_6();
			base.StopAllCoroutines();
			base.StartCoroutine(this.method_0());
		}

		// Token: 0x06006E66 RID: 28262 RVA: 0x004431AC File Offset: 0x004413AC
		public void Start()
		{
			this.animator_0 = base.GetComponent<Animator>();
			this.ik_0 = base.GetComponentsInChildren<IK>();
			this.bool_3 = new bool[this.ik_0.Length];
			this.bool_1 = new bool[this.ik_0.Length];
			if (this.ik != null)
			{
				IKSolver iksolver = this.ik.GetIKSolver();
				iksolver.OnPostUpdate = (IKSolver.GDelegate47)Delegate.Combine(iksolver.OnPostUpdate, new IKSolver.GDelegate47(this.method_1));
			}
			Rigidbody[] componentsInChildren = base.GetComponentsInChildren<Rigidbody>();
			int num = (componentsInChildren[0].gameObject == base.gameObject) ? 1 : 0;
			this.gclass1467_0 = new RagdollUtility.GClass1467[(num == 0) ? componentsInChildren.Length : (componentsInChildren.Length - 1)];
			for (int i = 0; i < this.gclass1467_0.Length; i++)
			{
				this.gclass1467_0[i] = new RagdollUtility.GClass1467(componentsInChildren[i + num]);
			}
			Transform[] componentsInChildren2 = base.GetComponentsInChildren<Transform>();
			this.gclass1468_0 = new RagdollUtility.GClass1468[componentsInChildren2.Length - 1];
			for (int j = 0; j < this.gclass1468_0.Length; j++)
			{
				this.gclass1468_0[j] = new RagdollUtility.GClass1468(componentsInChildren2[j + 1]);
			}
		}

		// Token: 0x06006E67 RID: 28263 RVA: 0x001C18A8 File Offset: 0x001BFAA8
		public IEnumerator method_0()
		{
			for (int i = 0; i < this.gclass1467_0.Length; i++)
			{
				this.gclass1467_0[i].r.isKinematic = true;
			}
			for (int j = 0; j < this.ik_0.Length; j++)
			{
				this.ik_0[j].fixTransforms = this.bool_1[j];
				if (this.bool_3[j])
				{
					this.ik_0[j].enabled = true;
				}
			}
			this.animator_0.updateMode = this.animatorUpdateMode_0;
			this.animator_0.enabled = true;
			while (this.float_0 > 0f)
			{
				this.float_0 = Mathf.SmoothDamp(this.float_0, 0f, ref this.float_1, this.ragdollToAnimationTime);
				if (this.float_0 < 0.001f)
				{
					this.float_0 = 0f;
				}
				yield return null;
			}
			yield return null;
			yield break;
		}

		// Token: 0x06006E68 RID: 28264 RVA: 0x004432D4 File Offset: 0x004414D4
		public void Update()
		{
			if (!this.Boolean_0)
			{
				return;
			}
			if (!this.applyIkOnRagdoll)
			{
				bool flag = false;
				for (int i = 0; i < this.ik_0.Length; i++)
				{
					if (this.ik_0[i].enabled)
					{
						flag = true;
						IL_3C:
						if (flag)
						{
							for (int j = 0; j < this.ik_0.Length; j++)
							{
								this.bool_3[j] = false;
							}
						}
						for (int k = 0; k < this.ik_0.Length; k++)
						{
							if (this.ik_0[k].enabled)
							{
								this.ik_0[k].enabled = false;
								this.bool_3[k] = true;
							}
						}
						return;
					}
				}
				goto IL_3C;
			}
			bool flag2 = false;
			for (int l = 0; l < this.ik_0.Length; l++)
			{
				if (this.bool_3[l])
				{
					flag2 = true;
					IL_BF:
					if (flag2)
					{
						for (int m = 0; m < this.ik_0.Length; m++)
						{
							if (this.bool_3[m])
							{
								this.ik_0[m].enabled = true;
							}
						}
						for (int n = 0; n < this.ik_0.Length; n++)
						{
							this.bool_3[n] = false;
						}
					}
					return;
				}
			}
			goto IL_BF;
		}

		// Token: 0x06006E69 RID: 28265 RVA: 0x001C18B7 File Offset: 0x001BFAB7
		public void FixedUpdate()
		{
			if (this.Boolean_0 && this.applyIkOnRagdoll)
			{
				this.method_7(1f);
			}
			this.bool_2 = true;
		}

		// Token: 0x06006E6A RID: 28266 RVA: 0x004433F8 File Offset: 0x004415F8
		public void LateUpdate()
		{
			if (this.animator_0.updateMode != AnimatorUpdateMode.AnimatePhysics || (this.animator_0.updateMode == AnimatorUpdateMode.AnimatePhysics && this.bool_2))
			{
				this.method_2();
			}
			this.bool_2 = false;
			if (!this.Boolean_1)
			{
				this.method_3();
			}
		}

		// Token: 0x06006E6B RID: 28267 RVA: 0x001C18DB File Offset: 0x001BFADB
		public void method_1()
		{
			if (this.Boolean_1)
			{
				this.method_3();
			}
		}

		// Token: 0x06006E6C RID: 28268 RVA: 0x001C18EB File Offset: 0x001BFAEB
		public void method_2()
		{
			if (this.Boolean_0)
			{
				this.method_6();
				return;
			}
			this.method_7(this.float_0);
		}

		// Token: 0x06006E6D RID: 28269 RVA: 0x001C1908 File Offset: 0x001BFB08
		public void method_3()
		{
			if (!this.Boolean_0)
			{
				this.method_5();
			}
			if (this.bool_0)
			{
				this.method_4();
			}
		}

		// Token: 0x06006E6E RID: 28270 RVA: 0x00443444 File Offset: 0x00441644
		public void method_4()
		{
			this.method_6();
			for (int i = 0; i < this.ik_0.Length; i++)
			{
				this.bool_3[i] = false;
			}
			if (!this.applyIkOnRagdoll)
			{
				for (int j = 0; j < this.ik_0.Length; j++)
				{
					if (this.ik_0[j].enabled)
					{
						this.ik_0[j].enabled = false;
						this.bool_3[j] = true;
					}
				}
			}
			this.animatorUpdateMode_0 = this.animator_0.updateMode;
			this.animator_0.updateMode = AnimatorUpdateMode.AnimatePhysics;
			this.animator_0.enabled = false;
			for (int k = 0; k < this.gclass1467_0.Length; k++)
			{
				this.gclass1467_0[k].WakeUp(this.applyVelocity, this.applyAngularVelocity);
			}
			for (int l = 0; l < this.bool_1.Length; l++)
			{
				this.bool_1[l] = this.ik_0[l].fixTransforms;
				this.ik_0[l].fixTransforms = false;
			}
			this.float_0 = 1f;
			this.float_1 = 0f;
			this.bool_0 = false;
		}

		// Token: 0x17000F79 RID: 3961
		// (get) Token: 0x06006E6F RID: 28271 RVA: 0x001C1926 File Offset: 0x001BFB26
		public bool Boolean_0
		{
			get
			{
				return !this.gclass1467_0[0].r.isKinematic && !this.animator_0.enabled;
			}
		}

		// Token: 0x06006E70 RID: 28272 RVA: 0x0044355C File Offset: 0x0044175C
		public void method_5()
		{
			RagdollUtility.GClass1467[] array = this.gclass1467_0;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].RecordVelocity();
			}
		}

		// Token: 0x17000F7A RID: 3962
		// (get) Token: 0x06006E71 RID: 28273 RVA: 0x00443588 File Offset: 0x00441788
		public bool Boolean_1
		{
			get
			{
				if (this.ik == null)
				{
					return false;
				}
				if (this.ik.enabled && this.ik.GetIKSolver().IKPositionWeight > 0f)
				{
					return true;
				}
				foreach (IK ik in this.ik_0)
				{
					if (ik.enabled && ik.GetIKSolver().IKPositionWeight > 0f)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x06006E72 RID: 28274 RVA: 0x00443604 File Offset: 0x00441804
		public void method_6()
		{
			RagdollUtility.GClass1468[] array = this.gclass1468_0;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].StoreLocalState();
			}
		}

		// Token: 0x06006E73 RID: 28275 RVA: 0x00443630 File Offset: 0x00441830
		public void method_7(float weight)
		{
			RagdollUtility.GClass1468[] array = this.gclass1468_0;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].FixTransform(weight);
			}
		}

		// Token: 0x06006E74 RID: 28276 RVA: 0x001C194C File Offset: 0x001BFB4C
		public void OnDestroy()
		{
			if (this.ik != null)
			{
				IKSolver iksolver = this.ik.GetIKSolver();
				iksolver.OnPostUpdate = (IKSolver.GDelegate47)Delegate.Remove(iksolver.OnPostUpdate, new IKSolver.GDelegate47(this.method_1));
			}
		}

		// Token: 0x0400607F RID: 24703
		[Tooltip("If you have multiple IK components, then this should be the one that solves last each frame.")]
		public IK ik;

		// Token: 0x04006080 RID: 24704
		[Tooltip("How long does it take to blend from ragdoll to animation?")]
		public float ragdollToAnimationTime = 0.2f;

		// Token: 0x04006081 RID: 24705
		[Tooltip("If true, IK can be used on top of physical ragdoll simulation.")]
		public bool applyIkOnRagdoll;

		// Token: 0x04006082 RID: 24706
		[Tooltip("How much velocity transfer from animation to ragdoll?")]
		public float applyVelocity = 1f;

		// Token: 0x04006083 RID: 24707
		[Tooltip("How much angular velocity to transfer from animation to ragdoll?")]
		public float applyAngularVelocity = 1f;

		// Token: 0x04006084 RID: 24708
		private Animator animator_0;

		// Token: 0x04006085 RID: 24709
		private RagdollUtility.GClass1467[] gclass1467_0 = new RagdollUtility.GClass1467[0];

		// Token: 0x04006086 RID: 24710
		private RagdollUtility.GClass1468[] gclass1468_0 = new RagdollUtility.GClass1468[0];

		// Token: 0x04006087 RID: 24711
		private bool bool_0;

		// Token: 0x04006088 RID: 24712
		private AnimatorUpdateMode animatorUpdateMode_0;

		// Token: 0x04006089 RID: 24713
		private IK[] ik_0 = new IK[0];

		// Token: 0x0400608A RID: 24714
		private bool[] bool_1 = new bool[0];

		// Token: 0x0400608B RID: 24715
		private float float_0;

		// Token: 0x0400608C RID: 24716
		private float float_1;

		// Token: 0x0400608D RID: 24717
		private bool bool_2;

		// Token: 0x0400608E RID: 24718
		private bool[] bool_3 = new bool[0];

		// Token: 0x020027C1 RID: 10177
		public class GClass1467
		{
			// Token: 0x06011D9C RID: 73116 RVA: 0x00675664 File Offset: 0x00673864
			public GClass1467(Rigidbody r)
			{
				this.r = r;
				this.t = r.transform;
				this.joint = this.t.GetComponent<Joint>();
				this.collider = this.t.GetComponent<Collider>();
				if (this.joint != null)
				{
					this.c = this.joint.connectedBody;
					this.updateAnchor = (this.c != null);
				}
				this.lastPosition = this.t.position;
				this.lastRotation = this.t.rotation;
			}

			// Token: 0x06011D9D RID: 73117 RVA: 0x00675700 File Offset: 0x00673900
			public void RecordVelocity()
			{
				this.deltaPosition = this.t.position - this.lastPosition;
				this.lastPosition = this.t.position;
				this.deltaRotation = GClass1463.FromToRotation(this.lastRotation, this.t.rotation);
				this.lastRotation = this.t.rotation;
				this.deltaTime = Time.deltaTime;
			}

			// Token: 0x06011D9E RID: 73118 RVA: 0x00675774 File Offset: 0x00673974
			public void WakeUp(float velocityWeight, float angularVelocityWeight)
			{
				if (this.updateAnchor)
				{
					this.joint.connectedAnchor = this.t.InverseTransformPoint(this.c.position);
				}
				this.r.isKinematic = false;
				if (velocityWeight != 0f)
				{
					this.r.velocity = this.deltaPosition / this.deltaTime * velocityWeight;
				}
				if (angularVelocityWeight != 0f)
				{
					float num = 0f;
					Vector3 vector = Vector3.zero;
					this.deltaRotation.ToAngleAxis(out num, out vector);
					num *= 0.017453292f;
					num /= this.deltaTime;
					vector *= num * angularVelocityWeight;
					this.r.angularVelocity = Vector3.ClampMagnitude(vector, this.r.maxAngularVelocity);
				}
				this.r.WakeUp();
			}

			// Token: 0x0400E676 RID: 58998
			public Rigidbody r;

			// Token: 0x0400E677 RID: 58999
			public Transform t;

			// Token: 0x0400E678 RID: 59000
			public Collider collider;

			// Token: 0x0400E679 RID: 59001
			public Joint joint;

			// Token: 0x0400E67A RID: 59002
			public Rigidbody c;

			// Token: 0x0400E67B RID: 59003
			public bool updateAnchor;

			// Token: 0x0400E67C RID: 59004
			public Vector3 deltaPosition;

			// Token: 0x0400E67D RID: 59005
			public Quaternion deltaRotation;

			// Token: 0x0400E67E RID: 59006
			public float deltaTime;

			// Token: 0x0400E67F RID: 59007
			public Vector3 lastPosition;

			// Token: 0x0400E680 RID: 59008
			public Quaternion lastRotation;
		}

		// Token: 0x020027C2 RID: 10178
		public class GClass1468
		{
			// Token: 0x06011D9F RID: 73119 RVA: 0x0023A05A File Offset: 0x0023825A
			public GClass1468(Transform transform)
			{
				this.t = transform;
				this.localPosition = this.t.localPosition;
				this.localRotation = this.t.localRotation;
			}

			// Token: 0x06011DA0 RID: 73120 RVA: 0x00675848 File Offset: 0x00673A48
			public void FixTransform(float weight)
			{
				if (weight <= 0f)
				{
					return;
				}
				if (weight >= 1f)
				{
					this.t.localPosition = this.localPosition;
					this.t.localRotation = this.localRotation;
					return;
				}
				this.t.localPosition = Vector3.Lerp(this.t.localPosition, this.localPosition, weight);
				this.t.localRotation = Quaternion.Lerp(this.t.localRotation, this.localRotation, weight);
			}

			// Token: 0x06011DA1 RID: 73121 RVA: 0x0023A08B File Offset: 0x0023828B
			public void StoreLocalState()
			{
				this.localPosition = this.t.localPosition;
				this.localRotation = this.t.localRotation;
			}

			// Token: 0x0400E681 RID: 59009
			public Transform t;

			// Token: 0x0400E682 RID: 59010
			public Vector3 localPosition;

			// Token: 0x0400E683 RID: 59011
			public Quaternion localRotation;
		}
	}
}
