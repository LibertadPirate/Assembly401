using System;
using UnityEngine;

// Token: 0x02000825 RID: 2085
public class CameraPixelPerfect : MonoBehaviour
{
	// Token: 0x060043F5 RID: 17397 RVA: 0x001A4DB3 File Offset: 0x001A2FB3
	public void Start()
	{
		if (Application.isPlaying)
		{
			this.method_0();
		}
	}

	// Token: 0x060043F6 RID: 17398 RVA: 0x001A4DC2 File Offset: 0x001A2FC2
	public void OnEnable()
	{
		this.method_0();
	}

	// Token: 0x060043F7 RID: 17399 RVA: 0x0037B198 File Offset: 0x00379398
	public void method_0()
	{
		Camera component = base.GetComponent<Camera>();
		if (component != null)
		{
			component.orthographic = true;
			component.orthographicSize = (float)Screen.height * 0.5f;
		}
	}
}
