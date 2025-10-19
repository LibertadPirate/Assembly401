using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DE5 RID: 3557
	[HelpURL("https://www.youtube.com/watch?v=r5jiZnsDH3M")]
	[AddComponentMenu("Scripts/RootMotion.FinalIK/Interaction System/Interaction Target")]
	public class InteractionTarget : MonoBehaviour
	{
		// Token: 0x06006E48 RID: 28232 RVA: 0x001C1754 File Offset: 0x001BF954
		[ContextMenu("TUTORIAL VIDEO (PART 1: BASICS)")]
		public void method_0()
		{
			Application.OpenURL("https://www.youtube.com/watch?v=r5jiZnsDH3M");
		}

		// Token: 0x06006E49 RID: 28233 RVA: 0x001C1760 File Offset: 0x001BF960
		[ContextMenu("TUTORIAL VIDEO (PART 2: PICKING UP...)")]
		public void method_1()
		{
			Application.OpenURL("https://www.youtube.com/watch?v=eP9-zycoHLk");
		}

		// Token: 0x06006E4A RID: 28234 RVA: 0x001C176C File Offset: 0x001BF96C
		[ContextMenu("TUTORIAL VIDEO (PART 3: ANIMATION)")]
		public void method_2()
		{
			Application.OpenURL("https://www.youtube.com/watch?v=sQfB2RcT1T4&index=14&list=PLVxSIA1OaTOu8Nos3CalXbJ2DrKnntMv6");
		}

		// Token: 0x06006E4B RID: 28235 RVA: 0x001C1778 File Offset: 0x001BF978
		[ContextMenu("TUTORIAL VIDEO (PART 4: TRIGGERS)")]
		public void method_3()
		{
			Application.OpenURL("https://www.youtube.com/watch?v=-TDZpNjt2mk&index=15&list=PLVxSIA1OaTOu8Nos3CalXbJ2DrKnntMv6");
		}

		// Token: 0x06006E4C RID: 28236 RVA: 0x001C1784 File Offset: 0x001BF984
		[ContextMenu("Support Group")]
		public void method_4()
		{
			Application.OpenURL("https://groups.google.com/forum/#!forum/final-ik");
		}

		// Token: 0x06006E4D RID: 28237 RVA: 0x001C1790 File Offset: 0x001BF990
		[ContextMenu("Asset Store Thread")]
		public void method_5()
		{
			Application.OpenURL("http://forum.unity3d.com/threads/final-ik-full-body-ik-aim-look-at-fabrik-ccd-ik-1-0-released.222685/");
		}

		// Token: 0x06006E4E RID: 28238 RVA: 0x00442DC8 File Offset: 0x00440FC8
		public float GetValue(InteractionObject.WeightCurve.Type curveType)
		{
			for (int i = 0; i < this.multipliers.Length; i++)
			{
				if (this.multipliers[i].curve == curveType)
				{
					return this.multipliers[i].multiplier;
				}
			}
			return 1f;
		}

		// Token: 0x06006E4F RID: 28239 RVA: 0x001C179C File Offset: 0x001BF99C
		public void ResetRotation()
		{
			if (this.pivot != null)
			{
				this.pivot.localRotation = this.quaternion_0;
			}
		}

		// Token: 0x06006E50 RID: 28240 RVA: 0x00442E10 File Offset: 0x00441010
		public void RotateTo(Vector3 position)
		{
			if (this.pivot == null)
			{
				return;
			}
			if (this.pivot != this.transform_0)
			{
				this.quaternion_0 = this.pivot.localRotation;
				this.transform_0 = this.pivot;
			}
			this.pivot.localRotation = this.quaternion_0;
			if (this.twistWeight > 0f)
			{
				Vector3 fromDirection = base.transform.position - this.pivot.position;
				Vector3 vector = this.pivot.rotation * this.twistAxis;
				Vector3 vector2 = vector;
				Vector3.OrthoNormalize(ref vector2, ref fromDirection);
				vector2 = vector;
				Vector3 toDirection = position - this.pivot.position;
				Vector3.OrthoNormalize(ref vector2, ref toDirection);
				Quaternion b = GClass1463.FromToAroundAxis(fromDirection, toDirection, vector);
				this.pivot.rotation = Quaternion.Lerp(Quaternion.identity, b, this.twistWeight) * this.pivot.rotation;
			}
			if (this.swingWeight > 0f)
			{
				Quaternion b2 = Quaternion.FromToRotation(base.transform.position - this.pivot.position, position - this.pivot.position);
				this.pivot.rotation = Quaternion.Lerp(Quaternion.identity, b2, this.swingWeight) * this.pivot.rotation;
			}
		}

		// Token: 0x06006E51 RID: 28241 RVA: 0x001C17BD File Offset: 0x001BF9BD
		[ContextMenu("User Manual")]
		public void method_6()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/page10.html");
		}

		// Token: 0x06006E52 RID: 28242 RVA: 0x001C17C9 File Offset: 0x001BF9C9
		[ContextMenu("Scrpt Reference")]
		public void method_7()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_interaction_target.html");
		}

		// Token: 0x0400606E RID: 24686
		[Tooltip("The type of the FBBIK effector.")]
		public FullBodyBipedEffector effectorType;

		// Token: 0x0400606F RID: 24687
		[Tooltip("InteractionObject weight curve multipliers for this effector target.")]
		public InteractionTarget.Multiplier[] multipliers;

		// Token: 0x04006070 RID: 24688
		[Tooltip("The interaction speed multiplier for this effector. This can be used to make interactions faster/slower for specific effectors.")]
		public float interactionSpeedMlp = 1f;

		// Token: 0x04006071 RID: 24689
		[Tooltip("The pivot to twist/swing this interaction target about. For symmetric objects that can be interacted with from a certain angular range.")]
		public Transform pivot;

		// Token: 0x04006072 RID: 24690
		[Tooltip("The axis of twisting the interaction target (blue line).")]
		public Vector3 twistAxis = Vector3.up;

		// Token: 0x04006073 RID: 24691
		[Tooltip("The weight of twisting the interaction target towards the effector bone in the start of the interaction.")]
		public float twistWeight = 1f;

		// Token: 0x04006074 RID: 24692
		[Tooltip("The weight of swinging the interaction target towards the effector bone in the start of the interaction. Swing is defined as a 3-DOF rotation around any axis, while twist is only around the twist axis.")]
		public float swingWeight;

		// Token: 0x04006075 RID: 24693
		[Tooltip("If true, will twist/swing around the pivot only once at the start of the interaction. If false, will continue rotating throuout the whole interaction.")]
		public bool rotateOnce = true;

		// Token: 0x04006076 RID: 24694
		private Quaternion quaternion_0;

		// Token: 0x04006077 RID: 24695
		private Transform transform_0;

		// Token: 0x020027BC RID: 10172
		[Serializable]
		public class Multiplier
		{
			// Token: 0x0400E65F RID: 58975
			[Tooltip("The curve type (InteractionObject.WeightCurve.Type).")]
			public InteractionObject.WeightCurve.Type curve;

			// Token: 0x0400E660 RID: 58976
			[Tooltip("Multiplier of the curve's value.")]
			public float multiplier;
		}
	}
}
