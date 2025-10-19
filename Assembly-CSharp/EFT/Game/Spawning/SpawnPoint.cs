using System;
using System.Collections.Generic;
using Comfort.Common;
using UnityEngine;

namespace EFT.Game.Spawning
{
	// Token: 0x02001BD4 RID: 7124
	[Serializable]
	public class SpawnPoint : ISpawnPoint, IPositionPoint
	{
		// Token: 0x170024F3 RID: 9459
		// (get) Token: 0x0600D7F7 RID: 55287 RVA: 0x0020716A File Offset: 0x0020536A
		public string BotZoneName
		{
			get
			{
				if (!(this.BotZone != null))
				{
					return "";
				}
				return this.BotZone.NameZone;
			}
		}

		// Token: 0x170024F4 RID: 9460
		// (get) Token: 0x0600D7F8 RID: 55288 RVA: 0x0020718B File Offset: 0x0020538B
		// (set) Token: 0x0600D7F9 RID: 55289 RVA: 0x00207193 File Offset: 0x00205393
		public ISpawnPointCollider Collider { get; set; }

		// Token: 0x170024F5 RID: 9461
		// (get) Token: 0x0600D7FA RID: 55290 RVA: 0x0020719C File Offset: 0x0020539C
		public string Id
		{
			get
			{
				return this.Id;
			}
		}

		// Token: 0x170024F6 RID: 9462
		// (get) Token: 0x0600D7FB RID: 55291 RVA: 0x002071A4 File Offset: 0x002053A4
		public string Name
		{
			get
			{
				return this.Name;
			}
		}

		// Token: 0x170024F7 RID: 9463
		// (get) Token: 0x0600D7FC RID: 55292 RVA: 0x002071AC File Offset: 0x002053AC
		// (set) Token: 0x0600D7FD RID: 55293 RVA: 0x002071B4 File Offset: 0x002053B4
		public bool SpawnBlocked { get; set; }

		// Token: 0x170024F8 RID: 9464
		// (get) Token: 0x0600D7FE RID: 55294 RVA: 0x002071BD File Offset: 0x002053BD
		public Vector3 Position
		{
			get
			{
				return this.Position;
			}
		}

		// Token: 0x170024F9 RID: 9465
		// (get) Token: 0x0600D7FF RID: 55295 RVA: 0x002071C5 File Offset: 0x002053C5
		public Vector3 Position
		{
			get
			{
				return this.Position;
			}
		}

		// Token: 0x170024FA RID: 9466
		// (get) Token: 0x0600D800 RID: 55296 RVA: 0x002071CD File Offset: 0x002053CD
		public Quaternion Rotation
		{
			get
			{
				return this.Rotation;
			}
		}

		// Token: 0x170024FB RID: 9467
		// (get) Token: 0x0600D801 RID: 55297 RVA: 0x002071D5 File Offset: 0x002053D5
		public EPlayerSideMask Sides
		{
			get
			{
				return this.Sides;
			}
		}

		// Token: 0x170024FC RID: 9468
		// (get) Token: 0x0600D802 RID: 55298 RVA: 0x002071DD File Offset: 0x002053DD
		public ESpawnCategoryMask Categories
		{
			get
			{
				return this.Categories;
			}
		}

		// Token: 0x170024FD RID: 9469
		// (get) Token: 0x0600D803 RID: 55299 RVA: 0x002071E5 File Offset: 0x002053E5
		public string Infiltration
		{
			get
			{
				return this.Infiltration;
			}
		}

		// Token: 0x170024FE RID: 9470
		// (get) Token: 0x0600D804 RID: 55300 RVA: 0x002071ED File Offset: 0x002053ED
		public string BotZoneName
		{
			get
			{
				if (!(this.BotZone != null))
				{
					return null;
				}
				return this.BotZone.NameZone;
			}
		}

		// Token: 0x170024FF RID: 9471
		// (get) Token: 0x0600D805 RID: 55301 RVA: 0x0020720A File Offset: 0x0020540A
		public bool IsSnipeZone
		{
			get
			{
				return this.BotZone != null && this.BotZone.SnipeZone;
			}
		}

		// Token: 0x17002500 RID: 9472
		// (get) Token: 0x0600D806 RID: 55302 RVA: 0x00207227 File Offset: 0x00205427
		public float DelayToCanSpawnSec
		{
			get
			{
				return this.DelayToCanSpawnSec;
			}
		}

		// Token: 0x17002501 RID: 9473
		// (get) Token: 0x0600D807 RID: 55303 RVA: 0x0020722F File Offset: 0x0020542F
		// (set) Token: 0x0600D808 RID: 55304 RVA: 0x00207237 File Offset: 0x00205437
		public float NextBornTime { get; set; }

		// Token: 0x17002502 RID: 9474
		// (get) Token: 0x0600D809 RID: 55305 RVA: 0x00207240 File Offset: 0x00205440
		// (set) Token: 0x0600D80A RID: 55306 RVA: 0x00207248 File Offset: 0x00205448
		public int CorePointId
		{
			get
			{
				return this.CorePointId;
			}
			set
			{
				this.CorePointId = value;
			}
		}

		// Token: 0x0600D80B RID: 55307 RVA: 0x00577E30 File Offset: 0x00576030
		public float CalcMultiSpawnDelay(float additionalDelay, BotCreationDataClass creationData)
		{
			foreach (Profile profile in creationData.Profiles)
			{
				if ((profile.Info.Settings.Role.IsBossOrFollower() || profile.Info.Settings.Role == WildSpawnType.marksman) && profile.Info.Settings.Role != WildSpawnType.assaultGroup)
				{
					return additionalDelay;
				}
			}
			this.method_0();
			int num = -1;
			Player player = this.method_1();
			if (player != null)
			{
				num = player.Id;
			}
			if (num >= 0)
			{
				if (this.LastNearestPlayerId != num)
				{
					this.LastNearestPlayerId = num;
					this.NearestPlayerSeries = 0;
				}
				this.NearestPlayerSeries++;
				float num2 = this.LockSpawnStartTime + (float)this.NearestPlayerSeries * this.LockSpawnStepTime;
				if (additionalDelay < num2)
				{
					return num2;
				}
			}
			return additionalDelay;
		}

		// Token: 0x0600D80C RID: 55308 RVA: 0x00577F2C File Offset: 0x0057612C
		public void method_0()
		{
			if (this.RuntimeConstantsInited)
			{
				return;
			}
			BotsController botsController = Singleton<IBotGame>.Instance.BotsController;
			this.LockSpawnStartTime = botsController.BotLocationModifier.LockSpawnStartTime;
			this.LockSpawnStepTime = botsController.BotLocationModifier.LockSpawnStepTime;
			this.LockSpawnCheckRadiusSqr = botsController.BotLocationModifier.LockSpawnCheckRadius * botsController.BotLocationModifier.LockSpawnCheckRadius;
			if (botsController.IsPvE)
			{
				this.LockSpawnStartTime = botsController.BotLocationModifier.LockSpawnStartTimePvE;
				this.LockSpawnStepTime = botsController.BotLocationModifier.LockSpawnStepTimePvE;
				this.LockSpawnCheckRadiusSqr = botsController.BotLocationModifier.LockSpawnCheckRadiusPvE * botsController.BotLocationModifier.LockSpawnCheckRadiusPvE;
			}
			this.RuntimeConstantsInited = true;
		}

		// Token: 0x0600D80D RID: 55309 RVA: 0x00207251 File Offset: 0x00205451
		public void Dispose()
		{
			if (this.BotZone != null)
			{
				this.BotZone.ClearPools();
			}
			this.BotZone = null;
		}

		// Token: 0x0600D80E RID: 55310 RVA: 0x00577FDC File Offset: 0x005761DC
		public bool IsNotCollidedArtillery(ServerShellingControllerClass artilleryShelling)
		{
			if (artilleryShelling == null)
			{
				return true;
			}
			bool flag;
			string text;
			artilleryShelling.PositionInShellingZoneCheck(this.Position, out flag, out text);
			return !flag;
		}

		// Token: 0x0600D80F RID: 55311 RVA: 0x00578004 File Offset: 0x00576204
		public bool IsInPlayersIndividualLimits(BotCreationDataClass creationData)
		{
			if (creationData == null)
			{
				return true;
			}
			foreach (Profile profile in creationData.Profiles)
			{
				if ((profile.Info.Settings.Role.IsBossOrFollower() || profile.Info.Settings.Role == WildSpawnType.marksman) && profile.Info.Settings.Role != WildSpawnType.assaultGroup)
				{
					return true;
				}
			}
			List<Player> allAlivePlayersList = Singleton<GameWorld>.Instance.AllAlivePlayersList;
			IBotGame instance = Singleton<IBotGame>.Instance;
			BotsController botsController = (instance != null) ? instance.BotsController : null;
			float num = float.MaxValue;
			Player player = null;
			if (botsController != null)
			{
				foreach (Player player2 in allAlivePlayersList)
				{
					if (!player2.IsAI)
					{
						float num2 = this.Position.SqrDistance(player2.Position);
						if (num2 < num)
						{
							num = num2;
							player = player2;
						}
					}
				}
				if (player != null)
				{
					return botsController.BotSpawnLimiter.IsInPlayerSpawnLimit(player, creationData);
				}
			}
			return false;
		}

		// Token: 0x0600D810 RID: 55312 RVA: 0x0057814C File Offset: 0x0057634C
		public Player method_1()
		{
			List<Player> allAlivePlayersList = Singleton<GameWorld>.Instance.AllAlivePlayersList;
			IBotGame instance = Singleton<IBotGame>.Instance;
			bool flag = ((instance != null) ? instance.BotsController : null) != null;
			Player result = null;
			float num = float.MaxValue;
			if (flag)
			{
				foreach (Player player in allAlivePlayersList)
				{
					if (!player.IsAI && player.HealthController.IsAlive)
					{
						float num2 = this.Position.SqrDistance(player.Position);
						if (num2 < num)
						{
							num = num2;
							result = player;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x0600D811 RID: 55313 RVA: 0x005781F4 File Offset: 0x005763F4
		public void IncreaseUsedPlayerSpawnsForNearestPlayer(BotCreationDataClass creationData)
		{
			IBotGame instance = Singleton<IBotGame>.Instance;
			BotsController botsController = (instance != null) ? instance.BotsController : null;
			Player player = this.method_1();
			if (player != null && botsController != null)
			{
				botsController.BotSpawnLimiter.IncreaseUsedPlayerSpawns(player, creationData);
			}
		}

		// Token: 0x0400A5B8 RID: 42424
		public string Id;

		// Token: 0x0400A5B9 RID: 42425
		public string Name;

		// Token: 0x0400A5BA RID: 42426
		public Vector3 Position;

		// Token: 0x0400A5BB RID: 42427
		public Quaternion Rotation;

		// Token: 0x0400A5BC RID: 42428
		public EPlayerSideMask Sides;

		// Token: 0x0400A5BD RID: 42429
		public ESpawnCategoryMask Categories;

		// Token: 0x0400A5BE RID: 42430
		public string Infiltration;

		// Token: 0x0400A5BF RID: 42431
		public BotZone BotZone;

		// Token: 0x0400A5C0 RID: 42432
		public float DelayToCanSpawnSec = 4f;

		// Token: 0x0400A5C1 RID: 42433
		public int CorePointId;

		// Token: 0x0400A5C5 RID: 42437
		[NonSerialized]
		public int LastNearestPlayerId;

		// Token: 0x0400A5C6 RID: 42438
		[NonSerialized]
		public int NearestPlayerSeries;

		// Token: 0x0400A5C7 RID: 42439
		[NonSerialized]
		public float LockSpawnStartTime = 10f;

		// Token: 0x0400A5C8 RID: 42440
		[NonSerialized]
		public float LockSpawnStepTime = 50f;

		// Token: 0x0400A5C9 RID: 42441
		[NonSerialized]
		public float LockSpawnCheckRadiusSqr = 22500f;

		// Token: 0x0400A5CA RID: 42442
		[NonSerialized]
		public bool RuntimeConstantsInited;
	}
}
