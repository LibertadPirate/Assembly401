using System;
using UnityEngine;

// Token: 0x02000746 RID: 1862
public class CurveRotator : MonoBehaviour
{
	// Token: 0x06003DF6 RID: 15862 RVA: 0x003651EC File Offset: 0x003633EC
	public void Set(bool isOn, bool initial)
	{
		if (initial)
		{
			this.float_0 = (isOn ? 1f : 0f);
			this.RotatedTransform.localRotation = (isOn ? this.OnRotation : this.OffRotation);
			this.bool_0 = false;
			return;
		}
		this.float_1 = (isOn ? 1f : 0f);
		if (!this.bool_0 && this.method_0())
		{
			this.bool_0 = true;
		}
	}

	// Token: 0x06003DF7 RID: 15863 RVA: 0x001A0BA8 File Offset: 0x0019EDA8
	public bool method_0()
	{
		return !Mathf.Approximately(this.float_0, this.float_1);
	}

	// Token: 0x06003DF8 RID: 15864 RVA: 0x00365264 File Offset: 0x00363464
	public void Update()
	{
		if (!this.bool_0)
		{
			return;
		}
		if (this.method_0())
		{
			this.float_0 = Mathf.MoveTowards(this.float_0, this.float_1, Time.deltaTime * this.RotationSpeed);
			this.RotatedTransform.localRotation = Quaternion.Lerp(this.OffRotation, this.OnRotation, this.AnimationCurve.Evaluate(this.float_0));
			return;
		}
		this.bool_0 = false;
	}

	// Token: 0x04003267 RID: 12903
	public Transform RotatedTransform;

	// Token: 0x04003268 RID: 12904
	public float RotationSpeed;

	// Token: 0x04003269 RID: 12905
	public Quaternion OffRotation;

	// Token: 0x0400326A RID: 12906
	public Quaternion OnRotation;

	// Token: 0x0400326B RID: 12907
	public AnimationCurve AnimationCurve;

	// Token: 0x0400326C RID: 12908
	private float float_0;

	// Token: 0x0400326D RID: 12909
	private bool bool_0;

	// Token: 0x0400326E RID: 12910
	private float float_1;
}
