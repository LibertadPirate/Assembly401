using System;
using EFT;
using UnityEngine;

// Token: 0x020003E1 RID: 993
public class GClass497 : GClass429
{
	// Token: 0x17000566 RID: 1382
	// (get) Token: 0x0600206D RID: 8301 RVA: 0x0018C663 File Offset: 0x0018A863
	public float InertiaonDownSpeed
	{
		get
		{
			return this.BotOwner_0.InertiaonDownSpeedTEMP;
		}
	}

	// Token: 0x17000567 RID: 1383
	// (get) Token: 0x0600206E RID: 8302 RVA: 0x0018C670 File Offset: 0x0018A870
	public float _collectedAngDownSpeed
	{
		get
		{
			return this.BotOwner_0.CollectedAngDownSpeedTEMP;
		}
	}

	// Token: 0x0600206F RID: 8303 RVA: 0x0018C67D File Offset: 0x0018A87D
	public GClass497(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06002070 RID: 8304 RVA: 0x0018C69C File Offset: 0x0018A89C
	public void Activate(PathControllerClass pathController)
	{
		if (this.PathControllerClass != null)
		{
			this.PathControllerClass.OnWayChanged -= this.method_0;
		}
		this.PathControllerClass = pathController;
		this.PathControllerClass.OnWayChanged += this.method_0;
	}

	// Token: 0x06002071 RID: 8305 RVA: 0x0018C6DB File Offset: 0x0018A8DB
	public void DropOffset()
	{
		this.Vector3_0 = Vector3.zero;
		this.Vector3_1 = Vector3.zero;
	}

	// Token: 0x06002072 RID: 8306 RVA: 0x002F732C File Offset: 0x002F552C
	public Vector3 AddToInertion(Vector3 realDelta, Vector3 curPos)
	{
		float num = Mathf.Abs(this.Float_0);
		bool isLeft = Vector3.Dot(GClass856.Rotate90(this.Vector3_0, 1), realDelta) > 0f;
		Vector3 to = new Vector3(realDelta.x, 0f, realDelta.z);
		float num2 = Vector3.Angle(new Vector3(this.Vector3_0.x, 0f, this.Vector3_0.z), to);
		if (Mathf.Abs(num2) > 0f)
		{
			this.method_2(num2, isLeft);
			num = Mathf.Abs(this.Float_0);
		}
		Vector3 vector = realDelta;
		Vector3 vector3_ = this.Vector3_1;
		float magnitude = vector3_.magnitude;
		if (num > 0f)
		{
			float num3 = Mathf.Cos(Mathf.Clamp(num, 1f, 85f) * 0.017453292f);
			vector = realDelta * num3;
			GClass855.SideTurn side = (this.Float_0 > 0f) ? GClass855.SideTurn.left : GClass855.SideTurn.right;
			Vector3 b = GClass855.Rotate90(realDelta, side) * (1f - num3);
			this.method_1();
			vector3_ = this.Vector3_1 + b;
		}
		realDelta = vector;
		this.Vector3_1 = vector3_;
		Vector3 result = curPos + realDelta;
		this.Vector3_0 = realDelta;
		if (this.Vector3_1.magnitude > 0f)
		{
			Vector3 vector2 = this.Vector3_1;
			vector2 = GClass855.NormalizeFastSelf(vector2);
			float num4 = this.InertiaonDownSpeed * Time.deltaTime;
			num4 = Mathf.Clamp(num4, 0f, this.Vector3_1.magnitude);
			this.Vector3_1 -= vector2 * num4;
		}
		if (this.Vector3_1.magnitude > 0.3f)
		{
			Vector3 a = GClass855.NormalizeFastSelf(this.Vector3_1);
			this.Vector3_1 = a * 0.3f;
		}
		this.Vector3_0 = realDelta;
		return result;
	}

	// Token: 0x06002073 RID: 8307 RVA: 0x0018C6F3 File Offset: 0x0018A8F3
	public Vector3 GetOffset()
	{
		return this.Vector3_1;
	}

	// Token: 0x06002074 RID: 8308 RVA: 0x0018C6FB File Offset: 0x0018A8FB
	public void method_0(bool havePrevWay)
	{
		this.DropOffset();
	}

	// Token: 0x06002075 RID: 8309 RVA: 0x002F7504 File Offset: 0x002F5704
	public void method_1()
	{
		float num = this._collectedAngDownSpeed * Time.deltaTime;
		if (this.Float_0 > 0f)
		{
			this.Float_0 -= num;
			if (this.Float_0 < 0f)
			{
				this.Float_0 = 0f;
				return;
			}
		}
		else if (this.Float_0 < 0f)
		{
			this.Float_0 += num;
			if (this.Float_0 > 0f)
			{
				this.Float_0 = 0f;
			}
		}
	}

	// Token: 0x06002076 RID: 8310 RVA: 0x0018C703 File Offset: 0x0018A903
	public void method_2(float ang, bool isLeft)
	{
		if (isLeft)
		{
			this.Float_0 -= ang;
		}
		else
		{
			this.Float_0 += ang;
		}
		this.Float_0 = Mathf.Clamp(this.Float_0, -85f, 85f);
	}

	// Token: 0x06002077 RID: 8311 RVA: 0x0018C741 File Offset: 0x0018A941
	public void Dispose()
	{
		this.PathControllerClass.OnWayChanged -= this.method_0;
	}

	// Token: 0x06002078 RID: 8312 RVA: 0x0018C75A File Offset: 0x0018A95A
	public void UpdateOnCoef(float coef)
	{
		this.Vector3_0 *= coef;
	}

	// Token: 0x04001732 RID: 5938
	public const float MAX_INERTION = 0.3f;

	// Token: 0x04001733 RID: 5939
	public const float CLAMP_ANG = 85f;

	// Token: 0x04001734 RID: 5940
	[NonSerialized]
	public Vector3 Vector3_0 = Vector3.zero;

	// Token: 0x04001735 RID: 5941
	[NonSerialized]
	public PathControllerClass PathControllerClass;

	// Token: 0x04001736 RID: 5942
	[NonSerialized]
	public float Float_0;

	// Token: 0x04001737 RID: 5943
	[NonSerialized]
	public Vector3 Vector3_1 = Vector3.zero;
}
