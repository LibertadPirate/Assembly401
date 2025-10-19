using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000478 RID: 1144
public class AIDataRequestController
{
	// Token: 0x17000639 RID: 1593
	// (get) Token: 0x060025B0 RID: 9648 RVA: 0x0019000C File Offset: 0x0018E20C
	public int RequestsCount
	{
		get
		{
			return this.CurrentRequests.Count;
		}
	}

	// Token: 0x1700063A RID: 1594
	// (get) Token: 0x060025B1 RID: 9649 RVA: 0x00190019 File Offset: 0x0018E219
	// (set) Token: 0x060025B2 RID: 9650 RVA: 0x00190021 File Offset: 0x0018E221
	public BotRequest ActivatedRequest { get; set; }

	// Token: 0x060025B3 RID: 9651 RVA: 0x0019002A File Offset: 0x0018E22A
	public AIDataRequestController(PlayerAIDataClass aiData)
	{
		this.AiData = aiData;
		this.NextCheckRequestsToEnd = Time.time + GClass856.Random(0f, 4f);
	}

	// Token: 0x060025B4 RID: 9652 RVA: 0x0030CD58 File Offset: 0x0030AF58
	public bool TryAdd(BotRequest request, BotGroupRequestController groupRequestController)
	{
		if (!this.CanAddByCount(request.BotRequestType))
		{
			return false;
		}
		if (!request.SetGroup(groupRequestController))
		{
			return false;
		}
		if (this.AiData.IsAI && request.Requester.Id != this.AiData.BotOwner.GetPlayer.Id)
		{
			Debug.LogError(string.Format("wrong requester data: + request.Requester.Id:{0}   _aiData.BotOwner.GetPlayer.Id:{1}", request.Requester.Id, this.AiData.BotOwner.GetPlayer.Id));
		}
		this.CurrentRequests.Add(request);
		return true;
	}

	// Token: 0x060025B5 RID: 9653 RVA: 0x0030CDF8 File Offset: 0x0030AFF8
	public bool CanAddByCount(BotRequestType type)
	{
		AIDataRequestController.Class278 @class = new AIDataRequestController.Class278();
		@class.type = type;
		if (this.AiData.IAmBoss)
		{
			return true;
		}
		int num = LocalBotSettingsProviderClass.Core.MAX_BASE_REQUESTS_PER_PLAYER;
		BotRequestType type2 = @class.type;
		switch (type2)
		{
		case BotRequestType.followMe:
			num = LocalBotSettingsProviderClass.Core.MAX_COME_WITH_ME_REQUESTS_PER_PLAYER;
			break;
		case BotRequestType.attackClose:
			break;
		case BotRequestType.hold:
			num = LocalBotSettingsProviderClass.Core.MAX_HOLD_REQUESTS_PER_PLAYER;
			break;
		case BotRequestType.goToPoint:
			num = LocalBotSettingsProviderClass.Core.MAX_GO_TO_REQUESTS_PER_PLAYER;
			break;
		default:
			if (type2 != BotRequestType.getInCover)
			{
				if (type2 == BotRequestType.wait)
				{
					num = LocalBotSettingsProviderClass.Core.MAX_WAIT_REQUESTS_PER_PLAYER;
				}
			}
			else
			{
				num = LocalBotSettingsProviderClass.Core.MAX_GET_IN_COVER_REQUESTS_PER_PLAYER;
			}
			break;
		}
		return this.CurrentRequests.Count(new Func<BotRequest, bool>(@class.method_0)) < num;
	}

	// Token: 0x060025B6 RID: 9654 RVA: 0x0019005F File Offset: 0x0018E25F
	public void MyRequestTaken(BotRequest request)
	{
		if (request.Requester.AIData.IsAI && request.DisposeOtherRequestsWhenTaken)
		{
			this.DisposeAll(request);
		}
		this.ActivatedRequest = request;
	}

	// Token: 0x060025B7 RID: 9655 RVA: 0x0030CEB0 File Offset: 0x0030B0B0
	public void CheckOnEndByRequester()
	{
		if (this.NextCheckRequestsToEnd < Time.time)
		{
			this.NextCheckRequestsToEnd = Time.time + 3.5f;
			if (this.CurrentRequests.Count == 0)
			{
				return;
			}
			BotRequest[] array = this.CurrentRequests.ToArray();
			for (int i = 0; i < array.Length; i++)
			{
				array[i].CheckIsEndBeforeTake();
			}
		}
	}

	// Token: 0x060025B8 RID: 9656 RVA: 0x00190089 File Offset: 0x0018E289
	public void Dispose(BotRequest request)
	{
		if (!this.CurrentRequests.Remove(request))
		{
			if (this.AiData.IsAI && !request.Removed)
			{
			}
		}
		else
		{
			request.Removed = true;
		}
		if (this.ActivatedRequest != null)
		{
			this.ActivatedRequest = null;
		}
	}

	// Token: 0x060025B9 RID: 9657 RVA: 0x0030CF0C File Offset: 0x0030B10C
	public void DisposeAll(BotRequest exeptThis = null)
	{
		AIDataRequestController.Class279 @class = new AIDataRequestController.Class279();
		@class.exeptThis = exeptThis;
		BotRequest[] array;
		if (@class.exeptThis == null)
		{
			array = this.CurrentRequests.ToArray();
		}
		else
		{
			array = this.CurrentRequests.Where(new Func<BotRequest, bool>(@class.method_0)).ToArray<BotRequest>();
		}
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Dispose();
		}
	}

	// Token: 0x060025BA RID: 9658 RVA: 0x001900C6 File Offset: 0x0018E2C6
	public void Dispose()
	{
		this.DisposeAll(null);
	}

	// Token: 0x04001A9B RID: 6811
	[NonSerialized]
	public List<BotRequest> CurrentRequests = new List<BotRequest>();

	// Token: 0x04001A9C RID: 6812
	[NonSerialized]
	public float NextCheckRequestsToEnd;

	// Token: 0x04001A9D RID: 6813
	[NonSerialized]
	public PlayerAIDataClass AiData;

	// Token: 0x020022DF RID: 8927
	[CompilerGenerated]
	public class Class278
	{
		// Token: 0x06010F4A RID: 69450 RVA: 0x00230714 File Offset: 0x0022E914
		public bool method_0(BotRequest x)
		{
			return x.BotRequestType == this.type;
		}

		// Token: 0x0400D1E3 RID: 53731
		public BotRequestType type;
	}

	// Token: 0x020022E0 RID: 8928
	[CompilerGenerated]
	public class Class279
	{
		// Token: 0x06010F4C RID: 69452 RVA: 0x0023072C File Offset: 0x0022E92C
		public bool method_0(BotRequest x)
		{
			return x != this.exeptThis;
		}

		// Token: 0x0400D1E4 RID: 53732
		public BotRequest exeptThis;
	}
}
