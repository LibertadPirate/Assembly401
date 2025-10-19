using System;
using UnityEngine;

// Token: 0x020016C0 RID: 5824
public class GClass2784 : GInterface313
{
	// Token: 0x17001D31 RID: 7473
	// (get) Token: 0x0600B73C RID: 46908 RVA: 0x001F085E File Offset: 0x001EEA5E
	public Vector3 Velocity
	{
		get
		{
			return this.Vector3_4;
		}
	}

	// Token: 0x17001D32 RID: 7474
	// (get) Token: 0x0600B73D RID: 46909 RVA: 0x001F0866 File Offset: 0x001EEA66
	public Vector3 Acceleration
	{
		get
		{
			return this.Vector3_5;
		}
	}

	// Token: 0x17001D33 RID: 7475
	// (get) Token: 0x0600B73E RID: 46910 RVA: 0x001F086E File Offset: 0x001EEA6E
	public Vector3 NormalizedDirection
	{
		get
		{
			return this.Vector3_2;
		}
	}

	// Token: 0x0600B73F RID: 46911 RVA: 0x001F0876 File Offset: 0x001EEA76
	public GClass2784(Transform playerTransform, Func<Vector2> directionGetter)
	{
		this.Transform_0 = playerTransform;
		this.Func_0 = directionGetter;
		this.Vector3_0 = this.Transform_0.position;
		this.Vector3_3 = Vector3.zero;
	}

	// Token: 0x0600B740 RID: 46912 RVA: 0x001F08A8 File Offset: 0x001EEAA8
	public void Tick()
	{
		this.method_0();
	}

	// Token: 0x0600B741 RID: 46913 RVA: 0x001F08B0 File Offset: 0x001EEAB0
	public void method_0()
	{
		this.Vector3_1 = this.Transform_0.position;
		this.method_1();
		this.method_2();
		this.method_3();
		this.method_4();
	}

	// Token: 0x0600B742 RID: 46914 RVA: 0x00523980 File Offset: 0x00521B80
	public void method_1()
	{
		this.Vector3_2 = (this.Vector3_1 - this.Vector3_0).normalized;
	}

	// Token: 0x0600B743 RID: 46915 RVA: 0x001F08DB File Offset: 0x001EEADB
	public void method_2()
	{
		this.Vector3_4 = (this.Vector3_1 - this.Vector3_0) / Time.deltaTime;
	}

	// Token: 0x0600B744 RID: 46916 RVA: 0x001F08FE File Offset: 0x001EEAFE
	public void method_3()
	{
		this.Vector3_5 = (this.Vector3_4 - this.Vector3_3) / Time.deltaTime;
	}

	// Token: 0x0600B745 RID: 46917 RVA: 0x001F0921 File Offset: 0x001EEB21
	public void method_4()
	{
		this.Vector3_0 = this.Vector3_1;
		this.Vector3_3 = this.Vector3_4;
	}

	// Token: 0x040092BA RID: 37562
	[NonSerialized]
	public Transform Transform_0;

	// Token: 0x040092BB RID: 37563
	[NonSerialized]
	public Func<Vector2> Func_0;

	// Token: 0x040092BC RID: 37564
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x040092BD RID: 37565
	[NonSerialized]
	public Vector3 Vector3_1;

	// Token: 0x040092BE RID: 37566
	[NonSerialized]
	public Vector3 Vector3_2;

	// Token: 0x040092BF RID: 37567
	[NonSerialized]
	public Vector3 Vector3_3;

	// Token: 0x040092C0 RID: 37568
	[NonSerialized]
	public Vector3 Vector3_4;

	// Token: 0x040092C1 RID: 37569
	[NonSerialized]
	public Vector3 Vector3_5;
}
