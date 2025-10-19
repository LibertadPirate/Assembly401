using System;
using UnityEngine;

// Token: 0x020007EF RID: 2031
public class SwitchFilter : MonoBehaviour
{
	// Token: 0x060042DD RID: 17117 RVA: 0x001A4240 File Offset: 0x001A2440
	public void Init(Action<float> action)
	{
		this.action_0 = action;
	}

	// Token: 0x060042DE RID: 17118 RVA: 0x001A4249 File Offset: 0x001A2449
	public void Deinit()
	{
		this.action_0 = null;
		base.enabled = false;
	}

	// Token: 0x060042DF RID: 17119 RVA: 0x0037742C File Offset: 0x0037562C
	public void Set(bool isOn, bool initial)
	{
		if (initial)
		{
			this.float_0 = (isOn ? 1f : 0f);
			this.action_0(this.AnimationCurve.Evaluate(this.float_0));
			base.enabled = false;
			return;
		}
		this.float_1 = (isOn ? 1f : 0f);
		if (!base.enabled && this.method_0())
		{
			base.enabled = true;
		}
	}

	// Token: 0x060042E0 RID: 17120 RVA: 0x001A4259 File Offset: 0x001A2459
	public bool method_0()
	{
		return !Mathf.Approximately(this.float_0, this.float_1);
	}

	// Token: 0x060042E1 RID: 17121 RVA: 0x003774A4 File Offset: 0x003756A4
	public void Update()
	{
		if (this.method_0())
		{
			this.float_0 = Mathf.MoveTowards(this.float_0, this.float_1, Time.deltaTime * this.RotationSpeed);
			this.action_0(this.AnimationCurve.Evaluate(this.float_0));
			return;
		}
		base.enabled = false;
	}

	// Token: 0x040036A2 RID: 13986
	public float RotationSpeed;

	// Token: 0x040036A3 RID: 13987
	public AnimationCurve AnimationCurve;

	// Token: 0x040036A4 RID: 13988
	private Action<float> action_0;

	// Token: 0x040036A5 RID: 13989
	private float float_0;

	// Token: 0x040036A6 RID: 13990
	private float float_1;
}
