using System;
using UnityEngine;

namespace GPUInstancer
{
	// Token: 0x02000C38 RID: 3128
	[RequireComponent(typeof(CharacterController))]
	public class FPController : MonoBehaviour
	{
		// Token: 0x060060DC RID: 24796 RVA: 0x00404000 File Offset: 0x00402200
		public void Start()
		{
			this.characterController_0 = base.GetComponent<CharacterController>();
			this.camera_0 = Camera.main;
			this.bool_3 = false;
			this.gclass1256_0 = new GClass1256();
			this.gclass1256_0.Init(base.transform, this.camera_0.transform);
		}

		// Token: 0x060060DD RID: 24797 RVA: 0x00404054 File Offset: 0x00402254
		public void Update()
		{
			this.method_1();
			if (!this.bool_1 && Cursor.lockState == CursorLockMode.Locked)
			{
				this.bool_1 = Input.GetButtonDown("Jump");
			}
			if (!this.bool_2 && this.characterController_0.isGrounded)
			{
				this.vector3_0.y = 0f;
				this.bool_3 = false;
			}
			if (!this.characterController_0.isGrounded && !this.bool_3 && this.bool_2)
			{
				this.vector3_0.y = 0f;
			}
			this.bool_2 = this.characterController_0.isGrounded;
		}

		// Token: 0x060060DE RID: 24798 RVA: 0x004040F4 File Offset: 0x004022F4
		public void FixedUpdate()
		{
			float num;
			this.method_0(out num);
			Vector3 vector = base.transform.forward * this.vector2_0.y + base.transform.right * this.vector2_0.x;
			RaycastHit raycastHit;
			Physics.SphereCast(base.transform.position, this.characterController_0.radius, Vector3.down, out raycastHit, this.characterController_0.height / 2f, -1, QueryTriggerInteraction.Ignore);
			vector = Vector3.ProjectOnPlane(vector, raycastHit.normal).normalized;
			this.vector3_0.x = vector.x * num;
			this.vector3_0.z = vector.z * num;
			if (this.characterController_0.isGrounded)
			{
				this.vector3_0.y = -this.float_1;
				if (this.bool_1)
				{
					this.vector3_0.y = this.m_JumpSpeed;
					this.bool_1 = false;
					this.bool_3 = true;
				}
			}
			else
			{
				this.vector3_0 += Physics.gravity * this.float_2 * Time.fixedDeltaTime;
			}
			this.collisionFlags_0 = this.characterController_0.Move(this.vector3_0 * Time.fixedDeltaTime);
			this.gclass1256_0.UpdateCursorLock();
		}

		// Token: 0x060060DF RID: 24799 RVA: 0x00404258 File Offset: 0x00402458
		public void method_0(out float speed)
		{
			float axis = Input.GetAxis("Horizontal");
			float axis2 = Input.GetAxis("Vertical");
			this.bool_0 = !Input.GetKey(KeyCode.LeftShift);
			speed = (this.bool_0 ? this.m_WalkSpeed : this.m_RunSpeed);
			this.vector2_0 = new Vector2(axis, axis2);
			if (this.vector2_0.sqrMagnitude > 1f)
			{
				this.vector2_0.Normalize();
			}
		}

		// Token: 0x060060E0 RID: 24800 RVA: 0x001B8A64 File Offset: 0x001B6C64
		public void method_1()
		{
			this.gclass1256_0.LookRotation(base.transform, this.camera_0.transform);
		}

		// Token: 0x060060E1 RID: 24801 RVA: 0x004042D0 File Offset: 0x004024D0
		public void OnControllerColliderHit(ControllerColliderHit hit)
		{
			Rigidbody attachedRigidbody = hit.collider.attachedRigidbody;
			if (this.collisionFlags_0 == CollisionFlags.Below)
			{
				return;
			}
			if (!(attachedRigidbody == null) && !attachedRigidbody.isKinematic)
			{
				attachedRigidbody.AddForceAtPosition(this.characterController_0.velocity * 0.1f, hit.point, ForceMode.Impulse);
				return;
			}
		}

		// Token: 0x04005570 RID: 21872
		[SerializeField]
		public float m_WalkSpeed;

		// Token: 0x04005571 RID: 21873
		[SerializeField]
		public float m_RunSpeed;

		// Token: 0x04005572 RID: 21874
		[SerializeField]
		public float m_JumpSpeed;

		// Token: 0x04005573 RID: 21875
		private bool bool_0;

		// Token: 0x04005574 RID: 21876
		private GClass1256 gclass1256_0;

		// Token: 0x04005575 RID: 21877
		private Camera camera_0;

		// Token: 0x04005576 RID: 21878
		private bool bool_1;

		// Token: 0x04005577 RID: 21879
		private float float_0;

		// Token: 0x04005578 RID: 21880
		private Vector2 vector2_0;

		// Token: 0x04005579 RID: 21881
		private Vector3 vector3_0 = Vector3.zero;

		// Token: 0x0400557A RID: 21882
		private CharacterController characterController_0;

		// Token: 0x0400557B RID: 21883
		private CollisionFlags collisionFlags_0;

		// Token: 0x0400557C RID: 21884
		private bool bool_2;

		// Token: 0x0400557D RID: 21885
		private bool bool_3;

		// Token: 0x0400557E RID: 21886
		private float float_1 = 10f;

		// Token: 0x0400557F RID: 21887
		private float float_2 = 2f;
	}
}
