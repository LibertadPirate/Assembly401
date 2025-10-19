using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace RootMotion.Demos
{
	// Token: 0x02000DAA RID: 3498
	public class CharacterThirdPerson : CharacterBase
	{
		// Token: 0x17000F31 RID: 3889
		// (get) Token: 0x06006B7D RID: 27517 RVA: 0x001BFBF8 File Offset: 0x001BDDF8
		// (set) Token: 0x06006B7E RID: 27518 RVA: 0x001BFC00 File Offset: 0x001BDE00
		public bool onGround { get; set; }

		// Token: 0x06006B7F RID: 27519 RVA: 0x00431F94 File Offset: 0x00430194
		public override void Start()
		{
			base.Start();
			this.animator_0 = base.GetComponent<Animator>();
			this.vector3_3 = Vector3.up;
			this.onGround = true;
			this.animState.onGround = true;
			if (this.cam != null)
			{
				this.cam.enabled = false;
			}
		}

		// Token: 0x06006B80 RID: 27520 RVA: 0x001BFC09 File Offset: 0x001BDE09
		public void OnAnimatorMove()
		{
			this.Move(this.animator_0.deltaPosition);
		}

		// Token: 0x06006B81 RID: 27521 RVA: 0x001BFC1C File Offset: 0x001BDE1C
		public override void Move(Vector3 deltaPosition)
		{
			this.vector3_5 += deltaPosition;
		}

		// Token: 0x06006B82 RID: 27522 RVA: 0x00431FEC File Offset: 0x004301EC
		public void FixedUpdate()
		{
			this.r.interpolation = (this.smoothPhysics ? RigidbodyInterpolation.Interpolate : RigidbodyInterpolation.None);
			this.characterAnimation.smoothFollow = this.smoothPhysics;
			this.method_0(this.vector3_5);
			this.vector3_5 = Vector3.zero;
			this.Rotate();
			this.method_5();
			if (this.userControl.state.move == Vector3.zero && this.float_3 < this.airborneThreshold * 0.5f)
			{
				base.HighFriction();
			}
			else
			{
				base.ZeroFriction();
			}
			if (this.onGround)
			{
				this.animState.jump = this.Jump();
			}
			else
			{
				this.r.AddForce(Physics.gravity * this.gravityMultiplier - Physics.gravity);
			}
			base.ScaleCapsule(this.userControl.state.crouch ? this.crouchCapsuleScaleMlp : 1f);
			this.bool_1 = true;
		}

		// Token: 0x06006B83 RID: 27523 RVA: 0x004320F0 File Offset: 0x004302F0
		public virtual void Update()
		{
			this.animState.onGround = this.onGround;
			this.animState.moveDirection = this.method_3();
			this.animState.yVelocity = this.r.velocity.y;
			this.animState.crouch = this.userControl.state.crouch;
			this.animState.isStrafing = (this.moveMode == CharacterThirdPerson.MoveMode.Strafe);
		}

		// Token: 0x06006B84 RID: 27524 RVA: 0x0043216C File Offset: 0x0043036C
		public virtual void LateUpdate()
		{
			if (this.cam == null)
			{
				return;
			}
			this.cam.UpdateInput();
			if (!this.bool_1 && this.r.interpolation == RigidbodyInterpolation.None)
			{
				return;
			}
			this.cam.UpdateTransform((this.r.interpolation == RigidbodyInterpolation.None) ? Time.fixedDeltaTime : Time.deltaTime);
			this.bool_1 = false;
		}

		// Token: 0x06006B85 RID: 27525 RVA: 0x004321D4 File Offset: 0x004303D4
		public void method_0(Vector3 deltaPosition)
		{
			this.method_1();
			Vector3 vector = deltaPosition / Time.deltaTime;
			vector += new Vector3(this.vector3_2.x, 0f, this.vector3_2.z);
			if (this.onGround)
			{
				if (this.velocityToGroundTangentWeight > 0f)
				{
					Quaternion b = Quaternion.FromToRotation(base.transform.up, this.vector3_1);
					vector = Quaternion.Lerp(Quaternion.identity, b, this.velocityToGroundTangentWeight) * vector;
				}
			}
			else
			{
				Vector3 b2 = new Vector3(this.userControl.state.move.x * this.airSpeed, 0f, this.userControl.state.move.z * this.airSpeed);
				vector = Vector3.Lerp(this.r.velocity, b2, Time.deltaTime * this.airControl);
			}
			if (this.onGround && Time.time > this.float_1)
			{
				this.r.velocity = this.r.velocity - base.transform.up * this.float_5 * Time.deltaTime;
			}
			vector.y = Mathf.Clamp(this.r.velocity.y, this.r.velocity.y, this.onGround ? this.maxVerticalVelocityOnGround : this.r.velocity.y);
			this.r.velocity = vector;
			float b3 = (!this.onGround) ? 1f : base.GetSlopeDamper(-deltaPosition / Time.deltaTime, this.vector3_1);
			this.float_2 = Mathf.Lerp(this.float_2, b3, Time.deltaTime * 5f);
		}

		// Token: 0x06006B86 RID: 27526 RVA: 0x004323B8 File Offset: 0x004305B8
		public void method_1()
		{
			bool flag = this.method_2();
			if (this.float_6 > 0f && !flag)
			{
				this.float_8 = Time.time;
			}
			if (Time.time < this.float_8 + 0.5f)
			{
				flag = false;
			}
			this.float_6 = Mathf.MoveTowards(this.float_6, flag ? 1f : 0f, Time.deltaTime * this.wallRunWeightSpeed);
			if (this.float_6 <= 0f && this.float_7 > 0f)
			{
				base.transform.rotation = Quaternion.LookRotation(new Vector3(base.transform.forward.x, 0f, base.transform.forward.z), Vector3.up);
				this.vector3_3 = Vector3.up;
			}
			this.float_7 = this.float_6;
			if (this.float_6 <= 0f)
			{
				return;
			}
			if (this.onGround && this.r.velocity.y < 0f)
			{
				this.r.velocity = new Vector3(this.r.velocity.x, 0f, this.r.velocity.z);
			}
			Vector3 forward = base.transform.forward;
			forward.y = 0f;
			RaycastHit raycastHit = default(RaycastHit);
			raycastHit.normal = Vector3.up;
			Physics.Raycast(this.onGround ? base.transform.position : this.capsule.bounds.center, forward, out raycastHit, 3f, this.wallRunLayers);
			this.vector3_3 = Vector3.Lerp(this.vector3_3, raycastHit.normal, Time.deltaTime * this.wallRunRotationSpeed);
			this.vector3_3 = Vector3.RotateTowards(Vector3.up, this.vector3_3, this.wallRunMaxRotationAngle * 0.017453292f, 0f);
			Vector3 forward2 = base.transform.forward;
			Vector3 vector = this.vector3_3;
			Vector3.OrthoNormalize(ref vector, ref forward2);
			base.transform.rotation = Quaternion.Slerp(Quaternion.LookRotation(forward, Vector3.up), Quaternion.LookRotation(forward2, this.vector3_3), this.float_6);
		}

		// Token: 0x06006B87 RID: 27527 RVA: 0x00432600 File Offset: 0x00430800
		public bool method_2()
		{
			return Time.time >= this.float_1 - 0.1f && Time.time <= this.float_1 - 0.1f + this.wallRunMaxLength && this.r.velocity.y >= this.wallRunMinVelocityY && this.userControl.state.move.magnitude >= this.wallRunMinMoveMag;
		}

		// Token: 0x06006B88 RID: 27528 RVA: 0x00432678 File Offset: 0x00430878
		public Vector3 method_3()
		{
			CharacterThirdPerson.MoveMode moveMode = this.moveMode;
			if (moveMode == CharacterThirdPerson.MoveMode.Directional)
			{
				this.vector3_0 = Vector3.SmoothDamp(this.vector3_0, new Vector3(0f, 0f, this.userControl.state.move.magnitude), ref this.vector3_4, this.smoothAccelerationTime);
				this.vector3_0 = Vector3.MoveTowards(this.vector3_0, new Vector3(0f, 0f, this.userControl.state.move.magnitude), Time.deltaTime * this.linearAccelerationSpeed);
				return this.vector3_0 * this.float_2;
			}
			if (moveMode != CharacterThirdPerson.MoveMode.Strafe)
			{
				return Vector3.zero;
			}
			this.vector3_0 = Vector3.SmoothDamp(this.vector3_0, this.userControl.state.move, ref this.vector3_4, this.smoothAccelerationTime);
			this.vector3_0 = Vector3.MoveTowards(this.vector3_0, this.userControl.state.move, Time.deltaTime * this.linearAccelerationSpeed);
			return base.transform.InverseTransformDirection(this.vector3_0);
		}

		// Token: 0x06006B89 RID: 27529 RVA: 0x00432798 File Offset: 0x00430998
		public virtual void Rotate()
		{
			float num = base.GetAngleFromForward(this.method_4());
			if (this.userControl.state.move == Vector3.zero)
			{
				num *= (1.01f - Mathf.Abs(num) / 180f) * this.stationaryTurnSpeedMlp;
			}
			base.RigidbodyRotateAround(this.characterAnimation.GetPivotPoint(), base.transform.up, num * Time.deltaTime * this.turnSpeed);
		}

		// Token: 0x06006B8A RID: 27530 RVA: 0x00432814 File Offset: 0x00430A14
		public Vector3 method_4()
		{
			bool flag = this.userControl.state.move != Vector3.zero;
			CharacterThirdPerson.MoveMode moveMode = this.moveMode;
			if (moveMode != CharacterThirdPerson.MoveMode.Directional)
			{
				if (moveMode != CharacterThirdPerson.MoveMode.Strafe)
				{
					return Vector3.zero;
				}
				if (flag)
				{
					return this.userControl.state.lookPos - this.r.position;
				}
				if (!this.lookInCameraDirection)
				{
					return base.transform.forward;
				}
				return this.userControl.state.lookPos - this.r.position;
			}
			else
			{
				if (flag)
				{
					return this.userControl.state.move;
				}
				if (!this.lookInCameraDirection)
				{
					return base.transform.forward;
				}
				return this.userControl.state.lookPos - this.r.position;
			}
		}

		// Token: 0x06006B8B RID: 27531 RVA: 0x004328F4 File Offset: 0x00430AF4
		public virtual bool Jump()
		{
			if (!this.userControl.state.jump)
			{
				return false;
			}
			if (this.userControl.state.crouch)
			{
				return false;
			}
			if (!this.characterAnimation.animationGrounded)
			{
				return false;
			}
			if (Time.time < this.float_4 + this.jumpRepeatDelayTime)
			{
				return false;
			}
			this.onGround = false;
			this.float_1 = Time.time + 0.1f;
			Vector3 velocity = this.userControl.state.move * this.airSpeed;
			this.r.velocity = velocity;
			this.r.velocity += base.transform.up * this.jumpPower;
			return true;
		}

		// Token: 0x06006B8C RID: 27532 RVA: 0x004329BC File Offset: 0x00430BBC
		public void method_5()
		{
			Vector3 b = Vector3.zero;
			float num = 0f;
			this.raycastHit_0 = this.GetSpherecastHit();
			this.vector3_1 = base.transform.up;
			this.float_3 = this.r.position.y - this.raycastHit_0.point.y;
			if (Time.time > this.float_1 && this.r.velocity.y < this.jumpPower * 0.5f)
			{
				bool onGround = this.onGround;
				this.onGround = false;
				float num2 = (!onGround) ? (this.airborneThreshold * 0.5f) : this.airborneThreshold;
				Vector3 velocity = this.r.velocity;
				velocity.y = 0f;
				float magnitude = velocity.magnitude;
				if (this.float_3 < num2)
				{
					num = this.groundStickyEffect * magnitude * num2;
					if (this.raycastHit_0.rigidbody != null)
					{
						b = this.raycastHit_0.rigidbody.GetPointVelocity(this.raycastHit_0.point);
					}
					this.onGround = true;
				}
			}
			this.vector3_2 = Vector3.Lerp(this.vector3_2, b, Time.deltaTime * this.platformFriction);
			this.float_5 = num;
			if (!this.onGround)
			{
				this.float_4 = Time.time;
			}
		}

		// Token: 0x04005E37 RID: 24119
		[Header("References")]
		[SerializeField]
		private CharacterAnimationBase characterAnimation;

		// Token: 0x04005E38 RID: 24120
		[SerializeField]
		private UserControlThirdPerson userControl;

		// Token: 0x04005E39 RID: 24121
		[SerializeField]
		private CameraController cam;

		// Token: 0x04005E3A RID: 24122
		[Header("Movement")]
		public CharacterThirdPerson.MoveMode moveMode;

		// Token: 0x04005E3B RID: 24123
		public bool smoothPhysics = true;

		// Token: 0x04005E3C RID: 24124
		public float smoothAccelerationTime = 0.2f;

		// Token: 0x04005E3D RID: 24125
		public float linearAccelerationSpeed = 3f;

		// Token: 0x04005E3E RID: 24126
		public float platformFriction = 7f;

		// Token: 0x04005E3F RID: 24127
		public float groundStickyEffect = 4f;

		// Token: 0x04005E40 RID: 24128
		public float maxVerticalVelocityOnGround = 3f;

		// Token: 0x04005E41 RID: 24129
		public float velocityToGroundTangentWeight;

		// Token: 0x04005E42 RID: 24130
		[Header("Rotation")]
		public bool lookInCameraDirection;

		// Token: 0x04005E43 RID: 24131
		public float turnSpeed = 5f;

		// Token: 0x04005E44 RID: 24132
		public float stationaryTurnSpeedMlp = 1f;

		// Token: 0x04005E45 RID: 24133
		[Header("Jumping and Falling")]
		public float airSpeed = 6f;

		// Token: 0x04005E46 RID: 24134
		public float airControl = 2f;

		// Token: 0x04005E47 RID: 24135
		public float jumpPower = 12f;

		// Token: 0x04005E48 RID: 24136
		public float jumpRepeatDelayTime;

		// Token: 0x04005E49 RID: 24137
		[Header("Wall Running")]
		[SerializeField]
		private LayerMask wallRunLayers;

		// Token: 0x04005E4A RID: 24138
		public float wallRunMaxLength = 1f;

		// Token: 0x04005E4B RID: 24139
		public float wallRunMinMoveMag = 0.6f;

		// Token: 0x04005E4C RID: 24140
		public float wallRunMinVelocityY = -1f;

		// Token: 0x04005E4D RID: 24141
		public float wallRunRotationSpeed = 1.5f;

		// Token: 0x04005E4E RID: 24142
		public float wallRunMaxRotationAngle = 70f;

		// Token: 0x04005E4F RID: 24143
		public float wallRunWeightSpeed = 5f;

		// Token: 0x04005E50 RID: 24144
		[Header("Crouching")]
		public float crouchCapsuleScaleMlp = 0.6f;

		// Token: 0x04005E51 RID: 24145
		[CompilerGenerated]
		private bool bool_0;

		// Token: 0x04005E52 RID: 24146
		public CharacterThirdPerson.GStruct145 animState;

		// Token: 0x04005E53 RID: 24147
		private Vector3 vector3_0;

		// Token: 0x04005E54 RID: 24148
		private Animator animator_0;

		// Token: 0x04005E55 RID: 24149
		private Vector3 vector3_1;

		// Token: 0x04005E56 RID: 24150
		private Vector3 vector3_2;

		// Token: 0x04005E57 RID: 24151
		private RaycastHit raycastHit_0;

		// Token: 0x04005E58 RID: 24152
		private float float_0;

		// Token: 0x04005E59 RID: 24153
		private float float_1;

		// Token: 0x04005E5A RID: 24154
		private float float_2;

		// Token: 0x04005E5B RID: 24155
		private float float_3;

		// Token: 0x04005E5C RID: 24156
		private float float_4;

		// Token: 0x04005E5D RID: 24157
		private float float_5;

		// Token: 0x04005E5E RID: 24158
		private Vector3 vector3_3 = Vector3.up;

		// Token: 0x04005E5F RID: 24159
		private Vector3 vector3_4;

		// Token: 0x04005E60 RID: 24160
		private float float_6;

		// Token: 0x04005E61 RID: 24161
		private float float_7;

		// Token: 0x04005E62 RID: 24162
		private Vector3 vector3_5;

		// Token: 0x04005E63 RID: 24163
		private bool bool_1;

		// Token: 0x04005E64 RID: 24164
		private float float_8;

		// Token: 0x0200279D RID: 10141
		[Serializable]
		public enum MoveMode
		{
			// Token: 0x0400E5D3 RID: 58835
			Directional,
			// Token: 0x0400E5D4 RID: 58836
			Strafe
		}

		// Token: 0x0200279E RID: 10142
		public struct GStruct145
		{
			// Token: 0x0400E5D5 RID: 58837
			public Vector3 moveDirection;

			// Token: 0x0400E5D6 RID: 58838
			public bool jump;

			// Token: 0x0400E5D7 RID: 58839
			public bool crouch;

			// Token: 0x0400E5D8 RID: 58840
			public bool onGround;

			// Token: 0x0400E5D9 RID: 58841
			public bool isStrafing;

			// Token: 0x0400E5DA RID: 58842
			public float yVelocity;
		}
	}
}
