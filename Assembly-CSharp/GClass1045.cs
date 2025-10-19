using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x020009F1 RID: 2545
public class GClass1045
{
	// Token: 0x17000C06 RID: 3078
	// (get) Token: 0x060052EB RID: 21227 RVA: 0x001AF509 File Offset: 0x001AD709
	// (set) Token: 0x060052EC RID: 21228 RVA: 0x001AF511 File Offset: 0x001AD711
	public List<GClass1045.GStruct85> currentBallisticData { get; set; }

	// Token: 0x17000C07 RID: 3079
	// (get) Token: 0x060052ED RID: 21229 RVA: 0x001AF51A File Offset: 0x001AD71A
	// (set) Token: 0x060052EE RID: 21230 RVA: 0x001AF522 File Offset: 0x001AD722
	public List<GClass1045.GStruct86> currentMeasurementData { get; set; }

	// Token: 0x060052F0 RID: 21232 RVA: 0x001AF533 File Offset: 0x001AD733
	public static GClass1045 getInstance()
	{
		if (GClass1045.Gclass1045_0 == null)
		{
			GClass1045.Gclass1045_0 = new GClass1045();
		}
		return GClass1045.Gclass1045_0;
	}

	// Token: 0x060052F1 RID: 21233 RVA: 0x003D6B44 File Offset: 0x003D4D44
	public List<GClass1045.GStruct85> method_0(int shootingHeight, int shootingRangeLimit, GClass1045.GStruct84 ammo)
	{
		Vector3 vector = new Vector3(0f, (float)shootingHeight, 0f);
		Vector3 vector2 = new Vector3(ammo.StartVelocity, 0f, 0f);
		Vector3 velocity = vector2;
		Vector3 position = vector;
		float num = Time.fixedDeltaTime;
		List<GClass1045.GStruct85> list = new List<GClass1045.GStruct85>();
		GClass3735 trajectoryInfo;
		EftBulletClass.FormTrajectory(vector, vector2, ammo.BulletMassGram, ammo.BulletDiameterMilimeters, ammo.BallisticCoefficientG1, out trajectoryInfo);
		list.Add(new GClass1045.GStruct85(vector, vector2));
		for (int i = 0; i < 100; i++)
		{
			EftBulletClass.PredictedTrajectoryCalculation(out position, out velocity, trajectoryInfo, num);
			list.Add(new GClass1045.GStruct85(position, velocity));
			num += Time.fixedDeltaTime;
		}
		return list;
	}

	// Token: 0x060052F2 RID: 21234 RVA: 0x003D6BF0 File Offset: 0x003D4DF0
	public List<GClass1045.GStruct86> method_1(List<GClass1045.GStruct85> trajectory, int step, int height)
	{
		int num = 1;
		List<GClass1045.GStruct86> list = new List<GClass1045.GStruct86>();
		GClass1045.GStruct85 gstruct;
		for (int i = 0; i < trajectory.Count - 1; i++)
		{
			while (trajectory[i].Position.x <= (float)(num * step) && trajectory[i + 1].Position.x >= (float)(num * step))
			{
				Vector3 vector = Vector3.Lerp(trajectory[i].Position, trajectory[i + 1].Position, ((float)(num * step) - trajectory[i].Position.x) / (trajectory[i + 1].Position.x - trajectory[i].Position.x));
				List<GClass1045.GStruct86> list2 = list;
				float x = vector.x;
				gstruct = trajectory[i];
				list2.Add(new GClass1045.GStruct86(x, gstruct.Velocity.magnitude, (float)height - vector.y));
				num++;
			}
		}
		List<GClass1045.GStruct86> list3 = list;
		float x2 = trajectory[trajectory.Count - 1].Position.x;
		gstruct = trajectory[trajectory.Count - 1];
		list3.Add(new GClass1045.GStruct86(x2, gstruct.Velocity.magnitude, (float)height - trajectory[trajectory.Count - 1].Position.y));
		return list;
	}

	// Token: 0x060052F3 RID: 21235 RVA: 0x001AF54B File Offset: 0x001AD74B
	public void Calculate(int shootingHeight, int shootingRangeLimit, int measurementStep, GClass1045.GStruct84 ammo)
	{
		this.currentBallisticData = this.method_0(shootingHeight, shootingRangeLimit, ammo);
		this.currentMeasurementData = this.method_1(this.currentBallisticData, measurementStep, shootingHeight);
	}

	// Token: 0x04004988 RID: 18824
	[NonSerialized]
	public static GClass1045 Gclass1045_0;

	// Token: 0x04004989 RID: 18825
	[CompilerGenerated]
	[NonSerialized]
	public List<GClass1045.GStruct85> List_0;

	// Token: 0x0400498A RID: 18826
	[CompilerGenerated]
	[NonSerialized]
	public List<GClass1045.GStruct86> List_1;

	// Token: 0x02002648 RID: 9800
	public struct GStruct84
	{
		// Token: 0x0601191A RID: 71962 RVA: 0x00236D92 File Offset: 0x00234F92
		public GStruct84(float startVelocity, float bulletMassGram, float bulletDiameterMilimeters, float ballisticCoefficientG1)
		{
			this.StartVelocity = startVelocity;
			this.BulletMassGram = bulletMassGram;
			this.BulletDiameterMilimeters = bulletDiameterMilimeters;
			this.BallisticCoefficientG1 = ballisticCoefficientG1;
		}

		// Token: 0x0400E014 RID: 57364
		public float StartVelocity;

		// Token: 0x0400E015 RID: 57365
		public float BulletMassGram;

		// Token: 0x0400E016 RID: 57366
		public float BulletDiameterMilimeters;

		// Token: 0x0400E017 RID: 57367
		public float BallisticCoefficientG1;
	}

	// Token: 0x02002649 RID: 9801
	public struct GStruct85
	{
		// Token: 0x0601191B RID: 71963 RVA: 0x00236DB1 File Offset: 0x00234FB1
		public GStruct85(Vector3 position, Vector3 velocity)
		{
			this.Position = position;
			this.Velocity = velocity;
		}

		// Token: 0x0400E018 RID: 57368
		public Vector3 Position;

		// Token: 0x0400E019 RID: 57369
		public Vector3 Velocity;
	}

	// Token: 0x0200264A RID: 9802
	public struct GStruct86
	{
		// Token: 0x0601191C RID: 71964 RVA: 0x00236DC1 File Offset: 0x00234FC1
		public GStruct86(float distance, float velocity, float drop)
		{
			this.Distance = distance;
			this.Velocity = velocity;
			this.Drop = drop;
		}

		// Token: 0x0400E01A RID: 57370
		public float Distance;

		// Token: 0x0400E01B RID: 57371
		public float Velocity;

		// Token: 0x0400E01C RID: 57372
		public float Drop;
	}
}
