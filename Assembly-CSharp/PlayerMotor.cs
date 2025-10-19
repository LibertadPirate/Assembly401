using System;
using UnityEngine;

// Token: 0x0200060E RID: 1550
public class PlayerMotor : MonoBehaviour
{
	// Token: 0x17000860 RID: 2144
	// (get) Token: 0x060033FB RID: 13307 RVA: 0x0019938C File Offset: 0x0019758C
	public bool IsGrounded
	{
		get
		{
			return this.raycastHit_0.collider != null;
		}
	}

	// Token: 0x17000861 RID: 2145
	// (get) Token: 0x060033FC RID: 13308 RVA: 0x0019939F File Offset: 0x0019759F
	// (set) Token: 0x060033FD RID: 13309 RVA: 0x0033DF4C File Offset: 0x0033C14C
	public Vector2 MovementDirection
	{
		get
		{
			return this.vector2_0;
		}
		set
		{
			this.vector2_0 = Vector2.ClampMagnitude(value, 1f);
			this.animator_0.SetFloat("Direct_X", this.vector2_0.x);
			this.animator_0.SetFloat("Direct_Y", this.vector2_0.y);
		}
	}

	// Token: 0x17000862 RID: 2146
	// (get) Token: 0x060033FE RID: 13310 RVA: 0x001993A7 File Offset: 0x001975A7
	// (set) Token: 0x060033FF RID: 13311 RVA: 0x001993AF File Offset: 0x001975AF
	public float PoseLevel
	{
		get
		{
			return this.float_1;
		}
		set
		{
			this.float_1 = Mathf.Clamp(value, 0f, 1f);
			this.animator_0.SetFloat("Level", this.float_1);
		}
	}

	// Token: 0x17000863 RID: 2147
	// (get) Token: 0x06003400 RID: 13312 RVA: 0x001993DD File Offset: 0x001975DD
	// (set) Token: 0x06003401 RID: 13313 RVA: 0x001993E5 File Offset: 0x001975E5
	public float Speed
	{
		get
		{
			return this.float_0;
		}
		set
		{
			this.float_0 = Mathf.Clamp(value, 0f, 1f);
			this.animator_0.SetFloat("Speed", this.float_0);
		}
	}

	// Token: 0x06003402 RID: 13314 RVA: 0x00199413 File Offset: 0x00197613
	public virtual void Awake()
	{
		this.animator_0 = base.GetComponent<Animator>();
		this.rigidbody_0 = base.GetComponent<Rigidbody>();
		this.PoseLevel = 1f;
		this.Speed = 0f;
	}

	// Token: 0x06003403 RID: 13315 RVA: 0x00199443 File Offset: 0x00197643
	public void CheckGrounded()
	{
		Physics.Raycast(new Ray(base.transform.position + Vector3.up * 0.5f, Vector3.down), out this.raycastHit_0, this._checkGroundedRayDistance);
	}

	// Token: 0x06003404 RID: 13316 RVA: 0x00199480 File Offset: 0x00197680
	public virtual void Move(Vector2 direction, float speed)
	{
		this.MovementDirection = direction;
		this.Speed = speed;
	}

	// Token: 0x06003405 RID: 13317 RVA: 0x00199490 File Offset: 0x00197690
	public void FixedUpdate()
	{
		this.Speed = 0f;
	}

	// Token: 0x06003406 RID: 13318 RVA: 0x0033DFA0 File Offset: 0x0033C1A0
	public void SetYaw(float yaw)
	{
		float y = base.transform.eulerAngles.y;
		float value = Mathf.DeltaAngle(base.transform.eulerAngles.y, yaw);
		this.animator_0.SetFloat("DeltaRotation", value);
		float num = Mathf.DeltaAngle(y, base.transform.rotation.eulerAngles.y);
		this.float_2 = Mathf.Lerp(this.float_2, num / Time.deltaTime, Time.deltaTime);
		this.animator_0.SetFloat("RotateSpeed", this.float_2);
	}

	// Token: 0x06003407 RID: 13319 RVA: 0x0033E038 File Offset: 0x0033C238
	public Vector3 ConvertToWorldXZCoordintaes(Vector3 vector)
	{
		Vector3 forward = base.transform.forward;
		forward.y = 0f;
		forward.Normalize();
		return Quaternion.LookRotation(forward) * vector;
	}

	// Token: 0x06003408 RID: 13320 RVA: 0x0019949D File Offset: 0x0019769D
	public void OnDrawGizmos()
	{
		Gizmos.color = Color.green;
		Gizmos.DrawLine(base.transform.position, base.transform.position + this.rigidbody_0.velocity);
	}

	// Token: 0x06003409 RID: 13321 RVA: 0x0033E070 File Offset: 0x0033C270
	public void OnGUI()
	{
		GUI.Label(new Rect(10f, 10f, 200f, 40f), this.rigidbody_0.velocity.ToString());
		GUI.Label(new Rect(10f, 50f, 200f, 40f), (this.raycastHit_0.collider != null) ? this.raycastHit_0.collider.ToString() : "NO COLLISION");
	}

	// Token: 0x04002857 RID: 10327
	public Vector3 LocalVelocity;

	// Token: 0x04002858 RID: 10328
	private RaycastHit raycastHit_0;

	// Token: 0x04002859 RID: 10329
	[SerializeField]
	private float _checkGroundedRayDistance = 1f;

	// Token: 0x0400285A RID: 10330
	private Animator animator_0;

	// Token: 0x0400285B RID: 10331
	private Vector2 vector2_0;

	// Token: 0x0400285C RID: 10332
	private float float_0;

	// Token: 0x0400285D RID: 10333
	private float float_1 = 1f;

	// Token: 0x0400285E RID: 10334
	private Rigidbody rigidbody_0;

	// Token: 0x0400285F RID: 10335
	private float float_2;

	// Token: 0x020023CA RID: 9162
	public abstract class GClass765
	{
		// Token: 0x0400D57C RID: 54652
		public const float PRONE_POSE = 0f;

		// Token: 0x0400D57D RID: 54653
		public const float CROUCH_POSE = 0.5f;

		// Token: 0x0400D57E RID: 54654
		public const float STAND_POSE = 1f;

		// Token: 0x0400D57F RID: 54655
		public const float SPEED_MIN = 0f;

		// Token: 0x0400D580 RID: 54656
		public const float SPEED_MAX = 1f;

		// Token: 0x0400D581 RID: 54657
		public const string POSE_LEVEL_PARAM_NAME = "Level";

		// Token: 0x0400D582 RID: 54658
		public const string DIRECTION_X_PARAM_NAME = "Direct_X";

		// Token: 0x0400D583 RID: 54659
		public const string DIRECTION_Y_PARAM_NAME = "Direct_Y";

		// Token: 0x0400D584 RID: 54660
		public const string SPEED_PARAM_NAME = "Speed";
	}
}
