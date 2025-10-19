using System;
using Comfort.Common;
using EFT.Settings.Graphics;
using UnityEngine;

// Token: 0x02000818 RID: 2072
public class MenuCameraResolutionFixer : MonoBehaviour
{
	// Token: 0x0600439F RID: 17311 RVA: 0x001A4986 File Offset: 0x001A2B86
	public void Awake()
	{
		this.camera_0 = base.GetComponent<Camera>();
	}

	// Token: 0x060043A0 RID: 17312 RVA: 0x00379F20 File Offset: 0x00378120
	public void OnPreCull()
	{
		if (Singleton<SharedGameSettingsClass>.Instantiated)
		{
			EftResolution resolution = Singleton<SharedGameSettingsClass>.Instance.Graphics.Settings.DisplaySettings.Resolution;
			this.camera_0.rect = new Rect(0f, 0f, (float)resolution.Width, (float)resolution.Height);
		}
	}

	// Token: 0x04003793 RID: 14227
	private Camera camera_0;

	// Token: 0x04003794 RID: 14228
	private CameraClass cameraClass;
}
