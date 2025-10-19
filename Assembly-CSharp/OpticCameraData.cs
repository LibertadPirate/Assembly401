using System;
using UnityEngine;

// Token: 0x020008CB RID: 2251
public class OpticCameraData : MonoBehaviour
{
	// Token: 0x060048FE RID: 18686 RVA: 0x0039C858 File Offset: 0x0039AA58
	[ContextMenu("ReInit")]
	public void ReInit()
	{
		Camera component = base.GetComponent<Camera>();
		this.Fov = component.fieldOfView;
	}

	// Token: 0x04003E89 RID: 16009
	public float Fov;
}
