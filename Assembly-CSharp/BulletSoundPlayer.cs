using System;
using EFT.CameraControl;
using UnityEngine;

// Token: 0x02000727 RID: 1831
public class BulletSoundPlayer : MonoBehaviour
{
	// Token: 0x06003CB0 RID: 15536 RVA: 0x0019FC4B File Offset: 0x0019DE4B
	public virtual void Init(Camera camera, PlayerCameraController playerCameraController)
	{
	}

	// Token: 0x06003CB1 RID: 15537 RVA: 0x0019FC4D File Offset: 0x0019DE4D
	public virtual void TryShot(EftBulletClass shot, Camera camera, string id, int currentIndex)
	{
	}
}
