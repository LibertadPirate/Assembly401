using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT.EnvironmentEffect
{
	// Token: 0x02001C10 RID: 7184
	[Obsolete]
	[RequireComponent(typeof(Collider))]
	public class EnvironmentSwitcherTrigger : MonoBehaviour, IPhysicsTriggerWithStay, IPhysicsTrigger
	{
		// Token: 0x1700256E RID: 9582
		// (get) Token: 0x0600D9E5 RID: 55781 RVA: 0x002084BB File Offset: 0x002066BB
		public string Description { get; } = "EnvironmentSwitcherTrigger";

		// Token: 0x0600D9E6 RID: 55782 RVA: 0x002084C3 File Offset: 0x002066C3
		public void OnTriggerEnter(Collider col)
		{
		}

		// Token: 0x0600D9E7 RID: 55783 RVA: 0x002084C5 File Offset: 0x002066C5
		public void OnTriggerStay(Collider enteredCollider, Collider triggerCollider)
		{
		}

		// Token: 0x0600D9E8 RID: 55784 RVA: 0x002084C7 File Offset: 0x002066C7
		public void OnTriggerExit(Collider col)
		{
		}

		// Token: 0x0600D9E9 RID: 55785 RVA: 0x0057E9D4 File Offset: 0x0057CBD4
		public void OnDrawGizmosSelected()
		{
			Gizmos.matrix = base.transform.localToWorldMatrix;
			float d = 0.3f;
			Gizmos.color = Color.red;
			Gizmos.DrawLine(Vector3.zero, Vector3.zero + Vector3.forward * 2f * d);
			Gizmos.DrawLine(Vector3.zero + Vector3.forward * 2f * d, Vector3.zero + (Vector3.forward * 1.5f * d + Vector3.left * 0.5f * d));
			Gizmos.DrawLine(Vector3.zero + Vector3.forward * 2f * d, Vector3.zero + (Vector3.forward * 1.5f * d + Vector3.right * 0.5f * d));
			Gizmos.color = new Color(0f, 0.2f, 0.8f, 0.5f);
			Gizmos.DrawCube(Vector3.zero, Vector3.one);
		}

		// Token: 0x0600D9EA RID: 55786 RVA: 0x002084C9 File Offset: 0x002066C9
		public void OnDrawGizmos()
		{
			Gizmos.matrix = base.transform.localToWorldMatrix;
			Gizmos.color = new Color(0.8f, 0.1f, 0f, 0.5f);
			Gizmos.DrawCube(Vector3.zero, Vector3.one);
		}

		// Token: 0x1700256F RID: 9583
		// (get) Token: 0x0600D9EC RID: 55788 RVA: 0x00208508 File Offset: 0x00206708
		// (set) Token: 0x0600D9ED RID: 55789 RVA: 0x00208510 File Offset: 0x00206710
		public bool enabled
		{
			get
			{
				return base.enabled;
			}
			set
			{
				base.enabled = value;
			}
		}

		// Token: 0x0400A6B3 RID: 42675
		[Header("Синяя стрелка (ось Z) должна указывать наружу помещения")]
		public float MaxDaylight = 1f;

		// Token: 0x0400A6B4 RID: 42676
		public bool ChangeHarmonics = true;

		// Token: 0x0400A6B5 RID: 42677
		public float FadeTime = 1f;

		// Token: 0x0400A6B6 RID: 42678
		public Color IndorColor = new Color(0.013f, 0.013f, 0.013f, 0f);

		// Token: 0x0400A6B7 RID: 42679
		[Space(15f)]
		public float SSAOIntensity = 1.5f;

		// Token: 0x0400A6B8 RID: 42680
		public int IndorShadowDistance = -1;

		// Token: 0x0400A6B9 RID: 42681
		[CompilerGenerated]
		private readonly string string_0;
	}
}
