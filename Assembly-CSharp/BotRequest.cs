using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;

// Token: 0x02000483 RID: 1155
public abstract class BotRequest
{
	// Token: 0x1700068D RID: 1677
	// (get) Token: 0x06002670 RID: 9840 RVA: 0x00190403 File Offset: 0x0018E603
	// (set) Token: 0x06002671 RID: 9841 RVA: 0x0019040B File Offset: 0x0018E60B
	public bool CanExecuteByMyself { get; set; }

	// Token: 0x1700068E RID: 1678
	// (get) Token: 0x06002672 RID: 9842 RVA: 0x00190414 File Offset: 0x0018E614
	// (set) Token: 0x06002673 RID: 9843 RVA: 0x0019041C File Offset: 0x0018E61C
	public bool Taken { get; set; }

	// Token: 0x1700068F RID: 1679
	// (get) Token: 0x06002674 RID: 9844
	public abstract EBotRequestMode RequestMode { get; }

	// Token: 0x17000690 RID: 1680
	// (get) Token: 0x06002675 RID: 9845 RVA: 0x00190425 File Offset: 0x0018E625
	public virtual float requestLifetime
	{
		get
		{
			return 120f;
		}
	}

	// Token: 0x17000691 RID: 1681
	// (get) Token: 0x06002676 RID: 9846 RVA: 0x0019042C File Offset: 0x0018E62C
	// (set) Token: 0x06002677 RID: 9847 RVA: 0x00190434 File Offset: 0x0018E634
	public bool Removed { get; set; }

	// Token: 0x06002678 RID: 9848 RVA: 0x0019043D File Offset: 0x0018E63D
	public BotRequest(IPlayer requester, BotRequestType requestType)
	{
		this.BotRequestType = requestType;
		this.Requester = requester;
		this.EndTimeBeforeTaken = Time.time + 20f;
	}

	// Token: 0x06002679 RID: 9849 RVA: 0x0030D950 File Offset: 0x0030BB50
	public virtual bool CanStartExecute(BotOwner executor)
	{
		if (executor.Settings.FileSettings.Mind.REACT_ADD_DRUNK_ENEMY)
		{
			return this.Requester.AIData.IsDrunk;
		}
		if (!this.Requester.IsAI)
		{
			switch (this.Requester.Side)
			{
			case EPlayerSide.Usec:
				if (!executor.Settings.FileSettings.Mind.CAN_RECEIVE_PLAYER_REQUESTS_USEC)
				{
					return false;
				}
				break;
			case EPlayerSide.Bear:
				if (!executor.Settings.FileSettings.Mind.CAN_RECEIVE_PLAYER_REQUESTS_BEAR)
				{
					return false;
				}
				break;
			case EPlayerSide.Savage:
				if (!executor.Settings.FileSettings.Mind.CAN_RECEIVE_PLAYER_REQUESTS_SAVAGE)
				{
					return false;
				}
				break;
			}
		}
		return !executor.Medecine.Using && (this.PossibleExecutors == null || this.PossibleExecutors.Contains(executor));
	}

	// Token: 0x0600267A RID: 9850
	public abstract bool CanRequest(BotOwner requester);

	// Token: 0x0600267B RID: 9851
	public abstract bool CanProceed();

	// Token: 0x0600267C RID: 9852 RVA: 0x00190475 File Offset: 0x0018E675
	public virtual void PlayerDestroy(Player player)
	{
	}

	// Token: 0x0600267D RID: 9853 RVA: 0x0030DA34 File Offset: 0x0030BC34
	public virtual void Take(BotOwner executor)
	{
		if (this.PossibleExecutors != null && this.PossibleExecutors.Contains(executor))
		{
			executor.Gesture.TryGestus(EInteraction.OkGesture, false);
		}
		this.Taken = true;
		float lastSetRequestTime = executor.BotRequestController.LastSetRequestTime;
		if (Time.time - lastSetRequestTime > 20f)
		{
			executor.BotTalk.Say(EPhraseTrigger.Roger, false, null);
			executor.Gesture.TryGestus(EInteraction.OkGesture, false);
		}
		executor.BotRequestController.SetCurrentRequest(this);
		this.Executor = executor;
		this.Requester.AIData.AskRequests.MyRequestTaken(this);
		executor.AIData.AskRequests.DisposeAll(this);
		this.Activate();
		this.TakenTime = Time.time;
	}

	// Token: 0x0600267E RID: 9854 RVA: 0x00190477 File Offset: 0x0018E677
	public void SetEndTimeOnTake(float period)
	{
		this.ShallEndByExecutor = true;
		this.EndTimeByExecutor = Time.time + period;
	}

	// Token: 0x0600267F RID: 9855 RVA: 0x0019048D File Offset: 0x0018E68D
	public virtual void Activate()
	{
		this.EndTimeBeforeTaken = Time.time + this.requestLifetime;
	}

	// Token: 0x06002680 RID: 9856 RVA: 0x001904A1 File Offset: 0x0018E6A1
	public virtual bool CanRequest(IPlayer player)
	{
		return true;
	}

	// Token: 0x06002681 RID: 9857 RVA: 0x001904A4 File Offset: 0x0018E6A4
	public void CheckIsEndBeforeTake()
	{
		if (this.EndTimeBeforeTaken < Time.time)
		{
			this.GroupRequestController.RemoveRequest(this);
			this.Dispose();
		}
	}

	// Token: 0x06002682 RID: 9858 RVA: 0x001904C5 File Offset: 0x0018E6C5
	public virtual void Complete()
	{
		this.Dispose();
	}

	// Token: 0x06002683 RID: 9859 RVA: 0x001904CD File Offset: 0x0018E6CD
	public void AddPossibleExecutors(BotOwner owner)
	{
		if (this.PossibleExecutors == null)
		{
			this.PossibleExecutors = new List<BotOwner>();
		}
		this.PossibleExecutors.Add(owner);
	}

	// Token: 0x06002684 RID: 9860 RVA: 0x001904EE File Offset: 0x0018E6EE
	public void UseOnlySelf()
	{
		if (this.Requester.AIData.IsAI)
		{
			this.PossibleExecutors = new List<BotOwner>();
			this.PossibleExecutors.Add(this.Requester.AIData.BotOwner);
		}
	}

	// Token: 0x06002685 RID: 9861 RVA: 0x00190528 File Offset: 0x0018E728
	public bool SetGroup(BotGroupRequestController groupRequestController)
	{
		this.GroupRequestController = groupRequestController;
		return this.GroupRequestController.TryAddRequest(this);
	}

	// Token: 0x06002686 RID: 9862 RVA: 0x0019053D File Offset: 0x0018E73D
	public void CheckSelfEnd()
	{
		if (this.ShallEndByExecutor && this.EndTimeByExecutor < Time.time)
		{
			this.Dispose();
		}
	}

	// Token: 0x06002687 RID: 9863 RVA: 0x0030DAF4 File Offset: 0x0030BCF4
	public string ExecutorInfo()
	{
		if (this.Executor != null)
		{
			return " id:" + this.Executor.Id.ToString() + "Requester:" + this.Requester.Id.ToString();
		}
		return " no executor Requester:" + this.Requester.Id.ToString();
	}

	// Token: 0x06002688 RID: 9864 RVA: 0x0030DB64 File Offset: 0x0030BD64
	public virtual void Dispose()
	{
		if (this.Executor != null)
		{
			this.Executor.BotRequestController.CompleteRequest(this);
		}
		if (this.Requester != null)
		{
			this.Requester.AIData.AskRequests.Dispose(this);
		}
		this.GroupRequestController.RemoveRequest(this);
	}

	// Token: 0x06002689 RID: 9865 RVA: 0x0019055A File Offset: 0x0018E75A
	public virtual bool FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> func, bool checkCurrent, out CustomNavigationPoint customNavigationPoint)
	{
		customNavigationPoint = null;
		return false;
	}

	// Token: 0x0600268A RID: 9866 RVA: 0x00190561 File Offset: 0x0018E761
	public virtual AICoreActionEndStruct EndHoldPosition()
	{
		return this.FinishNodeLogic;
	}

	// Token: 0x04001ACA RID: 6858
	[NonSerialized]
	public AICoreActionEndStruct FinishNodeLogic = new AICoreActionEndStruct("Base logic", true);

	// Token: 0x04001ACB RID: 6859
	[NonSerialized]
	public AICoreActionEndStruct ContinueNodeLogic;

	// Token: 0x04001ACC RID: 6860
	public const float BASE_REQUEST_LIFETIME_SEC = 120f;

	// Token: 0x04001ACD RID: 6861
	public IPlayer Requester;

	// Token: 0x04001ACE RID: 6862
	public BotRequestType BotRequestType;

	// Token: 0x04001ACF RID: 6863
	public float EndTimeBeforeTaken;

	// Token: 0x04001AD0 RID: 6864
	public float EndTimeByExecutor;

	// Token: 0x04001AD1 RID: 6865
	public bool ShallEndByExecutor;

	// Token: 0x04001AD2 RID: 6866
	public bool EndIfCantExecute;

	// Token: 0x04001AD3 RID: 6867
	public bool DisposeOtherRequestsWhenTaken;

	// Token: 0x04001AD4 RID: 6868
	[NonSerialized]
	public BotOwner Executor;

	// Token: 0x04001AD5 RID: 6869
	[NonSerialized]
	public BotGroupRequestController GroupRequestController;

	// Token: 0x04001AD6 RID: 6870
	[NonSerialized]
	public List<BotOwner> PossibleExecutors;

	// Token: 0x04001AD9 RID: 6873
	[NonSerialized]
	public float TakenTime;
}
