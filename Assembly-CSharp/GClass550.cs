using System;
using UnityEngine;

// Token: 0x020003F8 RID: 1016
public class GClass550 : BotCurrentPathAbstractClass
{
	// Token: 0x17000583 RID: 1411
	// (get) Token: 0x0600212C RID: 8492 RVA: 0x0018CEF9 File Offset: 0x0018B0F9
	public override GInterface9 TargetPoint
	{
		get
		{
			return this.Gclass554_0;
		}
	}

	// Token: 0x0600212D RID: 8493 RVA: 0x0018CF01 File Offset: 0x0018B101
	public GClass550(Vector3[] path, Action<GInterface9> endPathCallback) : base(path)
	{
		this.Gclass554_0 = new GClass554(this.Vector3_0[path.Length - 1]);
		this.Action_0 = endPathCallback;
	}

	// Token: 0x0600212E RID: 8494 RVA: 0x002FB7D4 File Offset: 0x002F99D4
	public override void DrawSelectedGizmosWay(float upCoef, Color color)
	{
		Vector3 b = Vector3.up * upCoef;
		for (int i = 0; i < this.Vector3_0.Length; i++)
		{
			Vector3 a = this.Vector3_0[i];
			if (i + 1 < this.Vector3_0.Length)
			{
				Gizmos.color = color;
				Vector3 a2 = this.Vector3_0[i + 1];
				Gizmos.DrawLine(a + b, a2 + b);
			}
			Gizmos.color = Color.yellow;
			Gizmos.DrawWireCube(a + b, new Vector3(0.1f, 1f, 0.1f));
		}
	}

	// Token: 0x0600212F RID: 8495 RVA: 0x002FB86C File Offset: 0x002F9A6C
	public override void DrawDebugWay(float upCoef)
	{
		Vector3 b = Vector3.up * upCoef;
		for (int i = 0; i < this.Vector3_0.Length; i++)
		{
			Vector3 a = this.Vector3_0[i];
			if (i + 1 < this.Vector3_0.Length)
			{
				Vector3 a2 = this.Vector3_0[i + 1];
				Debug.DrawLine(a + b, a2 + b, Color.magenta, 5f);
			}
		}
	}

	// Token: 0x06002130 RID: 8496 RVA: 0x0018CF2C File Offset: 0x0018B12C
	public override void Complete()
	{
		if (this.Bool_0)
		{
			return;
		}
		this.Bool_0 = true;
		this.Action_0(this.Gclass554_0);
	}

	// Token: 0x06002131 RID: 8497 RVA: 0x0018CF4F File Offset: 0x0018B14F
	public override bool IsSame(Vector3 target, Vector3 ownerPosition)
	{
		return this.Gclass554_0.IsSame(new GClass554(target));
	}

	// Token: 0x06002132 RID: 8498 RVA: 0x0018CF62 File Offset: 0x0018B162
	public override bool IsSame(IAICorePointLink target, Vector3 ownerPosition)
	{
		return this.Gclass554_0.IsSame(new GClass553(target));
	}

	// Token: 0x04001793 RID: 6035
	public new string DebugInfo;

	// Token: 0x04001794 RID: 6036
	[NonSerialized]
	public GClass554 Gclass554_0;

	// Token: 0x04001795 RID: 6037
	[NonSerialized]
	public Action<GInterface9> Action_0;

	// Token: 0x04001796 RID: 6038
	[NonSerialized]
	public bool Bool_0;
}
