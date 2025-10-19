using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x02000433 RID: 1075
public class BotFriendlyTilt : GClass429
{
	// Token: 0x060022F1 RID: 8945 RVA: 0x0018DFDA File Offset: 0x0018C1DA
	public BotFriendlyTilt(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x060022F2 RID: 8946 RVA: 0x0018DFFA File Offset: 0x0018C1FA
	public void StartTilt(GClass413 closest)
	{
		this.StartTilt(closest.GetAnother(this.BotOwner_0));
	}

	// Token: 0x060022F3 RID: 8947 RVA: 0x003043B0 File Offset: 0x003025B0
	public void StartTilt(IPlayer target)
	{
		if (!this.BotOwner_0.Settings.FileSettings.Patrol.CAN_FRIENDLY_TILT)
		{
			return;
		}
		this.method_3();
		this.LookTo = target;
		if (this.LookTo != null)
		{
			Player alivePlayerByProfileID = Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(this.LookTo.ProfileId);
			if (alivePlayerByProfileID != null)
			{
				alivePlayerByProfileID.OnPlayerDeadOrUnspawn += this.method_0;
			}
		}
		this.TiltIndex = 0;
		this.Tilting = true;
		for (int i = 0; i < 4; i++)
		{
			this.Times[i] = Time.time + 0.5f * (float)i;
		}
	}

	// Token: 0x060022F4 RID: 8948 RVA: 0x0018E00E File Offset: 0x0018C20E
	public void Activate()
	{
		this.BotOwner_0.Memory.OnPeaceChange += this.method_1;
	}

	// Token: 0x060022F5 RID: 8949 RVA: 0x00304450 File Offset: 0x00302650
	public void ManualUpdate()
	{
		if (!this.Tilting)
		{
			return;
		}
		try
		{
			Vector3 point = this.LookTo.Position + Vector3.up * 1.5f;
			this.BotOwner_0.Steering.LookToPoint(point);
			this.BotOwner_0.StopMove();
		}
		catch (Exception ex)
		{
			Debug.LogErrorFormat("{0} - cant process {1}, probably _lookTo [{2}] is unspaned :\n{3}", new object[]
			{
				this.BotOwner_0.ProfileId,
				"BotFriendlyTilt",
				this.LookTo.ProfileId,
				ex
			});
			this.Tilting = false;
			throw;
		}
		if (this.Times[this.TiltIndex] < Time.time)
		{
			this.TiltIndex++;
			if (this.TiltIndex >= this.Times.Length)
			{
				this.EndTilt();
				return;
			}
			this.PrevTiltSide = !this.PrevTiltSide;
			this.BotOwner_0.Tilt.Set(this.PrevTiltSide ? BotTiltType.left : BotTiltType.right);
		}
	}

	// Token: 0x060022F6 RID: 8950 RVA: 0x0018E02C File Offset: 0x0018C22C
	public void EndTilt()
	{
		this.BotOwner_0.Tilt.Stop();
		this.method_3();
		this.LookTo = null;
		this.Tilting = false;
	}

	// Token: 0x060022F7 RID: 8951 RVA: 0x0018E052 File Offset: 0x0018C252
	public bool HaveActions()
	{
		return this.Tilting;
	}

	// Token: 0x060022F8 RID: 8952 RVA: 0x0030455C File Offset: 0x0030275C
	public void TryAddRequest(IPlayer player)
	{
		BotFriendlyTilt.Class261 @class;
		if (this.TimesRequests.TryGetValue(player, out @class) && @class.Times > 6 && Time.time - @class.LastTime < 6f)
		{
			return;
		}
		float sqrMagnitude = (this.BotOwner_0.Transform.position - player.Transform.position).sqrMagnitude;
		bool flag = BotReceiver.CanReceiveFromPoint(player.Transform.position, this.BotOwner_0.Transform.position, this.BotOwner_0.LookDirection, this.BotOwner_0.LookSensor.VISIBLE_ANGLE);
		if (sqrMagnitude < LocalBotSettingsProviderClass.Core.GESTUS_DIST_ANSWERS_SQRT && flag)
		{
			this.method_2(player);
		}
		if (flag && GClass856.IsTrue100(111f))
		{
			this.BotOwner_0.BotTalk.TrySay(EPhraseTrigger.OnMutter, true);
		}
	}

	// Token: 0x060022F9 RID: 8953 RVA: 0x0018E05A File Offset: 0x0018C25A
	public void method_0(Player player)
	{
		this.EndTilt();
	}

	// Token: 0x060022FA RID: 8954 RVA: 0x0018E062 File Offset: 0x0018C262
	public void method_1(bool isPeace)
	{
		if (!isPeace)
		{
			this.EndTilt();
		}
	}

	// Token: 0x060022FB RID: 8955 RVA: 0x00304634 File Offset: 0x00302834
	public void method_2(IPlayer player)
	{
		BotFriendlyTilt.Class261 @class;
		if (!this.TimesRequests.TryGetValue(player, out @class))
		{
			@class = new BotFriendlyTilt.Class261();
			this.TimesRequests.Add(player, @class);
		}
		@class.Times++;
		@class.LastTime = Time.time;
		this.StartTilt(player);
	}

	// Token: 0x060022FC RID: 8956 RVA: 0x00304684 File Offset: 0x00302884
	public void method_3()
	{
		if (this.LookTo != null)
		{
			Player everExistedPlayerByID = Singleton<GameWorld>.Instance.GetEverExistedPlayerByID(this.LookTo.ProfileId);
			if (everExistedPlayerByID != null)
			{
				everExistedPlayerByID.OnPlayerDeadOrUnspawn -= this.method_0;
			}
		}
	}

	// Token: 0x060022FD RID: 8957 RVA: 0x0018E06D File Offset: 0x0018C26D
	public void Dispose()
	{
		if (this.BotOwner_0.Memory != null)
		{
			this.method_3();
			this.BotOwner_0.Memory.OnPeaceChange -= this.method_1;
		}
	}

	// Token: 0x040018E9 RID: 6377
	[NonSerialized]
	public const float CHANCE_MUMBLE_TILT = 111f;

	// Token: 0x040018EA RID: 6378
	[NonSerialized]
	public const float PLAYER_ANSWER_PERIOD_AFTER_MAX = 6f;

	// Token: 0x040018EB RID: 6379
	[NonSerialized]
	public const int PLAYER_ANSWER_TIMES_MAX = 6;

	// Token: 0x040018EC RID: 6380
	[NonSerialized]
	public const float SIDE_TILT_PERIOD = 0.5f;

	// Token: 0x040018ED RID: 6381
	[NonSerialized]
	public const int TILT_LENGHT = 4;

	// Token: 0x040018EE RID: 6382
	[NonSerialized]
	public float[] Times = new float[4];

	// Token: 0x040018EF RID: 6383
	[NonSerialized]
	public bool PrevTiltSide;

	// Token: 0x040018F0 RID: 6384
	[NonSerialized]
	public int TiltIndex;

	// Token: 0x040018F1 RID: 6385
	[NonSerialized]
	public bool Tilting;

	// Token: 0x040018F2 RID: 6386
	[NonSerialized]
	public IPlayer LookTo;

	// Token: 0x040018F3 RID: 6387
	[NonSerialized]
	public Dictionary<IPlayer, BotFriendlyTilt.Class261> TimesRequests = new Dictionary<IPlayer, BotFriendlyTilt.Class261>();

	// Token: 0x020022CD RID: 8909
	public class Class261
	{
		// Token: 0x0400D1B5 RID: 53685
		public int Times;

		// Token: 0x0400D1B6 RID: 53686
		public float LastTime;
	}
}
