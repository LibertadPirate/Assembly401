using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x020008E3 RID: 2275
[ExecuteInEditMode]
public class MuzzleSmoke : MonoBehaviour
{
	// Token: 0x17000AE0 RID: 2784
	// (get) Token: 0x060049A6 RID: 18854 RVA: 0x001A8DB1 File Offset: 0x001A6FB1
	// (set) Token: 0x060049A7 RID: 18855 RVA: 0x001A8DB9 File Offset: 0x001A6FB9
	public bool Destroyed { get; set; }

	// Token: 0x060049A8 RID: 18856 RVA: 0x001A8DC2 File Offset: 0x001A6FC2
	public void Awake()
	{
		this.Clear();
		this.float_3 = this.BrakeDistance * this.BrakeDistance;
		this.transform_0 = base.transform;
	}

	// Token: 0x060049A9 RID: 18857 RVA: 0x001A8DE9 File Offset: 0x001A6FE9
	public void OnValidate()
	{
		this.float_3 = this.BrakeDistance * this.BrakeDistance;
	}

	// Token: 0x060049AA RID: 18858 RVA: 0x003A0F54 File Offset: 0x0039F154
	public void LateUpdateValues(Camera cam, float dt)
	{
		this.float_0 = Mathf.Max(0f, this.float_0 - dt * this.ShotFactorDropTime);
		this.vector3_1 = this.vector3_0;
		this.vector3_0 = Vector3.Slerp(this.vector3_0, this.transform_0.position, 0.125f);
		this.vector3_2 = Vector3.Slerp(this.vector3_2, (this.vector3_0 - this.vector3_1) / dt, 0.03125f);
		this.float_2 = Mathf.Lerp(this.float_2, this.vector3_2.magnitude * this.MuzzleSpeedMultiplier, 0.25f);
		float num = (float)this.int_1 * this.float_5;
		this.float_1 = this.Smoke.Evaluate(num) * this.SmokeStrength;
		if (num >= 1f)
		{
			this.float_1 = 0f;
		}
		if (cam != null)
		{
			this.method_1(cam);
			if (this.linkedList_0.Count != 0)
			{
				this.method_3();
			}
		}
	}

	// Token: 0x060049AB RID: 18859 RVA: 0x003A1060 File Offset: 0x0039F260
	public void OnRenderObject()
	{
		if (Camera.current != CameraClass.Instance.Camera)
		{
			return;
		}
		if (this.linkedList_0.Count != 0)
		{
			this.Material.SetPass(0);
			GL.Begin(7);
			this.method_4();
			GL.End();
		}
	}

	// Token: 0x060049AC RID: 18860 RVA: 0x001A8DFE File Offset: 0x001A6FFE
	public void method_0()
	{
		base.enabled = true;
		this.int_1 = 1;
		this.float_5 = 1f / (this.SmokeLength + UnityEngine.Random.Range(0f, this.SmokeLengthRandomness));
	}

	// Token: 0x060049AD RID: 18861 RVA: 0x001A8E31 File Offset: 0x001A7031
	public void Clear()
	{
		this.linkedList_0.Clear();
		this.float_1 = 0f;
		if (this == null)
		{
			Debug.LogError("MissingReferenceException: The object of type 'MuzzleSmoke' has been destroyed but you are still trying to access it.\r\nYour script should either check if it is null or you should not destroy the object.");
			return;
		}
		base.enabled = false;
	}

	// Token: 0x060049AE RID: 18862 RVA: 0x001A8E64 File Offset: 0x001A7064
	public void Shot()
	{
		this.float_0 = Mathf.Min(this.float_0 + this.SmokeIncreasingByShot, 1f);
		if (this.float_0 >= 1f)
		{
			this.Clear();
			this.method_0();
		}
	}

	// Token: 0x060049AF RID: 18863 RVA: 0x003A10B0 File Offset: 0x0039F2B0
	public void method_1(Camera cam)
	{
		if (this.float_1 > 0.001f)
		{
			if (this.linkedList_0.Count == 0)
			{
				this.method_2(this.float_2, false);
				this.method_2(this.float_2, true);
			}
			else
			{
				this.linkedList_0.First.Value.Position = this.vector3_0;
			}
			if ((this.linkedList_0.First.Value.Position - this.linkedList_0.First.Next.Value.Position).sqrMagnitude > this.float_3)
			{
				MuzzleSmoke.Class651 value = this.linkedList_0.First.Value;
				this.int_1++;
				float num = this.SpeedTurbulenceDensity.Evaluate(this.float_2);
				this.float_4 += num * this.TurbulenceDensity;
				Vector3 lhs = this.vector3_2;
				lhs.y += 0.1f;
				value.Turbulence = Vector3.Cross(lhs, cam.transform.forward).normalized * MuzzleSmoke.smethod_0(this.float_4) * this.TurbulenceIntensity;
				value.Velocity += (this.vector3_2 + value.Turbulence * this.SpeedTurbulenceStrength.Evaluate(this.float_2)) * this.SmokeVelocity;
				value.Diffusion = this.SpeedStartDiffusion.Evaluate(this.float_2) * this.SmokeEnd;
				value.SkipProcess = false;
				this.method_2(this.float_2, true);
			}
		}
		else if (this.linkedList_0.Count >= 2 && this.linkedList_0.First.Value.SkipProcess && (this.linkedList_0.First.Value.Position - this.linkedList_0.First.Next.Value.Position).sqrMagnitude > this.float_3)
		{
			this.linkedList_0.First.Value.SkipProcess = false;
		}
		if (this.linkedList_0.Count > 0)
		{
			if (this.linkedList_0.Count == 2)
			{
				if (this.linkedList_0.Last.Previous.Value.Diffusion >= this.SmokeEnd)
				{
					this.linkedList_0.Clear();
					return;
				}
			}
			else if (this.linkedList_0.Last.Previous.Value.Diffusion >= this.SmokeEnd)
			{
				this.linkedList_0.RemoveLast();
				return;
			}
		}
		else
		{
			this.Clear();
		}
	}

	// Token: 0x060049B0 RID: 18864 RVA: 0x003A1368 File Offset: 0x0039F568
	public static float smethod_0(float t)
	{
		int num = (int)t;
		int num2 = num + 1;
		float a = (float)GClass2608.Int(num + 8324234, -1000, 2000) * 0.001f;
		float b = (float)GClass2608.Int(num2 + 8324234, -1000, 2000) * 0.001f;
		t -= (float)num;
		t = t * t * (3f - 2f * t);
		return Mathf.Lerp(a, b, t);
	}

	// Token: 0x060049B1 RID: 18865 RVA: 0x003A13DC File Offset: 0x0039F5DC
	public void method_2(float velocity, bool skipProcess = true)
	{
		byte a = (byte)(Mathf.Clamp01(this.float_1 * this.SpeedSmokeStrength.Evaluate(velocity)) * 255f);
		LinkedList<MuzzleSmoke.Class651> linkedList = this.linkedList_0;
		MuzzleSmoke.Class651 @class = new MuzzleSmoke.Class651();
		@class.Position = this.vector3_0;
		@class.Color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, a);
		int num = this.int_0;
		this.int_0 = num + 1;
		@class.YUv = (float)num;
		@class.SkipProcess = skipProcess;
		linkedList.AddFirst(@class);
	}

	// Token: 0x060049B2 RID: 18866 RVA: 0x003A1460 File Offset: 0x0039F660
	public void method_3()
	{
		float deltaTime = Time.deltaTime;
		float num = this.Gravity * deltaTime;
		foreach (MuzzleSmoke.Class651 @class in this.linkedList_0)
		{
			if (!@class.SkipProcess)
			{
				MuzzleSmoke.Class651 class2 = @class;
				class2.Velocity.y = class2.Velocity.y - num;
				@class.Velocity *= this.DragValue;
				Vector3 b = (@class.Velocity + @class.Turbulence) * deltaTime;
				@class.Position += b;
				@class.Diffusion += b.sqrMagnitude * this.SmokeDiffusionBySmokeVelocity;
			}
		}
	}

	// Token: 0x060049B3 RID: 18867 RVA: 0x003A1538 File Offset: 0x0039F738
	public void method_4()
	{
		this.linkedList_0.First.Value.Direction = this.linkedList_0.Last.Value.Position - this.linkedList_0.First.Value.Position;
		for (LinkedListNode<MuzzleSmoke.Class651> next = this.linkedList_0.First.Next; next != null; next = next.Next)
		{
			MuzzleSmoke.Class651 value = next.Value;
			LinkedListNode<MuzzleSmoke.Class651> previous = next.Previous;
			LinkedListNode<MuzzleSmoke.Class651> next2 = next.Next;
			Vector3 direction = (next2 != null) ? (next2.Value.Position - previous.Value.Position) : (value.Position - previous.Value.Position);
			value.Direction = direction;
		}
		MuzzleSmoke.Class651 @class = this.linkedList_0.First.Value;
		for (LinkedListNode<MuzzleSmoke.Class651> next3 = this.linkedList_0.First.Next; next3 != null; next3 = next3.Next)
		{
			MuzzleSmoke.Class651 value2 = next3.Value;
			GL.Color(@class.Color);
			GL.MultiTexCoord3(0, -1f, @class.YUv, @class.Diffusion);
			GL.MultiTexCoord(1, @class.Direction);
			GL.Vertex(@class.Position);
			GL.Color(value2.Color);
			GL.MultiTexCoord3(0, -1f, value2.YUv, value2.Diffusion);
			GL.MultiTexCoord(1, value2.Direction);
			GL.Vertex(value2.Position);
			GL.Color(value2.Color);
			GL.MultiTexCoord3(0, 1f, value2.YUv, value2.Diffusion);
			GL.MultiTexCoord(1, value2.Direction);
			GL.Vertex(value2.Position);
			GL.Color(@class.Color);
			GL.MultiTexCoord3(0, 1f, @class.YUv, @class.Diffusion);
			GL.MultiTexCoord(1, @class.Direction);
			GL.Vertex(@class.Position);
			@class = value2;
		}
	}

	// Token: 0x04003F7F RID: 16255
	public Material Material;

	// Token: 0x04003F80 RID: 16256
	public float SmokeEnd = 10f;

	// Token: 0x04003F81 RID: 16257
	public float BrakeDistance = 0.1f;

	// Token: 0x04003F82 RID: 16258
	[Space(8f)]
	public float DragValue = 0.98f;

	// Token: 0x04003F83 RID: 16259
	public float Gravity = -2f;

	// Token: 0x04003F84 RID: 16260
	public float SmokeVelocity = 0.1f;

	// Token: 0x04003F85 RID: 16261
	[Space(8f)]
	public float TurbulenceDensity = 0.1f;

	// Token: 0x04003F86 RID: 16262
	public float TurbulenceIntensity = 0.5f;

	// Token: 0x04003F87 RID: 16263
	[Space(8f)]
	public float SmokeDiffusionBySmokeVelocity;

	// Token: 0x04003F88 RID: 16264
	[Header("Driven By Muzzle Speed")]
	public float MuzzleSpeedMultiplier;

	// Token: 0x04003F89 RID: 16265
	public AnimationCurve SpeedTurbulenceDensity = AnimationCurve.Linear(0f, 0f, 30f, 6f);

	// Token: 0x04003F8A RID: 16266
	public AnimationCurve SpeedTurbulenceStrength = AnimationCurve.Linear(0f, 0f, 30f, 80f);

	// Token: 0x04003F8B RID: 16267
	public AnimationCurve SpeedSmokeStrength = AnimationCurve.Linear(0f, 1f, 20f, 0.1f);

	// Token: 0x04003F8C RID: 16268
	public AnimationCurve SpeedStartDiffusion = AnimationCurve.Linear(0f, 1f, 20f, 0.1f);

	// Token: 0x04003F8D RID: 16269
	[Header("Driven By Time")]
	public AnimationCurve Smoke = AnimationCurve.EaseInOut(0.1f, 0.2f, 3f, 0f);

	// Token: 0x04003F8E RID: 16270
	public float SmokeStrength = 1f;

	// Token: 0x04003F8F RID: 16271
	public float SmokeLength = 1f;

	// Token: 0x04003F90 RID: 16272
	public float SmokeLengthRandomness;

	// Token: 0x04003F91 RID: 16273
	public float SmokeIncreasingByShot = 0.4f;

	// Token: 0x04003F92 RID: 16274
	public float ShotFactorDropTime = 0.5f;

	// Token: 0x04003F93 RID: 16275
	private float float_0;

	// Token: 0x04003F94 RID: 16276
	private Transform transform_0;

	// Token: 0x04003F95 RID: 16277
	[CompilerGenerated]
	private bool bool_0;

	// Token: 0x04003F96 RID: 16278
	private float float_1;

	// Token: 0x04003F97 RID: 16279
	private LinkedList<MuzzleSmoke.Class651> linkedList_0 = new LinkedList<MuzzleSmoke.Class651>();

	// Token: 0x04003F98 RID: 16280
	private Vector3 vector3_0;

	// Token: 0x04003F99 RID: 16281
	private Vector3 vector3_1;

	// Token: 0x04003F9A RID: 16282
	private Vector3 vector3_2;

	// Token: 0x04003F9B RID: 16283
	private float float_2;

	// Token: 0x04003F9C RID: 16284
	private int int_0;

	// Token: 0x04003F9D RID: 16285
	private float float_3;

	// Token: 0x04003F9E RID: 16286
	private float float_4;

	// Token: 0x04003F9F RID: 16287
	private float float_5;

	// Token: 0x04003FA0 RID: 16288
	private int int_1;

	// Token: 0x0200259A RID: 9626
	public class Class651
	{
		// Token: 0x0400DD5E RID: 56670
		public bool SkipProcess;

		// Token: 0x0400DD5F RID: 56671
		public Vector3 Position;

		// Token: 0x0400DD60 RID: 56672
		public Vector3 Velocity;

		// Token: 0x0400DD61 RID: 56673
		public Vector3 Turbulence;

		// Token: 0x0400DD62 RID: 56674
		public Vector3 Direction;

		// Token: 0x0400DD63 RID: 56675
		public Color32 Color;

		// Token: 0x0400DD64 RID: 56676
		public float Diffusion;

		// Token: 0x0400DD65 RID: 56677
		public float YUv;
	}
}
