using System;
using UnityEngine;

// Token: 0x0200089D RID: 2205
[DisallowMultipleComponent]
public class HitCameraShaker : MonoBehaviour
{
	// Token: 0x060047CC RID: 18380 RVA: 0x003937EC File Offset: 0x003919EC
	public void Start()
	{
		if (this._transform == null)
		{
			this._transform = base.transform;
		}
		this.vector3_0 = this._transform.localPosition;
		this.vector3_1 = this._transform.localEulerAngles;
		this.vector3_3 = this.vector3_0;
		this.animationCurve_0 = this._positionCurve;
	}

	// Token: 0x060047CD RID: 18381 RVA: 0x00393850 File Offset: 0x00391A50
	public void Hit(Vector3 hitDirection, float hitPower)
	{
		if (hitDirection.sqrMagnitude < Mathf.Epsilon * Mathf.Epsilon)
		{
			hitDirection = new Vector3(0f, 0f, -1f);
		}
		this.bool_0 = true;
		this.float_1 = Mathf.Clamp01(hitPower / 10f);
		hitDirection.z = Mathf.Max(0f, hitDirection.z);
		hitDirection = -hitDirection;
		hitDirection.Normalize();
		float num = this.float_1 * this._maxOffset;
		hitDirection.Scale(new Vector3(num, num, num));
		this.vector3_2 = hitDirection + this.vector3_0;
		this.vector3_3 = this._transform.localPosition;
		this.animationCurve_0 = this._positionCurve;
	}

	// Token: 0x060047CE RID: 18382 RVA: 0x00393914 File Offset: 0x00391B14
	public void LateUpdate()
	{
		Vector3 b = Vector3.zero;
		if (this.bool_0)
		{
			this.float_0 = Mathf.Clamp01(this.float_0 + Time.deltaTime / (this._goForwardTime * this.float_1));
			if (this.float_0 >= 1f)
			{
				this.bool_0 = false;
				this.animationCurve_0 = this._hitBackCurve;
				this.vector3_3 = this.vector3_0;
			}
			this._transform.localEulerAngles = new Vector3(UnityEngine.Random.Range(-this._eulersNoiseXYMaxValue, this._eulersNoiseXYMaxValue) * this.float_1, UnityEngine.Random.Range(-this._eulersNoiseXYMaxValue, this._eulersNoiseXYMaxValue) * this.float_1, UnityEngine.Random.Range(-this._eulersNoiseZMaxValue, this._eulersNoiseZMaxValue) * this.float_1) + this.vector3_1;
			b = new Vector3(UnityEngine.Random.Range(-this._positionXYNoise, this._positionXYNoise) * this.float_1, UnityEngine.Random.Range(-this._positionXYNoise, this._positionXYNoise) * this.float_1, UnityEngine.Random.Range(-this._positionZNoise, this._positionZNoise)) * this.float_1;
		}
		else
		{
			this.float_0 = Mathf.Clamp01(this.float_0 - Time.deltaTime / (this._goBackTime * this.float_1));
			this._transform.localRotation = Quaternion.Slerp(Quaternion.Euler(this.vector3_1), Quaternion.Euler(this._transform.localEulerAngles), this.float_0);
		}
		this._transform.localPosition = Vector3.Lerp(this.vector3_3, this.vector3_2, Mathf.Clamp01(this.animationCurve_0.Evaluate(this.float_0))) + b;
	}

	// Token: 0x04003D16 RID: 15638
	[SerializeField]
	private AnimationCurve _positionCurve;

	// Token: 0x04003D17 RID: 15639
	[SerializeField]
	private AnimationCurve _hitBackCurve;

	// Token: 0x04003D18 RID: 15640
	[SerializeField]
	private float _maxOffset = 0.2f;

	// Token: 0x04003D19 RID: 15641
	[SerializeField]
	private float _goForwardTime = 0.5f;

	// Token: 0x04003D1A RID: 15642
	[SerializeField]
	private float _goBackTime = 1.5f;

	// Token: 0x04003D1B RID: 15643
	[SerializeField]
	private float _eulersNoiseXYMaxValue = 0.5f;

	// Token: 0x04003D1C RID: 15644
	[SerializeField]
	private float _eulersNoiseZMaxValue = 1f;

	// Token: 0x04003D1D RID: 15645
	[SerializeField]
	private float _positionXYNoise = 0.1f;

	// Token: 0x04003D1E RID: 15646
	[SerializeField]
	private float _positionZNoise = 0.02f;

	// Token: 0x04003D1F RID: 15647
	private float float_0;

	// Token: 0x04003D20 RID: 15648
	private Vector3 vector3_0;

	// Token: 0x04003D21 RID: 15649
	private Vector3 vector3_1;

	// Token: 0x04003D22 RID: 15650
	[SerializeField]
	private Transform _transform;

	// Token: 0x04003D23 RID: 15651
	private bool bool_0;

	// Token: 0x04003D24 RID: 15652
	private Vector3 vector3_2;

	// Token: 0x04003D25 RID: 15653
	private Vector3 vector3_3;

	// Token: 0x04003D26 RID: 15654
	private AnimationCurve animationCurve_0;

	// Token: 0x04003D27 RID: 15655
	private float float_1;
}
