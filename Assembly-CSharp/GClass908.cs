using System;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000767 RID: 1895
public class GClass908
{
	// Token: 0x06003EEE RID: 16110 RVA: 0x001A16CB File Offset: 0x0019F8CB
	public static GClass908[] CreateInstance(MotionEffectorParameters mep)
	{
		return mep.Vals.Select(new Func<Val, GClass908>(GClass908.Class546.class546_0.method_0)).ToArray<GClass908>();
	}

	// Token: 0x06003EEF RID: 16111 RVA: 0x00367C34 File Offset: 0x00365E34
	public GClass908(Val val)
	{
		this.Val_0 = val;
		GClass908.Func_1 = new Func<MotionEffector, float>[10];
		GClass908.Func_1[0] = new Func<MotionEffector, float>(GClass908.Class546.class546_0.method_1);
		GClass908.Func_1[1] = new Func<MotionEffector, float>(GClass908.Class546.class546_0.method_2);
		GClass908.Func_1[2] = new Func<MotionEffector, float>(GClass908.Class546.class546_0.method_3);
		GClass908.Func_1[3] = new Func<MotionEffector, float>(GClass908.Class546.class546_0.method_4);
		GClass908.Func_1[4] = new Func<MotionEffector, float>(GClass908.Class546.class546_0.method_5);
		GClass908.Func_1[5] = new Func<MotionEffector, float>(GClass908.Class546.class546_0.method_6);
		GClass908.Func_1[6] = new Func<MotionEffector, float>(GClass908.Class546.class546_0.method_7);
		GClass908.Func_1[7] = new Func<MotionEffector, float>(GClass908.Class546.class546_0.method_8);
		GClass908.Func_1[8] = new Func<MotionEffector, float>(GClass908.Class546.class546_0.method_9);
		GClass908.Func_1[9] = new Func<MotionEffector, float>(GClass908.Class546.class546_0.method_10);
	}

	// Token: 0x170009D4 RID: 2516
	// (get) Token: 0x06003EF0 RID: 16112 RVA: 0x001A16FC File Offset: 0x0019F8FC
	public int Component
	{
		get
		{
			return this.Int_0;
		}
	}

	// Token: 0x06003EF1 RID: 16113 RVA: 0x001A1704 File Offset: 0x0019F904
	public void Initialize(BetterSpring spring)
	{
		this.BetterSpring_0 = spring;
		this.Int_0 = (int)this.Val_0.Component;
		this.Func_0 = GClass908.Func_1[(int)this.Val_0.From];
	}

	// Token: 0x06003EF2 RID: 16114 RVA: 0x00367DD8 File Offset: 0x00365FD8
	public void Process(MotionEffector motion, float deltaTime, Vector3 swayFactors)
	{
		float num = this.Func_0(motion);
		num = motion.MouseParameters.Magnitude.Evaluate(num);
		num *= swayFactors[this.Int_0];
		this.BetterSpring_0.ApplyVelocity(this.Int_0, num * this.Val_0.Intensity * deltaTime);
	}

	// Token: 0x0400333E RID: 13118
	[NonSerialized]
	public BetterSpring BetterSpring_0;

	// Token: 0x0400333F RID: 13119
	[NonSerialized]
	public int Int_0;

	// Token: 0x04003340 RID: 13120
	[NonSerialized]
	public Func<MotionEffector, float> Func_0;

	// Token: 0x04003341 RID: 13121
	[NonSerialized]
	public static Func<MotionEffector, float>[] Func_1;

	// Token: 0x04003342 RID: 13122
	[NonSerialized]
	public Val Val_0;

	// Token: 0x020024AA RID: 9386
	[CompilerGenerated]
	[Serializable]
	public class Class546
	{
		// Token: 0x06011506 RID: 70918 RVA: 0x00233F5E File Offset: 0x0023215E
		public GClass908 method_0(Val x)
		{
			return new GClass908(x);
		}

		// Token: 0x06011507 RID: 70919 RVA: 0x00233F66 File Offset: 0x00232166
		public float method_1(MotionEffector reaction)
		{
			return reaction.RotationVelocity.x;
		}

		// Token: 0x06011508 RID: 70920 RVA: 0x00233F73 File Offset: 0x00232173
		public float method_2(MotionEffector reaction)
		{
			return reaction.RotationAcceleration.x;
		}

		// Token: 0x06011509 RID: 70921 RVA: 0x00233F80 File Offset: 0x00232180
		public float method_3(MotionEffector reaction)
		{
			return reaction.RotationVelocity.y;
		}

		// Token: 0x0601150A RID: 70922 RVA: 0x00233F8D File Offset: 0x0023218D
		public float method_4(MotionEffector reaction)
		{
			return reaction.RotationAcceleration.y;
		}

		// Token: 0x0601150B RID: 70923 RVA: 0x00233F9A File Offset: 0x0023219A
		public float method_5(MotionEffector reaction)
		{
			return reaction.PositionVelocity.x;
		}

		// Token: 0x0601150C RID: 70924 RVA: 0x00233FA7 File Offset: 0x002321A7
		public float method_6(MotionEffector reaction)
		{
			return reaction.PositionVelocity.y;
		}

		// Token: 0x0601150D RID: 70925 RVA: 0x00233FB4 File Offset: 0x002321B4
		public float method_7(MotionEffector reaction)
		{
			return reaction.PositionVelocity.z;
		}

		// Token: 0x0601150E RID: 70926 RVA: 0x00233FC1 File Offset: 0x002321C1
		public float method_8(MotionEffector reaction)
		{
			return reaction.PositionAcceleration.x;
		}

		// Token: 0x0601150F RID: 70927 RVA: 0x00233FCE File Offset: 0x002321CE
		public float method_9(MotionEffector reaction)
		{
			return reaction.PositionAcceleration.y;
		}

		// Token: 0x06011510 RID: 70928 RVA: 0x00233FDB File Offset: 0x002321DB
		public float method_10(MotionEffector reaction)
		{
			return reaction.PositionAcceleration.z;
		}

		// Token: 0x0400D8E7 RID: 55527
		public static readonly GClass908.Class546 class546_0 = new GClass908.Class546();

		// Token: 0x0400D8E8 RID: 55528
		public static Func<Val, GClass908> func_0;

		// Token: 0x0400D8E9 RID: 55529
		public static Func<MotionEffector, float> func_1;

		// Token: 0x0400D8EA RID: 55530
		public static Func<MotionEffector, float> func_2;

		// Token: 0x0400D8EB RID: 55531
		public static Func<MotionEffector, float> func_3;

		// Token: 0x0400D8EC RID: 55532
		public static Func<MotionEffector, float> func_4;

		// Token: 0x0400D8ED RID: 55533
		public static Func<MotionEffector, float> func_5;

		// Token: 0x0400D8EE RID: 55534
		public static Func<MotionEffector, float> func_6;

		// Token: 0x0400D8EF RID: 55535
		public static Func<MotionEffector, float> func_7;

		// Token: 0x0400D8F0 RID: 55536
		public static Func<MotionEffector, float> func_8;

		// Token: 0x0400D8F1 RID: 55537
		public static Func<MotionEffector, float> func_9;

		// Token: 0x0400D8F2 RID: 55538
		public static Func<MotionEffector, float> func_10;
	}
}
