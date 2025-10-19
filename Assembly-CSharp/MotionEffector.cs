using System;
using EFT.Animations;
using UnityEngine;

// Token: 0x02000761 RID: 1889
[Serializable]
public class MotionEffector : IEffector
{
	// Token: 0x170009D3 RID: 2515
	// (get) Token: 0x06003ED9 RID: 16089 RVA: 0x001A15D9 File Offset: 0x0019F7D9
	// (set) Token: 0x06003EDA RID: 16090 RVA: 0x001A15E1 File Offset: 0x0019F7E1
	public Transform Transform { get; set; }

	// Token: 0x06003EDB RID: 16091 RVA: 0x00367598 File Offset: 0x00365798
	public void Initialize(PlayerSpring playerSpring)
	{
		this.Transform = playerSpring.TrackingTransform;
		this.MovementProcessors = GClass907.CreateInstance(this.MovementParameters);
		this.MouseProcessors = GClass908.CreateInstance(this.MouseParameters);
		GClass908[] mouseProcessors = this.MouseProcessors;
		for (int i = 0; i < mouseProcessors.Length; i++)
		{
			mouseProcessors[i].Initialize(playerSpring.SwaySpring);
		}
		GClass907[] movementProcessors = this.MovementProcessors;
		for (int i = 0; i < movementProcessors.Length; i++)
		{
			movementProcessors[i].Initialize(playerSpring.CameraRotation, playerSpring.HandsPosition, playerSpring.HandsRotation);
		}
	}

	// Token: 0x06003EDC RID: 16092 RVA: 0x001A15EA File Offset: 0x0019F7EA
	public void AddPlatformMovement(Vector3 movement)
	{
		this.PlatformMovement += movement;
	}

	// Token: 0x06003EDD RID: 16093 RVA: 0x00367628 File Offset: 0x00365828
	public void FixedTracking(float deltaTime)
	{
		if (this.NeedReset)
		{
			this.method_1();
			this.NeedReset = false;
		}
		Vector3 motion = this.Motion;
		float num = Mathf.Abs(this.Velocity.y);
		motion.y = Mathf.Clamp(motion.y, -num, num);
		this.PositionVelocity = Vector3.SmoothDamp(this.PositionVelocity, this.Transform.InverseTransformDirection(motion), ref this.v2, this.MovementParameters.VelSmooth);
		this.LastPosition = this.Transform.position;
		this.PositionAcceleration = Vector3.SmoothDamp(this.PositionAcceleration, this.PositionVelocity - this.LastPositionVelocity, ref this.v3, this.MovementParameters.AccSmooth);
		this.LastPositionVelocity = this.PositionVelocity;
		Vector2 b = this.method_0() / deltaTime;
		this.RotationVelocity.x = Mathf.Clamp(this.RotationVelocity.x, -this.RotationInputClamp, this.RotationInputClamp);
		this.RotationVelocity.y = Mathf.Clamp(this.RotationVelocity.y, -this.RotationInputClamp, this.RotationInputClamp);
		this.RotAccSum = Vector2.Lerp(this.RotAccSum, this.RotationVelocity - this.LastRotationVelocity, 0.33333334f);
		this.LastRotationVelocity = this.RotationVelocity;
		this.RotVelSum = Vector2.Lerp(this.RotVelSum, b, 0.2f);
		this.RotationVelocity = Vector2.SmoothDamp(this.RotationVelocity, this.RotVelSum, ref this.v4, this.MouseParameters.VelSmooth, float.MaxValue, deltaTime);
		this.RotationAcceleration = Vector2.SmoothDamp(this.RotationAcceleration, this.RotAccSum, ref this.v, this.MouseParameters.AccSmooth, float.MaxValue, deltaTime);
	}

	// Token: 0x06003EDE RID: 16094 RVA: 0x003677F8 File Offset: 0x003659F8
	public Vector2 method_0()
	{
		Vector3 vector = this.Transform.InverseTransformDirection(this.LastForward);
		Vector2 result = default(Vector2);
		result.y = Mathf.Atan2(vector.z, vector.y) * 57.29578f - 90f;
		result.x = -Mathf.Atan2(vector.x, vector.z) * 57.29578f;
		this.LastForward = this.Transform.forward;
		return result;
	}

	// Token: 0x06003EDF RID: 16095 RVA: 0x00367874 File Offset: 0x00365A74
	public void Process(float deltaTime)
	{
		GClass907[] movementProcessors = this.MovementProcessors;
		for (int i = 0; i < movementProcessors.Length; i++)
		{
			movementProcessors[i].Process(this, deltaTime * this.Intensity * ((!this.IsMounted || !this.IsBipodUsed) ? 1f : this.BipodModifier));
		}
		GClass908[] mouseProcessors = this.MouseProcessors;
		for (int i = 0; i < mouseProcessors.Length; i++)
		{
			mouseProcessors[i].Process(this, deltaTime, this.SwayFactors * ((!this.IsMounted || !this.IsBipodUsed) ? 1f : this.BipodModifier));
		}
	}

	// Token: 0x06003EE0 RID: 16096 RVA: 0x001A15FE File Offset: 0x0019F7FE
	public void SetMounting(bool isMounted)
	{
		this.IsMounted = isMounted;
	}

	// Token: 0x06003EE1 RID: 16097 RVA: 0x001A1607 File Offset: 0x0019F807
	public void SetBipod(bool isBipodUsed)
	{
		this.IsBipodUsed = isBipodUsed;
	}

	// Token: 0x06003EE2 RID: 16098 RVA: 0x0036790C File Offset: 0x00365B0C
	public string DebugOutput()
	{
		return string.Format("_rotationVelocity:{0}\n_rotationAcceleration:{1}\n_positionAcceleration{2}\n_positionVelocity{3}", new object[]
		{
			this.RotationVelocity,
			this.RotationAcceleration,
			this.PositionAcceleration * 100f,
			this.PositionVelocity * 100f
		});
	}

	// Token: 0x06003EE3 RID: 16099 RVA: 0x001A1610 File Offset: 0x0019F810
	public void Reset()
	{
		this.NeedReset = true;
	}

	// Token: 0x06003EE4 RID: 16100 RVA: 0x00367978 File Offset: 0x00365B78
	public void method_1()
	{
		this.LastPosition = this.Transform.position;
		this.PositionVelocity = this.Transform.InverseTransformDirection(Vector3.zero);
		this.LastPositionVelocity = Vector3.zero;
		this.PositionAcceleration = Vector3.zero;
		this.LastForward = this.Transform.forward;
		this.LastRotationVelocity = Vector2.zero;
		this.RotationAcceleration = Vector2.zero;
		this.v = Vector2.zero;
		this.v2 = Vector3.zero;
		this.v3 = Vector3.zero;
		this.RotAccSum = Vector2.zero;
		this.RotVelSum = Vector2.zero;
	}

	// Token: 0x0400330E RID: 13070
	public Vector3 Motion;

	// Token: 0x0400330F RID: 13071
	public Vector3 Velocity;

	// Token: 0x04003310 RID: 13072
	public float RotationInputClamp = 300f;

	// Token: 0x04003311 RID: 13073
	[NonSerialized]
	public Vector3 LastPosition;

	// Token: 0x04003312 RID: 13074
	[NonSerialized]
	public Vector3 LastForward;

	// Token: 0x04003313 RID: 13075
	public Vector3 PositionVelocity;

	// Token: 0x04003314 RID: 13076
	public Vector2 RotationVelocity;

	// Token: 0x04003315 RID: 13077
	public Vector3 PositionAcceleration;

	// Token: 0x04003316 RID: 13078
	public Vector2 RotationAcceleration;

	// Token: 0x04003317 RID: 13079
	public Vector3 SwayFactors = Vector3.one;

	// Token: 0x04003318 RID: 13080
	[NonSerialized]
	public Vector3 LastPositionVelocity;

	// Token: 0x04003319 RID: 13081
	[NonSerialized]
	public Vector2 LastRotationVelocity;

	// Token: 0x0400331A RID: 13082
	[NonSerialized]
	public Vector2 RotVelSum;

	// Token: 0x0400331B RID: 13083
	[NonSerialized]
	public Vector2 RotAccSum;

	// Token: 0x0400331C RID: 13084
	[NonSerialized]
	public Vector3 LastRotation;

	// Token: 0x0400331D RID: 13085
	public float Intensity = 0.45f;

	// Token: 0x0400331E RID: 13086
	public float BipodModifier = 0.15f;

	// Token: 0x0400331F RID: 13087
	[NonSerialized]
	public Vector3 PlatformMovement;

	// Token: 0x04003320 RID: 13088
	[NonSerialized]
	public Vector2 v;

	// Token: 0x04003321 RID: 13089
	[NonSerialized]
	public Vector2 v4;

	// Token: 0x04003322 RID: 13090
	[NonSerialized]
	public GClass908[] MouseProcessors;

	// Token: 0x04003323 RID: 13091
	[NonSerialized]
	public GClass907[] MovementProcessors;

	// Token: 0x04003324 RID: 13092
	public MotionEffectorParameters MouseParameters;

	// Token: 0x04003325 RID: 13093
	public MotionEffectorParameters MovementParameters;

	// Token: 0x04003326 RID: 13094
	[NonSerialized]
	public bool IsMounted;

	// Token: 0x04003327 RID: 13095
	[NonSerialized]
	public bool IsBipodUsed;

	// Token: 0x04003328 RID: 13096
	[NonSerialized]
	public bool Initialized;

	// Token: 0x04003329 RID: 13097
	[NonSerialized]
	public Vector3 v2;

	// Token: 0x0400332A RID: 13098
	[NonSerialized]
	public Vector3 v3;

	// Token: 0x0400332B RID: 13099
	[NonSerialized]
	public bool NeedReset;
}
