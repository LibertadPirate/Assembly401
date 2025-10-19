using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.Ballistics;
using EFT.GlobalEvents;
using UnityEngine;

namespace EFT.Vehicle
{
	// Token: 0x02001B6C RID: 7020
	public class BTRVehicle : VehicleBase
	{
		// Token: 0x0600D54D RID: 54605 RVA: 0x00205284 File Offset: 0x00203484
		public void OnValidate()
		{
			this.ExplosionDistanceSqr = this._explosionDistance * this._explosionDistance;
		}

		// Token: 0x17002466 RID: 9318
		// (get) Token: 0x0600D54E RID: 54606 RVA: 0x00205299 File Offset: 0x00203499
		public IReadOnlyList<BTRPassenger> Passengers
		{
			get
			{
				return this._passengers;
			}
		}

		// Token: 0x14000389 RID: 905
		// (add) Token: 0x0600D54F RID: 54607 RVA: 0x00575028 File Offset: 0x00573228
		// (remove) Token: 0x0600D550 RID: 54608 RVA: 0x00575060 File Offset: 0x00573260
		public event Action<Player> OnPlayerAdded
		{
			[CompilerGenerated]
			add
			{
				Action<Player> action = this.action_0;
				Action<Player> action2;
				do
				{
					action2 = action;
					Action<Player> value2 = (Action<Player>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<Player>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<Player> action = this.action_0;
				Action<Player> action2;
				do
				{
					action2 = action;
					Action<Player> value2 = (Action<Player>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<Player>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x1400038A RID: 906
		// (add) Token: 0x0600D551 RID: 54609 RVA: 0x00575098 File Offset: 0x00573298
		// (remove) Token: 0x0600D552 RID: 54610 RVA: 0x005750D0 File Offset: 0x005732D0
		public event Action<Player> OnPlayerRemoved
		{
			[CompilerGenerated]
			add
			{
				Action<Player> action = this.action_1;
				Action<Player> action2;
				do
				{
					action2 = action;
					Action<Player> value2 = (Action<Player>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<Player>>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<Player> action = this.action_1;
				Action<Player> action2;
				do
				{
					action2 = action;
					Action<Player> value2 = (Action<Player>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<Player>>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x1400038B RID: 907
		// (add) Token: 0x0600D553 RID: 54611 RVA: 0x00575108 File Offset: 0x00573308
		// (remove) Token: 0x0600D554 RID: 54612 RVA: 0x00575140 File Offset: 0x00573340
		public event Action<Player> OnHitFromPlayer
		{
			[CompilerGenerated]
			add
			{
				Action<Player> action = this.action_2;
				Action<Player> action2;
				do
				{
					action2 = action;
					Action<Player> value2 = (Action<Player>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<Player>>(ref this.action_2, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<Player> action = this.action_2;
				Action<Player> action2;
				do
				{
					action2 = action;
					Action<Player> value2 = (Action<Player>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<Player>>(ref this.action_2, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x1400038C RID: 908
		// (add) Token: 0x0600D555 RID: 54613 RVA: 0x00575178 File Offset: 0x00573378
		// (remove) Token: 0x0600D556 RID: 54614 RVA: 0x005751B0 File Offset: 0x005733B0
		public event Action<byte, byte, bool> GoInEvent
		{
			[CompilerGenerated]
			add
			{
				Action<byte, byte, bool> action = this.action_3;
				Action<byte, byte, bool> action2;
				do
				{
					action2 = action;
					Action<byte, byte, bool> value2 = (Action<byte, byte, bool>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<byte, byte, bool>>(ref this.action_3, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<byte, byte, bool> action = this.action_3;
				Action<byte, byte, bool> action2;
				do
				{
					action2 = action;
					Action<byte, byte, bool> value2 = (Action<byte, byte, bool>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<byte, byte, bool>>(ref this.action_3, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x1400038D RID: 909
		// (add) Token: 0x0600D557 RID: 54615 RVA: 0x005751E8 File Offset: 0x005733E8
		// (remove) Token: 0x0600D558 RID: 54616 RVA: 0x00575220 File Offset: 0x00573420
		public event Action GoOutEvent
		{
			[CompilerGenerated]
			add
			{
				Action action = this.action_4;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_4, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.action_4;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_4, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600D559 RID: 54617 RVA: 0x002052A1 File Offset: 0x002034A1
		public override void Start()
		{
			this.method_47();
			this.method_48();
			this.gclass740_0 = new GClass740(this._killCollider, this._playerLayer, 20);
			base.Start();
			if (Singleton<AbstractGame>.Instance.GameType == EGameType.Offline)
			{
				this.method_26();
			}
		}

		// Token: 0x0600D55A RID: 54618 RVA: 0x00575258 File Offset: 0x00573458
		public override void Update()
		{
			foreach (BTRPassenger passenger in this._passengers)
			{
				this.method_37(passenger);
			}
			if (base.BtrState == EBtrState.Running)
			{
				this.gclass740_0.OverlapNonAlloc(new Action<Collider>(this.method_27));
			}
			this.method_35();
			base.Update();
		}

		// Token: 0x0600D55B RID: 54619 RVA: 0x002052E0 File Offset: 0x002034E0
		public override void ExtractPassengers()
		{
			this.EveryoneGoOut();
		}

		// Token: 0x0600D55C RID: 54620 RVA: 0x005752D8 File Offset: 0x005734D8
		public void method_26()
		{
			MeshRenderer[] componentsInChildren = base.gameObject.GetComponentsInChildren<MeshRenderer>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].enabled = false;
			}
		}

		// Token: 0x0600D55D RID: 54621 RVA: 0x00575308 File Offset: 0x00573508
		public void method_27(Collider targetCollider)
		{
			Player playerByCollider = Singleton<GameWorld>.Instance.GetPlayerByCollider(targetCollider);
			if (playerByCollider == null || playerByCollider == null)
			{
				return;
			}
			Player player = playerByCollider;
			BTRPassenger btrpassenger;
			if (this.IsPassenger(player, out btrpassenger))
			{
				return;
			}
			this.method_29(player);
		}

		// Token: 0x0600D55E RID: 54622 RVA: 0x00575344 File Offset: 0x00573544
		public DamageInfoStruct method_28(IPlayer player, BodyPartCollider partCollider)
		{
			return new DamageInfoStruct
			{
				DamageType = EDamageType.Btr,
				Damage = 100f,
				PenetrationPower = 100f,
				Direction = (base.transform.position - player.Position).normalized,
				HitCollider = partCollider.Collider,
				HitNormal = Vector3.zero,
				HitPoint = partCollider.Collider.transform.position,
				HittedBallisticCollider = partCollider,
				IsForwardHit = true
			};
		}

		// Token: 0x0600D55F RID: 54623 RVA: 0x005753E4 File Offset: 0x005735E4
		public void method_29(IPlayer player)
		{
			if (player.HealthController.DamageCoeff == 0f)
			{
				return;
			}
			foreach (BodyPartCollider bodyPartCollider in player.PlayerBones.BodyPartColliders)
			{
				if (bodyPartCollider.BodyPartType == EBodyPart.Head)
				{
					bodyPartCollider.ApplyHit(this.method_28(player, bodyPartCollider), ShotIdStruct.EMPTY_SHOT_ID);
				}
			}
		}

		// Token: 0x0600D560 RID: 54624 RVA: 0x002052E8 File Offset: 0x002034E8
		public override void HitFromPlayer(Player player)
		{
			base.HitFromPlayer(player);
			this.AddPlayerToBlackList(player);
			Action<Player> action = this.action_2;
			if (action != null)
			{
				action(player);
			}
			Singleton<BotEventHandler>.Instance.InterruptTraderServiceBtrSupportByBetrayer(player);
		}

		// Token: 0x0600D561 RID: 54625 RVA: 0x00205315 File Offset: 0x00203515
		public override bool IsDoorsClosed()
		{
			return this.LeftSideState == 0 && this.RightSideState == 0;
		}

		// Token: 0x0600D562 RID: 54626 RVA: 0x00575440 File Offset: 0x00573640
		public bool IsPassenger(IPlayer player, out BTRPassenger passengerInfo)
		{
			foreach (BTRPassenger btrpassenger in this._passengers)
			{
				if (btrpassenger.Player == player as LocalPlayer)
				{
					passengerInfo = btrpassenger;
					return true;
				}
			}
			passengerInfo = null;
			return false;
		}

		// Token: 0x0600D563 RID: 54627 RVA: 0x005754B0 File Offset: 0x005736B0
		public bool IsInBlackList(Player player)
		{
			if (string.IsNullOrEmpty(player.GroupId))
			{
				using (List<Player>.Enumerator enumerator = this.list_0.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Player y = enumerator.Current;
						if (player == y)
						{
							return true;
						}
					}
					return false;
				}
			}
			foreach (string b in this.list_1)
			{
				if (player.GroupId == b)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600D564 RID: 54628 RVA: 0x0020532A File Offset: 0x0020352A
		public bool method_30(IPlayer player)
		{
			return player.Profile.FenceInfo.FenceLoyalty.CanInteractWithBtr;
		}

		// Token: 0x0600D565 RID: 54629 RVA: 0x00205341 File Offset: 0x00203541
		public void AddPlayerToBlackList(Player player)
		{
			if (this.IsInBlackList(player))
			{
				return;
			}
			if (string.IsNullOrEmpty(player.GroupId))
			{
				this.list_0.Add(player);
			}
			else
			{
				this.list_1.Add(player.GroupId);
			}
			this.method_44(player, EBtrInteractionStatus.Blacklisted);
		}

		// Token: 0x0600D566 RID: 54630 RVA: 0x00205381 File Offset: 0x00203581
		public void RemoveFromBlackList(Player player)
		{
			this.list_0.Remove(player);
		}

		// Token: 0x0600D567 RID: 54631 RVA: 0x00205390 File Offset: 0x00203590
		public void ClearBlacklist()
		{
			this.list_0.Clear();
			this.list_1.Clear();
		}

		// Token: 0x0600D568 RID: 54632 RVA: 0x0057556C File Offset: 0x0057376C
		public void GoOutFromServer(Player player)
		{
			BTRPassenger passenger;
			if (!this.IsPassenger(player, out passenger))
			{
				return;
			}
			this.method_33(passenger);
		}

		// Token: 0x0600D569 RID: 54633 RVA: 0x0057558C File Offset: 0x0057378C
		public void EveryoneGoOut()
		{
			foreach (BTRPassenger passenger in this._passengers)
			{
				this.method_33(passenger);
			}
		}

		// Token: 0x0600D56A RID: 54634 RVA: 0x005755E0 File Offset: 0x005737E0
		public void method_31(Player player, PlayerInteractPacket packet)
		{
			BTRPassenger btrpassenger;
			if (this.IsPassenger(player, out btrpassenger))
			{
				return;
			}
			player.IsInBufferZone = true;
			this._passengers.Add(new BTRPassenger
			{
				Player = player,
				SideId = packet.SideId,
				SlotId = packet.SlotId
			});
			Action<Player> action = this.action_0;
			if (action == null)
			{
				return;
			}
			action(player);
		}

		// Token: 0x0600D56B RID: 54635 RVA: 0x00575640 File Offset: 0x00573840
		public void method_32(Player player)
		{
			BTRPassenger btrpassenger;
			if (!this.IsPassenger(player, out btrpassenger))
			{
				return;
			}
			int i = 0;
			while (i < this._passengers.Count)
			{
				if (this._passengers[i].Player != player)
				{
					i++;
				}
				else
				{
					player.IsInBufferZone = false;
					this._passengers.RemoveAt(i);
					Action<Player> action = this.action_1;
					if (action == null)
					{
						return;
					}
					action(player);
					return;
				}
			}
		}

		// Token: 0x0600D56C RID: 54636 RVA: 0x002053A8 File Offset: 0x002035A8
		public void method_33(BTRPassenger passenger)
		{
			if (this.list_2.Contains(passenger))
			{
				return;
			}
			this.list_2.Add(passenger);
		}

		// Token: 0x0600D56D RID: 54637 RVA: 0x002053C5 File Offset: 0x002035C5
		public void method_34(BTRPassenger passenger)
		{
			if (!this.list_2.Contains(passenger))
			{
				return;
			}
			this.list_2.Remove(passenger);
		}

		// Token: 0x0600D56E RID: 54638 RVA: 0x005756B0 File Offset: 0x005738B0
		public void method_35()
		{
			foreach (BTRPassenger btrpassenger in this._passengers)
			{
				if (this.IsInBlackList(btrpassenger.Player))
				{
					this.method_33(btrpassenger);
				}
			}
			for (int i = 0; i < this.list_2.Count; i++)
			{
				EBtrInteractionStatus ebtrInteractionStatus = this.method_38(this.list_2[i]);
				if (ebtrInteractionStatus == EBtrInteractionStatus.Confirmed || ebtrInteractionStatus == EBtrInteractionStatus.EmptySlot)
				{
					this.list_2.RemoveAt(i);
				}
			}
		}

		// Token: 0x0600D56F RID: 54639 RVA: 0x002053E3 File Offset: 0x002035E3
		public Transform method_36(BTRPassenger passenger)
		{
			if (passenger.SideId != 0)
			{
				if (passenger.SlotId != 0)
				{
					return this._rightSlot1Point;
				}
				return this._rightSlot0Point;
			}
			else
			{
				if (passenger.SlotId != 0)
				{
					return this._leftSlot1Point;
				}
				return this._leftSlot0Point;
			}
		}

		// Token: 0x0600D570 RID: 54640 RVA: 0x00575750 File Offset: 0x00573950
		public void method_37(BTRPassenger passenger)
		{
			Vector3 position = this.method_36(passenger).position;
			if (passenger.Player == null)
			{
				return;
			}
			passenger.Player.Teleport(position, false);
		}

		// Token: 0x0600D571 RID: 54641 RVA: 0x00575788 File Offset: 0x00573988
		public EBtrInteractionStatus method_38(BTRPassenger passenger)
		{
			return this.method_39(passenger.Player, new PlayerInteractPacket
			{
				HasInteraction = true,
				InteractionType = EInteractionType.GoOut,
				SideId = passenger.SideId,
				SlotId = passenger.SlotId
			});
		}

		// Token: 0x0600D572 RID: 54642 RVA: 0x005757D4 File Offset: 0x005739D4
		public void Interact(Player player, PlayerInteractPacket packet)
		{
			EBtrInteractionStatus status = this.method_39(player, packet);
			this.method_44(player, status);
		}

		// Token: 0x0600D573 RID: 54643 RVA: 0x005757F4 File Offset: 0x005739F4
		public EBtrInteractionStatus method_39(Player player, PlayerInteractPacket packet)
		{
			if (packet.InteractionType == EInteractionType.GoIn && (this.IsInBlackList(player) || !this.method_30(player)))
			{
				return EBtrInteractionStatus.Blacklisted;
			}
			if (packet.InteractionType == EInteractionType.GoIn && (base.BtrState == EBtrState.Running || this.timeToEndPause < 1f))
			{
				return EBtrInteractionStatus.BusyBTR;
			}
			EBtrSide sideId = (EBtrSide)packet.SideId;
			if (sideId != EBtrSide.Left)
			{
				if (sideId != EBtrSide.Right)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (this.RightSideState == 1)
				{
					return EBtrInteractionStatus.BusySide;
				}
				this.RightSideState = 1;
				this.method_50().HandleExceptions();
				byte slotId = packet.SlotId;
				if (slotId == 0)
				{
					return this.method_40(player, packet, ref this.RightSlot0State);
				}
				if (slotId != 1)
				{
					throw new ArgumentOutOfRangeException();
				}
				return this.method_40(player, packet, ref this.RightSlot1State);
			}
			else
			{
				if (this.LeftSideState == 1)
				{
					return EBtrInteractionStatus.BusySide;
				}
				this.LeftSideState = 1;
				this.method_49().HandleExceptions();
				byte slotId = packet.SlotId;
				if (slotId == 0)
				{
					return this.method_40(player, packet, ref this.LeftSlot0State);
				}
				if (slotId != 1)
				{
					throw new ArgumentOutOfRangeException();
				}
				return this.method_40(player, packet, ref this.LeftSlot1State);
			}
		}

		// Token: 0x0600D574 RID: 54644 RVA: 0x005758F0 File Offset: 0x00573AF0
		public EBtrInteractionStatus method_40(Player player, PlayerInteractPacket packet, ref byte slot)
		{
			EInteractionType interactionType = packet.InteractionType;
			if (interactionType != EInteractionType.GoIn)
			{
				if (interactionType != EInteractionType.GoOut)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (slot == 0)
				{
					return EBtrInteractionStatus.EmptySlot;
				}
				slot = 0;
				BTRControllerClass.Instance.LocalGoOut(player, packet.SideId, packet.SlotId, false);
				this.method_41(player, false);
				this.method_32(player);
			}
			else
			{
				if (slot == 1)
				{
					return EBtrInteractionStatus.BusySlot;
				}
				slot = 1;
				BTRControllerClass.Instance.LocalGoIn(player, packet.SideId, packet.SlotId, false);
				this.method_41(player, true);
				this.method_31(player, packet);
			}
			return EBtrInteractionStatus.Confirmed;
		}

		// Token: 0x0600D575 RID: 54645 RVA: 0x00205418 File Offset: 0x00203618
		public void method_41(Player player, bool flag)
		{
			(player as LocalPlayer).IgnoreDamage(flag);
		}

		// Token: 0x0600D576 RID: 54646 RVA: 0x00575978 File Offset: 0x00573B78
		public void method_42(BTRPassenger passenger, byte state)
		{
			EBtrSide sideId = (EBtrSide)passenger.SideId;
			if (sideId == EBtrSide.Left)
			{
				this.method_43(passenger.SlotId, ref this.LeftSlot0State, ref this.LeftSlot1State, state);
				return;
			}
			if (sideId != EBtrSide.Right)
			{
				throw new ArgumentOutOfRangeException();
			}
			this.method_43(passenger.SlotId, ref this.RightSlot0State, ref this.RightSlot1State, state);
		}

		// Token: 0x0600D577 RID: 54647 RVA: 0x00205426 File Offset: 0x00203626
		public void method_43(byte slot, ref byte slot0, ref byte slot1, byte state)
		{
			if (slot == 0)
			{
				slot0 = state;
				return;
			}
			if (slot != 1)
			{
				throw new ArgumentOutOfRangeException();
			}
			slot1 = state;
		}

		// Token: 0x0600D578 RID: 54648 RVA: 0x005759CC File Offset: 0x00573BCC
		public void method_44(Player player, EBtrInteractionStatus status)
		{
			int playerId = player.PlayerId;
			if (status - EBtrInteractionStatus.Blacklisted <= 2)
			{
				GlobalEventHandlerClass.CreateEvent<BtrNotificationInteractionMessageEvent>().Invoke(playerId, status);
			}
		}

		// Token: 0x0600D579 RID: 54649 RVA: 0x005759F4 File Offset: 0x00573BF4
		public override void OnIncomingToDestination(string pathID)
		{
			bool isAnyPassengerInGroupWithAggressor = this.method_45();
			bool isAnyEnemyNearBtr = this.method_46();
			GlobalEventHandlerClass.CreateEvent<BtrIncomingToDestinationGlobalEvent>().Invoke(pathID, isAnyPassengerInGroupWithAggressor, isAnyEnemyNearBtr);
			base.OnIncomingToDestination(pathID);
		}

		// Token: 0x0600D57A RID: 54650 RVA: 0x00575A24 File Offset: 0x00573C24
		public bool method_45()
		{
			if (this.list_1.Count == 0)
			{
				return false;
			}
			foreach (string b in this.list_1)
			{
				using (List<BTRPassenger>.Enumerator enumerator2 = this._passengers.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						if (enumerator2.Current.Player.GroupId == b)
						{
							return true;
						}
					}
				}
			}
			return false;
		}

		// Token: 0x0600D57B RID: 54651 RVA: 0x00575AD4 File Offset: 0x00573CD4
		public bool method_46()
		{
			List<Player> allAlivePlayersList = Singleton<GameWorld>.Instance.AllAlivePlayersList;
			bool result = false;
			foreach (Player player in allAlivePlayersList)
			{
				foreach (BTRPassenger btrpassenger in this._passengers)
				{
					Player player2 = btrpassenger.Player;
					if (player.Id != player2.Id && !(player.GroupId == player2.GroupId) && (result = ((player.Position - player2.Position).sqrMagnitude < 900f)))
					{
						break;
					}
				}
			}
			return result;
		}

		// Token: 0x0600D57C RID: 54652 RVA: 0x00575BBC File Offset: 0x00573DBC
		public void method_47()
		{
			base.transform.tag = "Vehicle";
			Transform[] componentsInChildren = base.gameObject.GetComponentsInChildren<Transform>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].tag = "Vehicle";
			}
		}

		// Token: 0x0600D57D RID: 54653 RVA: 0x00575C00 File Offset: 0x00573E00
		public void method_48()
		{
			if (Singleton<AbstractGame>.Instance != null && Singleton<AbstractGame>.Instance.GameType == EGameType.Offline)
			{
				int layer = LayerMask.NameToLayer(this._offlineLayerMaskName);
				Transform[] componentsInChildren = base.gameObject.GetComponentsInChildren<Transform>();
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					componentsInChildren[i].gameObject.layer = layer;
				}
			}
		}

		// Token: 0x0600D57F RID: 54655 RVA: 0x00575C5C File Offset: 0x00573E5C
		[CompilerGenerated]
		public Task method_49()
		{
			BTRVehicle.Struct946 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.btrvehicle_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<BTRVehicle.Struct946>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600D580 RID: 54656 RVA: 0x00575CA0 File Offset: 0x00573EA0
		[CompilerGenerated]
		public Task method_50()
		{
			BTRVehicle.Struct947 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.btrvehicle_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<BTRVehicle.Struct947>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0400A4AE RID: 42158
		[SerializeField]
		private float _explosionDistance;

		// Token: 0x0400A4AF RID: 42159
		public float ExplosionDistanceSqr;

		// Token: 0x0400A4B0 RID: 42160
		public Transform bodyViewRoot;

		// Token: 0x0400A4B1 RID: 42161
		public BTRTurretServer BTRTurret;

		// Token: 0x0400A4B2 RID: 42162
		public Vector3 botPosition;

		// Token: 0x0400A4B3 RID: 42163
		[Header("SLOTS INFO")]
		public byte LeftSideState;

		// Token: 0x0400A4B4 RID: 42164
		public byte LeftSlot0State;

		// Token: 0x0400A4B5 RID: 42165
		public byte LeftSlot1State;

		// Token: 0x0400A4B6 RID: 42166
		public byte RightSideState;

		// Token: 0x0400A4B7 RID: 42167
		public byte RightSlot0State;

		// Token: 0x0400A4B8 RID: 42168
		public byte RightSlot1State;

		// Token: 0x0400A4B9 RID: 42169
		private const int int_5 = 2000;

		// Token: 0x0400A4BA RID: 42170
		private const float float_16 = 900f;

		// Token: 0x0400A4BB RID: 42171
		[SerializeField]
		private List<BTRPassenger> _passengers = new List<BTRPassenger>();

		// Token: 0x0400A4BC RID: 42172
		private readonly List<Player> list_0 = new List<Player>();

		// Token: 0x0400A4BD RID: 42173
		private readonly List<string> list_1 = new List<string>();

		// Token: 0x0400A4BE RID: 42174
		private readonly List<BTRPassenger> list_2 = new List<BTRPassenger>();

		// Token: 0x0400A4BF RID: 42175
		[SerializeField]
		private Transform _leftSlot0Point;

		// Token: 0x0400A4C0 RID: 42176
		[SerializeField]
		private Transform _leftSlot1Point;

		// Token: 0x0400A4C1 RID: 42177
		[SerializeField]
		private Transform _rightSlot0Point;

		// Token: 0x0400A4C2 RID: 42178
		[SerializeField]
		private Transform _rightSlot1Point;

		// Token: 0x0400A4C3 RID: 42179
		[Header("BOX KILLER")]
		[SerializeField]
		private BoxCollider _killCollider;

		// Token: 0x0400A4C4 RID: 42180
		[SerializeField]
		private LayerMask _playerLayer;

		// Token: 0x0400A4C5 RID: 42181
		private GClass740 gclass740_0;

		// Token: 0x0400A4C6 RID: 42182
		[CompilerGenerated]
		private Action<Player> action_0;

		// Token: 0x0400A4C7 RID: 42183
		[CompilerGenerated]
		private Action<Player> action_1;

		// Token: 0x0400A4C8 RID: 42184
		[CompilerGenerated]
		private Action<Player> action_2;

		// Token: 0x0400A4C9 RID: 42185
		[CompilerGenerated]
		private Action<byte, byte, bool> action_3;

		// Token: 0x0400A4CA RID: 42186
		[CompilerGenerated]
		private Action action_4;

		// Token: 0x0400A4CB RID: 42187
		[SerializeField]
		private string _offlineLayerMaskName = "HitCollider";

		// Token: 0x0400A4CC RID: 42188
		[SerializeField]
		private List<BallisticCollider> _ballisticColliders;
	}
}
