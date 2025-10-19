using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace RootMotion.Demos
{
	// Token: 0x02000DAB RID: 3499
	[RequireComponent(typeof(Animator))]
	public class SimpleLocomotion : MonoBehaviour
	{
		// Token: 0x17000F32 RID: 3890
		// (get) Token: 0x06006B8E RID: 27534 RVA: 0x001BFC30 File Offset: 0x001BDE30
		// (set) Token: 0x06006B8F RID: 27535 RVA: 0x001BFC38 File Offset: 0x001BDE38
		public bool isGrounded { get; set; }

		// Token: 0x06006B90 RID: 27536 RVA: 0x001BFC41 File Offset: 0x001BDE41
		public void Start()
		{
			this.animator_0 = base.GetComponent<Animator>();
			this.characterController_0 = base.GetComponent<CharacterController>();
			this.cameraController.enabled = false;
		}

		// Token: 0x06006B91 RID: 27537 RVA: 0x001BFC67 File Offset: 0x001BDE67
		public void Update()
		{
			this.isGrounded = (base.transform.position.y < 0.1f);
			this.method_0();
			this.method_1();
		}

		// Token: 0x06006B92 RID: 27538 RVA: 0x001BFC92 File Offset: 0x001BDE92
		public void LateUpdate()
		{
			this.cameraController.UpdateInput();
			this.cameraController.UpdateTransform();
		}

		// Token: 0x06006B93 RID: 27539 RVA: 0x00432BF4 File Offset: 0x00430DF4
		public void method_0()
		{
			if (!this.isGrounded)
			{
				return;
			}
			Vector3 vector = this.method_2();
			if (vector == Vector3.zero)
			{
				return;
			}
			Vector3 vector2 = base.transform.forward;
			SimpleLocomotion.RotationMode rotationMode = this.rotationMode;
			if (rotationMode == SimpleLocomotion.RotationMode.Smooth)
			{
				Vector3 vector3 = this.cameraController.transform.rotation * vector;
				float current = Mathf.Atan2(vector2.x, vector2.z) * 57.29578f;
				float target = Mathf.Atan2(vector3.x, vector3.z) * 57.29578f;
				float angle = Mathf.SmoothDampAngle(current, target, ref this.float_1, this.turnTime);
				base.transform.rotation = Quaternion.AngleAxis(angle, Vector3.up);
				return;
			}
			if (rotationMode != SimpleLocomotion.RotationMode.Linear)
			{
				return;
			}
			Vector3 vector4 = this.method_3();
			if (vector4 != Vector3.zero)
			{
				this.vector3_0 = this.cameraController.transform.rotation * vector4;
			}
			vector2 = Vector3.RotateTowards(vector2, this.vector3_0, Time.deltaTime * (1f / this.turnTime), 1f);
			vector2.y = 0f;
			base.transform.rotation = Quaternion.LookRotation(vector2);
		}

		// Token: 0x06006B94 RID: 27540 RVA: 0x00432D24 File Offset: 0x00430F24
		public void method_1()
		{
			float target = this.walkByDefault ? (Input.GetKey(KeyCode.LeftShift) ? 1f : 0.5f) : (Input.GetKey(KeyCode.LeftShift) ? 0.5f : 1f);
			this.float_0 = Mathf.SmoothDamp(this.float_0, target, ref this.float_2, this.accelerationTime);
			float num = this.method_2().magnitude * this.float_0;
			this.animator_0.SetFloat("Speed", num);
			if (!this.animator_0.hasRootMotion && this.isGrounded)
			{
				Vector3 vector = base.transform.forward * num * this.moveSpeed;
				if (this.characterController_0 != null)
				{
					this.characterController_0.SimpleMove(vector);
					return;
				}
				base.transform.position += vector * Time.deltaTime;
			}
		}

		// Token: 0x06006B95 RID: 27541 RVA: 0x00432E24 File Offset: 0x00431024
		public Vector3 method_2()
		{
			Vector3 vector = new Vector3(Input.GetAxis("Horizontal"), 0f, Input.GetAxis("Vertical"));
			vector.z += Mathf.Abs(vector.x) * 0.05f;
			vector.x -= Mathf.Abs(vector.z) * 0.05f;
			return vector;
		}

		// Token: 0x06006B96 RID: 27542 RVA: 0x001BFCAA File Offset: 0x001BDEAA
		public Vector3 method_3()
		{
			return new Vector3(Input.GetAxisRaw("Horizontal"), 0f, Input.GetAxisRaw("Vertical"));
		}

		// Token: 0x04005E65 RID: 24165
		[Tooltip("The component that updates the camera.")]
		[SerializeField]
		private CameraController cameraController;

		// Token: 0x04005E66 RID: 24166
		[Tooltip("Acceleration of movement.")]
		[SerializeField]
		private float accelerationTime = 0.2f;

		// Token: 0x04005E67 RID: 24167
		[Tooltip("Turning speed.")]
		[SerializeField]
		private float turnTime = 0.2f;

		// Token: 0x04005E68 RID: 24168
		[Tooltip("If true, will run on left shift, if not will walk on left shift.")]
		[SerializeField]
		private bool walkByDefault = true;

		// Token: 0x04005E69 RID: 24169
		[Tooltip("Smooth or linear rotation.")]
		[SerializeField]
		private SimpleLocomotion.RotationMode rotationMode;

		// Token: 0x04005E6A RID: 24170
		[Tooltip("Procedural motion speed (if not using root motion).")]
		[SerializeField]
		private float moveSpeed = 3f;

		// Token: 0x04005E6B RID: 24171
		[CompilerGenerated]
		private bool bool_0;

		// Token: 0x04005E6C RID: 24172
		private Animator animator_0;

		// Token: 0x04005E6D RID: 24173
		private float float_0;

		// Token: 0x04005E6E RID: 24174
		private float float_1;

		// Token: 0x04005E6F RID: 24175
		private float float_2;

		// Token: 0x04005E70 RID: 24176
		private Vector3 vector3_0;

		// Token: 0x04005E71 RID: 24177
		private CharacterController characterController_0;

		// Token: 0x0200279F RID: 10143
		[Serializable]
		public enum RotationMode
		{
			// Token: 0x0400E5DC RID: 58844
			Smooth,
			// Token: 0x0400E5DD RID: 58845
			Linear
		}
	}
}
