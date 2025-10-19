using System;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x020003F9 RID: 1017
public class BotObserveDataClass : GClass429
{
	// Token: 0x17000584 RID: 1412
	// (get) Token: 0x06002133 RID: 8499 RVA: 0x0018CF75 File Offset: 0x0018B175
	// (set) Token: 0x06002134 RID: 8500 RVA: 0x0018CF7D File Offset: 0x0018B17D
	public bool IsActive { get; set; }

	// Token: 0x06002135 RID: 8501 RVA: 0x0018CF86 File Offset: 0x0018B186
	public BotObserveDataClass(BotOwner owner) : base(owner)
	{
		this.Gclass503_0 = new GClass503(owner);
	}

	// Token: 0x06002136 RID: 8502 RVA: 0x0018CFB1 File Offset: 0x0018B1B1
	public void Reset()
	{
		this.Float_4 = 0f;
	}

	// Token: 0x06002137 RID: 8503 RVA: 0x0018CFBE File Offset: 0x0018B1BE
	public void Stop()
	{
		this.IsActive = false;
	}

	// Token: 0x06002138 RID: 8504 RVA: 0x002FB8E0 File Offset: 0x002F9AE0
	public void SetVector(bool noTimeCheck = false)
	{
		if (noTimeCheck || this.Float_7 < Time.time)
		{
			this.Float_7 = Time.time + GClass856.Random(0.8f, 1.5f);
			int num = UnityEngine.Random.Range(-15, 25);
			Vector3 direction = GClass855.RotateOnAngUp(this.BotOwner_0.Mover.NormDirCurPoint, (float)num);
			this.SetVector(direction, 15f);
		}
	}

	// Token: 0x06002139 RID: 8505 RVA: 0x002FB948 File Offset: 0x002F9B48
	public void SetVectorToLook(Vector3 dir)
	{
		if (this.Float_7 < Time.time)
		{
			this.Float_7 = Time.time + 2f;
			float angDegree = UnityEngine.Random.Range(-33f, 33f);
			Vector3 direction = GClass855.RotateOnAngUp(GClass855.NormalizeFastSelf(dir), angDegree);
			this.SetVector(direction, 15f);
		}
	}

	// Token: 0x0600213A RID: 8506 RVA: 0x002FB99C File Offset: 0x002F9B9C
	public void SetVector(Vector3 direction, float speed = 15f)
	{
		Vector3 lookDirection = this.BotOwner_0.Steering.LookDirection;
		lookDirection.y = 0f;
		if (lookDirection.magnitude > 0.2f)
		{
			this.CoreDirection = lookDirection;
		}
		this.Float_6 = Vector3.Angle(direction, this.BotOwner_0.LookDirection);
		this.Vector3_1 = this.BotOwner_0.Steering.LookDirection;
		float num = Vector3.Dot(this.CoreDirection, direction);
		this.Float_5 = this.Float_6 / speed;
		if (num > 0f)
		{
			this.Float_6 = -this.Float_6;
		}
		if ((GClass855.RotateOnAngUp(this.CoreDirection, this.Float_6).normalized - direction).sqrMagnitude > 0.5f)
		{
			this.Float_6 = -this.Float_6;
		}
		this.Float_4 = 0f;
		this.IsActive = true;
	}

	// Token: 0x0600213B RID: 8507 RVA: 0x002FBA84 File Offset: 0x002F9C84
	public void Update()
	{
		if (this.IsActive)
		{
			this.Gclass503_0.ManualUpdate();
			float verAng = this.Gclass503_0.GetVerAng();
			Quaternion quaternion = Quaternion.Euler(verAng, 0f, verAng);
			if (this.BotOwner_0.HasPathAndNotComplete)
			{
				this.BotOwner_0.Steering.LookToMovingDirection();
				Vector3 vector = this.BotOwner_0.Mover.DirCurPoint;
				vector = vector.RotateAroundPivot(new Vector3(vector.y, 0f, vector.z), quaternion);
				this.BotOwner_0.Steering.LookToDirection(vector);
			}
			else
			{
				float t = Mathf.Clamp01(this.Float_4);
				float angDegree = Mathf.Lerp(0f, this.Float_6, t);
				Vector3 vector = (quaternion * GClass855.RotateOnAngUp(this.CoreDirection, angDegree)).normalized;
				vector = vector.RotateAroundPivot(new Vector3(this.Vector3_0.y, 0f, this.Vector3_0.z), quaternion);
				this.Vector3_0 = Vector3.Lerp(this.Vector3_1, vector, t);
				this.BotOwner_0.Steering.LookToDirection(this.Vector3_0);
			}
			this.Float_4 += Time.deltaTime;
			if (this.Float_4 > this.Float_5)
			{
				this.IsActive = false;
				this.Float_4 = 0f;
			}
		}
	}

	// Token: 0x04001797 RID: 6039
	[NonSerialized]
	public const float Float_0 = 33f;

	// Token: 0x04001798 RID: 6040
	[NonSerialized]
	public const float Float_1 = 15f;

	// Token: 0x04001799 RID: 6041
	[NonSerialized]
	public const float Float_2 = 4f;

	// Token: 0x0400179A RID: 6042
	[NonSerialized]
	public const float Float_3 = 15f;

	// Token: 0x0400179B RID: 6043
	public Vector3 CoreDirection;

	// Token: 0x0400179C RID: 6044
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400179D RID: 6045
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x0400179E RID: 6046
	[NonSerialized]
	public Vector3 Vector3_1;

	// Token: 0x0400179F RID: 6047
	[NonSerialized]
	public float Float_4;

	// Token: 0x040017A0 RID: 6048
	[NonSerialized]
	public float Float_5 = 1f;

	// Token: 0x040017A1 RID: 6049
	[NonSerialized]
	public float Float_6 = 1f;

	// Token: 0x040017A2 RID: 6050
	[NonSerialized]
	public float Float_7;

	// Token: 0x040017A3 RID: 6051
	[NonSerialized]
	public GClass503 Gclass503_0;

	// Token: 0x040017A4 RID: 6052
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_1;
}
