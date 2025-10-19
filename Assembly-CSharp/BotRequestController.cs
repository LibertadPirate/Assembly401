using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT;
using EFT.Interactive;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x020002A9 RID: 681
public class BotRequestController
{
	// Token: 0x17000446 RID: 1094
	// (get) Token: 0x060012BC RID: 4796 RVA: 0x001823AE File Offset: 0x001805AE
	public float LastSetRequestTime
	{
		get
		{
			return this.LastSetRequestTime_1;
		}
	}

	// Token: 0x17000447 RID: 1095
	// (get) Token: 0x060012BD RID: 4797 RVA: 0x001823B6 File Offset: 0x001805B6
	public BotGroupRequestController GroupRequestController
	{
		get
		{
			if (this.GroupRequestController_1 == null)
			{
				this.GroupRequestController_1 = this.Owner.BotsGroup.RequestsController;
				this.GroupRequestController_1.OnAddRequest += this.method_0;
			}
			return this.GroupRequestController_1;
		}
	}

	// Token: 0x060012BE RID: 4798 RVA: 0x001823F3 File Offset: 0x001805F3
	public int GetRequestsCount<T>() where T : BotRequest
	{
		if (this.GroupRequestController_1 == null)
		{
			return 0;
		}
		return this.GroupRequestController_1.GetRequestsCount<T>();
	}

	// Token: 0x060012BF RID: 4799 RVA: 0x002B41EC File Offset: 0x002B23EC
	public void method_0(BotRequest obj)
	{
		float num = (float)this.Owner.Id / 10f;
		float num2 = (float)((int)(num + 1f)) - num;
		this.NextFindTime = Time.time + num2;
	}

	// Token: 0x060012C0 RID: 4800 RVA: 0x002B4228 File Offset: 0x002B2428
	public BotRequestController(BotOwner owner)
	{
		this.Owner = owner;
		foreach (object obj in Enum.GetValues(typeof(BotRequestType)))
		{
			BotRequestType key = (BotRequestType)obj;
			this.BlockUntil.Add(key, 0f);
		}
	}

	// Token: 0x060012C1 RID: 4801 RVA: 0x002B42B0 File Offset: 0x002B24B0
	public bool TryThrowSuppressionRequest()
	{
		if (!this.method_1())
		{
			return false;
		}
		if (this.NextRequestTime < Time.time)
		{
			this.NextRequestTime = Time.time + 10f;
			return this.GroupRequestController.TryActivateSuppressionRequest(this.Owner, this.Owner.Memory.GoalEnemy);
		}
		return false;
	}

	// Token: 0x060012C2 RID: 4802 RVA: 0x0018240A File Offset: 0x0018060A
	public bool TryActivateGoToPointRequest(Vector3 point, Action completeCallback = null, Action disposeCallback = null)
	{
		return this.method_1() && this.GroupRequestController.TryActivateGoToPointRequest(this.Owner, point, completeCallback, disposeCallback);
	}

	// Token: 0x060012C3 RID: 4803 RVA: 0x0018242A File Offset: 0x0018062A
	public bool TryActivateThrowGrenadeRequest(Vector3 placeToThrow, ThrowWeapType? throwType, out GClass601 request)
	{
		if (this.method_1() && this.GroupRequestController != null && this.NextThrowGrenadeRequestTime < Time.time)
		{
			return this.GroupRequestController.TryActivateThrowGrenadeRequest(this.Owner, placeToThrow, throwType, out request);
		}
		request = null;
		return false;
	}

	// Token: 0x060012C4 RID: 4804 RVA: 0x00182462 File Offset: 0x00180662
	public bool TryActivateOpenDoorRequest(Door door, Action completeCallback)
	{
		return this.method_1() && this.GroupRequestController.TryActivateOpenDoorRequest(this.Owner, door, completeCallback);
	}

	// Token: 0x060012C5 RID: 4805 RVA: 0x002B4308 File Offset: 0x002B2508
	public bool TryActivateThrowGrenadeRequestToPlace(Player targetToThrow, Action callbackFinish = null)
	{
		IPlayer owner = this.Owner;
		if (this.method_1() && this.NextThrowGrenadeRequestTime < Time.time)
		{
			this.NextThrowGrenadeRequestTime = Time.time + 10f;
		}
		return this.GroupRequestController.TryActivateThrowGrenadePlaceRequest(owner, targetToThrow, callbackFinish);
	}

	// Token: 0x060012C6 RID: 4806 RVA: 0x002B4350 File Offset: 0x002B2550
	public bool TryActivateThrowGrenadeRequest(Player targetToThrow, bool onlyCached = false, Action callbackFinish = null)
	{
		IPlayer owner = this.Owner;
		if (this.method_1() && this.NextThrowGrenadeRequestTime < Time.time)
		{
			this.NextThrowGrenadeRequestTime = Time.time + 10f;
			bool flag = !onlyCached;
			if (onlyCached && targetToThrow.AIData.PlaceInfo != null && targetToThrow.AIData.PlaceInfo.GrenadePlaces.Length != 0)
			{
				ThrowGrenadePlace throwGrenadePlace = GClass600.FindPlace(targetToThrow);
				if (throwGrenadePlace != null && throwGrenadePlace.GetData().CanThrow)
				{
					flag = true;
				}
			}
			return flag && this.GroupRequestController.TryActivateThrowGrenadeRequest(owner, targetToThrow, onlyCached, callbackFinish);
		}
		return false;
	}

	// Token: 0x060012C7 RID: 4807 RVA: 0x002B43F0 File Offset: 0x002B25F0
	public void TrySayNegative(IPlayer player, BotRequestType rejectedRequest)
	{
		if (this.CurRequest != null && this.CurRequest.Requester == Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(player.ProfileId) && this.CurRequest.BotRequestType == rejectedRequest)
		{
			return;
		}
		this.Owner.Gesture.TryGestus(EInteraction.NoGesture, false);
		this.Owner.BotTalk.Say(EPhraseTrigger.Negative, true, null);
	}

	// Token: 0x060012C8 RID: 4808 RVA: 0x00182481 File Offset: 0x00180681
	public void Update()
	{
		this.method_2();
		this.Owner.AIData.AskRequests.CheckOnEndByRequester();
	}

	// Token: 0x060012C9 RID: 4809 RVA: 0x002B4460 File Offset: 0x002B2660
	public void TryToFind()
	{
		if (!this.Owner.Settings.FileSettings.Mind.CAN_EXECUTE_REQUESTS)
		{
			return;
		}
		if (this.NextFindTime > Time.time)
		{
			return;
		}
		if (this.CurRequest != null && this.CurRequest.BotRequestType != BotRequestType.goToPoint)
		{
			return;
		}
		this.NextFindTime = Time.time + 10f;
		BotGroupRequestController groupRequestController = this.GroupRequestController;
		if (groupRequestController == null)
		{
			return;
		}
		groupRequestController.FindForMe(this.Owner);
	}

	// Token: 0x060012CA RID: 4810 RVA: 0x0018249E File Offset: 0x0018069E
	public void SetCurrentRequest(BotRequest possibleRequest)
	{
		this.CurRequest = possibleRequest;
		this.LastSetRequestTime_1 = Time.time;
	}

	// Token: 0x060012CB RID: 4811 RVA: 0x002B44D8 File Offset: 0x002B26D8
	public void CompleteRequest(BotRequest botRequest)
	{
		if (botRequest != this.CurRequest)
		{
			string[] array = new string[6];
			array[0] = "stop not active request!!  CurRequest:";
			int num = 1;
			BotRequest curRequest = this.CurRequest;
			array[num] = ((curRequest != null) ? curRequest.ToString() : null);
			array[2] = "    trying:";
			array[3] = ((botRequest != null) ? botRequest.ToString() : null);
			array[4] = "  executer:";
			array[5] = botRequest.ExecutorInfo();
			Debug.LogError(string.Concat(array));
		}
		this.CurRequest = null;
		botRequest.Requester.AIData.AskRequests.Dispose(botRequest);
	}

	// Token: 0x060012CC RID: 4812 RVA: 0x001824B2 File Offset: 0x001806B2
	public void ResetTimer()
	{
		this.NextFindTime = 0f;
	}

	// Token: 0x060012CD RID: 4813 RVA: 0x001824BF File Offset: 0x001806BF
	public void RemoveAllRequestByRequester(Player getPlayer)
	{
		if (this.CurRequest != null && this.CurRequest.Requester == getPlayer)
		{
			this.Dispose();
		}
	}

	// Token: 0x060012CE RID: 4814 RVA: 0x001824DD File Offset: 0x001806DD
	public bool HaveActivatedRequests()
	{
		return this.CurRequest != null;
	}

	// Token: 0x060012CF RID: 4815 RVA: 0x002B4564 File Offset: 0x002B2764
	public bool TryStopCurrent(Player player, bool withTalk = true)
	{
		if (!this.HaveActivatedRequests())
		{
			return true;
		}
		if (this.CurRequest.Requester != player && (this.CurRequest.Requester != this.Owner || !this.CurRequest.CanExecuteByMyself))
		{
			if (withTalk)
			{
				this.Owner.BotTalk.Say(EPhraseTrigger.Negative, true, null);
				this.Owner.Gesture.TryGestus(EInteraction.NoGesture, false);
			}
			return false;
		}
		withTalk = (this.CurRequest == null);
		this.CurRequest.Dispose();
		if (withTalk)
		{
			this.Owner.BotTalk.Say(EPhraseTrigger.Roger, true, null);
			this.Owner.Gesture.TryGestus(EInteraction.OkGesture, false);
		}
		return true;
	}

	// Token: 0x060012D0 RID: 4816 RVA: 0x001824E8 File Offset: 0x001806E8
	public void DoNotAcceptRequests(BotRequest lastRequestFailed)
	{
		this.BlockUntil[lastRequestFailed.BotRequestType] = Time.time + 30f;
	}

	// Token: 0x060012D1 RID: 4817 RVA: 0x00182506 File Offset: 0x00180706
	public bool IsAvailableByTime(BotRequestType brt)
	{
		return this.BlockUntil[brt] < Time.time;
	}

	// Token: 0x060012D2 RID: 4818 RVA: 0x0018251B File Offset: 0x0018071B
	public bool method_1()
	{
		return this.Owner.Settings.FileSettings.Mind.CAN_THROW_REQUESTS && this.CurRequest == null;
	}

	// Token: 0x060012D3 RID: 4819 RVA: 0x00182544 File Offset: 0x00180744
	public void method_2()
	{
		BotRequest curRequest = this.CurRequest;
		if (curRequest == null)
		{
			return;
		}
		curRequest.CheckSelfEnd();
	}

	// Token: 0x060012D4 RID: 4820 RVA: 0x00182556 File Offset: 0x00180756
	public void Dispose()
	{
		if (this.GroupRequestController_1 != null)
		{
			this.GroupRequestController_1.OnAddRequest -= this.method_0;
		}
		BotRequest curRequest = this.CurRequest;
		if (curRequest == null)
		{
			return;
		}
		curRequest.Dispose();
	}

	// Token: 0x04000EA7 RID: 3751
	public const float PHRASE_DIST_SQRT = 25f;

	// Token: 0x04000EA8 RID: 3752
	[NonSerialized]
	public const float DELTA_TIME_ACTIVATE_REQUEST_SEC = 10f;

	// Token: 0x04000EA9 RID: 3753
	[NonSerialized]
	public const float DELTA_TIME_SEARCH_REQUEST_FO_SELF = 10f;

	// Token: 0x04000EAA RID: 3754
	public BotRequest CurRequest;

	// Token: 0x04000EAB RID: 3755
	[NonSerialized]
	public BotOwner Owner;

	// Token: 0x04000EAC RID: 3756
	[NonSerialized]
	public float NextFindTime;

	// Token: 0x04000EAD RID: 3757
	[NonSerialized]
	public float NextRequestTime;

	// Token: 0x04000EAE RID: 3758
	[NonSerialized]
	public float NextGoToPointRequestTime;

	// Token: 0x04000EAF RID: 3759
	[NonSerialized]
	public float NextThrowGrenadeRequestTime;

	// Token: 0x04000EB0 RID: 3760
	[NonSerialized]
	public BotGroupRequestController GroupRequestController_1;

	// Token: 0x04000EB1 RID: 3761
	[NonSerialized]
	public Dictionary<BotRequestType, float> BlockUntil = new Dictionary<BotRequestType, float>();

	// Token: 0x04000EB2 RID: 3762
	[NonSerialized]
	public float LastSetRequestTime_1;
}
