using System;
using UnityEngine;

// Token: 0x020016C4 RID: 5828
public class GClass2786 : GInterface314
{
	// Token: 0x17001D37 RID: 7479
	// (get) Token: 0x0600B755 RID: 46933 RVA: 0x001F097E File Offset: 0x001EEB7E
	public bool CanMove
	{
		get
		{
			return this.Bool_0;
		}
	}

	// Token: 0x0600B756 RID: 46934 RVA: 0x00523A00 File Offset: 0x00521C00
	public GClass2786(Func<Vector2> directionGetter, Func<Vector3> velocityGetter, Func<float> handsToBodyAngleGetter, Func<float> actualLinearVelicityGetter)
	{
		this.Func_0 = directionGetter;
		this.Func_1 = velocityGetter;
		this.Func_2 = handsToBodyAngleGetter;
		this.Func_3 = actualLinearVelicityGetter;
	}

	// Token: 0x0600B757 RID: 46935 RVA: 0x001F0986 File Offset: 0x001EEB86
	public void Recalculate(float velocityThreshold)
	{
		if (this.Bool_0 && this.method_0(velocityThreshold))
		{
			this.Bool_0 = false;
			this.Vector2_0 = this.Func_0();
		}
	}

	// Token: 0x0600B758 RID: 46936 RVA: 0x001F09B1 File Offset: 0x001EEBB1
	public void TryUnlock()
	{
		if (!this.Bool_0 && this.method_1())
		{
			this.Bool_0 = true;
			return;
		}
	}

	// Token: 0x0600B759 RID: 46937 RVA: 0x001F09CB File Offset: 0x001EEBCB
	public void Reset()
	{
		this.Bool_0 = true;
	}

	// Token: 0x0600B75A RID: 46938 RVA: 0x00523A64 File Offset: 0x00521C64
	public bool method_0(float velocityThreshold)
	{
		bool flag = this.Func_1().magnitude < velocityThreshold;
		bool flag2 = this.Func_0().magnitude > this.Float_0;
		bool flag3 = this.Float_3 > this.Float_4;
		if (flag)
		{
			this.Float_3 += Time.deltaTime;
		}
		else
		{
			this.method_2();
		}
		return flag && flag2 && flag3;
	}

	// Token: 0x0600B75B RID: 46939 RVA: 0x00523AD4 File Offset: 0x00521CD4
	public bool method_1()
	{
		bool flag = Mathf.Abs(Vector2.Angle(this.Vector2_0, this.Func_0())) > this.Float_1;
		return Mathf.Abs(this.Func_2()) > this.Float_2 || flag;
	}

	// Token: 0x0600B75C RID: 46940 RVA: 0x001F09D4 File Offset: 0x001EEBD4
	public void method_2()
	{
		this.Float_3 = 0f;
	}

	// Token: 0x040092C7 RID: 37575
	[NonSerialized]
	public Func<Vector2> Func_0;

	// Token: 0x040092C8 RID: 37576
	[NonSerialized]
	public Func<Vector3> Func_1;

	// Token: 0x040092C9 RID: 37577
	[NonSerialized]
	public Func<float> Func_2;

	// Token: 0x040092CA RID: 37578
	[NonSerialized]
	public Func<float> Func_3;

	// Token: 0x040092CB RID: 37579
	[NonSerialized]
	public bool Bool_0 = true;

	// Token: 0x040092CC RID: 37580
	[NonSerialized]
	public float Float_0 = 0.9f;

	// Token: 0x040092CD RID: 37581
	[NonSerialized]
	public float Float_1 = 5f;

	// Token: 0x040092CE RID: 37582
	[NonSerialized]
	public float Float_2 = 5f;

	// Token: 0x040092CF RID: 37583
	[NonSerialized]
	public Vector2 Vector2_0;

	// Token: 0x040092D0 RID: 37584
	[NonSerialized]
	public float Float_3;

	// Token: 0x040092D1 RID: 37585
	[NonSerialized]
	public float Float_4 = 0.1f;
}
