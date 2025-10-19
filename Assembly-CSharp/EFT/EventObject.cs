using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT.Ballistics;
using EFT.Interactive;
using EFT.UI;
using UnityEngine;

namespace EFT
{
	// Token: 0x020011FB RID: 4603
	public class EventObject : MonoBehaviour
	{
		// Token: 0x170015ED RID: 5613
		// (get) Token: 0x06009062 RID: 36962 RVA: 0x001D8A5F File Offset: 0x001D6C5F
		// (set) Token: 0x06009063 RID: 36963 RVA: 0x001D8A67 File Offset: 0x001D6C67
		public EventObject.EState State { get; set; }

		// Token: 0x170015EE RID: 5614
		// (get) Token: 0x06009064 RID: 36964 RVA: 0x001D8A70 File Offset: 0x001D6C70
		// (set) Token: 0x06009065 RID: 36965 RVA: 0x001D8A78 File Offset: 0x001D6C78
		public RunddansControllerAbstractClass Controller { get; set; }

		// Token: 0x170015EF RID: 5615
		// (get) Token: 0x06009066 RID: 36966 RVA: 0x001D8A81 File Offset: 0x001D6C81
		// (set) Token: 0x06009067 RID: 36967 RVA: 0x001D8A89 File Offset: 0x001D6C89
		public bool Handled { get; set; }

		// Token: 0x14000222 RID: 546
		// (add) Token: 0x06009068 RID: 36968 RVA: 0x004AE5E0 File Offset: 0x004AC7E0
		// (remove) Token: 0x06009069 RID: 36969 RVA: 0x004AE618 File Offset: 0x004AC818
		public event Action<EventObject.EState> OnStateChanged
		{
			[CompilerGenerated]
			add
			{
				Action<EventObject.EState> action = this.action_0;
				Action<EventObject.EState> action2;
				do
				{
					action2 = action;
					Action<EventObject.EState> value2 = (Action<EventObject.EState>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action<EventObject.EState>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action<EventObject.EState> action = this.action_0;
				Action<EventObject.EState> action2;
				do
				{
					action2 = action;
					Action<EventObject.EState> value2 = (Action<EventObject.EState>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action<EventObject.EState>>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600906A RID: 36970 RVA: 0x001D8A92 File Offset: 0x001D6C92
		public static string smethod_0(EventObject.EState state)
		{
			return string.Format("Generator/{0}", state);
		}

		// Token: 0x170015F0 RID: 5616
		// (get) Token: 0x0600906B RID: 36971 RVA: 0x004AE650 File Offset: 0x004AC850
		public bool InProgress
		{
			get
			{
				return (this.dateTime_0 - EFTDateTimeClass.UtcNow).TotalSeconds > 0.0;
			}
		}

		// Token: 0x170015F1 RID: 5617
		// (get) Token: 0x0600906C RID: 36972 RVA: 0x001D8AA4 File Offset: 0x001D6CA4
		public bool Boolean_0
		{
			get
			{
				return this.Handled && this.State == EventObject.EState.Running && this.InProgress;
			}
		}

		// Token: 0x14000223 RID: 547
		// (add) Token: 0x0600906D RID: 36973 RVA: 0x004AE680 File Offset: 0x004AC880
		// (remove) Token: 0x0600906E RID: 36974 RVA: 0x004AE6B8 File Offset: 0x004AC8B8
		public event Action OnFinish
		{
			[CompilerGenerated]
			add
			{
				Action action = this.action_1;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.action_1;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600906F RID: 36975 RVA: 0x001D8ABF File Offset: 0x001D6CBF
		public void OnEnable()
		{
			if (this.ballistics != null)
			{
				this.ballistics.OnHitAction += this.method_0;
			}
		}

		// Token: 0x06009070 RID: 36976 RVA: 0x001D8AE6 File Offset: 0x001D6CE6
		public void OnDisable()
		{
			if (this.ballistics != null)
			{
				this.ballistics.UnsubscribeHitAction();
			}
		}

		// Token: 0x06009071 RID: 36977 RVA: 0x004AE6F0 File Offset: 0x004AC8F0
		public void method_0(DamageInfoStruct damageInfo)
		{
			if (this.Controller != null && this.State != EventObject.EState.Disable)
			{
				if (this.Boolean_0)
				{
					int frameCount = Time.frameCount;
					if (this.int_0 == frameCount)
					{
						return;
					}
					float damage = damageInfo.Damage;
					if (damageInfo.DamageType == EDamageType.Melee && this.Controller.GetKnifeCritToBreak)
					{
						damage = this.float_1;
					}
					float num = this.float_1 - damage;
					this.float_1 = num;
					this.int_0 = frameCount;
					if (this.float_1 <= 0f)
					{
						this.SetState(EventObject.EState.Broken);
					}
				}
				return;
			}
		}

		// Token: 0x06009072 RID: 36978 RVA: 0x004AE77C File Offset: 0x004AC97C
		public void ExplosionCheck(IExplosiveItem grenadeItem, in Vector3 grenadePosition)
		{
			if (this.Controller == null || this.State == EventObject.EState.Disable)
			{
				return;
			}
			if (!this.Boolean_0)
			{
				return;
			}
			if ((grenadePosition - base.transform.position).sqrMagnitude <= this.Controller.GrenadeDistanceSqr)
			{
				this.ballistics.ApplyHit(new DamageInfoStruct
				{
					DamageType = EDamageType.Explosion,
					Damage = this.float_1,
					HitPoint = grenadePosition
				}, ShotIdStruct.EMPTY_SHOT_ID);
			}
		}

		// Token: 0x06009073 RID: 36979 RVA: 0x004AE810 File Offset: 0x004ACA10
		public void SetTime(ICollection<TransitPoint> points)
		{
			foreach (TransitPoint transitPoint in points)
			{
				if (transitPoint.parameters.events)
				{
					this.dateTime_0 = EFTDateTimeClass.UtcNow.AddSeconds((double)transitPoint.parameters.activateAfterSec);
					MonoBehaviourSingleton<GameUI>.Instance.EventStatePanel.dateTime = this.dateTime_0;
					break;
				}
			}
			if (this._trigger.Inside)
			{
				this.ShowPanel();
			}
		}

		// Token: 0x06009074 RID: 36980 RVA: 0x004AE8A8 File Offset: 0x004ACAA8
		public void FixedUpdate()
		{
			if (this.Controller != null && this.State != EventObject.EState.Disable)
			{
				if (this.State == EventObject.EState.Running && this.action_1 != null && !this.InProgress)
				{
					this.action_1();
					this.action_1 = null;
				}
				if (this.Boolean_0)
				{
					if (this.float_0 > 0f)
					{
						this.float_0 -= Time.deltaTime;
						return;
					}
					this.SetState(EventObject.EState.Broken);
				}
				return;
			}
		}

		// Token: 0x06009075 RID: 36981 RVA: 0x004AE920 File Offset: 0x004ACB20
		public void SetState(EventObject.EState state)
		{
			if (this.Controller == null)
			{
				return;
			}
			if (state == this.State)
			{
				return;
			}
			this.State = state;
			if (this.Handled && state == EventObject.EState.Running)
			{
				this.float_0 = this.Controller.GetSecToBreak;
				this.float_1 = this.Controller.GetDurability;
			}
			this.method_1(state == EventObject.EState.Running);
			switch (this.State)
			{
			default:
			{
				if (this._trigger.Inside)
				{
					this.ShowPanel();
				}
				Action<EventObject.EState> action = this.action_0;
				if (action == null)
				{
					return;
				}
				action(state);
				return;
			}
			}
		}

		// Token: 0x06009076 RID: 36982 RVA: 0x004AE9C0 File Offset: 0x004ACBC0
		public void method_1(bool state)
		{
			GameWorld instance = Singleton<GameWorld>.Instance;
			if (instance == null)
			{
				return;
			}
			if (this._controlledLampGroupIDs == null)
			{
				return;
			}
			foreach (ulong num in this._controlledLampGroupIDs)
			{
				ControlledLampGroup controlledLampGroup;
				if (instance.TryGetControlledLampGroup(num, out controlledLampGroup))
				{
					controlledLampGroup.SetLightStateExternal(state);
				}
			}
		}

		// Token: 0x06009077 RID: 36983 RVA: 0x004AEA14 File Offset: 0x004ACC14
		public void ShowPanel()
		{
			string text = EventObject.smethod_0(this.State);
			MonoBehaviourSingleton<GameUI>.Instance.EventStatePanel.Show(text, this.State != EventObject.EState.Running);
		}

		// Token: 0x04007926 RID: 31014
		[SerializeField]
		private EventObjectTrigger _trigger;

		// Token: 0x04007927 RID: 31015
		[SerializeField]
		private EventObjectInteractive _interactive;

		// Token: 0x04007928 RID: 31016
		[SerializeField]
		private ulong[] _controlledLampGroupIDs;

		// Token: 0x04007929 RID: 31017
		public BallisticCollider ballistics;

		// Token: 0x0400792A RID: 31018
		public int id = 1;

		// Token: 0x0400792B RID: 31019
		[CompilerGenerated]
		private EventObject.EState estate_0;

		// Token: 0x0400792C RID: 31020
		[CompilerGenerated]
		private RunddansControllerAbstractClass runddansControllerAbstractClass;

		// Token: 0x0400792D RID: 31021
		[CompilerGenerated]
		private bool bool_0;

		// Token: 0x0400792E RID: 31022
		[CompilerGenerated]
		private Action<EventObject.EState> action_0;

		// Token: 0x0400792F RID: 31023
		private float float_0;

		// Token: 0x04007930 RID: 31024
		private float float_1;

		// Token: 0x04007931 RID: 31025
		private int int_0;

		// Token: 0x04007932 RID: 31026
		private DateTime dateTime_0;

		// Token: 0x04007933 RID: 31027
		[CompilerGenerated]
		private Action action_1;

		// Token: 0x02002A7B RID: 10875
		public enum EInteraction
		{
			// Token: 0x0400F15B RID: 61787
			Run,
			// Token: 0x0400F15C RID: 61788
			Repair
		}

		// Token: 0x02002A7C RID: 10876
		public enum EState
		{
			// Token: 0x0400F15E RID: 61790
			Disable,
			// Token: 0x0400F15F RID: 61791
			Ready,
			// Token: 0x0400F160 RID: 61792
			Running,
			// Token: 0x0400F161 RID: 61793
			Broken
		}
	}
}
