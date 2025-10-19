using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x02000435 RID: 1077
public class BotGesture : GClass429
{
	// Token: 0x060022FE RID: 8958 RVA: 0x0018E09E File Offset: 0x0018C29E
	public BotGesture(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x060022FF RID: 8959 RVA: 0x0018E0BD File Offset: 0x0018C2BD
	public void StartExecuteCur()
	{
		GClass426 curRequest = this.CurRequest;
		if (curRequest == null)
		{
			return;
		}
		curRequest.StartFirstExecuting();
	}

	// Token: 0x06002300 RID: 8960 RVA: 0x003046CC File Offset: 0x003028CC
	public void StartSecondPart()
	{
		if (this.CurRequest.Answer.GetureAnswer != null)
		{
			this.TryGestus(this.CurRequest.Answer.GetureAnswer.Value, false);
			if (this.CurRequest.GestureByRequester != null)
			{
				this.ExecutedTypes.Add(this.CurRequest.GestureByRequester.Value);
			}
		}
		else
		{
			if (this.CurRequest.Answer.PhraseTrigger != null)
			{
				this.BotOwner_0.BotTalk.TrySay(this.CurRequest.Answer.PhraseTrigger.Value);
			}
			if (this.CurRequest.GestureByRequester != null)
			{
				this.ExecutedTypes.Add(this.CurRequest.GestureByRequester.Value);
			}
		}
		this.CurRequest.StartSecondExecuting();
	}

	// Token: 0x06002301 RID: 8961 RVA: 0x003047C0 File Offset: 0x003029C0
	public void TryGestus(EInteraction gesture, bool withAimingDelay)
	{
		if (!this.BotOwner_0.Settings.FileSettings.Patrol.CAN_GESTUS)
		{
			return;
		}
		if (this.NextPosibleGestus < Time.time)
		{
			if (withAimingDelay)
			{
				this.BotOwner_0.AimingManager.CurrentAiming.SetNextAimingDelay(LocalBotSettingsProviderClass.Core.GESTUS_AIMING_DELAY);
			}
			this.NextPosibleGestus = Time.time + LocalBotSettingsProviderClass.Core.GESTUS_PERIOD_SEC;
			this.BotOwner_0.GetPlayer.MovementContext.SetInteractInHands(gesture);
		}
	}

	// Token: 0x06002302 RID: 8962 RVA: 0x0018E0CF File Offset: 0x0018C2CF
	public bool HaveRequest()
	{
		if (this.CurRequest == null)
		{
			return false;
		}
		if (this.CurRequest.ShallDelete)
		{
			this.CurRequest = null;
			return false;
		}
		return true;
	}

	// Token: 0x06002303 RID: 8963 RVA: 0x0018E0F5 File Offset: 0x0018C2F5
	public bool CurRequestExecuting()
	{
		return this.HaveRequest() && this.CurRequest.Executing > AIRequestStage.none;
	}

	// Token: 0x06002304 RID: 8964 RVA: 0x00304848 File Offset: 0x00302A48
	public void TryAddRequest(GClass426 request, bool force, bool withCheckDist)
	{
		BotGesture.Class262 @class = new BotGesture.Class262();
		@class.request = request;
		if (this.CurRequest != null && this.CurRequest.Executing != AIRequestStage.none)
		{
			return;
		}
		if (force)
		{
			this.method_0(@class.request);
			return;
		}
		bool flag = true;
		bool flag2 = false;
		List<EInteraction> source;
		if (this.History.TryGetValue(@class.request.Requester.Profile.Id, out source))
		{
			flag = ((flag2 = (source.Count(new Func<EInteraction, bool>(@class.method_0)) < LocalBotSettingsProviderClass.Core.GESTUS_MAX_ANSWERS)) || GClass856.IsTrue100(LocalBotSettingsProviderClass.Core.GESTUS_ANYWAY_CHANCE));
		}
		float sqrMagnitude = (this.BotOwner_0.Transform.position - @class.request.Requester.Transform.position).sqrMagnitude;
		bool flag4;
		bool flag3 = flag4 = BotReceiver.CanReceiveFromPoint(@class.request.Requester.Transform.position, this.BotOwner_0.Transform.position, this.BotOwner_0.LookDirection, this.BotOwner_0.LookSensor.VISIBLE_ANGLE);
		if (flag && ((!withCheckDist || sqrMagnitude < LocalBotSettingsProviderClass.Core.GESTUS_DIST_ANSWERS_SQRT) && flag4))
		{
			this.method_0(@class.request);
		}
		if (flag3 && flag2 && GClass856.IsTrue100(50f))
		{
			this.BotOwner_0.BotTalk.TrySay(EPhraseTrigger.OnMutter, true);
		}
	}

	// Token: 0x06002305 RID: 8965 RVA: 0x003049B0 File Offset: 0x00302BB0
	public void method_0(GClass426 request)
	{
		this.CurRequest = request;
		this.CurRequest.Executer = this.BotOwner_0;
		string id = request.Requester.Profile.Id;
		List<EInteraction> list;
		if (this.History.ContainsKey(id))
		{
			list = this.History[id];
		}
		else
		{
			list = new List<EInteraction>();
			this.History.Add(id, list);
		}
		if (request.GestureByRequester != null)
		{
			list.Add(request.GestureByRequester.Value);
			EInteraction? gestureByRequester = request.GestureByRequester;
			if ((gestureByRequester.GetValueOrDefault() == EInteraction.GetOffGesture & gestureByRequester != null) && list.Count > LocalBotSettingsProviderClass.Core.GESTUS_FUCK_TO_SHOOT)
			{
				this.BotOwner_0.BotTalk.TrySay(EPhraseTrigger.OnFight, true);
				this.BotOwner_0.BotsGroup.AddEnemy(request.Requester, EBotEnemyCause.fuckGestus);
			}
		}
	}

	// Token: 0x040018F8 RID: 6392
	public GClass426 CurRequest;

	// Token: 0x040018F9 RID: 6393
	[NonSerialized]
	public float NextPosibleGestus;

	// Token: 0x040018FA RID: 6394
	[NonSerialized]
	public List<EInteraction> ExecutedTypes = new List<EInteraction>();

	// Token: 0x040018FB RID: 6395
	[NonSerialized]
	public Dictionary<string, List<EInteraction>> History = new Dictionary<string, List<EInteraction>>();

	// Token: 0x020022CE RID: 8910
	[CompilerGenerated]
	public class Class262
	{
		// Token: 0x06010F1C RID: 69404 RVA: 0x00646828 File Offset: 0x00644A28
		public bool method_0(EInteraction x)
		{
			EInteraction? gestureByRequester = this.request.GestureByRequester;
			return x == gestureByRequester.GetValueOrDefault() & gestureByRequester != null;
		}

		// Token: 0x0400D1B7 RID: 53687
		public GClass426 request;
	}
}
