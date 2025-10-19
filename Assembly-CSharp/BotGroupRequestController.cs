using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.Interactive;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x02000457 RID: 1111
public class BotGroupRequestController
{
	// Token: 0x1400004A RID: 74
	// (add) Token: 0x0600240D RID: 9229 RVA: 0x003077A0 File Offset: 0x003059A0
	// (remove) Token: 0x0600240E RID: 9230 RVA: 0x003077D8 File Offset: 0x003059D8
	public event Action<BotRequest> OnAddRequest;

	// Token: 0x170005D1 RID: 1489
	// (get) Token: 0x0600240F RID: 9231 RVA: 0x0018EFBB File Offset: 0x0018D1BB
	public int RequestsCount
	{
		get
		{
			return this.ListOfRequests.Count;
		}
	}

	// Token: 0x06002410 RID: 9232 RVA: 0x0018EFC8 File Offset: 0x0018D1C8
	public BotGroupRequestController(BotsGroup botGroup)
	{
		this.BotGroup = botGroup;
	}

	// Token: 0x06002411 RID: 9233 RVA: 0x0018EFE2 File Offset: 0x0018D1E2
	public int GetRequestsCount<T>() where T : BotRequest
	{
		return this.ListOfRequests.Count(new Func<BotRequest, bool>(BotGroupRequestController.Class269<T>.class269_0.method_0));
	}

	// Token: 0x06002412 RID: 9234 RVA: 0x00307810 File Offset: 0x00305A10
	public void FindForMe(BotOwner executer)
	{
		BotRequest botRequest = null;
		foreach (BotRequest botRequest2 in this.ListOfRequests)
		{
			if ((botRequest2.CanExecuteByMyself || botRequest2.Requester != executer.GetPlayer) && (!executer.Boss.IamBoss || executer.Boss.AllowRequestSelf || executer.GetPlayer.Id != botRequest2.Requester.Id) && botRequest2.CanStartExecute(executer))
			{
				botRequest = botRequest2;
				break;
			}
		}
		if (botRequest != null)
		{
			botRequest.Take(executer);
			this.ListOfRequests.Remove(botRequest);
		}
	}

	// Token: 0x06002413 RID: 9235 RVA: 0x003078CC File Offset: 0x00305ACC
	public void RemoveAllRequestByRequester(Player requester)
	{
		BotGroupRequestController.Class270 @class = new BotGroupRequestController.Class270();
		@class.requester = requester;
		BotRequest[] array = this.ListOfRequests.Where(new Func<BotRequest, bool>(@class.method_0)).ToArray<BotRequest>();
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Dispose();
		}
	}

	// Token: 0x06002414 RID: 9236 RVA: 0x0030791C File Offset: 0x00305B1C
	public bool TryAddRequest(BotRequest request)
	{
		if (this.ListOfRequests.Count > LocalBotSettingsProviderClass.Core.MAX_REQUESTS__PER_GROUP)
		{
			return false;
		}
		this.ListOfRequests.Add(request);
		Action<BotRequest> onAddRequest = this.OnAddRequest;
		if (onAddRequest != null)
		{
			onAddRequest(request);
		}
		for (int i = 0; i < this.BotGroup.MembersCount; i++)
		{
			this.BotGroup.Member(i).BotRequestController.ResetTimer();
		}
		return true;
	}

	// Token: 0x06002415 RID: 9237 RVA: 0x00307990 File Offset: 0x00305B90
	public bool TryActivateSuppressionRequest(IPlayer requester, EnemyInfo enemy)
	{
		GClass597 gclass = new GClass597(Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(requester.ProfileId), enemy);
		return gclass.CanRequest(Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(requester.ProfileId)) && requester.AIData.AskRequests.TryAdd(gclass, this);
	}

	// Token: 0x06002416 RID: 9238 RVA: 0x0018F00E File Offset: 0x0018D20E
	public bool TryActivateThrowGrenadeRequest(IPlayer requester, Vector3 placeToThrow, ThrowWeapType? throwType, out GClass601 request)
	{
		request = new GClass601(requester, placeToThrow, throwType);
		return request.CanRequest(requester) && requester.AIData.AskRequests.TryAdd(request, this);
	}

	// Token: 0x06002417 RID: 9239 RVA: 0x0018F03C File Offset: 0x0018D23C
	public bool TryActivateThrowGrenadeRequest(IPlayer requester, AIGreanageThrowData throwData, out GClass601 request)
	{
		request = new GClass601(requester, throwData);
		return request.CanRequest(requester) && requester.AIData.AskRequests.TryAdd(request, this);
	}

	// Token: 0x06002418 RID: 9240 RVA: 0x003079E0 File Offset: 0x00305BE0
	public bool TryActivateGoToPointRequest(IPlayer requester, Vector3 point, Action completeCallback = null, Action disposeCallback = null)
	{
		NavMeshPath navMeshPath = new NavMeshPath();
		NavMesh.CalculatePath(requester.Position, point, -1, navMeshPath);
		if (navMeshPath.status == NavMeshPathStatus.PathComplete)
		{
			GClass593 gclass = new GClass593(Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(requester.ProfileId), point, completeCallback, disposeCallback);
			if (gclass.CanRequest(Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(requester.ProfileId)))
			{
				return requester.AIData.AskRequests.TryAdd(gclass, this);
			}
		}
		return false;
	}

	// Token: 0x06002419 RID: 9241 RVA: 0x00307A50 File Offset: 0x00305C50
	public bool TryActivateThrowGrenadeRequest(IPlayer requester, Player targetToThrow, bool onlyCached)
	{
		GClass600 gclass = new GClass600(Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(requester.ProfileId), targetToThrow, onlyCached, new Action(BotGroupRequestController.Class268.class268_0.method_0));
		return gclass.CanRequest(Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(requester.ProfileId)) && requester.AIData.AskRequests.TryAdd(gclass, this);
	}

	// Token: 0x0600241A RID: 9242 RVA: 0x00307AC0 File Offset: 0x00305CC0
	public bool TryAskSuppressionRequest(IPlayer requester, EnemyInfo player)
	{
		GClass597 gclass = new GClass597(Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(requester.ProfileId), player);
		return gclass.CanRequest(Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(requester.ProfileId)) && requester.AIData.AskRequests.TryAdd(gclass, this);
	}

	// Token: 0x0600241B RID: 9243 RVA: 0x00307B10 File Offset: 0x00305D10
	public bool TryAskHideRequest(IPlayer requester)
	{
		GClass594 gclass = new GClass594(Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(requester.ProfileId));
		return gclass.CanRequest(Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(requester.ProfileId)) && requester.AIData.AskRequests.TryAdd(gclass, this);
	}

	// Token: 0x0600241C RID: 9244 RVA: 0x00307B60 File Offset: 0x00305D60
	public void TryAskHideRequest(IPlayer player, BotOwner posibleExecuter)
	{
		if (posibleExecuter.BotRequestController.TryStopCurrent(Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(player.ProfileId), true))
		{
			GClass594 gclass = new GClass594(Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(player.ProfileId));
			if (this.method_0(player, gclass, posibleExecuter))
			{
				gclass.AddPossibleExecutors(posibleExecuter);
				return;
			}
			posibleExecuter.BotRequestController.TrySayNegative(player, gclass.BotRequestType);
		}
	}

	// Token: 0x0600241D RID: 9245 RVA: 0x00307BC8 File Offset: 0x00305DC8
	public bool TryAskFollowMeRequest(IPlayer player, BotOwner posibleExecuter)
	{
		if (posibleExecuter.BotRequestController.TryStopCurrent(Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(player.ProfileId), true))
		{
			GClass592 gclass = new GClass592(Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(player.ProfileId));
			if (this.method_0(player, gclass, posibleExecuter))
			{
				gclass.AddPossibleExecutors(posibleExecuter);
				return true;
			}
			posibleExecuter.BotRequestController.TrySayNegative(player, gclass.BotRequestType);
		}
		return false;
	}

	// Token: 0x0600241E RID: 9246 RVA: 0x00307C30 File Offset: 0x00305E30
	public void TryActivateSuppressionRequest(IPlayer player, BotOwner posibleExecuter)
	{
		if (posibleExecuter.Memory.LastEnemy != null)
		{
			Player alivePlayerByProfileID = Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(player.ProfileId);
			if (posibleExecuter.BotRequestController.TryStopCurrent(alivePlayerByProfileID, true))
			{
				GClass597 gclass = new GClass597(alivePlayerByProfileID, posibleExecuter.Memory.LastEnemy);
				if (this.method_0(player, gclass, posibleExecuter))
				{
					gclass.AddPossibleExecutors(posibleExecuter);
					return;
				}
				posibleExecuter.BotRequestController.TrySayNegative(player, gclass.BotRequestType);
			}
		}
	}

	// Token: 0x0600241F RID: 9247 RVA: 0x00307CA4 File Offset: 0x00305EA4
	public bool TryActivateGetInCover(IPlayer player, BotOwner posibleExecuter, Vector3? nearestPoint, float period = -1f)
	{
		Player alivePlayerByProfileID = Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(player.ProfileId);
		if (posibleExecuter.BotRequestController.TryStopCurrent(alivePlayerByProfileID, true))
		{
			Class280 @class = new Class280(alivePlayerByProfileID, nearestPoint, period);
			if (this.method_0(alivePlayerByProfileID, @class, posibleExecuter))
			{
				@class.AddPossibleExecutors(posibleExecuter);
				return true;
			}
			posibleExecuter.BotRequestController.TrySayNegative(alivePlayerByProfileID, @class.BotRequestType);
		}
		return false;
	}

	// Token: 0x06002420 RID: 9248 RVA: 0x00307D04 File Offset: 0x00305F04
	public bool TryActivateThrowGrenadeRequest(IPlayer requester, BotOwner posibleExecuter, ThrowWeapType? throwType = null)
	{
		if (posibleExecuter.Memory.LastEnemy != null)
		{
			Vector3 enemyLastPosition = posibleExecuter.Memory.LastEnemy.EnemyLastPosition;
			if (posibleExecuter.BotRequestController.TryStopCurrent(Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(requester.ProfileId), true))
			{
				GClass601 gclass = new GClass601(requester, enemyLastPosition, throwType);
				if (this.method_0(requester, gclass, posibleExecuter))
				{
					gclass.AddPossibleExecutors(posibleExecuter);
					return true;
				}
				posibleExecuter.BotRequestController.TrySayNegative(Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(requester.ProfileId), gclass.BotRequestType);
			}
		}
		return false;
	}

	// Token: 0x06002421 RID: 9249 RVA: 0x00307D8C File Offset: 0x00305F8C
	public void TryAskHoldRequest(IPlayer player, BotOwner posibleExecuter)
	{
		GClass595 gclass = posibleExecuter.BotRequestController.CurRequest as GClass595;
		if (gclass != null)
		{
			Vector3 lookDirection = Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(player.ProfileId).MovementContext.LookDirection;
			gclass.SetDirection(lookDirection, player.PlayerBones.Head.position);
			return;
		}
		if (posibleExecuter.BotRequestController.TryStopCurrent(Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(player.ProfileId), true))
		{
			Vector3 lookDirection2 = Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(player.ProfileId).MovementContext.LookDirection;
			GClass595 gclass2 = new GClass595(Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(player.ProfileId), lookDirection2);
			if (this.method_0(player, gclass2, posibleExecuter))
			{
				gclass2.AddPossibleExecutors(posibleExecuter);
			}
		}
	}

	// Token: 0x06002422 RID: 9250 RVA: 0x00307E44 File Offset: 0x00306044
	public void TryActivateGoToCheckRequest(IPlayer player, BotOwner posibleExecuter)
	{
		if (posibleExecuter.Memory.LastEnemy != null)
		{
			Vector3 enemyLastPosition = posibleExecuter.Memory.LastEnemy.EnemyLastPosition;
			if (posibleExecuter.BotRequestController.TryStopCurrent(Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(player.ProfileId), true))
			{
				GClass593 gclass = new GClass593(Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(player.ProfileId), enemyLastPosition, null, null);
				if (this.method_0(player, gclass, posibleExecuter))
				{
					gclass.AddPossibleExecutors(posibleExecuter);
					return;
				}
				posibleExecuter.BotRequestController.TrySayNegative(player, gclass.BotRequestType);
			}
		}
	}

	// Token: 0x06002423 RID: 9251 RVA: 0x0018F066 File Offset: 0x0018D266
	public void RemoveRequest(BotRequest botRequest)
	{
		this.ListOfRequests.Remove(botRequest);
	}

	// Token: 0x06002424 RID: 9252 RVA: 0x00307ECC File Offset: 0x003060CC
	public bool TryActivateThrowGrenadeRequest(IPlayer requester, Player targetToThrow, bool onlyCached = false, Action callbackFinish = null)
	{
		GClass600 gclass = new GClass600(Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(requester.ProfileId), targetToThrow, onlyCached, callbackFinish);
		return gclass.CanRequest(Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(requester.ProfileId)) && requester.AIData.AskRequests.TryAdd(gclass, this);
	}

	// Token: 0x06002425 RID: 9253 RVA: 0x00307F20 File Offset: 0x00306120
	public bool TryActivateWait(IPlayer player, BotOwner posibleExecuter)
	{
		Player alivePlayerByProfileID = Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(player.ProfileId);
		if (posibleExecuter.BotRequestController.TryStopCurrent(alivePlayerByProfileID.GetPlayer, true))
		{
			Class281 @class = new Class281(alivePlayerByProfileID.GetPlayer);
			if (@class.CanRequest(alivePlayerByProfileID.GetPlayer))
			{
				@class.AddPossibleExecutors(posibleExecuter);
				return alivePlayerByProfileID.AIData.AskRequests.TryAdd(@class, this);
			}
		}
		return false;
	}

	// Token: 0x06002426 RID: 9254 RVA: 0x00307F88 File Offset: 0x00306188
	public bool TryActivateOpenDoorRequest(IPlayer requester, Door door, Action completeCallback)
	{
		GClass596 gclass = new GClass596(door, Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(requester.ProfileId), completeCallback);
		return gclass.CanRequest(Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(requester.ProfileId)) && requester.AIData.AskRequests.TryAdd(gclass, this);
	}

	// Token: 0x06002427 RID: 9255 RVA: 0x00307FDC File Offset: 0x003061DC
	public bool TryActivateThrowGrenadePlaceRequest(IPlayer requester, Player targetToThrow, Action callbackFinish = null)
	{
		if (targetToThrow.AIData.PlaceInfo == null)
		{
			return false;
		}
		ThrowGrenadePlace throwGrenadePlace = targetToThrow.AIData.PlaceInfo.GrenadePlaces.RandomElement<ThrowGrenadePlace>();
		GClass596 gclass = null;
		if (throwGrenadePlace != null && throwGrenadePlace.HaveDoor && throwGrenadePlace.Door.DoorState != EDoorState.Open)
		{
			gclass = new GClass596(throwGrenadePlace.Door, Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(requester.ProfileId), null);
			if (!requester.AIData.AskRequests.TryAdd(gclass, this))
			{
				return false;
			}
		}
		GClass599 gclass2 = new GClass599(Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(requester.ProfileId), throwGrenadePlace, gclass, callbackFinish);
		return gclass2.CanRequest(Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(requester.ProfileId)) && requester.AIData.AskRequests.TryAdd(gclass2, this);
	}

	// Token: 0x06002428 RID: 9256 RVA: 0x003080B0 File Offset: 0x003062B0
	public bool method_0(IPlayer player, BotRequest request, BotOwner posibleExecuter)
	{
		return !posibleExecuter.ArtilleryDangerPlace.ShallRunAway() && !posibleExecuter.BewareGrenade.ShallRunAway() && !posibleExecuter.DangerPointsData.IsPanic && (posibleExecuter.BotRequestController.CurRequest == null && posibleExecuter.AIData.AskRequests.RequestsCount == 0) && (posibleExecuter.BotRequestController.IsAvailableByTime(request.BotRequestType) & player.AIData.AskRequests.TryAdd(request, this));
	}

	// Token: 0x04001985 RID: 6533
	[NonSerialized]
	public List<BotRequest> ListOfRequests = new List<BotRequest>();

	// Token: 0x04001986 RID: 6534
	[NonSerialized]
	public BotsGroup BotGroup;

	// Token: 0x020022D4 RID: 8916
	[CompilerGenerated]
	[Serializable]
	public class Class268
	{
		// Token: 0x06010F2C RID: 69420 RVA: 0x002305BD File Offset: 0x0022E7BD
		public void method_0()
		{
		}

		// Token: 0x0400D1C7 RID: 53703
		public static readonly BotGroupRequestController.Class268 class268_0 = new BotGroupRequestController.Class268();

		// Token: 0x0400D1C8 RID: 53704
		public static Action action_0;
	}

	// Token: 0x020022D5 RID: 8917
	[CompilerGenerated]
	[Serializable]
	public class Class269<T> where T : BotRequest
	{
		// Token: 0x06010F2F RID: 69423 RVA: 0x002305D3 File Offset: 0x0022E7D3
		public bool method_0(BotRequest x)
		{
			return x is T;
		}

		// Token: 0x0400D1C9 RID: 53705
		public static readonly BotGroupRequestController.Class269<T> class269_0 = new BotGroupRequestController.Class269<T>();

		// Token: 0x0400D1CA RID: 53706
		public static Func<BotRequest, bool> func_0;
	}

	// Token: 0x020022D6 RID: 8918
	[CompilerGenerated]
	public class Class270
	{
		// Token: 0x06010F31 RID: 69425 RVA: 0x002305E6 File Offset: 0x0022E7E6
		public bool method_0(BotRequest x)
		{
			return x.Requester == this.requester;
		}

		// Token: 0x0400D1CB RID: 53707
		public Player requester;
	}
}
