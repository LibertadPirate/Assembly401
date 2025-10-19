using System;
using UnityEngine;

namespace RootMotion.Demos
{
	// Token: 0x02000DA9 RID: 3497
	[RequireComponent(typeof(Rigidbody))]
	[RequireComponent(typeof(CapsuleCollider))]
	public abstract class CharacterBase : MonoBehaviour
	{
		// Token: 0x06006B73 RID: 27507
		public abstract void Move(Vector3 deltaPosition);

		// Token: 0x06006B74 RID: 27508 RVA: 0x00431D0C File Offset: 0x0042FF0C
		public virtual void Start()
		{
			this.capsule = (base.GetComponent<Collider>() as CapsuleCollider);
			this.r = base.GetComponent<Rigidbody>();
			this.originalHeight = this.capsule.height;
			this.originalCenter = this.capsule.center;
			this.physicMaterial_0 = new PhysicMaterial();
			this.physicMaterial_0.dynamicFriction = 0f;
			this.physicMaterial_0.staticFriction = 0f;
			this.physicMaterial_0.frictionCombine = PhysicMaterialCombine.Minimum;
			this.physicMaterial_0.bounciness = 0f;
			this.physicMaterial_0.bounceCombine = PhysicMaterialCombine.Minimum;
			this.physicMaterial_1 = new PhysicMaterial();
			this.r.constraints = RigidbodyConstraints.FreezeRotation;
		}

		// Token: 0x06006B75 RID: 27509 RVA: 0x00431DC4 File Offset: 0x0042FFC4
		public virtual RaycastHit GetSpherecastHit()
		{
			Vector3 up = base.transform.up;
			Ray ray = new Ray(this.r.position + up * this.airborneThreshold, -up);
			RaycastHit result = default(RaycastHit);
			Physics.SphereCast(ray, this.spherecastRadius, out result, this.airborneThreshold * 2f, this.groundLayers);
			return result;
		}

		// Token: 0x06006B76 RID: 27510 RVA: 0x00431E34 File Offset: 0x00430034
		public float GetAngleFromForward(Vector3 worldDirection)
		{
			Vector3 vector = base.transform.InverseTransformDirection(worldDirection);
			return Mathf.Atan2(vector.x, vector.z) * 57.29578f;
		}

		// Token: 0x06006B77 RID: 27511 RVA: 0x00431E68 File Offset: 0x00430068
		public void RigidbodyRotateAround(Vector3 point, Vector3 axis, float angle)
		{
			Quaternion quaternion = Quaternion.AngleAxis(angle, axis);
			Vector3 point2 = base.transform.position - point;
			this.r.MovePosition(point + quaternion * point2);
			this.r.MoveRotation(quaternion * base.transform.rotation);
		}

		// Token: 0x06006B78 RID: 27512 RVA: 0x00431EC4 File Offset: 0x004300C4
		public void ScaleCapsule(float mlp)
		{
			if (this.capsule.height != this.originalHeight * mlp)
			{
				this.capsule.height = Mathf.MoveTowards(this.capsule.height, this.originalHeight * mlp, Time.deltaTime * 4f);
				this.capsule.center = Vector3.MoveTowards(this.capsule.center, this.originalCenter * mlp, Time.deltaTime * 2f);
			}
		}

		// Token: 0x06006B79 RID: 27513 RVA: 0x001BFB93 File Offset: 0x001BDD93
		public void HighFriction()
		{
			this.capsule.material = this.physicMaterial_1;
		}

		// Token: 0x06006B7A RID: 27514 RVA: 0x001BFBA6 File Offset: 0x001BDDA6
		public void ZeroFriction()
		{
			this.capsule.material = this.physicMaterial_0;
		}

		// Token: 0x06006B7B RID: 27515 RVA: 0x00431F48 File Offset: 0x00430148
		public float GetSlopeDamper(Vector3 velocity, Vector3 groundNormal)
		{
			float num = 90f - Vector3.Angle(velocity, groundNormal);
			num -= this.slopeStartAngle;
			float num2 = this.slopeEndAngle - this.slopeStartAngle;
			return 1f - Mathf.Clamp(num / num2, 0f, 1f);
		}

		// Token: 0x06006B7C RID: 27516 RVA: 0x001BFBB9 File Offset: 0x001BDDB9
		public CharacterBase()
		{
		}

		// Token: 0x04005E2A RID: 24106
		[Header("Base Parameters")]
		[Range(1f, 4f)]
		[SerializeField]
		protected float gravityMultiplier = 2f;

		// Token: 0x04005E2B RID: 24107
		[SerializeField]
		protected float airborneThreshold = 0.6f;

		// Token: 0x04005E2C RID: 24108
		[SerializeField]
		private float slopeStartAngle = 50f;

		// Token: 0x04005E2D RID: 24109
		[SerializeField]
		private float slopeEndAngle = 85f;

		// Token: 0x04005E2E RID: 24110
		[SerializeField]
		private float spherecastRadius = 0.1f;

		// Token: 0x04005E2F RID: 24111
		[SerializeField]
		private LayerMask groundLayers;

		// Token: 0x04005E30 RID: 24112
		private PhysicMaterial physicMaterial_0;

		// Token: 0x04005E31 RID: 24113
		private PhysicMaterial physicMaterial_1;

		// Token: 0x04005E32 RID: 24114
		protected Rigidbody r;

		// Token: 0x04005E33 RID: 24115
		protected const float half = 0.5f;

		// Token: 0x04005E34 RID: 24116
		protected float originalHeight;

		// Token: 0x04005E35 RID: 24117
		protected Vector3 originalCenter;

		// Token: 0x04005E36 RID: 24118
		protected CapsuleCollider capsule;
	}
}
