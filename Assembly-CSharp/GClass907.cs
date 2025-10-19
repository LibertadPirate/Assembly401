using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.Animations;

// Token: 0x02000766 RID: 1894
public class GClass907
{
	// Token: 0x06003EEA RID: 16106 RVA: 0x001A166D File Offset: 0x0019F86D
	public static GClass907[] CreateInstance(MotionEffectorParameters mep)
	{
		return mep.Vals.Select(new Func<global::Val, GClass907>(GClass907.Class545.class545_0.method_0)).ToArray<GClass907>();
	}

	// Token: 0x06003EEB RID: 16107 RVA: 0x00367A20 File Offset: 0x00365C20
	public GClass907(global::Val val)
	{
		this.Val_0 = val;
		GClass907.Func_1 = new Func<MotionEffector, float>[10];
		GClass907.Func_1[0] = new Func<MotionEffector, float>(GClass907.Class545.class545_0.method_1);
		GClass907.Func_1[1] = new Func<MotionEffector, float>(GClass907.Class545.class545_0.method_2);
		GClass907.Func_1[2] = new Func<MotionEffector, float>(GClass907.Class545.class545_0.method_3);
		GClass907.Func_1[3] = new Func<MotionEffector, float>(GClass907.Class545.class545_0.method_4);
		GClass907.Func_1[4] = new Func<MotionEffector, float>(GClass907.Class545.class545_0.method_5);
		GClass907.Func_1[5] = new Func<MotionEffector, float>(GClass907.Class545.class545_0.method_6);
		GClass907.Func_1[6] = new Func<MotionEffector, float>(GClass907.Class545.class545_0.method_7);
		GClass907.Func_1[7] = new Func<MotionEffector, float>(GClass907.Class545.class545_0.method_8);
		GClass907.Func_1[8] = new Func<MotionEffector, float>(GClass907.Class545.class545_0.method_9);
		GClass907.Func_1[9] = new Func<MotionEffector, float>(GClass907.Class545.class545_0.method_10);
	}

	// Token: 0x06003EEC RID: 16108 RVA: 0x00367BC4 File Offset: 0x00365DC4
	public void Initialize(Spring rootRotation, Spring handsPosition, Spring handsRotation)
	{
		switch (this.Val_0.To)
		{
		case global::Target.CameraRotation:
			this.Spring_0 = rootRotation;
			break;
		case global::Target.HandsPosition:
			this.Spring_0 = handsPosition;
			break;
		case global::Target.HandsRotation:
			this.Spring_0 = handsRotation;
			break;
		}
		this.Int_0 = (int)this.Val_0.Component;
		this.Func_0 = GClass907.Func_1[(int)this.Val_0.From];
	}

	// Token: 0x06003EED RID: 16109 RVA: 0x001A169E File Offset: 0x0019F89E
	public void Process(MotionEffector motion, float deltaTime)
	{
		this.Spring_0.AddAcceleration(this.Int_0, this.Func_0(motion) * this.Val_0.Intensity * deltaTime);
	}

	// Token: 0x04003339 RID: 13113
	[NonSerialized]
	public Spring Spring_0;

	// Token: 0x0400333A RID: 13114
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400333B RID: 13115
	[NonSerialized]
	public Func<MotionEffector, float> Func_0;

	// Token: 0x0400333C RID: 13116
	[NonSerialized]
	public static Func<MotionEffector, float>[] Func_1;

	// Token: 0x0400333D RID: 13117
	[NonSerialized]
	public global::Val Val_0;

	// Token: 0x020024A9 RID: 9385
	[CompilerGenerated]
	[Serializable]
	public class Class545
	{
		// Token: 0x060114F9 RID: 70905 RVA: 0x00233EC0 File Offset: 0x002320C0
		public GClass907 method_0(global::Val x)
		{
			return new GClass907(x);
		}

		// Token: 0x060114FA RID: 70906 RVA: 0x00233EC8 File Offset: 0x002320C8
		public float method_1(MotionEffector reaction)
		{
			return reaction.RotationVelocity.x;
		}

		// Token: 0x060114FB RID: 70907 RVA: 0x00233ED5 File Offset: 0x002320D5
		public float method_2(MotionEffector reaction)
		{
			return reaction.RotationAcceleration.x;
		}

		// Token: 0x060114FC RID: 70908 RVA: 0x00233EE2 File Offset: 0x002320E2
		public float method_3(MotionEffector reaction)
		{
			return reaction.RotationVelocity.y;
		}

		// Token: 0x060114FD RID: 70909 RVA: 0x00233EEF File Offset: 0x002320EF
		public float method_4(MotionEffector reaction)
		{
			return reaction.RotationAcceleration.y;
		}

		// Token: 0x060114FE RID: 70910 RVA: 0x00233EFC File Offset: 0x002320FC
		public float method_5(MotionEffector reaction)
		{
			return reaction.PositionVelocity.x;
		}

		// Token: 0x060114FF RID: 70911 RVA: 0x00233F09 File Offset: 0x00232109
		public float method_6(MotionEffector reaction)
		{
			return reaction.PositionVelocity.y;
		}

		// Token: 0x06011500 RID: 70912 RVA: 0x00233F16 File Offset: 0x00232116
		public float method_7(MotionEffector reaction)
		{
			return reaction.PositionVelocity.z;
		}

		// Token: 0x06011501 RID: 70913 RVA: 0x00233F23 File Offset: 0x00232123
		public float method_8(MotionEffector reaction)
		{
			return reaction.PositionAcceleration.x;
		}

		// Token: 0x06011502 RID: 70914 RVA: 0x00233F30 File Offset: 0x00232130
		public float method_9(MotionEffector reaction)
		{
			return reaction.PositionAcceleration.y;
		}

		// Token: 0x06011503 RID: 70915 RVA: 0x00233F3D File Offset: 0x0023213D
		public float method_10(MotionEffector reaction)
		{
			return reaction.PositionAcceleration.z;
		}

		// Token: 0x0400D8DB RID: 55515
		public static readonly GClass907.Class545 class545_0 = new GClass907.Class545();

		// Token: 0x0400D8DC RID: 55516
		public static Func<global::Val, GClass907> func_0;

		// Token: 0x0400D8DD RID: 55517
		public static Func<MotionEffector, float> func_1;

		// Token: 0x0400D8DE RID: 55518
		public static Func<MotionEffector, float> func_2;

		// Token: 0x0400D8DF RID: 55519
		public static Func<MotionEffector, float> func_3;

		// Token: 0x0400D8E0 RID: 55520
		public static Func<MotionEffector, float> func_4;

		// Token: 0x0400D8E1 RID: 55521
		public static Func<MotionEffector, float> func_5;

		// Token: 0x0400D8E2 RID: 55522
		public static Func<MotionEffector, float> func_6;

		// Token: 0x0400D8E3 RID: 55523
		public static Func<MotionEffector, float> func_7;

		// Token: 0x0400D8E4 RID: 55524
		public static Func<MotionEffector, float> func_8;

		// Token: 0x0400D8E5 RID: 55525
		public static Func<MotionEffector, float> func_9;

		// Token: 0x0400D8E6 RID: 55526
		public static Func<MotionEffector, float> func_10;
	}
}
