using System;
using System.Collections;
using UnityEngine;

// Token: 0x020007EE RID: 2030
public class SmoothLookAt : MonoBehaviour
{
	// Token: 0x060042D4 RID: 17108 RVA: 0x001A41BF File Offset: 0x001A23BF
	public void OnDestroy()
	{
		this.method_0();
	}

	// Token: 0x060042D5 RID: 17109 RVA: 0x001A41C7 File Offset: 0x001A23C7
	public void method_0()
	{
		this.ToggleWorking(false);
		if (this.coroutine_1 != null)
		{
			base.StopCoroutine(this.coroutine_1);
			this.coroutine_1 = null;
		}
	}

	// Token: 0x060042D6 RID: 17110 RVA: 0x001A41EB File Offset: 0x001A23EB
	public void SetTransformForRotation(Transform forRotation)
	{
		this.transform_0 = forRotation;
	}

	// Token: 0x060042D7 RID: 17111 RVA: 0x001A41F4 File Offset: 0x001A23F4
	public void SetTransformToLookAt(Transform toLookAt)
	{
		this.transform_1 = toLookAt;
	}

	// Token: 0x060042D8 RID: 17112 RVA: 0x0037730C File Offset: 0x0037550C
	public void ToggleWorking(bool enable)
	{
		if (enable)
		{
			if (this.transform_1 != null && this.transform_0 != null && this.coroutine_0 == null)
			{
				this.quaternion_0 = this.transform_0.localRotation;
				this.vector3_0 = this.transform_0.position + this.transform_0.forward - this.transform_0.position;
				this.vector3_1 = this.vector3_0;
				this.coroutine_0 = base.StartCoroutine(this.method_2());
				return;
			}
		}
		else if (this.coroutine_0 != null)
		{
			base.StopCoroutine(this.coroutine_0);
			this.coroutine_0 = null;
			if (this._returnStartRotationOnEnd && this.transform_0 != null)
			{
				this.coroutine_1 = base.StartCoroutine(this.method_1());
			}
		}
	}

	// Token: 0x060042D9 RID: 17113 RVA: 0x001A41FD File Offset: 0x001A23FD
	public IEnumerator method_1()
	{
		SmoothLookAt.Class579 @class = new SmoothLookAt.Class579(0);
		@class.smoothLookAt_0 = this;
		return @class;
	}

	// Token: 0x060042DA RID: 17114 RVA: 0x003773F0 File Offset: 0x003755F0
	public float GetTimeToLookAt()
	{
		Vector3 to = this.transform_1.position - this.transform_0.position;
		return Vector3.Angle(this.vector3_1, to) / this._lerpToTargetRotationSpeed;
	}

	// Token: 0x060042DB RID: 17115 RVA: 0x001A420C File Offset: 0x001A240C
	public IEnumerator method_2()
	{
		bool flag = false;
		while (!(this.transform_1 == null) && !(this.transform_0 == null))
		{
			this.vector3_0 = this.transform_1.position - this.transform_0.position;
			Quaternion b = Quaternion.LookRotation(this.vector3_0);
			float num = Quaternion.Angle(this.transform_0.rotation, b);
			if (!flag && num > this._angleDifForStartRotation)
			{
				this.vector3_1 = Vector3.Lerp(this.vector3_1, this.vector3_0, Time.deltaTime * this._lerpToTargetRotationSpeed);
				this.transform_0.rotation = Quaternion.LookRotation(this.vector3_1);
				flag = true;
			}
			else if (flag)
			{
				this.vector3_1 = Vector3.Lerp(this.vector3_1, this.vector3_0, Time.deltaTime * this._lerpToTargetRotationSpeed);
				this.transform_0.rotation = Quaternion.LookRotation(this.vector3_1);
				if (num <= this._angleDifForStopRotation)
				{
					flag = false;
				}
			}
			yield return null;
		}
		this.method_0();
		yield break;
	}

	// Token: 0x04003696 RID: 13974
	[SerializeField]
	private float _lerpToTargetRotationSpeed;

	// Token: 0x04003697 RID: 13975
	[SerializeField]
	private float _angleDifForStartRotation;

	// Token: 0x04003698 RID: 13976
	[SerializeField]
	private float _angleDifForStopRotation = 1f;

	// Token: 0x04003699 RID: 13977
	[SerializeField]
	private bool _returnStartRotationOnEnd = true;

	// Token: 0x0400369A RID: 13978
	[SerializeField]
	private float _returnToStartRotationTime = 1f;

	// Token: 0x0400369B RID: 13979
	private Transform transform_0;

	// Token: 0x0400369C RID: 13980
	private Transform transform_1;

	// Token: 0x0400369D RID: 13981
	private Vector3 vector3_0;

	// Token: 0x0400369E RID: 13982
	private Vector3 vector3_1;

	// Token: 0x0400369F RID: 13983
	private Coroutine coroutine_0;

	// Token: 0x040036A0 RID: 13984
	private Coroutine coroutine_1;

	// Token: 0x040036A1 RID: 13985
	private Quaternion quaternion_0;
}
