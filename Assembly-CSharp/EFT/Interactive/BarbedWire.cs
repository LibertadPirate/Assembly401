using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001CC3 RID: 7363
	public class BarbedWire : DamageTrigger
	{
		// Token: 0x170026C5 RID: 9925
		// (get) Token: 0x0600E10F RID: 57615 RVA: 0x0020DBF2 File Offset: 0x0020BDF2
		public override bool IsStatic
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170026C6 RID: 9926
		// (get) Token: 0x0600E110 RID: 57616 RVA: 0x0020DBF5 File Offset: 0x0020BDF5
		public override string Description { get; } = "BarbedWire";

		// Token: 0x0600E111 RID: 57617 RVA: 0x005991CC File Offset: 0x005973CC
		public override void ProceedDamage(IPlayerOwner player, BodyPartCollider bodyPart)
		{
			Player alivePlayerByProfileID = Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(player.iPlayer.ProfileId);
			if (alivePlayerByProfileID != null && alivePlayerByProfileID.IsSprintEnabled)
			{
				alivePlayerByProfileID.EnableSprint(false);
			}
			if (bodyPart.ProceedBarb())
			{
				bool useOcclusion = alivePlayerByProfileID == null || !alivePlayerByProfileID.IsYourPlayer;
				this.PlaySound(useOcclusion);
			}
		}

		// Token: 0x0600E112 RID: 57618 RVA: 0x0059922C File Offset: 0x0059742C
		public override void AddPenalty(IPlayerOwner player)
		{
			Player alivePlayerByProfileID = Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(player.iPlayer.ProfileId);
			if (alivePlayerByProfileID != null)
			{
				alivePlayerByProfileID.AddStateSpeedLimit(0.15f, Player.ESpeedLimit.BarbedWire);
			}
		}

		// Token: 0x0600E113 RID: 57619 RVA: 0x00599264 File Offset: 0x00597464
		public override void RemovePenalty(IPlayerOwner player)
		{
			Player alivePlayerByProfileID = Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(player.iPlayer.ProfileId);
			if (alivePlayerByProfileID != null)
			{
				alivePlayerByProfileID.RemoveStateSpeedLimit(Player.ESpeedLimit.BarbedWire);
			}
		}

		// Token: 0x0600E114 RID: 57620 RVA: 0x00599298 File Offset: 0x00597498
		public override void PlaySound(bool useOcclusion = false)
		{
			if (Time.time - this.float_2 >= 0.5f)
			{
				if (Singleton<BetterAudio>.Instantiated)
				{
					Singleton<BetterAudio>.Instance.PlayAtPoint(base.transform.position, this._soundBank, CameraClass.Instance.Distance(base.transform.position), 1f, -1f, EnvironmentType.Outdoor, useOcclusion ? EOcclusionTest.OneShotPropagation : EOcclusionTest.None, false, false);
				}
				this.float_2 = Time.time;
			}
		}

		// Token: 0x0400A9FD RID: 43517
		private const float float_0 = 0.15f;

		// Token: 0x0400A9FE RID: 43518
		private const float float_1 = 0.5f;

		// Token: 0x0400A9FF RID: 43519
		private float float_2;

		// Token: 0x0400AA00 RID: 43520
		[SerializeField]
		private SoundBank _soundBank;

		// Token: 0x0400AA01 RID: 43521
		[CompilerGenerated]
		private readonly string string_1;
	}
}
