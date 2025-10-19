using System;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x020002A8 RID: 680
public class BotReceiver : GClass429
{
	// Token: 0x060012AF RID: 4783 RVA: 0x002B397C File Offset: 0x002B1B7C
	public static bool CanReceiveFromPoint(Vector3 p, Vector3 from, Vector3 dir, float cos)
	{
		Vector3 vector = p - from;
		return !(dir == Vector3.zero) && !(vector == Vector3.zero) && GClass855.IsAngLessNormalized(dir, GClass855.NormalizeFastSelf(vector), cos);
	}

	// Token: 0x060012B0 RID: 4784 RVA: 0x00182352 File Offset: 0x00180552
	public BotReceiver(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x060012B1 RID: 4785 RVA: 0x002B39BC File Offset: 0x002B1BBC
	public void Init()
	{
		Singleton<BotEventHandler>.Instance.OnQETilt += this.method_4;
		Singleton<BotEventHandler>.Instance.OnGestusShow += this.method_6;
		Singleton<BotEventHandler>.Instance.OnPhraseSay += this.method_0;
		Singleton<BotEventHandler>.Instance.OnHardAimDelegate += this.method_3;
		EPhraseTrigger[] array = (EPhraseTrigger[])Enum.GetValues(typeof(EPhraseTrigger));
	}

	// Token: 0x060012B2 RID: 4786 RVA: 0x002B3A38 File Offset: 0x002B1C38
	public void method_0(BotEventHandler.GClass692 info)
	{
		if (!this.method_5(info.PlayerRequester))
		{
			return;
		}
		float num;
		if (this.NextPossibleUse.TryGet(info.PlayerRequester.Id, info.phrase, out num) && num > Time.time)
		{
			return;
		}
		bool flag;
		if (this.ForeverBlock.TryGet(info.PlayerRequester.Id, info.phrase, out flag) && flag)
		{
			return;
		}
		EPhraseTrigger phrase = info.phrase;
		float num2;
		if (phrase <= EPhraseTrigger.Silence)
		{
			if (phrase == EPhraseTrigger.FollowMe || phrase == EPhraseTrigger.Stop)
			{
				goto IL_95;
			}
			if (phrase != EPhraseTrigger.Silence)
			{
				return;
			}
		}
		else
		{
			if (phrase == EPhraseTrigger.Spreadout)
			{
				num2 = 625f;
				goto IL_A3;
			}
			if (phrase == EPhraseTrigger.GetInCover)
			{
				goto IL_95;
			}
			if (phrase != EPhraseTrigger.NeedHelp)
			{
				return;
			}
		}
		num2 = 10000f;
		goto IL_A3;
		IL_95:
		num2 = 100f;
		IL_A3:
		if ((this.BotOwner_0.Position - info.PlayerRequester.Transform.position).sqrMagnitude > num2)
		{
			return;
		}
		phrase = info.phrase;
		if (phrase <= EPhraseTrigger.Silence)
		{
			if (phrase == EPhraseTrigger.FollowMe)
			{
				if (this.method_2(info))
				{
					this.BotOwner_0.BotsGroup.RequestsController.TryAskFollowMeRequest(info.PlayerRequester, this.BotOwner_0);
				}
				this.NextPossibleUse.Set(info.PlayerRequester.Id, info.phrase, Time.time + 120f);
				return;
			}
			if (phrase == EPhraseTrigger.Stop)
			{
				if (this.method_2(info))
				{
					this.BotOwner_0.BotsGroup.RequestsController.TryActivateWait(info.PlayerRequester, this.BotOwner_0);
				}
				else
				{
					GClass426 request = new GClass426(info.PlayerRequester, new EInteraction?(EInteraction.GetOffGesture), new GClass425(EInteraction.GetOffGesture));
					this.BotOwner_0.Gesture.TryAddRequest(request, false, true);
					this.ForeverBlock.Set(info.PlayerRequester.Id, info.phrase, true);
				}
				this.NextPossibleUse.Set(info.PlayerRequester.Id, info.phrase, Time.time + 120f);
				return;
			}
			if (phrase == EPhraseTrigger.Silence)
			{
				if (this.method_2(info))
				{
					this.method_1(info, 15f, 30f);
					this.BotOwner_0.BotTalk.SetSilence(30f);
				}
				this.NextPossibleUse.Set(info.PlayerRequester.Id, info.phrase, Time.time + 120f);
				return;
			}
		}
		else
		{
			if (phrase == EPhraseTrigger.Spreadout)
			{
				if (this.method_2(info))
				{
					this.method_1(info, 10f, 30f);
				}
				this.NextPossibleUse.Set(info.PlayerRequester.Id, info.phrase, Time.time + 120f);
				return;
			}
			if (phrase == EPhraseTrigger.GetInCover)
			{
				if (this.method_2(info))
				{
					this.method_1(info, 5f, 30f);
				}
				else
				{
					GClass426 request2 = new GClass426(info.PlayerRequester, new EInteraction?(EInteraction.GetOffGesture), new GClass425(EInteraction.GetOffGesture));
					this.BotOwner_0.Gesture.TryAddRequest(request2, false, true);
					this.ForeverBlock.Set(info.PlayerRequester.Id, info.phrase, true);
				}
				this.NextPossibleUse.Set(info.PlayerRequester.Id, info.phrase, Time.time + 120f);
				return;
			}
			if (phrase == EPhraseTrigger.NeedHelp)
			{
				if (this.method_2(info))
				{
					this.method_1(info, 15f, 30f);
				}
				this.NextPossibleUse.Set(info.PlayerRequester.Id, info.phrase, Time.time + 120f);
				return;
			}
		}
		this.NextPossibleUse.Set(info.PlayerRequester.Id, info.phrase, Time.time + 120f);
	}

	// Token: 0x060012B3 RID: 4787 RVA: 0x002B3DD0 File Offset: 0x002B1FD0
	public void method_1(BotEventHandler.GClass692 info, float distToCenter, float period)
	{
		int num = info.UsedTimes;
		if (GClass369.BaseDirections.Count <= num)
		{
			int num2 = num / GClass369.BaseDirections.Count;
			num = Mathf.Clamp(num - num2 * GClass369.BaseDirections.Count, 0, info.UsedTimes - 1);
		}
		Vector3 value = GClass369.BaseDirections[num] * distToCenter + info.PlayerRequester.Position;
		this.BotOwner_0.BotsGroup.RequestsController.TryActivateGetInCover(info.PlayerRequester, this.BotOwner_0, new Vector3?(value), period);
	}

	// Token: 0x060012B4 RID: 4788 RVA: 0x002B3E68 File Offset: 0x002B2068
	public bool method_2(BotEventHandler.GClass692 info)
	{
		if (this.BotOwner_0.Settings.FileSettings.Mind.REACT_ADD_DRUNK_ENEMY)
		{
			return info.PlayerRequester.AIData.IsDrunk;
		}
		if (info.CalcChanceByLoyalty())
		{
			info.UsedTimes++;
			return true;
		}
		return false;
	}

	// Token: 0x060012B5 RID: 4789 RVA: 0x00182371 File Offset: 0x00180571
	public void method_3(IPlayer player, bool status)
	{
		if (!this.method_5(player))
		{
			return;
		}
		if (status)
		{
			this.BotOwner_0.PeaceHardAim.TryAddRequest(player);
		}
	}

	// Token: 0x060012B6 RID: 4790 RVA: 0x00182391 File Offset: 0x00180591
	public void method_4(IPlayer player)
	{
		if (!this.method_5(player))
		{
			return;
		}
		this.BotOwner_0.FriendlyTilt.TryAddRequest(player);
	}

	// Token: 0x060012B7 RID: 4791 RVA: 0x002B3EC0 File Offset: 0x002B20C0
	public bool method_5(IPlayer player)
	{
		if (player.AIData == null)
		{
			return false;
		}
		if (player.AIData.IsAI)
		{
			return false;
		}
		if (this.BotOwner_0.BotsGroup.IsEnemy(player))
		{
			return false;
		}
		if (Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(player.ProfileId) == this.BotOwner_0.GetPlayer)
		{
			return false;
		}
		if (this.BotOwner_0.Settings.FileSettings.Mind.REACT_ADD_DRUNK_ENEMY)
		{
			return player.AIData.IsDrunk;
		}
		return (this.BotOwner_0.Settings.FileSettings.Mind.CAN_RECEIVE_PLAYER_REQUESTS_SAVAGE && player.Side == EPlayerSide.Savage) || (this.BotOwner_0.Settings.FileSettings.Mind.CAN_RECEIVE_PLAYER_REQUESTS_BEAR && player.Side == EPlayerSide.Bear) || (this.BotOwner_0.Settings.FileSettings.Mind.CAN_RECEIVE_PLAYER_REQUESTS_USEC && player.Side == EPlayerSide.Usec);
	}

	// Token: 0x060012B8 RID: 4792 RVA: 0x002B3FC4 File Offset: 0x002B21C4
	public void method_6(GClass532 data)
	{
		IPlayer player = data.Player;
		EInteraction gesture = data.Gesture;
		if (!this.method_5(player))
		{
			return;
		}
		bool flag = false;
		if (this.BotOwner_0.BotFollower.HaveBoss && this.BotOwner_0.BotFollower.BossToFollow.IsMe(player))
		{
			flag = true;
		}
		if (!flag && (this.BotOwner_0.Position - player.Transform.position).sqrMagnitude > LocalBotSettingsProviderClass.Core.GESTUS_DIST_ANSWERS_SQRT)
		{
			return;
		}
		if (gesture == EInteraction.HoldGesture && this.BotOwner_0.BotRequestController.TryStopCurrent(Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(player.ProfileId), true))
		{
			return;
		}
		if (gesture != EInteraction.ThereGesture)
		{
			if (gesture != EInteraction.ComeWithMeGesture)
			{
				GClass426 request = new GClass426(player, new EInteraction?(gesture), GClass425.Create(gesture));
				this.BotOwner_0.Gesture.TryAddRequest(request, false, true);
				return;
			}
			this.BotOwner_0.BotsGroup.RequestsController.TryAskFollowMeRequest(player, this.BotOwner_0);
			return;
		}
		else
		{
			if (flag)
			{
				this.BotOwner_0.BotsGroup.RequestsController.TryActivateSuppressionRequest(player, this.BotOwner_0);
				return;
			}
			this.method_8(player);
			return;
		}
	}

	// Token: 0x060012B9 RID: 4793 RVA: 0x002B40E8 File Offset: 0x002B22E8
	public bool method_7(bool comandFromMyBoss, bool addVal)
	{
		if (comandFromMyBoss)
		{
			BotOwner firstFollower = this.BotOwner_0.BotFollower.BossToFollow.GetFirstFollower(addVal);
			if (firstFollower != null && firstFollower == this.BotOwner_0)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060012BA RID: 4794 RVA: 0x002B412C File Offset: 0x002B232C
	public void method_8(IPlayer player)
	{
		if (this.BotOwner_0.Memory.GoalEnemy == null)
		{
			this.BotOwner_0.BotsGroup.RequestsController.TryAskHoldRequest(player, this.BotOwner_0);
			return;
		}
		this.BotOwner_0.BotsGroup.RequestsController.TryActivateSuppressionRequest(player, this.BotOwner_0);
	}

	// Token: 0x060012BB RID: 4795 RVA: 0x002B4184 File Offset: 0x002B2384
	public void Dispose()
	{
		Singleton<BotEventHandler>.Instance.OnHardAimDelegate -= this.method_3;
		Singleton<BotEventHandler>.Instance.OnQETilt -= this.method_4;
		Singleton<BotEventHandler>.Instance.OnGestusShow -= this.method_6;
		Singleton<BotEventHandler>.Instance.OnPhraseSay -= this.method_0;
	}

	// Token: 0x04000E9A RID: 3738
	[NonSerialized]
	public const float BIG_SDIST = 10000f;

	// Token: 0x04000E9B RID: 3739
	[NonSerialized]
	public const float DELAY_FollowMe = 120f;

	// Token: 0x04000E9C RID: 3740
	[NonSerialized]
	public const float DELAY_GetInCover = 120f;

	// Token: 0x04000E9D RID: 3741
	[NonSerialized]
	public const float DELAY_NeedHelp = 120f;

	// Token: 0x04000E9E RID: 3742
	[NonSerialized]
	public const float DELAY_Silence = 120f;

	// Token: 0x04000E9F RID: 3743
	[NonSerialized]
	public const float DELAY_Spreadout = 120f;

	// Token: 0x04000EA0 RID: 3744
	[NonSerialized]
	public const float DELAY_Stop = 120f;

	// Token: 0x04000EA1 RID: 3745
	[NonSerialized]
	public const float MED_SDIST = 625f;

	// Token: 0x04000EA2 RID: 3746
	[NonSerialized]
	public const float SMALL_SDIST = 100f;

	// Token: 0x04000EA3 RID: 3747
	[NonSerialized]
	public const float STANDART_DELAY = 120f;

	// Token: 0x04000EA4 RID: 3748
	[NonSerialized]
	public const float TALK_DELAY = 30f;

	// Token: 0x04000EA5 RID: 3749
	[NonSerialized]
	public GClass624<int, EPhraseTrigger, float> NextPossibleUse = new GClass624<int, EPhraseTrigger, float>();

	// Token: 0x04000EA6 RID: 3750
	[NonSerialized]
	public GClass624<int, EPhraseTrigger, bool> ForeverBlock = new GClass624<int, EPhraseTrigger, bool>();
}
