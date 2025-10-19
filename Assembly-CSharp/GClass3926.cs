using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using ChatShared;
using Comfort.Common;
using EFT;
using EFT.Communications;
using EFT.UI;
using TMPro;
using UnityEngine;

// Token: 0x02001FE1 RID: 8161
public abstract class GClass3926<T> : IMatchmakerPlayersController where T : IRaidSettings<T>
{
	// Token: 0x170029F4 RID: 10740
	// (get) Token: 0x0600FBC3 RID: 64451
	public abstract bool SupportsLookingForGroup { get; }

	// Token: 0x1400041F RID: 1055
	// (add) Token: 0x0600FBC4 RID: 64452 RVA: 0x005FD114 File Offset: 0x005FB314
	// (remove) Token: 0x0600FBC5 RID: 64453 RVA: 0x005FD14C File Offset: 0x005FB34C
	public event Action OnGroupCreated
	{
		[CompilerGenerated]
		add
		{
			Action action = this.Action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.Action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.Action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.Action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000420 RID: 1056
	// (add) Token: 0x0600FBC6 RID: 64454 RVA: 0x005FD184 File Offset: 0x005FB384
	// (remove) Token: 0x0600FBC7 RID: 64455 RVA: 0x005FD1BC File Offset: 0x005FB3BC
	public event Action OnGroupRemoved
	{
		[CompilerGenerated]
		add
		{
			Action action = this.Action_1;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.Action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.Action_1;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.Action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000421 RID: 1057
	// (add) Token: 0x0600FBC8 RID: 64456 RVA: 0x005FD1F4 File Offset: 0x005FB3F4
	// (remove) Token: 0x0600FBC9 RID: 64457 RVA: 0x005FD22C File Offset: 0x005FB42C
	public event Action OnGroupStatusChanged
	{
		[CompilerGenerated]
		add
		{
			Action action = this.Action_2;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.Action_2, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.Action_2;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.Action_2, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000422 RID: 1058
	// (add) Token: 0x0600FBCA RID: 64458 RVA: 0x005FD264 File Offset: 0x005FB464
	// (remove) Token: 0x0600FBCB RID: 64459 RVA: 0x005FD29C File Offset: 0x005FB49C
	public event Action<bool> OnLimitedServersAvailability
	{
		[CompilerGenerated]
		add
		{
			Action<bool> action = this.Action_3;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.Action_3, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<bool> action = this.Action_3;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.Action_3, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000423 RID: 1059
	// (add) Token: 0x0600FBCC RID: 64460 RVA: 0x005FD2D4 File Offset: 0x005FB4D4
	// (remove) Token: 0x0600FBCD RID: 64461 RVA: 0x005FD30C File Offset: 0x005FB50C
	public event Action OnActiveInviteCancelled
	{
		[CompilerGenerated]
		add
		{
			Action action = this.Action_4;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.Action_4, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.Action_4;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.Action_4, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000424 RID: 1060
	// (add) Token: 0x0600FBCE RID: 64462 RVA: 0x005FD344 File Offset: 0x005FB544
	// (remove) Token: 0x0600FBCF RID: 64463 RVA: 0x005FD37C File Offset: 0x005FB57C
	public event Action OnInviteAccepted
	{
		[CompilerGenerated]
		add
		{
			Action action = this.Action_5;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.Action_5, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.Action_5;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.Action_5, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000425 RID: 1061
	// (add) Token: 0x0600FBD0 RID: 64464 RVA: 0x005FD3B4 File Offset: 0x005FB5B4
	// (remove) Token: 0x0600FBD1 RID: 64465 RVA: 0x005FD3EC File Offset: 0x005FB5EC
	public event Action<GClass1413> OnInviteReceived
	{
		[CompilerGenerated]
		add
		{
			Action<GClass1413> action = this.Action_6;
			Action<GClass1413> action2;
			do
			{
				action2 = action;
				Action<GClass1413> value2 = (Action<GClass1413>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<GClass1413>>(ref this.Action_6, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<GClass1413> action = this.Action_6;
			Action<GClass1413> action2;
			do
			{
				action2 = action;
				Action<GClass1413> value2 = (Action<GClass1413>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<GClass1413>>(ref this.Action_6, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000426 RID: 1062
	// (add) Token: 0x0600FBD2 RID: 64466 RVA: 0x005FD424 File Offset: 0x005FB624
	// (remove) Token: 0x0600FBD3 RID: 64467 RVA: 0x005FD45C File Offset: 0x005FB65C
	public event Action OnInviteInRaidAccepted
	{
		[CompilerGenerated]
		add
		{
			Action action = this.Action_7;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.Action_7, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.Action_7;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.Action_7, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000427 RID: 1063
	// (add) Token: 0x0600FBD4 RID: 64468 RVA: 0x005FD494 File Offset: 0x005FB694
	// (remove) Token: 0x0600FBD5 RID: 64469 RVA: 0x005FD4CC File Offset: 0x005FB6CC
	public event Action OnInviteInRaidShow
	{
		[CompilerGenerated]
		add
		{
			Action action = this.Action_8;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.Action_8, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.Action_8;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.Action_8, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000428 RID: 1064
	// (add) Token: 0x0600FBD6 RID: 64470 RVA: 0x005FD504 File Offset: 0x005FB704
	// (remove) Token: 0x0600FBD7 RID: 64471 RVA: 0x005FD53C File Offset: 0x005FB73C
	public event Action<EMatchingType> OnMatchingTypeUpdate
	{
		[CompilerGenerated]
		add
		{
			Action<EMatchingType> action = this.Action_9;
			Action<EMatchingType> action2;
			do
			{
				action2 = action;
				Action<EMatchingType> value2 = (Action<EMatchingType>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<EMatchingType>>(ref this.Action_9, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<EMatchingType> action = this.Action_9;
			Action<EMatchingType> action2;
			do
			{
				action2 = action;
				Action<EMatchingType> value2 = (Action<EMatchingType>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<EMatchingType>>(ref this.Action_9, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000429 RID: 1065
	// (add) Token: 0x0600FBD8 RID: 64472 RVA: 0x005FD574 File Offset: 0x005FB774
	// (remove) Token: 0x0600FBD9 RID: 64473 RVA: 0x005FD5AC File Offset: 0x005FB7AC
	public event Action<EMatchingStatus> OnMatchingAvailabilityChanged
	{
		[CompilerGenerated]
		add
		{
			Action<EMatchingStatus> action = this.Action_10;
			Action<EMatchingStatus> action2;
			do
			{
				action2 = action;
				Action<EMatchingStatus> value2 = (Action<EMatchingStatus>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<EMatchingStatus>>(ref this.Action_10, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<EMatchingStatus> action = this.Action_10;
			Action<EMatchingStatus> action2;
			do
			{
				action2 = action;
				Action<EMatchingStatus> value2 = (Action<EMatchingStatus>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<EMatchingStatus>>(ref this.Action_10, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400042A RID: 1066
	// (add) Token: 0x0600FBDA RID: 64474 RVA: 0x005FD5E4 File Offset: 0x005FB7E4
	// (remove) Token: 0x0600FBDB RID: 64475 RVA: 0x005FD61C File Offset: 0x005FB81C
	public event Action<bool> OnLookingForGroupStatusChanged
	{
		[CompilerGenerated]
		add
		{
			Action<bool> action = this.Action_11;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.Action_11, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<bool> action = this.Action_11;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.Action_11, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400042B RID: 1067
	// (add) Token: 0x0600FBDC RID: 64476 RVA: 0x005FD654 File Offset: 0x005FB854
	// (remove) Token: 0x0600FBDD RID: 64477 RVA: 0x005FD68C File Offset: 0x005FB88C
	public event Action<GroupPlayerViewModelClass, Vector2> OnPlayerContextRequest
	{
		[CompilerGenerated]
		add
		{
			Action<GroupPlayerViewModelClass, Vector2> action = this.Action_12;
			Action<GroupPlayerViewModelClass, Vector2> action2;
			do
			{
				action2 = action;
				Action<GroupPlayerViewModelClass, Vector2> value2 = (Action<GroupPlayerViewModelClass, Vector2>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<GroupPlayerViewModelClass, Vector2>>(ref this.Action_12, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<GroupPlayerViewModelClass, Vector2> action = this.Action_12;
			Action<GroupPlayerViewModelClass, Vector2> action2;
			do
			{
				action2 = action;
				Action<GroupPlayerViewModelClass, Vector2> value2 = (Action<GroupPlayerViewModelClass, Vector2>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<GroupPlayerViewModelClass, Vector2>>(ref this.Action_12, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400042C RID: 1068
	// (add) Token: 0x0600FBDE RID: 64478 RVA: 0x005FD6C4 File Offset: 0x005FB8C4
	// (remove) Token: 0x0600FBDF RID: 64479 RVA: 0x005FD6FC File Offset: 0x005FB8FC
	public event Action<GroupPlayerViewModelClass, bool> OnRaidReadyStatusChanged
	{
		[CompilerGenerated]
		add
		{
			Action<GroupPlayerViewModelClass, bool> action = this.Action_13;
			Action<GroupPlayerViewModelClass, bool> action2;
			do
			{
				action2 = action;
				Action<GroupPlayerViewModelClass, bool> value2 = (Action<GroupPlayerViewModelClass, bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<GroupPlayerViewModelClass, bool>>(ref this.Action_13, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<GroupPlayerViewModelClass, bool> action = this.Action_13;
			Action<GroupPlayerViewModelClass, bool> action2;
			do
			{
				action2 = action;
				Action<GroupPlayerViewModelClass, bool> value2 = (Action<GroupPlayerViewModelClass, bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<GroupPlayerViewModelClass, bool>>(ref this.Action_13, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400042D RID: 1069
	// (add) Token: 0x0600FBE0 RID: 64480 RVA: 0x005FD734 File Offset: 0x005FB934
	// (remove) Token: 0x0600FBE1 RID: 64481 RVA: 0x005FD76C File Offset: 0x005FB96C
	public event Action OnInviteInRaidReceived
	{
		[CompilerGenerated]
		add
		{
			Action action = this.Action_14;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.Action_14, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.Action_14;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.Action_14, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400042E RID: 1070
	// (add) Token: 0x0600FBE2 RID: 64482 RVA: 0x005FD7A4 File Offset: 0x005FB9A4
	// (remove) Token: 0x0600FBE3 RID: 64483 RVA: 0x005FD7DC File Offset: 0x005FB9DC
	public event Action OnPreTransferLeadership
	{
		[CompilerGenerated]
		add
		{
			Action action = this.Action_15;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.Action_15, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.Action_15;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.Action_15, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400042F RID: 1071
	// (add) Token: 0x0600FBE4 RID: 64484 RVA: 0x005FD814 File Offset: 0x005FBA14
	// (remove) Token: 0x0600FBE5 RID: 64485 RVA: 0x005FD84C File Offset: 0x005FBA4C
	public event Action OnMatchingAbortReceived
	{
		[CompilerGenerated]
		add
		{
			Action action = this.Action_16;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.Action_16, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.Action_16;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.Action_16, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x170029F5 RID: 10741
	// (get) Token: 0x0600FBE6 RID: 64486 RVA: 0x0022237E File Offset: 0x0022057E
	public GClass1628<GClass1413> SentInvites { get; }

	// Token: 0x170029F6 RID: 10742
	// (get) Token: 0x0600FBE7 RID: 64487 RVA: 0x00222386 File Offset: 0x00220586
	// (set) Token: 0x0600FBE8 RID: 64488 RVA: 0x0022238E File Offset: 0x0022058E
	public bool IsSearchingForGame
	{
		get
		{
			return this.Bool_4;
		}
		set
		{
			this.Bool_4 = value;
		}
	}

	// Token: 0x170029F7 RID: 10743
	// (get) Token: 0x0600FBE9 RID: 64489 RVA: 0x00222397 File Offset: 0x00220597
	// (set) Token: 0x0600FBEA RID: 64490 RVA: 0x0022239F File Offset: 0x0022059F
	public DateTime MatchingStartTime { get; set; }

	// Token: 0x170029F8 RID: 10744
	// (get) Token: 0x0600FBEB RID: 64491 RVA: 0x002223A8 File Offset: 0x002205A8
	public BindableStateClass<GClass3928> GroupState { get; }

	// Token: 0x170029F9 RID: 10745
	// (get) Token: 0x0600FBEC RID: 64492 RVA: 0x002223B0 File Offset: 0x002205B0
	public GClass1630<GroupPlayerViewModelClass> RaidReadyPlayers { get; }

	// Token: 0x170029FA RID: 10746
	// (get) Token: 0x0600FBED RID: 64493 RVA: 0x002223B8 File Offset: 0x002205B8
	public GClass1628<GroupPlayerViewModelClass> GroupPlayers { get; }

	// Token: 0x170029FB RID: 10747
	// (get) Token: 0x0600FBEE RID: 64494 RVA: 0x002223C0 File Offset: 0x002205C0
	// (set) Token: 0x0600FBEF RID: 64495 RVA: 0x002223C8 File Offset: 0x002205C8
	public bool Initialized { get; set; }

	// Token: 0x170029FC RID: 10748
	// (get) Token: 0x0600FBF0 RID: 64496 RVA: 0x002223D1 File Offset: 0x002205D1
	public BindableStateClass<bool> LeaderRaidReadyState { get; }

	// Token: 0x170029FD RID: 10749
	// (get) Token: 0x0600FBF1 RID: 64497 RVA: 0x005FD884 File Offset: 0x005FBA84
	public bool LeaderRaidReadyStatus
	{
		get
		{
			GClass3928 group = this.Group;
			bool? flag;
			if (group == null)
			{
				flag = null;
			}
			else
			{
				BindableStateClass<GroupPlayerViewModelClass> owner = group.Owner;
				if (owner == null)
				{
					flag = null;
				}
				else
				{
					GroupPlayerViewModelClass value = owner.Value;
					flag = ((value != null) ? new bool?(value.IsReady) : null);
				}
			}
			bool? flag2 = flag;
			return flag2.GetValueOrDefault();
		}
	}

	// Token: 0x170029FE RID: 10750
	// (get) Token: 0x0600FBF2 RID: 64498 RVA: 0x002223D9 File Offset: 0x002205D9
	public int TotalReadyGroupPlayers
	{
		get
		{
			return this.GroupPlayers.Count(new Func<GroupPlayerViewModelClass, bool>(GClass3926<T>.Class3277.class3277_0.method_0));
		}
	}

	// Token: 0x170029FF RID: 10751
	// (get) Token: 0x0600FBF3 RID: 64499 RVA: 0x005FD8E0 File Offset: 0x005FBAE0
	public bool LookingForGroupBlocked
	{
		get
		{
			if (!GClass3926<T>.Bool_0)
			{
				T gparam_ = this.Gparam_1;
				if (!gparam_.Local)
				{
					return !this.SupportsLookingForGroup;
				}
			}
			return true;
		}
	}

	// Token: 0x17002A00 RID: 10752
	// (get) Token: 0x0600FBF4 RID: 64500 RVA: 0x005FD918 File Offset: 0x005FBB18
	public bool IsLocalGame
	{
		get
		{
			T gparam_ = this.Gparam_1;
			return gparam_.Local;
		}
	}

	// Token: 0x17002A01 RID: 10753
	// (get) Token: 0x0600FBF5 RID: 64501 RVA: 0x00222405 File Offset: 0x00220605
	// (set) Token: 0x0600FBF6 RID: 64502 RVA: 0x005FD93C File Offset: 0x005FBB3C
	public GClass3928 Group
	{
		get
		{
			return this.Gclass3928_0;
		}
		set
		{
			if (this.Gclass3928_0 == value)
			{
				return;
			}
			this.Gclass3928_0 = value;
			this.GroupState.Value = this.Gclass3928_0;
			if (this.Gclass3928_0 != null)
			{
				Action action_ = this.Action_0;
				if (action_ == null)
				{
					return;
				}
				action_();
				return;
			}
			else
			{
				Action action_2 = this.Action_1;
				if (action_2 == null)
				{
					return;
				}
				action_2();
				return;
			}
		}
	}

	// Token: 0x17002A02 RID: 10754
	// (get) Token: 0x0600FBF7 RID: 64503 RVA: 0x0022240D File Offset: 0x0022060D
	// (set) Token: 0x0600FBF8 RID: 64504 RVA: 0x00222415 File Offset: 0x00220615
	public bool LimitedServersAvailability
	{
		get
		{
			return this.Bool_5;
		}
		set
		{
			if (this.Bool_5 == value)
			{
				return;
			}
			this.Bool_5 = value;
			Action<bool> action_ = this.Action_3;
			if (action_ == null)
			{
				return;
			}
			action_(this.Bool_5);
		}
	}

	// Token: 0x17002A03 RID: 10755
	// (get) Token: 0x0600FBF9 RID: 64505 RVA: 0x0022243E File Offset: 0x0022063E
	// (set) Token: 0x0600FBFA RID: 64506 RVA: 0x00222446 File Offset: 0x00220646
	public EMatchingStatus MatchingStatus
	{
		get
		{
			return this.EmatchingStatus_0;
		}
		set
		{
			if (this.EmatchingStatus_0 == value)
			{
				return;
			}
			this.EmatchingStatus_0 = value;
			Action<EMatchingStatus> action_ = this.Action_10;
			if (action_ == null)
			{
				return;
			}
			action_(this.EmatchingStatus_0);
		}
	}

	// Token: 0x17002A04 RID: 10756
	// (get) Token: 0x0600FBFB RID: 64507 RVA: 0x0022246F File Offset: 0x0022066F
	// (set) Token: 0x0600FBFC RID: 64508 RVA: 0x00222477 File Offset: 0x00220677
	public bool IsLookingForGroup
	{
		get
		{
			return this.Bool_1;
		}
		set
		{
			this.Bool_1 = value;
			Action<bool> action_ = this.Action_11;
			if (action_ == null)
			{
				return;
			}
			action_(this.Bool_1);
		}
	}

	// Token: 0x17002A05 RID: 10757
	// (get) Token: 0x0600FBFD RID: 64509 RVA: 0x00222496 File Offset: 0x00220696
	public EMatchingType CurrentProfileMatchingStatus
	{
		get
		{
			return this.GetMatchingType(this.String_0);
		}
	}

	// Token: 0x17002A06 RID: 10758
	// (get) Token: 0x0600FBFE RID: 64510 RVA: 0x002224A4 File Offset: 0x002206A4
	// (set) Token: 0x0600FBFF RID: 64511 RVA: 0x002224AC File Offset: 0x002206AC
	public bool Disposed { get; set; }

	// Token: 0x17002A07 RID: 10759
	// (get) Token: 0x0600FC00 RID: 64512 RVA: 0x002224B5 File Offset: 0x002206B5
	public bool IsMeInGroup
	{
		get
		{
			return this.Group != null && this.GroupPlayers.Count > 1;
		}
	}

	// Token: 0x17002A08 RID: 10760
	// (get) Token: 0x0600FC01 RID: 64513 RVA: 0x002224CF File Offset: 0x002206CF
	public string GroupId
	{
		get
		{
			GClass3928 group = this.Group;
			string result;
			if (group != null)
			{
				if ((result = group.Id) != null)
				{
					return result;
				}
			}
			result = string.Empty;
			return result;
		}
	}

	// Token: 0x17002A09 RID: 10761
	// (get) Token: 0x0600FC02 RID: 64514 RVA: 0x002224EC File Offset: 0x002206EC
	public bool IsOwner
	{
		get
		{
			GClass3928 group = this.Group;
			string a;
			if (group == null)
			{
				a = null;
			}
			else
			{
				GroupPlayerViewModelClass value = group.Owner.Value;
				a = ((value != null) ? value.AccountId : null);
			}
			return a == this.CurrentPlayer.AccountId;
		}
	}

	// Token: 0x17002A0A RID: 10762
	// (get) Token: 0x0600FC03 RID: 64515 RVA: 0x00222521 File Offset: 0x00220721
	public bool IsLeader
	{
		get
		{
			return this.CurrentProfileMatchingStatus == EMatchingType.GroupLeader;
		}
	}

	// Token: 0x17002A0B RID: 10763
	// (get) Token: 0x0600FC04 RID: 64516 RVA: 0x005FD994 File Offset: 0x005FBB94
	public bool CanShowGroupPreview
	{
		get
		{
			T gparam_ = this.Gparam_1;
			if (gparam_.RaidMode == ERaidMode.Coop)
			{
				gparam_ = this.Gparam_1;
				return gparam_.PlayersSpawnPlace == EPlayersSpawnPlace.SamePlace;
			}
			return true;
		}
	}

	// Token: 0x17002A0C RID: 10764
	// (get) Token: 0x0600FC05 RID: 64517 RVA: 0x0022252C File Offset: 0x0022072C
	public bool Boolean_0
	{
		get
		{
			return !this.Bool_2 && !this.Bool_3 && !this.Bool_4 && !this.Boolean_1 && this.IsInvited;
		}
	}

	// Token: 0x17002A0D RID: 10765
	// (get) Token: 0x0600FC06 RID: 64518 RVA: 0x00222556 File Offset: 0x00220756
	public bool CanHandleRaidInvite
	{
		get
		{
			return !this.Bool_4 && !this.Boolean_1;
		}
	}

	// Token: 0x17002A0E RID: 10766
	// (get) Token: 0x0600FC07 RID: 64519 RVA: 0x0022256B File Offset: 0x0022076B
	public bool Boolean_1
	{
		get
		{
			return Singleton<HideoutClass>.Instance.IsClientBusy;
		}
	}

	// Token: 0x17002A0F RID: 10767
	// (get) Token: 0x0600FC08 RID: 64520 RVA: 0x00222577 File Offset: 0x00220777
	public virtual bool CoopAvailableForGroup
	{
		get
		{
			return this.GroupPlayers.All(new Func<GroupPlayerViewModelClass, bool>(GClass3926<T>.Class3277.class3277_0.method_1));
		}
	}

	// Token: 0x17002A10 RID: 10768
	// (get) Token: 0x0600FC09 RID: 64521 RVA: 0x002225A3 File Offset: 0x002207A3
	public bool IsInvited
	{
		get
		{
			return this.List_0.Count > 0;
		}
	}

	// Token: 0x17002A11 RID: 10769
	// (get) Token: 0x0600FC0A RID: 64522 RVA: 0x002225B3 File Offset: 0x002207B3
	public GClass1413 ActiveInvite
	{
		get
		{
			if (this.List_0.Count <= 0)
			{
				return null;
			}
			return this.List_0[0];
		}
	}

	// Token: 0x17002A12 RID: 10770
	// (get) Token: 0x0600FC0B RID: 64523 RVA: 0x002225D1 File Offset: 0x002207D1
	public bool GroupIsFull
	{
		get
		{
			return this.GroupPlayers.Count >= this.MaxGroupCount.Value;
		}
	}

	// Token: 0x17002A13 RID: 10771
	// (get) Token: 0x0600FC0C RID: 64524 RVA: 0x002225EE File Offset: 0x002207EE
	// (set) Token: 0x0600FC0D RID: 64525 RVA: 0x002225F6 File Offset: 0x002207F6
	public bool Enabled { get; set; }

	// Token: 0x17002A14 RID: 10772
	// (get) Token: 0x0600FC0E RID: 64526 RVA: 0x002225FF File Offset: 0x002207FF
	public string CurrentProfileAid
	{
		get
		{
			return this.String_0;
		}
	}

	// Token: 0x0600FC0F RID: 64527 RVA: 0x005FD9D4 File Offset: 0x005FBBD4
	public GClass3926(GInterface225<T> session, T raidSettings, SocialNetworkClass socialNetwork, bool notificationsEnabled)
	{
		this.ItemUiContext_0 = ItemUiContext.Instance;
		this.Ginterface225_0 = session;
		this.SocialNetworkClass = socialNetwork;
		this.Gparam_0 = raidSettings.Clone();
		this.Gparam_1 = raidSettings;
		Profile profile = this.Ginterface225_0.Profile;
		this.String_0 = profile.AccountId;
		this.Enabled = notificationsEnabled;
		this.method_7(this.Ginterface225_0.Profile, this.Ginterface225_0.ProfileOfPet);
		this.MaxGroupCount = new BindableStateClass<int>(5, null);
		this.List_0 = new List<GClass1413>();
		this.SentInvites = new GClass1628<GClass1413>();
		this.GroupState = new BindableStateClass<GClass3928>();
		this.RaidReadyPlayers = new GClass1630<GroupPlayerViewModelClass>();
		this.Group = new GClass3928(this.CurrentPlayer);
		this.GroupPlayers = new GClass1628<GroupPlayerViewModelClass>();
		this.LeaderRaidReadyState = new BindableStateClass<bool>(this.LeaderRaidReadyStatus, null);
		this.GroupPlayers.ItemsChanged.Bind(new Action(this.method_4));
		this.method_2();
		this.OnRaidReadyStatusChanged += this.method_1;
		this.Ginterface225_0.Profile.Info.OnLevelChanged += this.method_43;
		if (this.Enabled)
		{
			GClass3926<T>.Class3278 @class = new GClass3926<T>.Class3278();
			@class.gclass3926_0 = this;
			@class.notificator = Singleton<NotificationManagerClass>.Instance;
			@class.notificator.OnNotificationReceived += this.NotificationReceivedHandler;
			this.CompositeDisposableClass.AddDisposable(new Action(@class.method_0));
		}
		Application.quitting += this.method_0;
		this.method_5().HandleExceptions();
	}

	// Token: 0x0600FC10 RID: 64528 RVA: 0x00222607 File Offset: 0x00220807
	public void method_0()
	{
		if (!this.Ginterface225_0.Destroyed)
		{
			this.LeaveGroup().HandleExceptions();
		}
	}

	// Token: 0x0600FC11 RID: 64529 RVA: 0x00222621 File Offset: 0x00220821
	public void StartGame()
	{
		Action<EMatchingStatus> action_ = this.Action_10;
		if (action_ == null)
		{
			return;
		}
		action_(EMatchingStatus.Ready);
	}

	// Token: 0x0600FC12 RID: 64530 RVA: 0x00222634 File Offset: 0x00220834
	public void method_1(GroupPlayerViewModelClass _, bool __)
	{
		this.method_4();
	}

	// Token: 0x0600FC13 RID: 64531 RVA: 0x005FDB8C File Offset: 0x005FBD8C
	public bool HasLockedScav(out string playerName, out double farScavTime)
	{
		playerName = string.Empty;
		farScavTime = double.MinValue;
		int utcNowUnixInt = EFTDateTimeClass.UtcNowUnixInt;
		foreach (GroupPlayerViewModelClass groupPlayerViewModelClass in this.GroupPlayers)
		{
			double num = groupPlayerViewModelClass.Info.SavageLockTime - (double)utcNowUnixInt;
			if (num >= farScavTime)
			{
				playerName = groupPlayerViewModelClass.Info.Nickname;
				farScavTime = num;
			}
		}
		return farScavTime > 0.0;
	}

	// Token: 0x0600FC14 RID: 64532 RVA: 0x0022263C File Offset: 0x0022083C
	public void method_2()
	{
		this.Ginterface225_0.GetGroupStatus(new Callback<GClass1415<T>>(this.method_44));
	}

	// Token: 0x0600FC15 RID: 64533 RVA: 0x005FDC1C File Offset: 0x005FBE1C
	public void method_3(T raidSettings)
	{
		T gparam_ = this.Gparam_1;
		gparam_.ApplyFromBackend(raidSettings);
		this.UpdateMatchmakerSettings();
	}

	// Token: 0x0600FC16 RID: 64534 RVA: 0x005FDC44 File Offset: 0x005FBE44
	public void UpdateMatchmakerSettings()
	{
		T gparam_ = this.Gparam_1;
		this.Gparam_0 = gparam_.Clone();
		gparam_ = this.Gparam_1;
		Profile profile = (gparam_.Side == ESideType.Pmc) ? this.Ginterface225_0.Profile : this.Ginterface225_0.ProfileOfPet;
		this.CurrentPlayer.PlayerVisualRepresentation = profile.GetVisualEquipmentState(false);
		this.CurrentPlayer.Info = this.CreateRaidPlayerInfo(this.Ginterface225_0.Profile, this.Ginterface225_0.ProfileOfPet);
		this.CurrentPlayer.IsLeader = (this.IsLeader && this.GroupPlayers.Count > 1);
		GroupPlayerViewModelClass groupPlayerViewModelClass = this.GroupPlayers[this.CurrentPlayer];
		groupPlayerViewModelClass.PlayerVisualRepresentation = this.CurrentPlayer.PlayerVisualRepresentation;
		groupPlayerViewModelClass.Info = this.CurrentPlayer.Info;
	}

	// Token: 0x0600FC17 RID: 64535 RVA: 0x005FDD2C File Offset: 0x005FBF2C
	public void UpdateMaxGroupCount()
	{
		GClass1642<int> maxGroupCount = this.MaxGroupCount;
		T gparam_ = this.Gparam_1;
		int value;
		if (gparam_.RaidMode != ERaidMode.Coop)
		{
			gparam_ = this.Gparam_1;
			value = ((gparam_.Side == ESideType.Pmc) ? 5 : 4);
		}
		else
		{
			gparam_ = this.Gparam_1;
			value = gparam_.SelectedLocation.MaxCoopGroup;
		}
		maxGroupCount.Value = value;
	}

	// Token: 0x0600FC18 RID: 64536 RVA: 0x00222655 File Offset: 0x00220855
	public void ResetMaxGroupCount()
	{
		this.MaxGroupCount.Value = 5;
	}

	// Token: 0x0600FC19 RID: 64537 RVA: 0x005FDD90 File Offset: 0x005FBF90
	public void method_4()
	{
		EMatchingType matchingType = this.GetMatchingType(this.CurrentPlayer.AccountId);
		EMatchingStatus matchingStatus = EMatchingStatus.Ready;
		bool flag = this.TotalReadyGroupPlayers != this.GroupPlayers.Count;
		T gparam_ = this.Gparam_1;
		ERaidMode raidMode = gparam_.RaidMode;
		if (raidMode != ERaidMode.Online)
		{
			if (raidMode == ERaidMode.Coop)
			{
				if (matchingType != EMatchingType.Single)
				{
					int count = this.GroupPlayers.Count;
					gparam_ = this.Gparam_1;
					if (count >= gparam_.SelectedLocation.MinGroupSize)
					{
						if (matchingType == EMatchingType.GroupPlayer)
						{
							matchingStatus = EMatchingStatus.GroupPlayer;
							goto IL_90;
						}
						if (!flag)
						{
							goto IL_8A;
						}
						goto IL_86;
					}
				}
				matchingStatus = EMatchingStatus.NotEnoughPlayers;
				goto IL_90;
			}
			goto IL_8A;
		}
		else if (!flag)
		{
			goto IL_8A;
		}
		IL_86:
		matchingStatus = EMatchingStatus.NotReady;
		goto IL_90;
		IL_8A:
		if (matchingType == EMatchingType.GroupPlayer)
		{
			matchingStatus = EMatchingStatus.GroupPlayer;
		}
		IL_90:
		this.MatchingStatus = matchingStatus;
	}

	// Token: 0x0600FC1A RID: 64538 RVA: 0x005FDE34 File Offset: 0x005FC034
	public Task method_5()
	{
		GClass3926<T>.Struct1202 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass3926_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass3926<T>.Struct1202>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600FC1B RID: 64539
	public abstract GClass3834 ShowInviteInGroupWindow(GClass1413 groupInvite);

	// Token: 0x0600FC1C RID: 64540 RVA: 0x005FDE78 File Offset: 0x005FC078
	public void method_6()
	{
		T gparam_ = this.Gparam_1;
		if (gparam_.PlayersSpawnPlace != this.Gparam_0.PlayersSpawnPlace && !this.IsOwner)
		{
			gparam_ = this.Gparam_1;
			gparam_.Apply(this.Gparam_0);
		}
	}

	// Token: 0x0600FC1D RID: 64541 RVA: 0x00222663 File Offset: 0x00220863
	public void method_7(Profile mainProfile, Profile profileOfPet)
	{
		this.CurrentPlayer = new GroupPlayerViewModelClass(new GroupPlayerDataClass
		{
			AccountId = mainProfile.AccountId,
			Id = mainProfile.Id,
			Info = this.CreateRaidPlayerInfo(mainProfile, profileOfPet)
		});
	}

	// Token: 0x0600FC1E RID: 64542
	public abstract GClass1410 CreateRaidPlayerInfo(Profile mainProfile, Profile profileOfPet);

	// Token: 0x0600FC1F RID: 64543 RVA: 0x0022269B File Offset: 0x0022089B
	public void ReportNickname(string profileId)
	{
		this.SocialNetworkClass.ReportNickname(profileId, new Callback(GClass3926<T>.Class3277.class3277_0.method_2));
	}

	// Token: 0x0600FC20 RID: 64544 RVA: 0x002226C8 File Offset: 0x002208C8
	public bool CanReportPlayer(string accountId, EReportType reportType)
	{
		return this.SocialNetworkClass.ReportAvailable && !this.SocialNetworkClass.PlayerAlreadyReported(accountId, reportType);
	}

	// Token: 0x0600FC21 RID: 64545 RVA: 0x005FDED0 File Offset: 0x005FC0D0
	public void method_8(GClass1413 invite)
	{
		GClass3926<T>.Class3280 @class = new GClass3926<T>.Class3280();
		@class.gclass3926_0 = this;
		@class.invite = invite;
		if (!this.method_41(@class.invite.From))
		{
			Debug.LogError("You are already in group!");
			this.method_31(@class.invite.From);
			return;
		}
		if (this.Bool_2)
		{
			Debug.LogError("You are processing invite already");
			return;
		}
		this.StopLookingForGroup().HandleExceptions();
		this.Bool_2 = true;
		this.method_21(true);
		this.method_31(@class.invite.From);
		this.Ginterface225_0.AcceptGroupInvite(@class.invite.RequestId, new Callback<GroupPlayerDataClass[]>(@class.method_0));
	}

	// Token: 0x0600FC22 RID: 64546 RVA: 0x005FDF80 File Offset: 0x005FC180
	public void method_9(GClass1413 invite)
	{
		GClass3926<T>.Class3281 @class = new GClass3926<T>.Class3281();
		@class.invite = invite;
		if (this.List_0.All(new Func<GClass1413, bool>(@class.method_0)))
		{
			return;
		}
		this.method_10(@class.invite);
	}

	// Token: 0x0600FC23 RID: 64547 RVA: 0x005FDFC0 File Offset: 0x005FC1C0
	public void method_10(GClass1413 invite)
	{
		GClass3926<T>.Class3282 @class = new GClass3926<T>.Class3282();
		@class.gclass3926_0 = this;
		@class.invite = invite;
		if (this.Bool_2)
		{
			Debug.LogError("You are processing invite already");
			return;
		}
		this.Bool_2 = true;
		this.method_31(@class.invite.From);
		this.Ginterface225_0.DeclineGroupInvite(@class.invite.RequestId, new Callback(@class.method_0));
	}

	// Token: 0x0600FC24 RID: 64548 RVA: 0x005FE030 File Offset: 0x005FC230
	public Task UpdateStatus()
	{
		GClass3926<T>.Class3283 @class = new GClass3926<T>.Class3283();
		@class.source = new TaskCompletionSource<bool>();
		this.method_11(new Action(@class.method_0));
		return @class.source.Task;
	}

	// Token: 0x0600FC25 RID: 64549 RVA: 0x005FE06C File Offset: 0x005FC26C
	public void method_11(Action callback)
	{
		GClass3926<T>.Class3284 @class = new GClass3926<T>.Class3284();
		@class.gclass3926_0 = this;
		@class.callback = callback;
		T gparam_ = this.Gparam_1;
		object updateStatusParams = gparam_.GetUpdateStatusParams();
		this.Ginterface225_0.GetRaidReadyStatus(updateStatusParams, new Callback<GClass1414>(@class.method_0));
	}

	// Token: 0x0600FC26 RID: 64550 RVA: 0x005FE0BC File Offset: 0x005FC2BC
	public bool IsInGroup(string profileAid)
	{
		GClass3926<T>.Class3285 @class = new GClass3926<T>.Class3285();
		@class.profileAid = profileAid;
		return this.GroupPlayers.Any(new Func<GroupPlayerViewModelClass, bool>(@class.method_0));
	}

	// Token: 0x0600FC27 RID: 64551 RVA: 0x005FE0F0 File Offset: 0x005FC2F0
	public void TransferLeadership(string newLeaderAid, Action callback)
	{
		GClass3926<T>.Class3286 @class = new GClass3926<T>.Class3286();
		@class.gclass3926_0 = this;
		@class.newLeaderAid = newLeaderAid;
		@class.callback = callback;
		Action action_ = this.Action_15;
		if (action_ != null)
		{
			action_();
		}
		this.Ginterface225_0.TransferGroupLeadership(@class.newLeaderAid, new Callback(@class.method_0));
	}

	// Token: 0x0600FC28 RID: 64552 RVA: 0x005FE148 File Offset: 0x005FC348
	public void DisbandGroup(Action callback = null)
	{
		GClass3926<T>.Class3287 @class = new GClass3926<T>.Class3287();
		@class.gclass3926_0 = this;
		@class.callback = callback;
		if (this.GroupPlayers.Count == 1)
		{
			this.method_21(true);
			return;
		}
		this.Ginterface225_0.DisbandRaidGroup(new Callback(@class.method_0));
	}

	// Token: 0x0600FC29 RID: 64553 RVA: 0x005FE198 File Offset: 0x005FC398
	public Task LeaveGroup()
	{
		GClass3926<T>.Struct1205 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass3926_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass3926<T>.Struct1205>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600FC2A RID: 64554 RVA: 0x005FE1DC File Offset: 0x005FC3DC
	public void SendInvite(string accountId, bool inLobby, Action callback)
	{
		GClass3926<T>.Class3288 @class = new GClass3926<T>.Class3288();
		@class.accountId = accountId;
		@class.gclass3926_0 = this;
		@class.inLobby = inLobby;
		@class.callback = callback;
		UpdatableChatMember updatableChatMember = this.SocialNetworkClass.FriendsList.FirstOrDefault(new Func<UpdatableChatMember, bool>(@class.method_0));
		if (updatableChatMember == null)
		{
			@class.player = this.RaidReadyPlayers.FirstOrDefault(new Func<GroupPlayerViewModelClass, bool>(@class.method_1));
			if (@class.player == null)
			{
				return;
			}
		}
		else
		{
			@class.player = new GroupPlayerViewModelClass(new GroupPlayerDataClass
			{
				AccountId = updatableChatMember.AccountId,
				Id = updatableChatMember.Id,
				Info = GClass1410.GetFromChatMemberInfo(updatableChatMember.Info)
			});
		}
		if (!this.IsInGroup(this.String_0))
		{
			this.method_13(new Action(@class.method_2));
			return;
		}
		this.method_12(@class.player, @class.inLobby, @class.callback);
	}

	// Token: 0x0600FC2B RID: 64555 RVA: 0x005FE2C4 File Offset: 0x005FC4C4
	public void method_12(GroupPlayerViewModelClass player, bool inLobby, Action callback)
	{
		GClass3926<T>.Class3289 @class = new GClass3926<T>.Class3289();
		@class.gclass3926_0 = this;
		@class.player = player;
		@class.callback = callback;
		this.Bool_3 = true;
		this.Ginterface225_0.SendGroupInvite(@class.player.AccountId, inLobby, new Callback<string>(@class.method_0));
	}

	// Token: 0x0600FC2C RID: 64556 RVA: 0x002226E9 File Offset: 0x002208E9
	public void method_13(Action callback = null)
	{
		this.method_32();
		this.method_39(this.CurrentPlayer);
		Action<EMatchingType> action_ = this.Action_9;
		if (action_ != null)
		{
			action_(EMatchingType.GroupLeader);
		}
		GClass3752.RequestGlobalRedraw();
		if (callback != null)
		{
			callback();
		}
	}

	// Token: 0x0600FC2D RID: 64557 RVA: 0x005FE318 File Offset: 0x005FC518
	public void CancelInvite(string playerAid, Action callback)
	{
		GClass3926<T>.Class3290 @class = new GClass3926<T>.Class3290();
		@class.playerAid = playerAid;
		@class.gclass3926_0 = this;
		@class.callback = callback;
		GClass1413 gclass = this.SentInvites.FirstOrDefault(new Func<GClass1413, bool>(@class.method_0));
		string text = (gclass != null) ? gclass.RequestId : null;
		if (text == null)
		{
			return;
		}
		this.Ginterface225_0.CancelInvite(text, new Callback(@class.method_1));
	}

	// Token: 0x0600FC2E RID: 64558 RVA: 0x005FE380 File Offset: 0x005FC580
	public Task StartLookingForGroup()
	{
		GClass3926<T>.Struct1206 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass3926_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass3926<T>.Struct1206>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600FC2F RID: 64559 RVA: 0x005FE3C4 File Offset: 0x005FC5C4
	public Task StopLookingForGroup()
	{
		GClass3926<T>.Struct1207 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass3926_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass3926<T>.Struct1207>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600FC30 RID: 64560 RVA: 0x005FE408 File Offset: 0x005FC608
	public void RemovePlayerFromGroup(string playerAid, Action callback)
	{
		GClass3926<T>.Class3291 @class = new GClass3926<T>.Class3291();
		@class.gclass3926_0 = this;
		@class.playerAid = playerAid;
		@class.callback = callback;
		this.Ginterface225_0.RemovePlayerFromGroup(@class.playerAid, new Callback(@class.method_0));
	}

	// Token: 0x0600FC31 RID: 64561 RVA: 0x005FE450 File Offset: 0x005FC650
	public bool IsInvitedByMe(string playerAid)
	{
		GClass3926<T>.Class3292 @class = new GClass3926<T>.Class3292();
		@class.playerAid = playerAid;
		return this.SentInvites.Any(new Func<GClass1413, bool>(@class.method_0));
	}

	// Token: 0x0600FC32 RID: 64562 RVA: 0x005FE484 File Offset: 0x005FC684
	public EMatchingType GetMatchingType(string profileAid)
	{
		GClass3928 group = this.Group;
		string text;
		if (group == null)
		{
			text = null;
		}
		else
		{
			BindableStateClass<GroupPlayerViewModelClass> owner = group.Owner;
			if (owner == null)
			{
				text = null;
			}
			else
			{
				GroupPlayerViewModelClass value = owner.Value;
				text = ((value != null) ? value.AccountId : null);
			}
		}
		string text2 = text;
		if (string.IsNullOrEmpty(text2))
		{
			return EMatchingType.Single;
		}
		if (!(text2 == profileAid))
		{
			return EMatchingType.GroupPlayer;
		}
		return EMatchingType.GroupLeader;
	}

	// Token: 0x0600FC33 RID: 64563 RVA: 0x0022271D File Offset: 0x0022091D
	public virtual void OpenPlayerProfile(string accountId)
	{
		throw new NotImplementedException();
	}

	// Token: 0x0600FC34 RID: 64564 RVA: 0x005FE4D4 File Offset: 0x005FC6D4
	public GroupPlayerViewModelClass method_14(string profileAid)
	{
		GClass3926<T>.Class3293 @class = new GClass3926<T>.Class3293();
		@class.profileAid = profileAid;
		GroupPlayerViewModelClass groupPlayerViewModelClass = this.GroupPlayers.FirstOrDefault(new Func<GroupPlayerViewModelClass, bool>(@class.method_0));
		if (groupPlayerViewModelClass == null)
		{
			Debug.LogError("Can't find player " + @class.profileAid + " in group");
			return null;
		}
		return groupPlayerViewModelClass;
	}

	// Token: 0x0600FC35 RID: 64565 RVA: 0x005FE528 File Offset: 0x005FC728
	public void SetCurrentPlayerReadyStatus(bool isReady, Action callback = null)
	{
		GClass3926<T>.Class3294 @class = new GClass3926<T>.Class3294();
		@class.gclass3926_0 = this;
		@class.callback = callback;
		T gparam_ = this.Gparam_1;
		if (gparam_.Local)
		{
			return;
		}
		this.method_38();
		if (this.GroupPlayers.Count == 1)
		{
			this.Ginterface225_0.CancelAllInvites();
			this.method_15(isReady, @class.callback);
			return;
		}
		if (isReady)
		{
			this.Ginterface225_0.SetReadyRaidStatus(new Callback(@class.method_0));
			return;
		}
		this.Ginterface225_0.SetNotReadyReadyStatus(new Callback(@class.method_1));
	}

	// Token: 0x0600FC36 RID: 64566 RVA: 0x00222724 File Offset: 0x00220924
	public void method_15(bool status, Action callback)
	{
		this.CurrentPlayer.UpdateReadyStatus(status, false);
		Action<GroupPlayerViewModelClass, bool> action_ = this.Action_13;
		if (action_ != null)
		{
			action_(this.CurrentPlayer, status);
		}
		if (callback != null)
		{
			callback();
		}
		GClass3752.RequestGlobalRedraw();
	}

	// Token: 0x0600FC37 RID: 64567 RVA: 0x005FE5C0 File Offset: 0x005FC7C0
	public bool GetReadyStatus(string profileAid)
	{
		GroupPlayerViewModelClass groupPlayerViewModelClass = this.method_14(profileAid);
		return groupPlayerViewModelClass != null && groupPlayerViewModelClass.IsReady;
	}

	// Token: 0x0600FC38 RID: 64568 RVA: 0x00222759 File Offset: 0x00220959
	public void StartSearchingForGame()
	{
		this.IsSearchingForGame = true;
		GClass3834 gclass3834_ = this.Gclass3834_0;
		if (gclass3834_ != null)
		{
			gclass3834_.Close();
		}
		this.MatchingStartTime = EFTDateTimeClass.Now;
	}

	// Token: 0x0600FC39 RID: 64569 RVA: 0x005FE5E0 File Offset: 0x005FC7E0
	public Task ExitFromMatchMaker()
	{
		GClass3926<T>.Struct1204 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass3926_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass3926<T>.Struct1204>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600FC3A RID: 64570 RVA: 0x005FE624 File Offset: 0x005FC824
	public virtual void NotificationReceivedHandler(NotificationAbstractClass notification)
	{
		if (notification is GClass2513)
		{
			this.method_38();
			return;
		}
		GClass2507 gclass = notification as GClass2507;
		if (gclass != null)
		{
			this.method_30(gclass);
			return;
		}
		GClass2508 gclass2 = notification as GClass2508;
		if (gclass2 != null)
		{
			this.method_27(gclass2);
			return;
		}
		GClass2509 gclass3 = notification as GClass2509;
		if (gclass3 != null)
		{
			this.method_28(gclass3);
			return;
		}
		GClass2510 gclass4 = notification as GClass2510;
		if (gclass4 != null)
		{
			this.method_24(gclass4);
			return;
		}
		GClass2511 gclass5 = notification as GClass2511;
		if (gclass5 != null)
		{
			this.method_25(gclass5);
			return;
		}
		GClass2512 gclass6 = notification as GClass2512;
		if (gclass6 != null)
		{
			this.method_26(gclass6);
			return;
		}
		if (notification is GClass2530)
		{
			this.method_22();
			return;
		}
		GClass2529 gclass7 = notification as GClass2529;
		if (gclass7 != null)
		{
			this.method_23(gclass7);
			return;
		}
		GClass2526 gclass8 = notification as GClass2526;
		if (gclass8 != null)
		{
			this.method_16(gclass8);
			return;
		}
		GClass2527 gclass9 = notification as GClass2527;
		if (gclass9 != null)
		{
			this.method_19(gclass9);
			return;
		}
		if (notification is GClass2502)
		{
			this.Dispose();
			return;
		}
		if (!(notification is GClass2528))
		{
			return;
		}
		this.MatchingAbort();
	}

	// Token: 0x0600FC3B RID: 64571 RVA: 0x0022277E File Offset: 0x0022097E
	public void MatchingAbort()
	{
		Class1523.MatchingCanceledByPlayer = true;
		this.IsSearchingForGame = false;
		Action action_ = this.Action_16;
		if (action_ == null)
		{
			return;
		}
		action_();
	}

	// Token: 0x0600FC3C RID: 64572 RVA: 0x005FE730 File Offset: 0x005FC930
	public void method_16(GClass2526 notificationGroupMatchRaidReady)
	{
		GroupPlayerViewModelClass groupPlayerViewModelClass = this.method_14(notificationGroupMatchRaidReady.GroupPlayer.AccountId);
		if (groupPlayerViewModelClass == null)
		{
			return;
		}
		groupPlayerViewModelClass.UpdateFromAnotherItem(notificationGroupMatchRaidReady.GroupPlayer);
		NotificationManagerClass.DisplayMessageNotification(string.Format("NotificationGroupMatchRaidReady".Localized(null), groupPlayerViewModelClass.Info.Nickname), ENotificationDurationType.Default, ENotificationIconType.Default, null);
		Action<GroupPlayerViewModelClass, bool> action_ = this.Action_13;
		if (action_ != null)
		{
			action_(groupPlayerViewModelClass, true);
		}
		if (this.Group.Owner.Value.AccountId == groupPlayerViewModelClass.AccountId)
		{
			this.ShowInviteInRaidWindow();
		}
	}

	// Token: 0x0600FC3D RID: 64573 RVA: 0x0022279D File Offset: 0x0022099D
	public virtual void ShowInviteInRaidWindow()
	{
		this.method_17();
	}

	// Token: 0x0600FC3E RID: 64574 RVA: 0x002227A5 File Offset: 0x002209A5
	public void method_17()
	{
		Action action_ = this.Action_14;
		if (action_ == null)
		{
			return;
		}
		action_();
	}

	// Token: 0x0600FC3F RID: 64575 RVA: 0x002227B7 File Offset: 0x002209B7
	public void method_18()
	{
		Action action_ = this.Action_8;
		if (action_ == null)
		{
			return;
		}
		action_();
	}

	// Token: 0x0600FC40 RID: 64576 RVA: 0x005FE7C8 File Offset: 0x005FC9C8
	public void method_19(GClass2527 notificationGroupMatchRaidNotReady)
	{
		GroupPlayerViewModelClass groupPlayerViewModelClass = this.method_14(notificationGroupMatchRaidNotReady.PlayerAid);
		if (groupPlayerViewModelClass == null)
		{
			return;
		}
		if (this.Group.OwnerAccountId == groupPlayerViewModelClass.AccountId)
		{
			GClass3834 gclass3834_ = this.Gclass3834_0;
			if (gclass3834_ != null)
			{
				gclass3834_.Close();
			}
		}
		groupPlayerViewModelClass.UpdateReadyStatus(false, true);
		NotificationManagerClass.DisplayMessageNotification(string.Format("NotificationGroupMatchRaidNotReady".Localized(null), groupPlayerViewModelClass.Info.Nickname), ENotificationDurationType.Default, ENotificationIconType.Default, null);
		Action<GroupPlayerViewModelClass, bool> action_ = this.Action_13;
		if (action_ == null)
		{
			return;
		}
		action_(groupPlayerViewModelClass, false);
	}

	// Token: 0x0600FC41 RID: 64577
	public abstract ContextInteractionsClass GetContextInteractions(GroupPlayerDataClass player, bool canShowProfile, bool inLobby = false);

	// Token: 0x0600FC42 RID: 64578 RVA: 0x005FE854 File Offset: 0x005FCA54
	public void method_20(ERaidPlayerButton button, Action acceptAction)
	{
		this.Gclass3834_0 = this.ItemUiContext_0.ShowMessageWindow((button.ToStringNoBox<ERaidPlayerButton>() + " message").Localized(null), acceptAction, new Action(GClass3926<T>.Class3277.class3277_0.method_3), null, 0f, false, TextAlignmentOptions.Center);
	}

	// Token: 0x0600FC43 RID: 64579 RVA: 0x005FE8B4 File Offset: 0x005FCAB4
	public void method_21(bool revertSettings = true)
	{
		this.CurrentPlayer.UpdateReadyStatus(false, false);
		this.GroupPlayers.Clear();
		this.SentInvites.Clear();
		this.Group.RemoveOwner();
		if (revertSettings)
		{
			this.method_6();
		}
		this.method_13(null);
		Action<EMatchingType> action_ = this.Action_9;
		if (action_ != null)
		{
			action_(EMatchingType.Single);
		}
		GClass3752.RequestGlobalRedraw();
		GClass3834 gclass3834_ = this.Gclass3834_0;
		if (gclass3834_ == null)
		{
			return;
		}
		gclass3834_.Close();
	}

	// Token: 0x0600FC44 RID: 64580 RVA: 0x002227C9 File Offset: 0x002209C9
	public void method_22()
	{
		NotificationManagerClass.Logger.LogDebug("Group disbanded", Array.Empty<object>());
		this.method_21(true);
	}

	// Token: 0x0600FC45 RID: 64581 RVA: 0x002227E6 File Offset: 0x002209E6
	public void method_23(GClass2529 notification)
	{
		NotificationManagerClass.Logger.LogDebug("Group leader changed", Array.Empty<object>());
		this.method_33(notification.OwnerAid);
	}

	// Token: 0x0600FC46 RID: 64582 RVA: 0x005FE928 File Offset: 0x005FCB28
	public void method_24(GClass2510 notification)
	{
		NotificationManagerClass.Logger.LogDebug("User accept invite | username " + notification.Info.Nickname, Array.Empty<object>());
		LastPlayerStateClass playerVisualRepresentation = (notification.PlayerVisualRepresentation != null) ? new LastPlayerStateClass(notification.PlayerVisualRepresentation) : null;
		GroupPlayerDataClass player = new GroupPlayerDataClass
		{
			AccountId = notification.AccountId,
			Id = notification.PlayerId,
			Info = notification.Info,
			IsReady = notification.IsReady,
			PlayerVisualRepresentation = playerVisualRepresentation
		};
		this.method_39(new GroupPlayerViewModelClass(player));
		this.method_37(notification.AccountId);
	}

	// Token: 0x0600FC47 RID: 64583 RVA: 0x00222808 File Offset: 0x00220A08
	public void method_25(GClass2511 notification)
	{
		NotificationManagerClass.Logger.LogDebug("User decline invite | username " + notification.Name, Array.Empty<object>());
		this.method_37(notification.PlayerAid);
	}

	// Token: 0x0600FC48 RID: 64584 RVA: 0x005FE9C8 File Offset: 0x005FCBC8
	public void method_26(GClass2512 notification)
	{
		NotificationManagerClass.Logger.LogDebug("User left the group | username " + notification.Name, Array.Empty<object>());
		if (!string.IsNullOrEmpty(notification.PlayerAid) && !(notification.PlayerAid == this.String_0))
		{
			this.method_34(notification.PlayerAid);
			return;
		}
		this.method_21(true);
	}

	// Token: 0x0600FC49 RID: 64585 RVA: 0x00222835 File Offset: 0x00220A35
	public void method_27(GClass2508 notification)
	{
		this.method_29(notification.PlayerAid);
		NotificationManagerClass.Logger.LogDebug("Invite canceled", Array.Empty<object>());
	}

	// Token: 0x0600FC4A RID: 64586 RVA: 0x00222857 File Offset: 0x00220A57
	public void method_28(GClass2509 notification)
	{
		NotificationManagerClass.Logger.LogDebug("User invite expired | username " + notification.Nickname, Array.Empty<object>());
		this.method_37(notification.PlayerAid);
	}

	// Token: 0x0600FC4B RID: 64587 RVA: 0x005FEA28 File Offset: 0x005FCC28
	public void method_29(string playerAid)
	{
		bool flag = this.IsInvited && this.ActiveInvite.From == playerAid;
		this.method_31(playerAid);
		if (!flag)
		{
			return;
		}
		GClass3834 gclass3834_ = this.Gclass3834_0;
		if (gclass3834_ != null)
		{
			gclass3834_.Close();
		}
		Action action_ = this.Action_4;
		if (action_ == null)
		{
			return;
		}
		action_();
	}

	// Token: 0x0600FC4C RID: 64588 RVA: 0x005FEA7C File Offset: 0x005FCC7C
	public void method_30(GClass2507 notification)
	{
		GClass3926<T>.Class3295 @class = new GClass3926<T>.Class3295();
		@class.notification = notification;
		GroupPlayerDataClass groupPlayerDataClass = @class.notification.Members.FirstOrDefault(new Func<GroupPlayerDataClass, bool>(@class.method_0));
		if (groupPlayerDataClass == null)
		{
			Debug.LogError("Can't find profile of invite sender");
			return;
		}
		@class.invite = new GClass1413
		{
			Id = @class.notification.RequestId,
			RequestId = @class.notification.RequestId,
			From = @class.notification.Aid,
			To = this.String_0,
			FromProfile = groupPlayerDataClass,
			Members = @class.notification.Members
		};
		if (!this.method_41(@class.notification.Aid))
		{
			NotificationManagerClass.Logger.LogWarn("Invite received while you in a group", Array.Empty<object>());
			this.method_10(@class.invite);
			return;
		}
		if (this.List_0.All(new Func<GClass1413, bool>(@class.method_1)))
		{
			this.List_0.Add(@class.invite);
		}
		Action<GClass1413> action_ = this.Action_6;
		if (action_ == null)
		{
			return;
		}
		action_(@class.invite);
	}

	// Token: 0x0600FC4D RID: 64589 RVA: 0x005FEB98 File Offset: 0x005FCD98
	public void method_31(string ownerAid)
	{
		GClass3926<T>.Class3296 @class = new GClass3926<T>.Class3296();
		@class.ownerAid = ownerAid;
		this.List_0.RemoveFirst(new Predicate<GClass1413>(@class.method_0));
	}

	// Token: 0x0600FC4E RID: 64590 RVA: 0x00222884 File Offset: 0x00220A84
	public void method_32()
	{
		this.List_0.Clear();
		this.SentInvites.Clear();
	}

	// Token: 0x0600FC4F RID: 64591 RVA: 0x0022289C File Offset: 0x00220A9C
	public void CreateGroupForSoloPlayer()
	{
		this.StopLookingForGroup().HandleExceptions();
		this.method_33(this.CurrentPlayer.AccountId);
	}

	// Token: 0x0600FC50 RID: 64592 RVA: 0x005FEBCC File Offset: 0x005FCDCC
	public void method_33(string playerAid)
	{
		GClass3926<T>.Class3297 @class = new GClass3926<T>.Class3297();
		@class.playerAid = playerAid;
		GClass3928 group = this.Group;
		if (group != null)
		{
			group.UpdateOwner(this.GroupPlayers.FirstOrDefault(new Func<GroupPlayerViewModelClass, bool>(@class.method_0)));
		}
		GClass3752.RequestGlobalRedraw();
		GClass3834 gclass3834_ = this.Gclass3834_0;
		if (gclass3834_ != null)
		{
			gclass3834_.Close();
		}
		Action<EMatchingType> action_ = this.Action_9;
		if (action_ != null)
		{
			action_(this.IsOwner ? EMatchingType.GroupLeader : EMatchingType.GroupPlayer);
		}
		this.method_4();
	}

	// Token: 0x0600FC51 RID: 64593 RVA: 0x005FEC48 File Offset: 0x005FCE48
	public void method_34(string playerAid)
	{
		GClass3926<T>.Class3298 @class = new GClass3926<T>.Class3298();
		@class.playerAid = playerAid;
		this.GroupPlayers.RemoveFirst(new Predicate<GroupPlayerViewModelClass>(@class.method_0));
	}

	// Token: 0x0600FC52 RID: 64594 RVA: 0x002228BA File Offset: 0x00220ABA
	public void method_35(GClass1413 invite)
	{
		this.SentInvites.Add(invite);
	}

	// Token: 0x0600FC53 RID: 64595 RVA: 0x002228C8 File Offset: 0x00220AC8
	public bool method_36()
	{
		return this.IsLeader && this.GroupPlayers.Count == 1;
	}

	// Token: 0x0600FC54 RID: 64596 RVA: 0x005FEC7C File Offset: 0x005FCE7C
	public void method_37(string playerAid)
	{
		GClass3926<T>.Class3299 @class = new GClass3926<T>.Class3299();
		@class.playerAid = playerAid;
		this.SentInvites.RemoveFirst(new Predicate<GClass1413>(@class.method_0));
		if (this.SentInvites.Count == 0 && this.method_36())
		{
			this.Group.RemoveOwner();
		}
		GClass3752.RequestGlobalRedraw();
	}

	// Token: 0x0600FC55 RID: 64597 RVA: 0x002228E2 File Offset: 0x00220AE2
	public void method_38()
	{
		this.SentInvites.Clear();
		if (this.method_36())
		{
			this.Group.RemoveOwner();
		}
		GClass3752.RequestGlobalRedraw();
	}

	// Token: 0x0600FC56 RID: 64598 RVA: 0x005FECD4 File Offset: 0x005FCED4
	public void method_39(GroupPlayerViewModelClass player)
	{
		GClass3926<T>.Class3300 @class = new GClass3926<T>.Class3300();
		@class.player = player;
		if (this.GroupPlayers.All(new Func<GroupPlayerViewModelClass, bool>(@class.method_0)))
		{
			this.GroupPlayers.Add(@class.player);
		}
		this.RaidReadyPlayers.RemoveFirst(new Predicate<GroupPlayerViewModelClass>(@class.method_1));
	}

	// Token: 0x0600FC57 RID: 64599 RVA: 0x005FED30 File Offset: 0x005FCF30
	public void method_40(GroupPlayerDataClass[] players)
	{
		List<GroupPlayerViewModelClass> newItems = players.Where(new Func<GroupPlayerDataClass, bool>(this.method_47)).Select(new Func<GroupPlayerDataClass, GroupPlayerViewModelClass>(GClass3926<T>.Class3277.class3277_0.method_4)).ToList<GroupPlayerViewModelClass>();
		this.RaidReadyPlayers.UpdateItems(newItems);
	}

	// Token: 0x0600FC58 RID: 64600 RVA: 0x005FED88 File Offset: 0x005FCF88
	public bool method_41(string fromAid)
	{
		GClass3926<T>.Class3302 @class = new GClass3926<T>.Class3302();
		@class.fromAid = fromAid;
		return !this.IsMeInGroup || (this.GroupPlayers.Count <= 1 && (this.SentInvites.Count <= 0 || (this.SentInvites.Count == 1 && this.SentInvites.Any(new Func<GClass1413, bool>(@class.method_0)))));
	}

	// Token: 0x0600FC59 RID: 64601 RVA: 0x00222907 File Offset: 0x00220B07
	public void RequestContextMenuForPlayer(GroupPlayerViewModelClass player, Vector2 position)
	{
		Action<GroupPlayerViewModelClass, Vector2> action_ = this.Action_12;
		if (action_ == null)
		{
			return;
		}
		action_(player, position);
	}

	// Token: 0x0600FC5A RID: 64602 RVA: 0x0022291B File Offset: 0x00220B1B
	public void Dispose()
	{
		this.method_42().HandleExceptions();
	}

	// Token: 0x0600FC5B RID: 64603 RVA: 0x005FEDF4 File Offset: 0x005FCFF4
	public Task method_42()
	{
		GClass3926<T>.Struct1203 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass3926_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass3926<T>.Struct1203>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600FC5C RID: 64604 RVA: 0x00222928 File Offset: 0x00220B28
	[CompilerGenerated]
	public void method_43(int _, int __)
	{
		this.UpdateMatchmakerSettings();
	}

	// Token: 0x0600FC5D RID: 64605 RVA: 0x005FEE38 File Offset: 0x005FD038
	[CompilerGenerated]
	public void method_44(Result<GClass1415<T>> groupStatusResult)
	{
		if (!groupStatusResult.Succeed)
		{
			Debug.LogError("Error updating group status: " + groupStatusResult.Error);
			return;
		}
		this.method_13(null);
		GClass1415<T> value = groupStatusResult.Value;
		if (value.Players != null && value.Players.Length != 0)
		{
			foreach (GroupPlayerDataClass groupPlayerDataClass in value.Players)
			{
				GroupPlayerViewModelClass player = new GroupPlayerViewModelClass(groupPlayerDataClass);
				this.method_39(player);
				if (groupPlayerDataClass.IsLeader)
				{
					this.method_33(groupPlayerDataClass.AccountId);
				}
			}
			if (value.RaidSettings != null)
			{
				this.method_3(value.RaidSettings);
			}
		}
		this.Initialized = true;
		Action action_ = this.Action_2;
		if (action_ != null)
		{
			action_();
		}
		GClass3752.RequestGlobalRedraw();
	}

	// Token: 0x0600FC5E RID: 64606 RVA: 0x00222930 File Offset: 0x00220B30
	[CompilerGenerated]
	public bool method_45()
	{
		return !this.LookingForGroupBlocked;
	}

	// Token: 0x0600FC5F RID: 64607 RVA: 0x0022293B File Offset: 0x00220B3B
	[CompilerGenerated]
	public bool method_46()
	{
		return !this.LookingForGroupBlocked;
	}

	// Token: 0x0600FC60 RID: 64608 RVA: 0x005FEEF8 File Offset: 0x005FD0F8
	[CompilerGenerated]
	public bool method_47(GroupPlayerDataClass x)
	{
		GClass3926<T>.Class3301 @class = new GClass3926<T>.Class3301();
		@class.x = x;
		return this.GroupPlayers.All(new Func<GroupPlayerViewModelClass, bool>(@class.method_0));
	}

	// Token: 0x0400C1AE RID: 49582
	public const int MAX_PMC_COUNT = 5;

	// Token: 0x0400C1AF RID: 49583
	public const int MAX_SCAV_COUNT = 4;

	// Token: 0x0400C1B0 RID: 49584
	public static bool StartLookingForGroupByDefault;

	// Token: 0x0400C1B1 RID: 49585
	[NonSerialized]
	public static bool Bool_0;

	// Token: 0x0400C1B2 RID: 49586
	[CompilerGenerated]
	[NonSerialized]
	public Action Action_0;

	// Token: 0x0400C1B3 RID: 49587
	[CompilerGenerated]
	[NonSerialized]
	public Action Action_1;

	// Token: 0x0400C1B4 RID: 49588
	[CompilerGenerated]
	[NonSerialized]
	public Action Action_2;

	// Token: 0x0400C1B5 RID: 49589
	[CompilerGenerated]
	[NonSerialized]
	public Action<bool> Action_3;

	// Token: 0x0400C1B6 RID: 49590
	[CompilerGenerated]
	[NonSerialized]
	public Action Action_4;

	// Token: 0x0400C1B7 RID: 49591
	[CompilerGenerated]
	[NonSerialized]
	public Action Action_5;

	// Token: 0x0400C1B8 RID: 49592
	[CompilerGenerated]
	[NonSerialized]
	public Action<GClass1413> Action_6;

	// Token: 0x0400C1B9 RID: 49593
	[CompilerGenerated]
	[NonSerialized]
	public Action Action_7;

	// Token: 0x0400C1BA RID: 49594
	[CompilerGenerated]
	[NonSerialized]
	public Action Action_8;

	// Token: 0x0400C1BB RID: 49595
	[CompilerGenerated]
	[NonSerialized]
	public Action<EMatchingType> Action_9;

	// Token: 0x0400C1BC RID: 49596
	[CompilerGenerated]
	[NonSerialized]
	public Action<EMatchingStatus> Action_10;

	// Token: 0x0400C1BD RID: 49597
	[CompilerGenerated]
	[NonSerialized]
	public Action<bool> Action_11;

	// Token: 0x0400C1BE RID: 49598
	[CompilerGenerated]
	[NonSerialized]
	public Action<GroupPlayerViewModelClass, Vector2> Action_12;

	// Token: 0x0400C1BF RID: 49599
	[CompilerGenerated]
	[NonSerialized]
	public Action<GroupPlayerViewModelClass, bool> Action_13;

	// Token: 0x0400C1C0 RID: 49600
	[CompilerGenerated]
	[NonSerialized]
	public Action Action_14;

	// Token: 0x0400C1C1 RID: 49601
	[CompilerGenerated]
	[NonSerialized]
	public Action Action_15;

	// Token: 0x0400C1C2 RID: 49602
	[CompilerGenerated]
	[NonSerialized]
	public Action Action_16;

	// Token: 0x0400C1C3 RID: 49603
	public readonly BindableStateClass<int> MaxGroupCount;

	// Token: 0x0400C1C4 RID: 49604
	public GroupPlayerViewModelClass CurrentPlayer;

	// Token: 0x0400C1C5 RID: 49605
	[NonSerialized]
	public List<GClass1413> List_0;

	// Token: 0x0400C1C6 RID: 49606
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x0400C1C7 RID: 49607
	[NonSerialized]
	public T Gparam_1;

	// Token: 0x0400C1C8 RID: 49608
	[NonSerialized]
	public string String_0;

	// Token: 0x0400C1C9 RID: 49609
	[NonSerialized]
	public GInterface225<T> Ginterface225_0;

	// Token: 0x0400C1CA RID: 49610
	[NonSerialized]
	public ItemUiContext ItemUiContext_0;

	// Token: 0x0400C1CB RID: 49611
	[NonSerialized]
	public CompositeDisposableClass CompositeDisposableClass = new CompositeDisposableClass();

	// Token: 0x0400C1CC RID: 49612
	[NonSerialized]
	public GClass3928 Gclass3928_0;

	// Token: 0x0400C1CD RID: 49613
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x0400C1CE RID: 49614
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x0400C1CF RID: 49615
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x0400C1D0 RID: 49616
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x0400C1D1 RID: 49617
	[NonSerialized]
	public bool Bool_5;

	// Token: 0x0400C1D2 RID: 49618
	[NonSerialized]
	public EMatchingStatus EmatchingStatus_0;

	// Token: 0x0400C1D3 RID: 49619
	[NonSerialized]
	public GClass3834 Gclass3834_0;

	// Token: 0x0400C1D4 RID: 49620
	[NonSerialized]
	public SocialNetworkClass SocialNetworkClass;

	// Token: 0x0400C1D5 RID: 49621
	[CompilerGenerated]
	[NonSerialized]
	public GClass1628<GClass1413> Gclass1628_0;

	// Token: 0x0400C1D6 RID: 49622
	[CompilerGenerated]
	[NonSerialized]
	public DateTime DateTime_0;

	// Token: 0x0400C1D7 RID: 49623
	[CompilerGenerated]
	[NonSerialized]
	public BindableStateClass<GClass3928> Gclass1643_0;

	// Token: 0x0400C1D8 RID: 49624
	[CompilerGenerated]
	[NonSerialized]
	public GClass1630<GroupPlayerViewModelClass> Gclass1630_0;

	// Token: 0x0400C1D9 RID: 49625
	[CompilerGenerated]
	[NonSerialized]
	public GClass1628<GroupPlayerViewModelClass> Gclass1628_1;

	// Token: 0x0400C1DA RID: 49626
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_6;

	// Token: 0x0400C1DB RID: 49627
	[CompilerGenerated]
	[NonSerialized]
	public BindableStateClass<bool> Gclass1643_1;

	// Token: 0x0400C1DC RID: 49628
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_7;

	// Token: 0x0400C1DD RID: 49629
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_8;

	// Token: 0x0200370A RID: 14090
	[CompilerGenerated]
	[Serializable]
	public class Class3277
	{
		// Token: 0x0601539B RID: 86939 RVA: 0x0025E9A0 File Offset: 0x0025CBA0
		public bool method_0(GroupPlayerViewModelClass item)
		{
			return item.IsReady;
		}

		// Token: 0x0601539C RID: 86940 RVA: 0x0025E9A8 File Offset: 0x0025CBA8
		public bool method_1(GroupPlayerViewModelClass player)
		{
			return player.HasAccessToCoop;
		}

		// Token: 0x0601539D RID: 86941 RVA: 0x0025E9B0 File Offset: 0x0025CBB0
		public void method_2(IResult result)
		{
			if (result.Failed)
			{
				NotificationManagerClass.DisplayWarningNotification(result.Error.Localized(null), ENotificationDurationType.Default);
			}
			NotificationManagerClass.DisplayWarningNotification("Voip/PlayersReported".Localized(null), ENotificationDurationType.Default);
		}

		// Token: 0x0601539E RID: 86942 RVA: 0x0025E9DD File Offset: 0x0025CBDD
		public void method_3()
		{
		}

		// Token: 0x0601539F RID: 86943 RVA: 0x0025E9DF File Offset: 0x0025CBDF
		public GroupPlayerViewModelClass method_4(GroupPlayerDataClass x)
		{
			return new GroupPlayerViewModelClass(x);
		}

		// Token: 0x04011F3F RID: 73535
		public static readonly GClass3926<TRaidSettings>.Class3277 class3277_0 = new GClass3926<TRaidSettings>.Class3277();

		// Token: 0x04011F40 RID: 73536
		public static Func<GroupPlayerViewModelClass, bool> func_0;

		// Token: 0x04011F41 RID: 73537
		public static Func<GroupPlayerViewModelClass, bool> func_1;

		// Token: 0x04011F42 RID: 73538
		public static Callback callback_0;

		// Token: 0x04011F43 RID: 73539
		public static Action action_0;

		// Token: 0x04011F44 RID: 73540
		public static Func<GroupPlayerDataClass, GroupPlayerViewModelClass> func_2;
	}

	// Token: 0x0200370B RID: 14091
	[CompilerGenerated]
	public class Class3278
	{
		// Token: 0x060153A1 RID: 86945 RVA: 0x0025E9EF File Offset: 0x0025CBEF
		public void method_0()
		{
			this.notificator.OnNotificationReceived -= this.gclass3926_0.NotificationReceivedHandler;
		}

		// Token: 0x04011F45 RID: 73541
		public NotificationManagerClass notificator;

		// Token: 0x04011F46 RID: 73542
		public GClass3926<T> gclass3926_0;
	}

	// Token: 0x0200370C RID: 14092
	[CompilerGenerated]
	public class Class3279
	{
		// Token: 0x060153A3 RID: 86947 RVA: 0x0070E8EC File Offset: 0x0070CAEC
		public bool method_0()
		{
			return this.cancellationToken.IsCancellationRequested || (this.gclass3926_0.List_0.Count > 0 && !this.gclass3926_0.ItemUiContext_0.MessageWindowActive && this.gclass3926_0.Boolean_0);
		}

		// Token: 0x04011F47 RID: 73543
		public CancellationToken cancellationToken;

		// Token: 0x04011F48 RID: 73544
		public GClass3926<T> gclass3926_0;
	}

	// Token: 0x0200370D RID: 14093
	[CompilerGenerated]
	public class Class3280
	{
		// Token: 0x060153A5 RID: 86949 RVA: 0x0070E93C File Offset: 0x0070CB3C
		public void method_0(Result<GroupPlayerDataClass[]> result)
		{
			this.gclass3926_0.Bool_2 = false;
			this.gclass3926_0.method_21(true);
			if (!result.Succeed)
			{
				return;
			}
			this.gclass3926_0.method_32();
			Debug.Log("Accepted group invite from aid " + this.invite.From);
			string playerAid = string.Empty;
			foreach (GroupPlayerDataClass groupPlayerDataClass in result.Value)
			{
				this.gclass3926_0.method_39(new GroupPlayerViewModelClass(groupPlayerDataClass));
				if (groupPlayerDataClass.IsLeader)
				{
					playerAid = groupPlayerDataClass.AccountId;
				}
			}
			this.gclass3926_0.method_33(playerAid);
			Action action_ = this.gclass3926_0.Action_5;
			if (action_ != null)
			{
				action_();
			}
			GClass3752.RequestGlobalRedraw();
		}

		// Token: 0x04011F49 RID: 73545
		public GClass3926<T> gclass3926_0;

		// Token: 0x04011F4A RID: 73546
		public GClass1413 invite;
	}

	// Token: 0x0200370E RID: 14094
	[CompilerGenerated]
	public class Class3281
	{
		// Token: 0x060153A7 RID: 86951 RVA: 0x0025EA26 File Offset: 0x0025CC26
		public bool method_0(GClass1413 x)
		{
			return x.From != this.invite.From;
		}

		// Token: 0x04011F4B RID: 73547
		public GClass1413 invite;
	}

	// Token: 0x0200370F RID: 14095
	[CompilerGenerated]
	public class Class3282
	{
		// Token: 0x060153A9 RID: 86953 RVA: 0x0025EA46 File Offset: 0x0025CC46
		public void method_0(IResult result)
		{
			this.gclass3926_0.Bool_2 = false;
			if (result.Succeed)
			{
				Debug.Log("Declined group invite from aid " + this.invite.From);
				return;
			}
			GClass3752.RequestGlobalRedraw();
		}

		// Token: 0x04011F4C RID: 73548
		public GClass3926<T> gclass3926_0;

		// Token: 0x04011F4D RID: 73549
		public GClass1413 invite;
	}

	// Token: 0x02003710 RID: 14096
	[CompilerGenerated]
	public class Class3283
	{
		// Token: 0x060153AB RID: 86955 RVA: 0x0025EA84 File Offset: 0x0025CC84
		public void method_0()
		{
			this.source.SetResult(true);
		}

		// Token: 0x04011F4E RID: 73550
		public TaskCompletionSource<bool> source;
	}

	// Token: 0x02003711 RID: 14097
	[CompilerGenerated]
	public class Class3284
	{
		// Token: 0x060153AD RID: 86957 RVA: 0x0070E9F8 File Offset: 0x0070CBF8
		public void method_0(Result<GClass1414> groupStatusResult)
		{
			if (!groupStatusResult.Succeed)
			{
				Debug.LogError("Error updating group list: " + groupStatusResult.Error);
				return;
			}
			GClass1414 value = groupStatusResult.Value;
			this.gclass3926_0.method_40(value.Players);
			this.gclass3926_0.LimitedServersAvailability = value.LimitedServersAvailability;
			Action action = this.callback;
			if (action != null)
			{
				action();
			}
			GClass3752.RequestGlobalRedraw();
		}

		// Token: 0x04011F4F RID: 73551
		public GClass3926<T> gclass3926_0;

		// Token: 0x04011F50 RID: 73552
		public Action callback;
	}

	// Token: 0x02003712 RID: 14098
	[CompilerGenerated]
	public class Class3285
	{
		// Token: 0x060153AF RID: 86959 RVA: 0x0025EAA2 File Offset: 0x0025CCA2
		public bool method_0(GroupPlayerViewModelClass player)
		{
			return player.AccountId == this.profileAid;
		}

		// Token: 0x04011F51 RID: 73553
		public string profileAid;
	}

	// Token: 0x02003713 RID: 14099
	[CompilerGenerated]
	public class Class3286
	{
		// Token: 0x060153B1 RID: 86961 RVA: 0x0025EABD File Offset: 0x0025CCBD
		public void method_0(IResult result)
		{
			if (result.Failed)
			{
				return;
			}
			this.gclass3926_0.method_33(this.newLeaderAid);
			Action action = this.callback;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x04011F52 RID: 73554
		public GClass3926<T> gclass3926_0;

		// Token: 0x04011F53 RID: 73555
		public string newLeaderAid;

		// Token: 0x04011F54 RID: 73556
		public Action callback;
	}

	// Token: 0x02003714 RID: 14100
	[CompilerGenerated]
	public class Class3287
	{
		// Token: 0x060153B3 RID: 86963 RVA: 0x0025EAF1 File Offset: 0x0025CCF1
		public void method_0(IResult result)
		{
			if (result.Failed)
			{
				return;
			}
			this.gclass3926_0.method_21(true);
			Action action = this.callback;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x04011F55 RID: 73557
		public GClass3926<T> gclass3926_0;

		// Token: 0x04011F56 RID: 73558
		public Action callback;
	}

	// Token: 0x02003715 RID: 14101
	[CompilerGenerated]
	public class Class3288
	{
		// Token: 0x060153B5 RID: 86965 RVA: 0x0025EB20 File Offset: 0x0025CD20
		public bool method_0(UpdatableChatMember item)
		{
			return item.AccountId == this.accountId;
		}

		// Token: 0x060153B6 RID: 86966 RVA: 0x0025EB33 File Offset: 0x0025CD33
		public bool method_1(GroupPlayerViewModelClass p)
		{
			return p.AccountId == this.accountId;
		}

		// Token: 0x060153B7 RID: 86967 RVA: 0x0025EB46 File Offset: 0x0025CD46
		public void method_2()
		{
			this.gclass3926_0.method_12(this.player, this.inLobby, this.callback);
		}

		// Token: 0x04011F57 RID: 73559
		public string accountId;

		// Token: 0x04011F58 RID: 73560
		public GClass3926<T> gclass3926_0;

		// Token: 0x04011F59 RID: 73561
		public GroupPlayerViewModelClass player;

		// Token: 0x04011F5A RID: 73562
		public bool inLobby;

		// Token: 0x04011F5B RID: 73563
		public Action callback;
	}

	// Token: 0x02003716 RID: 14102
	[CompilerGenerated]
	public class Class3289
	{
		// Token: 0x060153B9 RID: 86969 RVA: 0x0070EA68 File Offset: 0x0070CC68
		public void method_0(Result<string> result)
		{
			this.gclass3926_0.Bool_3 = false;
			if (result.Failed)
			{
				return;
			}
			if (this.gclass3926_0.GetMatchingType(this.gclass3926_0.String_0) == EMatchingType.Single)
			{
				this.gclass3926_0.method_33(this.gclass3926_0.String_0);
			}
			this.gclass3926_0.method_35(new GClass1413
			{
				From = this.gclass3926_0.String_0,
				To = this.player.AccountId,
				RequestId = result.Value,
				FromProfile = this.player.Clone()
			});
			Action action = this.callback;
			if (action != null)
			{
				action();
			}
			GClass3752.RequestGlobalRedraw();
		}

		// Token: 0x04011F5C RID: 73564
		public GClass3926<T> gclass3926_0;

		// Token: 0x04011F5D RID: 73565
		public GroupPlayerViewModelClass player;

		// Token: 0x04011F5E RID: 73566
		public Action callback;
	}

	// Token: 0x02003717 RID: 14103
	[CompilerGenerated]
	public class Class3290
	{
		// Token: 0x060153BB RID: 86971 RVA: 0x0025EB75 File Offset: 0x0025CD75
		public bool method_0(GClass1413 item)
		{
			return item.To == this.playerAid;
		}

		// Token: 0x060153BC RID: 86972 RVA: 0x0025EB88 File Offset: 0x0025CD88
		public void method_1(IResult result)
		{
			if (result.Failed)
			{
				return;
			}
			this.gclass3926_0.method_37(this.playerAid);
			Action action = this.callback;
			if (action != null)
			{
				action();
			}
			GClass3752.RequestGlobalRedraw();
		}

		// Token: 0x04011F5F RID: 73567
		public string playerAid;

		// Token: 0x04011F60 RID: 73568
		public GClass3926<T> gclass3926_0;

		// Token: 0x04011F61 RID: 73569
		public Action callback;
	}

	// Token: 0x02003718 RID: 14104
	[CompilerGenerated]
	public class Class3291
	{
		// Token: 0x060153BE RID: 86974 RVA: 0x0025EBC2 File Offset: 0x0025CDC2
		public void method_0(IResult result)
		{
			if (result.Failed)
			{
				return;
			}
			this.gclass3926_0.method_34(this.playerAid);
			Action action = this.callback;
			if (action != null)
			{
				action();
			}
			GClass3752.RequestGlobalRedraw();
		}

		// Token: 0x04011F62 RID: 73570
		public GClass3926<T> gclass3926_0;

		// Token: 0x04011F63 RID: 73571
		public string playerAid;

		// Token: 0x04011F64 RID: 73572
		public Action callback;
	}

	// Token: 0x02003719 RID: 14105
	[CompilerGenerated]
	public class Class3292
	{
		// Token: 0x060153C0 RID: 86976 RVA: 0x0025EBFC File Offset: 0x0025CDFC
		public bool method_0(GClass1413 invite)
		{
			return invite.To == this.playerAid;
		}

		// Token: 0x04011F65 RID: 73573
		public string playerAid;
	}

	// Token: 0x0200371A RID: 14106
	[CompilerGenerated]
	public class Class3293
	{
		// Token: 0x060153C2 RID: 86978 RVA: 0x0025EC17 File Offset: 0x0025CE17
		public bool method_0(GroupPlayerViewModelClass groupPlayer)
		{
			return groupPlayer.AccountId == this.profileAid;
		}

		// Token: 0x04011F66 RID: 73574
		public string profileAid;
	}

	// Token: 0x0200371B RID: 14107
	[CompilerGenerated]
	public class Class3294
	{
		// Token: 0x060153C4 RID: 86980 RVA: 0x0025EC32 File Offset: 0x0025CE32
		public void method_0(IResult result)
		{
			if (result.Failed)
			{
				return;
			}
			this.gclass3926_0.method_15(true, this.callback);
		}

		// Token: 0x060153C5 RID: 86981 RVA: 0x0025EC4F File Offset: 0x0025CE4F
		public void method_1(IResult result)
		{
			if (result.Failed)
			{
				return;
			}
			this.gclass3926_0.method_15(false, this.callback);
		}

		// Token: 0x04011F67 RID: 73575
		public GClass3926<T> gclass3926_0;

		// Token: 0x04011F68 RID: 73576
		public Action callback;
	}

	// Token: 0x0200371C RID: 14108
	[CompilerGenerated]
	public class Class3295
	{
		// Token: 0x060153C7 RID: 86983 RVA: 0x0025EC74 File Offset: 0x0025CE74
		public bool method_0(GroupPlayerDataClass player)
		{
			return player.AccountId == this.notification.Aid;
		}

		// Token: 0x060153C8 RID: 86984 RVA: 0x0025EC8C File Offset: 0x0025CE8C
		public bool method_1(GClass1413 i)
		{
			return i.Id != this.invite.Id;
		}

		// Token: 0x04011F69 RID: 73577
		public GClass2507 notification;

		// Token: 0x04011F6A RID: 73578
		public GClass1413 invite;
	}

	// Token: 0x0200371D RID: 14109
	[CompilerGenerated]
	public class Class3296
	{
		// Token: 0x060153CA RID: 86986 RVA: 0x0025ECAC File Offset: 0x0025CEAC
		public bool method_0(GClass1413 item)
		{
			return item.From == this.ownerAid;
		}

		// Token: 0x04011F6B RID: 73579
		public string ownerAid;
	}

	// Token: 0x0200371E RID: 14110
	[CompilerGenerated]
	public class Class3297
	{
		// Token: 0x060153CC RID: 86988 RVA: 0x0025ECC7 File Offset: 0x0025CEC7
		public bool method_0(GroupPlayerViewModelClass player)
		{
			return player.AccountId == this.playerAid;
		}

		// Token: 0x04011F6C RID: 73580
		public string playerAid;
	}

	// Token: 0x0200371F RID: 14111
	[CompilerGenerated]
	public class Class3298
	{
		// Token: 0x060153CE RID: 86990 RVA: 0x0025ECE2 File Offset: 0x0025CEE2
		public bool method_0(GroupPlayerViewModelClass player)
		{
			return player.AccountId == this.playerAid;
		}

		// Token: 0x04011F6D RID: 73581
		public string playerAid;
	}

	// Token: 0x02003720 RID: 14112
	[CompilerGenerated]
	public class Class3299
	{
		// Token: 0x060153D0 RID: 86992 RVA: 0x0025ECFD File Offset: 0x0025CEFD
		public bool method_0(GClass1413 x)
		{
			return x.To == this.playerAid;
		}

		// Token: 0x04011F6E RID: 73582
		public string playerAid;
	}

	// Token: 0x02003721 RID: 14113
	[CompilerGenerated]
	public class Class3300
	{
		// Token: 0x060153D2 RID: 86994 RVA: 0x0025ED18 File Offset: 0x0025CF18
		public bool method_0(GroupPlayerViewModelClass p)
		{
			return p.AccountId != this.player.AccountId;
		}

		// Token: 0x060153D3 RID: 86995 RVA: 0x0025ED30 File Offset: 0x0025CF30
		public bool method_1(GroupPlayerViewModelClass x)
		{
			return x.AccountId == this.player.AccountId;
		}

		// Token: 0x04011F6F RID: 73583
		public GroupPlayerViewModelClass player;
	}

	// Token: 0x02003722 RID: 14114
	[CompilerGenerated]
	public class Class3301
	{
		// Token: 0x060153D5 RID: 86997 RVA: 0x0025ED50 File Offset: 0x0025CF50
		public bool method_0(GroupPlayerViewModelClass gp)
		{
			return gp.AccountId != this.x.AccountId;
		}

		// Token: 0x04011F70 RID: 73584
		public GroupPlayerDataClass x;
	}

	// Token: 0x02003723 RID: 14115
	[CompilerGenerated]
	public class Class3302
	{
		// Token: 0x060153D7 RID: 86999 RVA: 0x0025ED70 File Offset: 0x0025CF70
		public bool method_0(GClass1413 x)
		{
			return x.To == this.fromAid;
		}

		// Token: 0x04011F71 RID: 73585
		public string fromAid;
	}
}
