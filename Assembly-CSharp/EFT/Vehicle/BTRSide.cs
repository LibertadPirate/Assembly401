using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.Communications;
using EFT.NextObservedPlayer;
using UnityEngine;

namespace EFT.Vehicle
{
	// Token: 0x02001B59 RID: 7001
	[DefaultExecutionOrder(1)]
	public class BTRSide : MonoBehaviour, GInterface177
	{
		// Token: 0x17002459 RID: 9305
		// (get) Token: 0x0600D4A7 RID: 54439 RVA: 0x00204C47 File Offset: 0x00202E47
		// (set) Token: 0x0600D4A8 RID: 54440 RVA: 0x00204C4F File Offset: 0x00202E4F
		public BTRSide.EState State
		{
			get
			{
				return this._state;
			}
			set
			{
				if (this._state != value)
				{
					Action<BTRSide.EState, BTRSide.EState> onStateChanged = this.OnStateChanged;
					if (onStateChanged != null)
					{
						onStateChanged(this._state, value);
					}
				}
				this._state = value;
			}
		}

		// Token: 0x14000386 RID: 902
		// (add) Token: 0x0600D4A9 RID: 54441 RVA: 0x00572514 File Offset: 0x00570714
		// (remove) Token: 0x0600D4AA RID: 54442 RVA: 0x0057254C File Offset: 0x0057074C
		public event Action<BTRSide.EState, BTRSide.EState> OnStateChanged;

		// Token: 0x1700245A RID: 9306
		// (get) Token: 0x0600D4AB RID: 54443 RVA: 0x00204C79 File Offset: 0x00202E79
		// (set) Token: 0x0600D4AC RID: 54444 RVA: 0x00204C81 File Offset: 0x00202E81
		public BTRView BtrView { get; set; }

		// Token: 0x0600D4AD RID: 54445 RVA: 0x00204C8A File Offset: 0x00202E8A
		public void Init(BTRView btrView)
		{
			this.BtrView = btrView;
		}

		// Token: 0x0600D4AE RID: 54446 RVA: 0x00204C93 File Offset: 0x00202E93
		public void SyncStateFromServer(byte state, byte place0State, byte place1State)
		{
			this.State = (BTRSide.EState)state;
			this._btrPlaces[0].SyncStateFromServer(place0State);
			this._btrPlaces[1].SyncStateFromServer(place1State);
		}

		// Token: 0x0600D4AF RID: 54447 RVA: 0x00572584 File Offset: 0x00570784
		public bool[] SideInfo()
		{
			bool[] array = new bool[this._btrPlaces.Length];
			for (int i = 0; i < this._btrPlaces.Length; i++)
			{
				array[i] = (this._btrPlaces[i].State == BTRPlace.EState.Free);
			}
			return array;
		}

		// Token: 0x0600D4B0 RID: 54448 RVA: 0x005725C8 File Offset: 0x005707C8
		public bool TryGetPlace(out byte placeId)
		{
			placeId = 0;
			if (this.State == BTRSide.EState.Busy)
			{
				NotificationManagerClass.DisplaySingletonWarningNotification(string.Format("Btr/InteractionMessage".Localized(null), EBtrInteractionStatus.BusyDoor.LocalizedEnum(null)), ENotificationDurationType.Default);
				return false;
			}
			byte b = 0;
			while ((int)b < this._btrPlaces.Length)
			{
				if (this._btrPlaces[(int)b].State == BTRPlace.EState.Free)
				{
					placeId = b;
					return true;
				}
				b += 1;
			}
			NotificationManagerClass.DisplaySingletonWarningNotification(string.Format("Btr/InteractionMessage".Localized(null), EBtrInteractionStatus.BusySide.LocalizedEnum(null)), ENotificationDurationType.Default);
			return false;
		}

		// Token: 0x0600D4B1 RID: 54449 RVA: 0x00572648 File Offset: 0x00570848
		public bool TryGetCachedPlace(out byte placeId)
		{
			placeId = 0;
			ValueTuple<Player, int> localPassenger = this._localPassenger;
			Player item = localPassenger.Item1;
			int item2 = localPassenger.Item2;
			if (item == null && item2 == 0)
			{
				return false;
			}
			if (this._localPassenger.Item1 == null)
			{
				return false;
			}
			placeId = (byte)this._localPassenger.Item2;
			return true;
		}

		// Token: 0x0600D4B2 RID: 54450 RVA: 0x00204CB8 File Offset: 0x00202EB8
		public bool DistanceCheck(Vector3 position)
		{
			return Vector3.SqrMagnitude(base.transform.position - position) <= this._interactionDistanceSqr;
		}

		// Token: 0x0600D4B3 RID: 54451 RVA: 0x005726A0 File Offset: 0x005708A0
		public PlayerInteractPacket GetInteractWithBtrPacket(byte placeId, EInteractionType interaction)
		{
			return new PlayerInteractPacket
			{
				HasInteraction = true,
				InteractionType = interaction,
				SideId = this.BtrView.GetSideId(this),
				SlotId = placeId,
				Fast = false
			};
		}

		// Token: 0x0600D4B4 RID: 54452 RVA: 0x005726EC File Offset: 0x005708EC
		public bool method_0(Player player, out ApproachStateClass approachState)
		{
			IPlayerStateContainerBehaviour[] getInitedMovementState = player.MovementContext.GetInitedMovementState;
			for (int i = 0; i < getInitedMovementState.Length; i++)
			{
				ApproachStateClass approachStateClass = getInitedMovementState[i].EncapsulatedState as ApproachStateClass;
				if (approachStateClass != null)
				{
					approachState = approachStateClass;
					return true;
				}
			}
			approachState = null;
			return false;
		}

		// Token: 0x0600D4B5 RID: 54453 RVA: 0x00572730 File Offset: 0x00570930
		public Task ProcessApproach(Player player, Vector3 start, Vector3 target)
		{
			BTRSide.Struct938 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.btrside_0 = this;
			@struct.player = player;
			@struct.start = start;
			@struct.target = target;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<BTRSide.Struct938>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600D4B6 RID: 54454 RVA: 0x0057278C File Offset: 0x0057098C
		public void method_1()
		{
			if (this._doors == null)
			{
				return;
			}
			foreach (BTRDoor btrdoor in this._doors)
			{
				if (btrdoor != null)
				{
					btrdoor.Init();
					btrdoor.Set(false, true);
				}
			}
		}

		// Token: 0x0600D4B7 RID: 54455 RVA: 0x005727CC File Offset: 0x005709CC
		public void method_2()
		{
			if (this._doors == null)
			{
				return;
			}
			foreach (BTRDoor btrdoor in this._doors)
			{
				if (btrdoor != null)
				{
					btrdoor.Dispose();
				}
			}
		}

		// Token: 0x0600D4B8 RID: 54456 RVA: 0x00572808 File Offset: 0x00570A08
		public void method_3(bool open)
		{
			BTRDoor[] doors = this._doors;
			for (int i = 0; i < doors.Length; i++)
			{
				doors[i].Set(open, false);
			}
		}

		// Token: 0x0600D4B9 RID: 54457 RVA: 0x00572834 File Offset: 0x00570A34
		public bool IsPlayerInRange(IPlayer player)
		{
			return (player.Position - this._startPoint.position).sqrMagnitude < 3f;
		}

		// Token: 0x0600D4BA RID: 54458 RVA: 0x00572868 File Offset: 0x00570A68
		public void method_4(bool subscribe)
		{
			foreach (BTRPlace btrplace in this._btrPlaces)
			{
				if (subscribe)
				{
					btrplace.OnStateChanged += this.method_7;
				}
				else
				{
					btrplace.OnStateChanged -= this.method_7;
				}
			}
		}

		// Token: 0x0600D4BB RID: 54459 RVA: 0x00204CDB File Offset: 0x00202EDB
		public void method_5(bool subscribe)
		{
			if (subscribe)
			{
				this.OnStateChanged += this.method_6;
				return;
			}
			this.OnStateChanged -= this.method_6;
		}

		// Token: 0x0600D4BC RID: 54460 RVA: 0x00204D05 File Offset: 0x00202F05
		public void method_6(BTRSide.EState previousState, BTRSide.EState newState)
		{
			this.method_3(newState == BTRSide.EState.Busy);
		}

		// Token: 0x0600D4BD RID: 54461 RVA: 0x00204D11 File Offset: 0x00202F11
		public void method_7()
		{
			this.BtrView.PlaceUpdated = true;
		}

		// Token: 0x0600D4BE RID: 54462 RVA: 0x00204D1F File Offset: 0x00202F1F
		public void AddPassenger(Player player, int placeId)
		{
			player.Transform.Original.parent = this._startPoint;
			this.method_8(player);
			this._localPassenger = new ValueTuple<Player, int>(player, placeId);
			this.method_9();
		}

		// Token: 0x0600D4BF RID: 54463 RVA: 0x00204D51 File Offset: 0x00202F51
		public void AddPassenger(ObservedPlayerView player, int placeId)
		{
			player.Transform.Original.parent = this._startPoint;
			this.method_8(player);
			this._observedPassengers.Add(new ValueTuple<ObservedPlayerView, int>(player, placeId));
			this.method_10();
		}

		// Token: 0x0600D4C0 RID: 54464 RVA: 0x00204D88 File Offset: 0x00202F88
		public void method_8(IPlayer player)
		{
			player.Transform.Original.localPosition = Vector3.zero;
			player.Transform.Original.localRotation = Quaternion.identity;
		}

		// Token: 0x0600D4C1 RID: 54465 RVA: 0x00204DB4 File Offset: 0x00202FB4
		public void RemovePassenger(Player player)
		{
			this._localPassenger = default(ValueTuple<Player, int>);
			player.Transform.Original.parent = null;
		}

		// Token: 0x0600D4C2 RID: 54466 RVA: 0x005728B8 File Offset: 0x00570AB8
		public void RemovePassenger(ObservedPlayerView player)
		{
			for (int i = 0; i < this._observedPassengers.Count; i++)
			{
				if (this._observedPassengers[i].Item1 == player)
				{
					this._observedPassengers.RemoveAt(i);
				}
			}
			player.Transform.Original.parent = null;
		}

		// Token: 0x0600D4C3 RID: 54467 RVA: 0x00204DD3 File Offset: 0x00202FD3
		public void Start()
		{
			this.method_1();
			this.method_4(true);
			this.method_5(true);
		}

		// Token: 0x0600D4C4 RID: 54468 RVA: 0x00204DE9 File Offset: 0x00202FE9
		public void OnDestroy()
		{
			this.method_2();
			this.method_4(false);
			this.method_5(false);
		}

		// Token: 0x0600D4C5 RID: 54469 RVA: 0x00204DFF File Offset: 0x00202FFF
		public void Update()
		{
			this.method_9();
		}

		// Token: 0x0600D4C6 RID: 54470 RVA: 0x00204E07 File Offset: 0x00203007
		public void LateUpdate()
		{
			this.method_10();
		}

		// Token: 0x0600D4C7 RID: 54471 RVA: 0x00572914 File Offset: 0x00570B14
		public void method_9()
		{
			ValueTuple<Player, int> localPassenger = this._localPassenger;
			Player item = localPassenger.Item1;
			int item2 = localPassenger.Item2;
			if (item == null && item2 == 0)
			{
				return;
			}
			if (this._localPassenger.Item1 == null)
			{
				return;
			}
			switch (this._localPassenger.Item1.BtrState)
			{
			case EPlayerBtrState.GoIn:
			case EPlayerBtrState.GoOut:
				this.method_12(this._startPoint.position);
				this.method_13();
				return;
			case EPlayerBtrState.Inside:
				this.method_12(this.method_11(this._localPassenger.Item2));
				this.method_13();
				this.method_14();
				return;
			default:
				return;
			}
		}

		// Token: 0x0600D4C8 RID: 54472 RVA: 0x005729B8 File Offset: 0x00570BB8
		public void ApplyPlayerRotation(MovementContext movementContext, Vector3 start, Vector3 target)
		{
			Vector2 vector = movementContext.CalculateLookAtDirection(target, start, 0f);
			movementContext.SetDirectlyLookRotations(vector, vector);
		}

		// Token: 0x0600D4C9 RID: 54473 RVA: 0x005729DC File Offset: 0x00570BDC
		public void method_10()
		{
			foreach (ValueTuple<ObservedPlayerView, int> passenger in this._observedPassengers)
			{
				BTRSide.Struct937 @struct;
				@struct.passenger = passenger;
				if (!(@struct.passenger.Item1 == null))
				{
					switch (@struct.passenger.Item1.BtrState)
					{
					case EPlayerBtrState.GoIn:
					case EPlayerBtrState.GoOut:
						this.method_15(this._startPoint.position, ref @struct);
						break;
					case EPlayerBtrState.Inside:
						this.method_15(this.method_11(@struct.passenger.Item2), ref @struct);
						break;
					}
				}
			}
		}

		// Token: 0x0600D4CA RID: 54474 RVA: 0x00204E0F File Offset: 0x0020300F
		public Vector3 method_11(int placeId)
		{
			return this._btrPlaces[placeId].Point.position;
		}

		// Token: 0x0600D4CB RID: 54475 RVA: 0x00572A98 File Offset: 0x00570C98
		[return: TupleElementNames(new string[]
		{
			"start",
			"target"
		})]
		public ValueTuple<Vector3, Vector3> GoInPoints()
		{
			return new ValueTuple<Vector3, Vector3>(this._startPoint.position, this._goInPoint.position);
		}

		// Token: 0x0600D4CC RID: 54476 RVA: 0x00572AC0 File Offset: 0x00570CC0
		[return: TupleElementNames(new string[]
		{
			"start",
			"target"
		})]
		public ValueTuple<Vector3, Vector3> GoOutPoints()
		{
			return new ValueTuple<Vector3, Vector3>(this._startPoint.position, this._goOutPoint.position);
		}

		// Token: 0x0600D4CE RID: 54478 RVA: 0x00204E41 File Offset: 0x00203041
		[CompilerGenerated]
		public void method_12(Vector3 targetPosition)
		{
			this._localPassenger.Item1.Teleport(targetPosition, false);
		}

		// Token: 0x0600D4CF RID: 54479 RVA: 0x00572AE8 File Offset: 0x00570CE8
		[CompilerGenerated]
		public void method_13()
		{
			ValueTuple<Vector3, Vector3> valueTuple = this.GoInPoints();
			this.ApplyPlayerRotation(this._localPassenger.Item1.MovementContext, valueTuple.Item1, valueTuple.Item2);
		}

		// Token: 0x0600D4D0 RID: 54480 RVA: 0x00572B20 File Offset: 0x00570D20
		[CompilerGenerated]
		public void method_14()
		{
			float num = Mathf.Lerp(0f, 0.05f, Mathf.InverseLerp(0f, this.BtrView.MoveSpeed, this.BtrView.CurrentSpeed));
			if (num > Mathf.Epsilon)
			{
				this._localPassenger.Item1.ProceduralWeaponAnimation.ForceReact.HardShake(num);
			}
		}

		// Token: 0x0600D4D1 RID: 54481 RVA: 0x00572B80 File Offset: 0x00570D80
		[CompilerGenerated]
		public void method_15(Vector3 targetPosition, ref BTRSide.Struct937 struct937_0)
		{
			struct937_0.passenger.Item1.Transform.Original.position = targetPosition;
			struct937_0.passenger.Item1.Transform.Original.rotation = this._startPoint.rotation;
			if (struct937_0.passenger.Item1.PlayerAnimator.GetItemUse())
			{
				struct937_0.passenger.Item1.UpdateWeaponRoot();
			}
		}

		// Token: 0x0400A406 RID: 41990
		private const int MAX_PLACES = 2;

		// Token: 0x0400A407 RID: 41991
		private const float PLAYER_IN_RANGE_DISTANCE_SQR = 3f;

		// Token: 0x0400A408 RID: 41992
		private const float MAX_CAMERA_SHAKE = 0.05f;

		// Token: 0x0400A409 RID: 41993
		[SerializeField]
		private float _interactionDistanceSqr = 2f;

		// Token: 0x0400A40A RID: 41994
		[SerializeField]
		private Transform _startPoint;

		// Token: 0x0400A40B RID: 41995
		[SerializeField]
		private Transform _goInPoint;

		// Token: 0x0400A40C RID: 41996
		[SerializeField]
		private Transform _goOutPoint;

		// Token: 0x0400A40D RID: 41997
		[SerializeField]
		private BTRPlace[] _btrPlaces;

		// Token: 0x0400A40E RID: 41998
		[SerializeField]
		private BTRDoor[] _doors;

		// Token: 0x0400A40F RID: 41999
		private BTRSide.EState _state;

		// Token: 0x0400A412 RID: 42002
		[TupleElementNames(new string[]
		{
			"player",
			"place"
		})]
		private ValueTuple<Player, int> _localPassenger;

		// Token: 0x0400A413 RID: 42003
		[TupleElementNames(new string[]
		{
			"player",
			"place"
		})]
		private readonly List<ValueTuple<ObservedPlayerView, int>> _observedPassengers = new List<ValueTuple<ObservedPlayerView, int>>();

		// Token: 0x02003258 RID: 12888
		public enum EState : byte
		{
			// Token: 0x04010EB2 RID: 69298
			Free,
			// Token: 0x04010EB3 RID: 69299
			Busy
		}

		// Token: 0x02003259 RID: 12889
		[CompilerGenerated]
		[StructLayout(LayoutKind.Auto)]
		public struct Struct937
		{
			// Token: 0x04010EB4 RID: 69300
			[TupleElementNames(new string[]
			{
				"player",
				"place"
			})]
			public ValueTuple<ObservedPlayerView, int> passenger;
		}
	}
}
