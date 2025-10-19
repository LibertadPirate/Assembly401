using System;
using EFT;
using UnityEngine;

// Token: 0x02000895 RID: 2197
public class GrassTrampler : MonoBehaviour
{
	// Token: 0x17000AC1 RID: 2753
	// (get) Token: 0x0600479D RID: 18333 RVA: 0x001A772F File Offset: 0x001A592F
	public Player Player_0
	{
		get
		{
			return GamePlayerOwner.MyPlayer;
		}
	}

	// Token: 0x17000AC2 RID: 2754
	// (get) Token: 0x0600479E RID: 18334 RVA: 0x001A7736 File Offset: 0x001A5936
	public EPlayerPose EPlayerPose_0
	{
		get
		{
			return this.Player_0.Pose;
		}
	}

	// Token: 0x0600479F RID: 18335 RVA: 0x00392964 File Offset: 0x00390B64
	public void Awake()
	{
		this.grassValues_0 = (this.grassValues_1 = this.StandGrassValues);
		this.float_6 = this.grassValues_0.AngleInRads;
		this.eplayerPose_0 = EPlayerPose.Stand;
		this.animationCurve_0.keys = this._angleCurve.keys;
		for (int i = 0; i < this.animationCurve_0.keys.Length; i++)
		{
			this.animationCurve_0.keys[i].value = this._angleCurve.keys[i].value * this.grassValues_0.AngleInRads;
		}
	}

	// Token: 0x060047A0 RID: 18336 RVA: 0x00392A04 File Offset: 0x00390C04
	public void Update()
	{
		if (this.Player_0 == null)
		{
			return;
		}
		if (this.EPlayerPose_0 != this.eplayerPose_0)
		{
			this.float_2 = Time.time;
			this.grassValues_1 = this.grassValues_0;
			this.eplayerPose_0 = this.EPlayerPose_0;
		}
		this.method_0();
		this.method_2();
	}

	// Token: 0x060047A1 RID: 18337 RVA: 0x00392A60 File Offset: 0x00390C60
	public void method_0()
	{
		GrassValues to = this.method_1();
		float t = Mathf.Min(Mathf.Sqrt(Time.time - this.float_2 / this.TransitionTimeBetweenStates), 1f);
		this.grassValues_0.Lerp(this.grassValues_1, to, t);
		this.bool_0 = (Time.time - this.float_2 < this.TransitionTimeBetweenStates && this.EPlayerPose_0 == EPlayerPose.Prone);
		this.vector3_1 = ((this.EPlayerPose_0 != EPlayerPose.Prone) ? this.Player_0.Velocity : this.Player_0.LookDirection);
		this.float_1 = this.grassValues_0.ReturnTime / 2f;
		this.float_0 = 0.2f * this.grassValues_0.ReturnTime;
		float num = Time.time - this.float_4;
		if (this.vector3_1.sqrMagnitude > 0.0001f)
		{
			if (Vector3.Angle(this.vector3_1, this.vector3_2) > 40f && num <= this.float_1 && !this.bool_0)
			{
				if (Math.Abs(num - this.float_1) < 0.025f)
				{
					this.float_3 = Time.time;
				}
				this.float_5 = num + this.float_0;
			}
			else
			{
				this.vector3_2 = this.vector3_1;
				this.float_4 = Time.time;
				this.float_5 = float.MaxValue;
			}
		}
		else
		{
			this.float_5 = ((num <= this.grassValues_0.ReturnTime) ? (num + this.float_0) : -1f);
			this.float_3 = Time.time;
		}
		if (Math.Abs(this.float_6 - this.grassValues_0.AngleInRads) > 0.01f)
		{
			for (int i = 0; i < this.animationCurve_0.keys.Length; i++)
			{
				this.animationCurve_0.keys[i].value = this._angleCurve.keys[i].value * this.grassValues_0.AngleInRads;
			}
			this.float_6 = this.grassValues_0.AngleInRads;
		}
	}

	// Token: 0x060047A2 RID: 18338 RVA: 0x00392C8C File Offset: 0x00390E8C
	public GrassValues method_1()
	{
		GrassValues result;
		switch (this.EPlayerPose_0)
		{
		case EPlayerPose.Prone:
			result = this.ProneGrassValues;
			break;
		case EPlayerPose.Duck:
			result = this.DuckGrassValues;
			break;
		case EPlayerPose.Stand:
			result = this.StandGrassValues;
			break;
		default:
			result = new GrassValues();
			break;
		}
		return result;
	}

	// Token: 0x060047A3 RID: 18339 RVA: 0x00392CD4 File Offset: 0x00390ED4
	public void method_2()
	{
		float startTimeOfMove = Time.time - this.float_3;
		float w = (this.EPlayerPose_0 != EPlayerPose.Prone) ? this.method_3(startTimeOfMove, this.float_5) : this.method_4(startTimeOfMove, this.float_5);
		Shader.SetGlobalVector("_GrassValues", this.grassValues_0.ToVector4ExceptReturnTime());
		Shader.SetGlobalVector("_GrassPlayerPosition", this.Player_0.Position);
		Shader.SetGlobalVector("_GrassPlayerDirection", new Vector4(this.vector3_2.x, this.vector3_2.z, 0f, w));
	}

	// Token: 0x060047A4 RID: 18340 RVA: 0x00392D70 File Offset: 0x00390F70
	public float method_3(float startTimeOfMove, float delta)
	{
		float result;
		if (delta <= this.grassValues_0.ReturnTime + this.float_0)
		{
			float num = delta / this.grassValues_0.ReturnTime;
			num = Mathf.Clamp(num, 0f, 1f);
			result = this.animationCurve_0.Evaluate(num);
		}
		else if (startTimeOfMove > 0f && startTimeOfMove < this.float_0)
		{
			result = this.animationCurve_0.Evaluate(startTimeOfMove / this.grassValues_0.ReturnTime);
		}
		else
		{
			result = this.grassValues_0.AngleInRads;
		}
		return result;
	}

	// Token: 0x060047A5 RID: 18341 RVA: 0x00392E00 File Offset: 0x00391000
	public float method_4(float startTimeOfMove, float delta)
	{
		if (delta > this.grassValues_0.ReturnTime && startTimeOfMove > 0f && startTimeOfMove < this.float_0)
		{
			return this.animationCurve_0.Evaluate(startTimeOfMove / this.grassValues_0.ReturnTime);
		}
		return this.grassValues_0.AngleInRads;
	}

	// Token: 0x04003CC7 RID: 15559
	[SerializeField]
	private AnimationCurve _angleCurve;

	// Token: 0x04003CC8 RID: 15560
	[SerializeField]
	public float TransitionTimeBetweenStates;

	// Token: 0x04003CC9 RID: 15561
	[SerializeField]
	public GrassValues StandGrassValues;

	// Token: 0x04003CCA RID: 15562
	[SerializeField]
	public GrassValues DuckGrassValues;

	// Token: 0x04003CCB RID: 15563
	[SerializeField]
	public GrassValues ProneGrassValues;

	// Token: 0x04003CCC RID: 15564
	private const string string_0 = "_GrassPlayerPosition";

	// Token: 0x04003CCD RID: 15565
	private const string string_1 = "_GrassPlayerDirection";

	// Token: 0x04003CCE RID: 15566
	private const string string_2 = "_GrassValues";

	// Token: 0x04003CCF RID: 15567
	private AnimationCurve animationCurve_0 = new AnimationCurve();

	// Token: 0x04003CD0 RID: 15568
	private GrassValues grassValues_0;

	// Token: 0x04003CD1 RID: 15569
	private Vector3 vector3_0;

	// Token: 0x04003CD2 RID: 15570
	private Vector3 vector3_1;

	// Token: 0x04003CD3 RID: 15571
	private Vector3 vector3_2;

	// Token: 0x04003CD4 RID: 15572
	private EPlayerPose eplayerPose_0;

	// Token: 0x04003CD5 RID: 15573
	private bool bool_0;

	// Token: 0x04003CD6 RID: 15574
	private float float_0;

	// Token: 0x04003CD7 RID: 15575
	private float float_1;

	// Token: 0x04003CD8 RID: 15576
	private float float_2;

	// Token: 0x04003CD9 RID: 15577
	private float float_3;

	// Token: 0x04003CDA RID: 15578
	private float float_4;

	// Token: 0x04003CDB RID: 15579
	private float float_5;

	// Token: 0x04003CDC RID: 15580
	private GrassValues grassValues_1;

	// Token: 0x04003CDD RID: 15581
	private float float_6;
}
