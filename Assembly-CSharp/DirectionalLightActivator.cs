using System;
using UnityEngine;

// Token: 0x02000884 RID: 2180
public class DirectionalLightActivator : MonoBehaviour
{
	// Token: 0x060046CE RID: 18126 RVA: 0x001A6BAD File Offset: 0x001A4DAD
	public void Awake()
	{
		this.light_0 = base.GetComponentsInChildren<Light>();
		this.method_1(false);
		CameraClass.Instance.OnCameraChanged += this.method_0;
	}

	// Token: 0x060046CF RID: 18127 RVA: 0x001A6BD8 File Offset: 0x001A4DD8
	public void OnDestroy()
	{
		CameraClass.Instance.OnCameraChanged -= this.method_0;
	}

	// Token: 0x060046D0 RID: 18128 RVA: 0x001A6BF0 File Offset: 0x001A4DF0
	public void method_0()
	{
		this.method_1(true);
	}

	// Token: 0x060046D1 RID: 18129 RVA: 0x0038CB34 File Offset: 0x0038AD34
	public void method_1(bool value)
	{
		for (int i = 0; i < this.light_0.Length; i++)
		{
			this.light_0[i].enabled = value;
		}
	}

	// Token: 0x04003B4A RID: 15178
	private Light[] light_0;
}
