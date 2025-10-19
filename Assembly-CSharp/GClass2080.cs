using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x020010EF RID: 4335
public abstract class GClass2080
{
	// Token: 0x06008715 RID: 34581 RVA: 0x0048DCEC File Offset: 0x0048BEEC
	public static void ApplyLightAndSoundHealthEffects(List<IPlayerOwner> players, Dictionary<IPlayerOwner, GStruct230> playerEmitterCaches, Vector3 emitterPosition, Vector3 blindnessSettings, Vector3 contusionSettings = default(Vector3))
	{
		for (int i = 0; i < players.Count; i++)
		{
			IPlayerOwner playerOwner = players[i];
			Player alivePlayerByProfileID = Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(playerOwner.iPlayer.ProfileId);
			GClass2080.Struct332 @struct;
			@struct.playerEmitterCache = playerEmitterCaches[playerOwner];
			if ((@struct.playerEmitterCache.TryToApplyStun || @struct.playerEmitterCache.TryToApplyBurnEyes || @struct.playerEmitterCache.TryToApplyContusion) && !Physics.Linecast(emitterPosition, playerOwner.iPlayer.PlayerBones.Head.position, LayerMaskClass.GrenadeObstaclesColliderMask))
			{
				float num = Mathf.Clamp01(Vector3.Dot(@struct.playerEmitterCache.DirectionToEmitter, playerOwner.iPlayer.LookDirection));
				float num2 = GClass2080.smethod_0(blindnessSettings, ref @struct);
				float num3 = num2 * num;
				if (!(alivePlayerByProfileID == null) && alivePlayerByProfileID.ActiveHealthController != null)
				{
					if (alivePlayerByProfileID.ActiveHealthController.IsAlive && playerOwner.AIData != null && playerOwner.AIData.IsAI)
					{
						BotOwner botOwner = alivePlayerByProfileID.AIData.BotOwner;
						if (botOwner.BotState == EBotState.Active)
						{
							float num4 = blindnessSettings.z * botOwner.Settings.FileSettings.Grenade.FLASH_GRENADE_TIME_COEF;
							float time = num4 * num2;
							botOwner.FlashGrenade.AddSoundEffect(time, emitterPosition);
							if (num3.Positive())
							{
								botOwner.FlashGrenade.AddBlindEffect(num4 * num3, emitterPosition);
							}
						}
					}
					if (num3.Positive())
					{
						if (@struct.playerEmitterCache.TryToApplyStun)
						{
							alivePlayerByProfileID.ActiveHealthController.DoStun(blindnessSettings.z, num3);
						}
						if (@struct.playerEmitterCache.TryToApplyBurnEyes)
						{
							alivePlayerByProfileID.ActiveHealthController.DoBurnEyes(emitterPosition, GClass2080.smethod_0(new Vector2(0f, blindnessSettings.y), ref @struct), num3, blindnessSettings.z);
						}
					}
					if (@struct.playerEmitterCache.TryToApplyContusion && contusionSettings != Vector3.zero)
					{
						float num5 = GClass2080.smethod_0(contusionSettings, ref @struct) * contusionSettings.z;
						if (num5 > 2f)
						{
							alivePlayerByProfileID.ActiveHealthController.DoContusion(num5, 1f);
						}
					}
				}
			}
		}
	}

	// Token: 0x06008716 RID: 34582 RVA: 0x001D2055 File Offset: 0x001D0255
	[CompilerGenerated]
	public static float smethod_0(Vector2 settings, ref GClass2080.Struct332 struct332_0)
	{
		return Mathf.InverseLerp(settings.y, settings.x, struct332_0.playerEmitterCache.Distance);
	}

	// Token: 0x0400709F RID: 28831
	public const float MIN_CONTUSION_TIME = 2f;

	// Token: 0x020029F7 RID: 10743
	[CompilerGenerated]
	[StructLayout(LayoutKind.Auto)]
	public struct Struct332
	{
		// Token: 0x0400EF35 RID: 61237
		public GStruct230 playerEmitterCache;
	}
}
