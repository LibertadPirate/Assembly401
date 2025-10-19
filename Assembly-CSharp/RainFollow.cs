using System;
using UnityEngine;

// Token: 0x02000922 RID: 2338
[ExecuteInEditMode]
public class RainFollow : MonoBehaviour
{
	// Token: 0x06004BCB RID: 19403 RVA: 0x001AA3BA File Offset: 0x001A85BA
	public void Start()
	{
		this.transform_0 = base.GetComponent<Transform>();
	}

	// Token: 0x06004BCC RID: 19404 RVA: 0x001AA3C8 File Offset: 0x001A85C8
	public void Update()
	{
		this.transform_0.position = this._target.position + new Vector3(0f, this._offset, 0f);
	}

	// Token: 0x040042A9 RID: 17065
	[SerializeField]
	private Transform _target;

	// Token: 0x040042AA RID: 17066
	[SerializeField]
	private float _offset = 10f;

	// Token: 0x040042AB RID: 17067
	private Transform transform_0;
}
