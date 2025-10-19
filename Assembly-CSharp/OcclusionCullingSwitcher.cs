using System;
using UnityEngine;

// Token: 0x02000956 RID: 2390
[ExecuteInEditMode]
public class OcclusionCullingSwitcher : DisablerCullingObjectBase
{
	// Token: 0x06004DB7 RID: 19895 RVA: 0x001ABC2C File Offset: 0x001A9E2C
	public override void SetComponentsEnabled(bool hasEntered)
	{
		this.method_3();
	}

	// Token: 0x06004DB8 RID: 19896 RVA: 0x003B66D8 File Offset: 0x003B48D8
	public void method_3()
	{
		Camera camera = this.method_4();
		if (camera != null)
		{
			bool flag = this.Boolean_0 && this.HasEntered;
			if (camera.useOcclusionCulling != flag)
			{
				camera.useOcclusionCulling = flag;
				Debug.Log("camera.useOcclusionCulling = " + camera.useOcclusionCulling.ToString());
			}
		}
	}

	// Token: 0x06004DB9 RID: 19897 RVA: 0x001ABC34 File Offset: 0x001A9E34
	public Camera method_4()
	{
		return CameraClass.Instance.Camera;
	}

	// Token: 0x17000B6A RID: 2922
	// (get) Token: 0x06004DBA RID: 19898 RVA: 0x001ABC40 File Offset: 0x001A9E40
	public bool Boolean_0
	{
		get
		{
			return CameraClass.Instance.IsOcclusionCullingAllowed;
		}
	}
}
