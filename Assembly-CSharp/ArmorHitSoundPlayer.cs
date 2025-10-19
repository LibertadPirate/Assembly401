using System;
using Comfort.Common;
using EFT;
using EFT.CameraControl;
using UnityEngine;

// Token: 0x02000726 RID: 1830
public class ArmorHitSoundPlayer : BulletSoundPlayer
{
	// Token: 0x06003CA8 RID: 15528 RVA: 0x0019FC01 File Offset: 0x0019DE01
	public override void Init(Camera camera, PlayerCameraController playerCameraController)
	{
		this.playerCameraController_0 = playerCameraController;
	}

	// Token: 0x06003CA9 RID: 15529 RVA: 0x0019FC0A File Offset: 0x0019DE0A
	public void Start()
	{
		GClass897.OnArmorHit += this.method_0;
	}

	// Token: 0x06003CAA RID: 15530 RVA: 0x0019FC1D File Offset: 0x0019DE1D
	public void OnDestroy()
	{
		GClass897.OnArmorHit -= this.method_0;
	}

	// Token: 0x06003CAB RID: 15531 RVA: 0x0019FC30 File Offset: 0x0019DE30
	public void OnDisable()
	{
		GClass897.OnArmorHit -= this.method_0;
	}

	// Token: 0x06003CAC RID: 15532 RVA: 0x0036269C File Offset: 0x0036089C
	public void method_0(IPlayer player, IPlayer enemy, Vector3 directionFromPlayer)
	{
		if (this.playerCameraController_0 == null)
		{
			return;
		}
		if (this.playerCameraController_0.Player == player)
		{
			this.method_1(this.playerCameraController_0.Camera.transform.forward, directionFromPlayer);
			return;
		}
		float magnitude = (this.playerCameraController_0.Player.Position - player.Position).magnitude;
		this.method_2(player, magnitude);
	}

	// Token: 0x06003CAD RID: 15533 RVA: 0x00362710 File Offset: 0x00360910
	public void method_1(Vector3 forward, Vector3 normal)
	{
		int num = UnityEngine.Random.Range(0, this._fpSounds.Length - 1);
		float panStereo = GClass897.CalculatePan(forward, normal);
		Singleton<BetterAudio>.Instance.PlayNonspatial(this._fpSounds[num], BetterAudio.AudioSourceGroupType.Impacts, panStereo, 1f, null);
	}

	// Token: 0x06003CAE RID: 15534 RVA: 0x00362750 File Offset: 0x00360950
	public void method_2(IPlayer player, float distance)
	{
		Singleton<BetterAudio>.Instance.PlayAtPoint(player.Position, this._closeDistandeSound, distance, 1f, -1f, EnvironmentType.Outdoor, EOcclusionTest.None, true, false);
	}

	// Token: 0x040031DF RID: 12767
	[SerializeField]
	private AudioClip[] _fpSounds;

	// Token: 0x040031E0 RID: 12768
	[SerializeField]
	private SoundBank _closeDistandeSound;

	// Token: 0x040031E1 RID: 12769
	private PlayerCameraController playerCameraController_0;
}
