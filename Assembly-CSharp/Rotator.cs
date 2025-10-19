using System;
using UnityEngine;

// Token: 0x02000842 RID: 2114
public class Rotator : MonoBehaviour
{
	// Token: 0x06004480 RID: 17536 RVA: 0x001A5456 File Offset: 0x001A3656
	public void LateUpdate()
	{
		base.transform.Rotate(this._axis, this._speed * Time.unscaledDeltaTime);
	}

	// Token: 0x04003823 RID: 14371
	[SerializeField]
	private Vector3 _axis;

	// Token: 0x04003824 RID: 14372
	[SerializeField]
	private float _speed;
}
