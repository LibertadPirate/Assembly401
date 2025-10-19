using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x020005E1 RID: 1505
public class BouncingObject : MonoBehaviour
{
	// Token: 0x17000829 RID: 2089
	// (get) Token: 0x0600310F RID: 12559 RVA: 0x001974EA File Offset: 0x001956EA
	// (set) Token: 0x06003110 RID: 12560 RVA: 0x001974F2 File Offset: 0x001956F2
	public bool Finished { get; set; }

	// Token: 0x1700082A RID: 2090
	// (get) Token: 0x06003111 RID: 12561 RVA: 0x001974FB File Offset: 0x001956FB
	public float VelocitySqrMagnitude
	{
		get
		{
			return this.struct74_0.currentVelocity.sqrMagnitude;
		}
	}

	// Token: 0x06003112 RID: 12562 RVA: 0x00335398 File Offset: 0x00333598
	public void Init(Vector3 beginPoint, Vector3 velocity, float radius, float playMult, LayerMask castMask, int maxCastCount, float deltaTimeStep, float randomReboundSpread, float bounceSpeedMult, bool showDebug)
	{
		base.transform.position = beginPoint;
		this.layerMask_0 = castMask;
		this.int_0 = maxCastCount;
		this.float_0 = deltaTimeStep;
		this.float_1 = playMult;
		this.float_2 = randomReboundSpread;
		this.bool_0 = showDebug;
		this.float_3 = bounceSpeedMult;
		this.float_4 = radius;
		this.Finished = false;
		this.struct74_0 = this.method_0(0, beginPoint, velocity);
		this.int_1 = 3;
	}

	// Token: 0x06003113 RID: 12563 RVA: 0x00335410 File Offset: 0x00333610
	public BouncingObject.Struct74 method_0(int index, Vector3 beginPoint, Vector3 velocity)
	{
		BouncingObject.Struct74 @struct = default(BouncingObject.Struct74);
		@struct.Init(index, beginPoint, velocity, this.vector3_0);
		float num = 0f;
		while (this.int_0 > 0)
		{
			float bezierStartTime = num;
			num += this.float_0;
			this.int_0--;
			Vector3 currentVelocity = @struct.CalculateVelocity(num);
			Vector3 vector = @struct.CalculatePoint(num, currentVelocity);
			Vector3 direction = vector - beginPoint;
			float magnitude = direction.magnitude;
			RaycastHit raycastHit;
			if (this.method_3(beginPoint, direction, magnitude, out raycastHit))
			{
				@struct.hitCollider = raycastHit.collider;
				Vector3 a;
				if (magnitude > 0f)
				{
					a = direction.normalized;
					num -= (1f - raycastHit.distance / magnitude) * this.float_0;
				}
				else
				{
					a = Vector3.down;
				}
				@struct.nextJumpDirection = (a + 2f * raycastHit.normal + UnityEngine.Random.insideUnitSphere * this.float_2).normalized;
				Vector3 endPoint = raycastHit.point + raycastHit.normal * this.float_4;
				@struct.SetUseBezier(bezierStartTime, beginPoint, endPoint, raycastHit.distance);
				if (this.bool_0)
				{
					GClass810.DebugPoint(@struct.bezierRaisePoint, Color.red, 0.2f, 5f, true);
				}
				IL_15E:
				@struct.endTime = num;
				return @struct;
			}
			beginPoint = vector;
		}
		goto IL_15E;
	}

	// Token: 0x06003114 RID: 12564 RVA: 0x0019750D File Offset: 0x0019570D
	[Conditional("UNITY_EDITOR")]
	public void method_1(BouncingObject.Struct74 jump, float time)
	{
	}

	// Token: 0x06003115 RID: 12565 RVA: 0x00335584 File Offset: 0x00333784
	public void method_2(float time)
	{
		Collider collider = null;
		int num = 100;
		while (time > 0f)
		{
			bool flag = this.struct74_0.Update(ref time);
			if (this.bool_0)
			{
				if (this.vector3_1 == Vector3.zero)
				{
					this.vector3_1 = base.transform.position;
				}
				UnityEngine.Debug.DrawLine(this.vector3_1, this.struct74_0.currentPoint, Color.blue, 5f);
				this.vector3_1 = this.struct74_0.currentPoint;
			}
			if (flag)
			{
				if (this.int_0 <= 0)
				{
					this.OnDone();
					break;
				}
				collider = this.struct74_0.hitCollider;
				float num2 = this.struct74_0.currentVelocity.magnitude * this.float_3;
				if (num2 < 0f)
				{
					num2 = 0f;
				}
				Vector3 velocity = this.struct74_0.nextJumpDirection * num2;
				this.struct74_0 = this.method_0(this.struct74_0.index + 1, this.struct74_0.currentPoint, velocity);
			}
			num--;
			if (num > 0)
			{
				continue;
			}
			UnityEngine.Debug.LogError("wtf?");
			this.OnDone();
			IL_114:
			if (collider != null && this.int_1 >= 3)
			{
				this.int_1 = 0;
				this.OnBounce(collider);
			}
			return;
		}
		goto IL_114;
	}

	// Token: 0x06003116 RID: 12566 RVA: 0x0019750F File Offset: 0x0019570F
	public virtual void Update()
	{
		this.method_2(Time.deltaTime * this.float_1);
		this.int_1++;
		base.transform.position = this.struct74_0.currentPoint;
	}

	// Token: 0x06003117 RID: 12567 RVA: 0x003356C8 File Offset: 0x003338C8
	public bool method_3(Vector3 point, Vector3 direction, float maxDistance, out RaycastHit hit)
	{
		hit = default(RaycastHit);
		Ray ray = new Ray(point, direction);
		if (this.bool_0)
		{
			UnityEngine.Debug.DrawRay(ray.origin, ray.direction * maxDistance, new Color(1f, 1f, 0f, 0.25f), 5f);
		}
		int num = Physics.RaycastNonAlloc(ray, this.raycastHit_0, maxDistance, this.layerMask_0, QueryTriggerInteraction.Ignore);
		if (num > 0)
		{
			float num2 = float.MaxValue;
			for (int i = 0; i < num; i++)
			{
				RaycastHit raycastHit = this.raycastHit_0[i];
				if (raycastHit.distance < num2)
				{
					hit = raycastHit;
					num2 = raycastHit.distance;
				}
			}
			return true;
		}
		return false;
	}

	// Token: 0x06003118 RID: 12568 RVA: 0x00197547 File Offset: 0x00195747
	public virtual void OnDone()
	{
		this.Finished = true;
		base.enabled = false;
		if (this.bool_0)
		{
			UnityEngine.Debug.Log("done");
		}
	}

	// Token: 0x06003119 RID: 12569 RVA: 0x00197569 File Offset: 0x00195769
	public virtual void OnBounce(Collider collider)
	{
		if (this.bool_0)
		{
			UnityEngine.Debug.Log("OnBounce");
		}
	}

	// Token: 0x0600311A RID: 12570 RVA: 0x0019757D File Offset: 0x0019577D
	public void OnDrawGizmos()
	{
		if (!this.bool_0)
		{
			return;
		}
		Gizmos.color = Color.red;
		Gizmos.DrawSphere(base.transform.position, 0.1f);
	}

	// Token: 0x040026B1 RID: 9905
	private float float_0;

	// Token: 0x040026B2 RID: 9906
	private LayerMask layerMask_0;

	// Token: 0x040026B3 RID: 9907
	private RaycastHit[] raycastHit_0 = new RaycastHit[8];

	// Token: 0x040026B4 RID: 9908
	private int int_0;

	// Token: 0x040026B5 RID: 9909
	private BouncingObject.Struct74 struct74_0;

	// Token: 0x040026B6 RID: 9910
	private float float_1;

	// Token: 0x040026B7 RID: 9911
	private float float_2;

	// Token: 0x040026B8 RID: 9912
	private float float_3;

	// Token: 0x040026B9 RID: 9913
	private float float_4;

	// Token: 0x040026BA RID: 9914
	private int int_1;

	// Token: 0x040026BB RID: 9915
	private const int int_2 = 3;

	// Token: 0x040026BC RID: 9916
	private bool bool_0;

	// Token: 0x040026BD RID: 9917
	private Vector3 vector3_0 = Physics.gravity;

	// Token: 0x040026BE RID: 9918
	[CompilerGenerated]
	private bool bool_1;

	// Token: 0x040026BF RID: 9919
	private Vector3 vector3_1;

	// Token: 0x020023B4 RID: 9140
	public struct Struct74
	{
		// Token: 0x060111DA RID: 70106 RVA: 0x00231EAC File Offset: 0x002300AC
		public void Init(int index, Vector3 beginPoint, Vector3 startVelocity, Vector3 acceleration)
		{
			this.index = index;
			this.beginPoint = beginPoint;
			this.startVelocity = startVelocity;
			this.acceleration = acceleration;
		}

		// Token: 0x060111DB RID: 70107 RVA: 0x006505F4 File Offset: 0x0064E7F4
		public void SetUseBezier(float bezierStartTime, Vector3 startPoint, Vector3 endPoint, float distance)
		{
			Vector3 a = (endPoint + startPoint) * 0.5f;
			this.SetUseBezier(bezierStartTime, startPoint, a + Vector3.up * (distance * 0.3f), endPoint);
		}

		// Token: 0x060111DC RID: 70108 RVA: 0x00231ECB File Offset: 0x002300CB
		public void SetUseBezier(float bezierStartTime, Vector3 startPoint, Vector3 bezierRaisePoint, Vector3 endPoint)
		{
			this.useBezier = true;
			this.bezierStartPoint = startPoint;
			this.bezierEndPoint = endPoint;
			this.bezierRaisePoint = bezierRaisePoint;
			this.bezierStartTime = bezierStartTime;
		}

		// Token: 0x060111DD RID: 70109 RVA: 0x00231EF1 File Offset: 0x002300F1
		public Vector3 CalculateVelocity(float time)
		{
			return this.startVelocity + this.acceleration * time;
		}

		// Token: 0x060111DE RID: 70110 RVA: 0x00231F0A File Offset: 0x0023010A
		public Vector3 CalculatePoint(float time, Vector3 currentVelocity)
		{
			return this.beginPoint + currentVelocity * time + 0.5f * this.acceleration * (time * time);
		}

		// Token: 0x060111DF RID: 70111 RVA: 0x00650634 File Offset: 0x0064E834
		public bool Update(ref float deltaTime)
		{
			this.currentTime += deltaTime;
			float num = this.currentTime - this.endTime;
			bool result;
			if (num > 0f)
			{
				this.currentTime = this.endTime;
				deltaTime = num;
				result = true;
			}
			else
			{
				deltaTime = 0f;
				result = false;
			}
			this.currentVelocity = this.CalculateVelocity(this.currentTime);
			if (this.useBezier && this.currentTime >= this.bezierStartTime)
			{
				if (this.endTime > 0f)
				{
					float t = this.currentTime / this.endTime;
					this.currentPoint = GClass1280.GetPoint(this.bezierStartPoint, this.bezierRaisePoint, this.bezierEndPoint, t);
				}
				else
				{
					this.currentPoint = this.bezierEndPoint;
				}
			}
			else
			{
				this.currentPoint = this.CalculatePoint(this.currentTime, this.currentVelocity);
			}
			return result;
		}

		// Token: 0x0400D50F RID: 54543
		public int index;

		// Token: 0x0400D510 RID: 54544
		public Vector3 beginPoint;

		// Token: 0x0400D511 RID: 54545
		public Vector3 startVelocity;

		// Token: 0x0400D512 RID: 54546
		public Vector3 acceleration;

		// Token: 0x0400D513 RID: 54547
		public float endTime;

		// Token: 0x0400D514 RID: 54548
		public float currentTime;

		// Token: 0x0400D515 RID: 54549
		public Vector3 currentPoint;

		// Token: 0x0400D516 RID: 54550
		public Vector3 currentVelocity;

		// Token: 0x0400D517 RID: 54551
		public Vector3 nextJumpDirection;

		// Token: 0x0400D518 RID: 54552
		public bool useBezier;

		// Token: 0x0400D519 RID: 54553
		public Vector3 bezierRaisePoint;

		// Token: 0x0400D51A RID: 54554
		public float bezierStartTime;

		// Token: 0x0400D51B RID: 54555
		public Vector3 bezierStartPoint;

		// Token: 0x0400D51C RID: 54556
		public Vector3 bezierEndPoint;

		// Token: 0x0400D51D RID: 54557
		public Collider hitCollider;

		// Token: 0x0400D51E RID: 54558
		[NonSerialized]
		public const float Float_0 = 0.3f;
	}
}
