using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x02000436 RID: 1078
public class BotPeacefulActions : GClass429
{
	// Token: 0x14000044 RID: 68
	// (add) Token: 0x06002306 RID: 8966 RVA: 0x00304A90 File Offset: 0x00302C90
	// (remove) Token: 0x06002307 RID: 8967 RVA: 0x00304AC8 File Offset: 0x00302CC8
	public event Action<GClass413> OnStartPeacefulMove;

	// Token: 0x170005B4 RID: 1460
	// (get) Token: 0x06002308 RID: 8968 RVA: 0x0018E10F File Offset: 0x0018C30F
	public BotGlobalPatrolSettings BotGlobalPatrolSettings_0
	{
		get
		{
			return this.BotOwner_0.Settings.FileSettings.Patrol;
		}
	}

	// Token: 0x06002309 RID: 8969 RVA: 0x00304B00 File Offset: 0x00302D00
	public BotPeacefulActions(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x0600230A RID: 8970 RVA: 0x00304B50 File Offset: 0x00302D50
	public void StartDo(GClass413 pairData)
	{
		float num = 1f;
		bool shallStop = false;
		EInteraction gestus = this.List.RandomElement<EInteraction>();
		bool flag = false;
		bool flag2 = false;
		if (pairData.Person1.AIData.IsAI)
		{
			if (GClass856.IsTrue100(pairData.Person1.AIData.BotOwner.Settings.FileSettings.Patrol.CHANCE_TO_PLAY_GESTURE_WHEN_CLOSE))
			{
				flag = true;
			}
			if (pairData.Person1.AIData.BotOwner.Settings.FileSettings.Patrol.FORCE_OPPONENT_TO_PEAEFUL)
			{
				flag2 = true;
			}
			if (GClass856.IsTrue100(pairData.Person1.AIData.BotOwner.Settings.FileSettings.Patrol.CHANCE_TO_PLAY_VOICE_WHEN_CLOSE))
			{
				pairData.Person1.AIData.BotOwner.BotTalk.TrySay(EPhraseTrigger.Roger, true);
			}
			float gesture_LENGTH = pairData.Person1.AIData.BotOwner.Settings.FileSettings.Patrol.GESTURE_LENGTH;
			if (pairData.Person1.AIData.BotOwner.Settings.FileSettings.Patrol.SHALL_STOP_IN_PEACEFUL_ACTION)
			{
				shallStop = true;
			}
			num = Mathf.Max(num, gesture_LENGTH);
		}
		if (pairData.Person2.AIData.IsAI)
		{
			if (GClass856.IsTrue100(pairData.Person2.AIData.BotOwner.Settings.FileSettings.Patrol.CHANCE_TO_PLAY_GESTURE_WHEN_CLOSE))
			{
				flag2 = true;
			}
			if (pairData.Person2.AIData.BotOwner.Settings.FileSettings.Patrol.FORCE_OPPONENT_TO_PEAEFUL)
			{
				flag = true;
			}
			if (GClass856.IsTrue100(pairData.Person2.AIData.BotOwner.Settings.FileSettings.Patrol.CHANCE_TO_PLAY_VOICE_WHEN_CLOSE))
			{
				pairData.Person2.AIData.BotOwner.BotTalk.TrySay(EPhraseTrigger.OnMutter, true);
			}
			float gesture_LENGTH2 = pairData.Person2.AIData.BotOwner.Settings.FileSettings.Patrol.GESTURE_LENGTH;
			if (pairData.Person2.AIData.BotOwner.Settings.FileSettings.Patrol.SHALL_STOP_IN_PEACEFUL_ACTION)
			{
				shallStop = true;
			}
			num = Mathf.Max(num, gesture_LENGTH2);
		}
		pairData.SetAction(EBotPairActionType.clap, num, shallStop);
		float delay = -1f;
		float delay2 = -1f;
		if (flag && flag2)
		{
			if (pairData.Person1.AIData.BotOwner.Boss.IamBoss)
			{
				delay2 = 1f;
			}
			else if (pairData.Person2.AIData.BotOwner.Boss.IamBoss)
			{
				delay = 1f;
			}
			else if (GClass856.IsTrue100(50f))
			{
				delay2 = 1f;
			}
			else
			{
				delay = 1f;
			}
		}
		if (flag)
		{
			pairData.Person1.AIData.BotOwner.PeacefulActions.SetActiveAction(pairData, gestus, delay);
		}
		if (flag2)
		{
			pairData.Person2.AIData.BotOwner.PeacefulActions.SetActiveAction(pairData, gestus, delay2);
		}
	}

	// Token: 0x0600230B RID: 8971 RVA: 0x00304E50 File Offset: 0x00303050
	public void SetActiveAction(GClass413 pairData, EInteraction gestus, float delay = -1f)
	{
		BotPeacefulActions.Class263 @class = new BotPeacefulActions.Class263();
		@class.botPeacefulActions_0 = this;
		@class.gestus = gestus;
		@class.pairData = pairData;
		if (delay > 0f)
		{
			this.BotOwner_0.AITaskManager.RegisterDelayedTask(this.BotOwner_0, delay, new Action(@class.method_0));
			return;
		}
		@class.method_0();
	}

	// Token: 0x0600230C RID: 8972 RVA: 0x0018E126 File Offset: 0x0018C326
	public bool HaveActions()
	{
		return this.ActiveData != null && this.ActiveData.ActionType != EBotPairActionType.none && this.ActiveData.AllAlive();
	}

	// Token: 0x0600230D RID: 8973 RVA: 0x00304EAC File Offset: 0x003030AC
	public void UpdateAction()
	{
		try
		{
			if (this.ActiveData.ShallStop)
			{
				this.BotOwner_0.StopMove();
			}
			IPlayer another = this.ActiveData.GetAnother(this.BotOwner_0);
			this.BotOwner_0.Steering.LookToPoint(another.Position + Vector3.up * 1.5f);
			if (this.NextGusture < Time.time)
			{
				this.NextGusture = Time.time + 5f;
				this.BotOwner_0.Gesture.TryGestus(this.LastGesture, false);
			}
		}
		catch (Exception)
		{
			if (!this.ErrorInited)
			{
				this.ErrorInited = true;
			}
			this.method_0(null);
		}
	}

	// Token: 0x0600230E RID: 8974 RVA: 0x00304F70 File Offset: 0x00303170
	public void RemovePlayer(IPlayer gamePerson)
	{
		if (this.ActiveData != null)
		{
			IPlayer another = this.ActiveData.GetAnother(this.BotOwner_0);
			if (another != null && another == gamePerson)
			{
				this.method_0(null);
			}
		}
	}

	// Token: 0x0600230F RID: 8975 RVA: 0x00304FA8 File Offset: 0x003031A8
	public void method_0(GClass413 data)
	{
		if (this.ActiveData != null)
		{
			this.ActiveData.OnPairDataStops -= this.method_1;
		}
		this.ActiveData = data;
		if (this.ActiveData != null)
		{
			this.ActiveData.OnPairDataStops += this.method_1;
		}
	}

	// Token: 0x06002310 RID: 8976 RVA: 0x0018E14A File Offset: 0x0018C34A
	public void method_1(GClass413 obj)
	{
		if (this.ActiveData != null)
		{
			this.ActiveData.OnPairDataStops -= this.method_1;
		}
		this.ActiveData = null;
	}

	// Token: 0x06002311 RID: 8977 RVA: 0x0018E172 File Offset: 0x0018C372
	public void Dispose()
	{
		this.OnStartPeacefulMove = null;
	}

	// Token: 0x040018FC RID: 6396
	[NonSerialized]
	public const float STANDART_DELAY = 1f;

	// Token: 0x040018FD RID: 6397
	[NonSerialized]
	public List<EInteraction> List = new List<EInteraction>
	{
		EInteraction.OkGesture,
		EInteraction.FriendlyGesture,
		EInteraction.ComeWithMeGesture,
		EInteraction.HoldGesture,
		EInteraction.ThereGesture,
		EInteraction.GetOffGesture
	};

	// Token: 0x040018FE RID: 6398
	[NonSerialized]
	public float NextGusture;

	// Token: 0x040018FF RID: 6399
	[NonSerialized]
	public GClass413 ActiveData;

	// Token: 0x04001900 RID: 6400
	[NonSerialized]
	public EInteraction LastGesture = EInteraction.FriendlyGesture;

	// Token: 0x04001901 RID: 6401
	[NonSerialized]
	public bool ErrorInited;

	// Token: 0x020022CF RID: 8911
	[CompilerGenerated]
	public class Class263
	{
		// Token: 0x06010F1E RID: 69406 RVA: 0x0023051F File Offset: 0x0022E71F
		public void method_0()
		{
			this.botPeacefulActions_0.LastGesture = this.gestus;
			this.botPeacefulActions_0.method_0(this.pairData);
			Action<GClass413> onStartPeacefulMove = this.botPeacefulActions_0.OnStartPeacefulMove;
			if (onStartPeacefulMove == null)
			{
				return;
			}
			onStartPeacefulMove(this.pairData);
		}

		// Token: 0x0400D1B8 RID: 53688
		public BotPeacefulActions botPeacefulActions_0;

		// Token: 0x0400D1B9 RID: 53689
		public EInteraction gestus;

		// Token: 0x0400D1BA RID: 53690
		public GClass413 pairData;
	}
}
