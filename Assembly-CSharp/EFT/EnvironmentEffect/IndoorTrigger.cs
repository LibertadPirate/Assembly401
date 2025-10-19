using System;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.EnvironmentEffect
{
	// Token: 0x02001C0C RID: 7180
	public class IndoorTrigger : MonoBehaviour, EnvironmentManagerBase.GInterface24
	{
		// Token: 0x0600D9BE RID: 55742 RVA: 0x00208341 File Offset: 0x00206541
		public void OnValidate()
		{
			if (Application.isPlaying)
			{
				return;
			}
			this.Awake();
		}

		// Token: 0x0600D9BF RID: 55743 RVA: 0x0057DD74 File Offset: 0x0057BF74
		public void Awake()
		{
			if (this.Bounds.size.magnitude < Mathf.Epsilon)
			{
				this.Reinit();
			}
		}

		// Token: 0x0600D9C0 RID: 55744 RVA: 0x0057DDA4 File Offset: 0x0057BFA4
		public void Reinit()
		{
			float num = 0.5f;
			Vector3 vector = base.transform.TransformPoint(new Vector3(num, num, num));
			Vector3 vector2 = base.transform.TransformPoint(new Vector3(-0.5f, -0.5f, -0.5f));
			Vector3 vector3 = base.transform.TransformPoint(new Vector3(-0.5f, num, num));
			Vector3 vector4 = base.transform.TransformPoint(new Vector3(num, -0.5f, num));
			Vector3 vector5 = base.transform.TransformPoint(new Vector3(num, num, -0.5f));
			Vector3 vector6 = base.transform.TransformPoint(new Vector3(num, -0.5f, -0.5f));
			Vector3 vector7 = base.transform.TransformPoint(new Vector3(-0.5f, -0.5f, num));
			Vector3 vector8 = base.transform.TransformPoint(new Vector3(-0.5f, num, -0.5f));
			Vector3 b = new Vector3(Mathf.Min(new float[]
			{
				vector.x,
				vector2.x,
				vector3.x,
				vector4.x,
				vector5.x,
				vector6.x,
				vector7.x,
				vector8.x
			}), Mathf.Min(new float[]
			{
				vector.y,
				vector2.y,
				vector3.y,
				vector4.y,
				vector5.y,
				vector6.y,
				vector7.y,
				vector8.y
			}), Mathf.Min(new float[]
			{
				vector.z,
				vector2.z,
				vector3.z,
				vector4.z,
				vector5.z,
				vector6.z,
				vector7.z,
				vector8.z
			}));
			Vector3 size = new Vector3(Mathf.Max(new float[]
			{
				vector.x,
				vector2.x,
				vector3.x,
				vector4.x,
				vector5.x,
				vector6.x,
				vector7.x,
				vector8.x
			}), Mathf.Max(new float[]
			{
				vector.y,
				vector2.y,
				vector3.y,
				vector4.y,
				vector5.y,
				vector6.y,
				vector7.y,
				vector8.y
			}), Mathf.Max(new float[]
			{
				vector.z,
				vector2.z,
				vector3.z,
				vector4.z,
				vector5.z,
				vector6.z,
				vector7.z,
				vector8.z
			})) - b;
			this.Bounds = new Bounds(base.transform.position, size);
		}

		// Token: 0x0600D9C1 RID: 55745 RVA: 0x0057E0CC File Offset: 0x0057C2CC
		[CanBeNull]
		public IndoorTrigger Check(Vector3 pos)
		{
			if (!this.Bounds.Contains(pos))
			{
				return null;
			}
			Vector3 vector = base.transform.InverseTransformPoint(pos);
			if (Mathf.Abs(vector.x) >= 0.5f || Mathf.Abs(vector.y) >= 0.5f || Mathf.Abs(vector.z) >= 0.5f)
			{
				return null;
			}
			return this;
		}

		// Token: 0x0600D9C2 RID: 55746 RVA: 0x0057E134 File Offset: 0x0057C334
		public void OnDrawGizmosSelected()
		{
			Gizmos.matrix = base.transform.localToWorldMatrix;
			Gizmos.color = new Color(0f, 0.2f, 0.4f, 0.4f);
			Gizmos.DrawCube(Vector3.zero, Vector3.one);
			Gizmos.color = new Color(0f, 0.5f, 0f, 0.9f);
			Gizmos.DrawWireCube(Vector3.zero, Vector3.one);
		}

		// Token: 0x0600D9C3 RID: 55747 RVA: 0x00208351 File Offset: 0x00206551
		public void OnDrawGizmos()
		{
			Gizmos.matrix = base.transform.localToWorldMatrix;
			Gizmos.color = new Color(0f, 0.2f, 0.4f, 0.3f);
			Gizmos.DrawCube(Vector3.zero, Vector3.one);
		}

		// Token: 0x0400A690 RID: 42640
		[SerializeField]
		public bool IsBunker;

		// Token: 0x0400A691 RID: 42641
		[SerializeField]
		public float FadeTime = 1f;

		// Token: 0x0400A692 RID: 42642
		[SerializeField]
		public float BunkerDepth = -15f;

		// Token: 0x0400A693 RID: 42643
		[SerializeField]
		public float BunkerLowPass = 300f;

		// Token: 0x0400A694 RID: 42644
		[Space(15f)]
		[SerializeField]
		public float ExposureSpeed = 4f;

		// Token: 0x0400A695 RID: 42645
		[SerializeField]
		public float ExposureOffset = 0.14f;

		// Token: 0x0400A696 RID: 42646
		[SerializeField]
		public float RainVolume = 0.7f;

		// Token: 0x0400A697 RID: 42647
		[SerializeField]
		public Bounds Bounds;

		// Token: 0x0400A698 RID: 42648
		private static int int_0;

		// Token: 0x0400A699 RID: 42649
		public int AreaAutoId;
	}
}
