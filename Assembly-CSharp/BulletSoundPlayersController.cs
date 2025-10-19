using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT;
using EFT.CameraControl;
using UnityEngine;

// Token: 0x02000728 RID: 1832
public class BulletSoundPlayersController : MonoBehaviour
{
	// Token: 0x06003CB3 RID: 15539 RVA: 0x0019FC57 File Offset: 0x0019DE57
	public void Awake()
	{
		PlayerCameraController.OnPlayerCameraControllerCreated += this.method_0;
	}

	// Token: 0x06003CB4 RID: 15540 RVA: 0x0019FC6A File Offset: 0x0019DE6A
	public void Update()
	{
		this.method_1();
	}

	// Token: 0x06003CB5 RID: 15541 RVA: 0x0019FC72 File Offset: 0x0019DE72
	public void OnDestroy()
	{
		PlayerCameraController.OnPlayerCameraControllerCreated -= this.method_0;
	}

	// Token: 0x06003CB6 RID: 15542 RVA: 0x0019FC85 File Offset: 0x0019DE85
	public void method_0(PlayerCameraController playerCameraController, Camera camera)
	{
		this.InitCamera(playerCameraController, camera);
	}

	// Token: 0x06003CB7 RID: 15543 RVA: 0x00362784 File Offset: 0x00360984
	public void InitCamera(PlayerCameraController playerCameraController, Camera camera)
	{
		this.camera_0 = camera;
		this.playerCameraController_0 = playerCameraController;
		foreach (BulletSoundPlayer bulletSoundPlayer in this._bulletSoundPlayers)
		{
			bulletSoundPlayer.Init(this.camera_0, playerCameraController);
		}
	}

	// Token: 0x06003CB8 RID: 15544 RVA: 0x003627EC File Offset: 0x003609EC
	public void method_1()
	{
		if (this.camera_0 == null)
		{
			return;
		}
		if (this.playerCameraController_0 == null)
		{
			return;
		}
		if (!Singleton<GameWorld>.Instantiated)
		{
			return;
		}
		if (Singleton<GameWorld>.Instance.SharedBallisticsCalculator == null)
		{
			return;
		}
		ISharedBallisticsCalculator sharedBallisticsCalculator = Singleton<GameWorld>.Instance.SharedBallisticsCalculator;
		for (int i = 0; i < sharedBallisticsCalculator.ActiveShotsCount; i++)
		{
			this.method_2(sharedBallisticsCalculator.GetActiveShot(i), this.camera_0);
		}
	}

	// Token: 0x06003CB9 RID: 15545 RVA: 0x0036285C File Offset: 0x00360A5C
	public void method_2(EftBulletClass shot, Camera camera)
	{
		if (shot.Player != null)
		{
			if (shot.Player.iPlayer != this.playerCameraController_0.Player)
			{
				int currentIndex = shot.PositionHistory.Count - 1;
				string id = shot.Ammo.Id;
				if (shot.Player.WeaponSoundPlayer != null && shot.Player.WeaponSoundPlayer.IsOccludedToListener)
				{
					return;
				}
				foreach (BulletSoundPlayer bulletSoundPlayer in this._bulletSoundPlayers)
				{
					bulletSoundPlayer.TryShot(shot, camera, id, currentIndex);
				}
				return;
			}
		}
	}

	// Token: 0x040031E2 RID: 12770
	[SerializeField]
	private List<BulletSoundPlayer> _bulletSoundPlayers;

	// Token: 0x040031E3 RID: 12771
	private Camera camera_0;

	// Token: 0x040031E4 RID: 12772
	private PlayerCameraController playerCameraController_0;
}
