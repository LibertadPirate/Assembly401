using System;
using System.Collections.Generic;
using NLog;
using UnityEngine;

namespace AnimationEventSystem
{
	// Token: 0x02000D81 RID: 3457
	public class AnimationEventsEmitter : IEventsConsumer, IDisposable
	{
		// Token: 0x14000139 RID: 313
		// (add) Token: 0x06006A1D RID: 27165 RVA: 0x0042D048 File Offset: 0x0042B248
		// (remove) Token: 0x06006A1E RID: 27166 RVA: 0x0042D080 File Offset: 0x0042B280
		public event Action<int, AnimationEventParameter> OnEventAction;

		// Token: 0x17000F0F RID: 3855
		// (get) Token: 0x06006A1F RID: 27167 RVA: 0x001BEA9C File Offset: 0x001BCC9C
		public AnimationEventsSequenceData EventsSequenceData
		{
			get
			{
				return this.EventsSequenceData_1;
			}
		}

		// Token: 0x06006A20 RID: 27168 RVA: 0x0042D0B8 File Offset: 0x0042B2B8
		public void SetAnimator(IAnimator animator, AnimationEventsEmitter.EEmitType emitType, string distinctId = "undefined", bool force = false)
		{
			if (this.Animator != animator || force)
			{
				this.RemoveBindedAnimator();
				this.Animator = animator;
				this.EmitType = emitType;
				if (this.Animator != null)
				{
					this.Logger = new AnimationEventsEmitter.GClass715(this, LoggerMode.Add, distinctId);
					this.method_0();
				}
			}
		}

		// Token: 0x06006A21 RID: 27169 RVA: 0x001BEAA4 File Offset: 0x001BCCA4
		public void RemoveBindedAnimator()
		{
			if (this.Animator != null)
			{
				this.method_1();
			}
			this.Animator = null;
		}

		// Token: 0x06006A22 RID: 27170 RVA: 0x001BEABB File Offset: 0x001BCCBB
		public void Dispose()
		{
			this.method_1();
		}

		// Token: 0x06006A23 RID: 27171 RVA: 0x001BEAC3 File Offset: 0x001BCCC3
		public void SubscribeToAnimatorEvent(GInterface137 behaviour)
		{
			behaviour.EventsContainer.SetEventsConsumer(this);
			this.AnimationEventsStateBehaviours.Add(behaviour);
		}

		// Token: 0x06006A24 RID: 27172 RVA: 0x001BEADE File Offset: 0x001BCCDE
		public void UnsubscribeToAnimatorEvent(GInterface137 behaviour)
		{
			behaviour.EventsContainer.UnsetEventsConsumer(this);
			this.AnimationEventsStateBehaviours.Remove(behaviour);
		}

		// Token: 0x06006A25 RID: 27173 RVA: 0x0042D108 File Offset: 0x0042B308
		public void method_0()
		{
			foreach (GInterface137 behaviour in this.Animator.GetBehaviours<GInterface137>())
			{
				this.SubscribeToAnimatorEvent(behaviour);
			}
		}

		// Token: 0x06006A26 RID: 27174 RVA: 0x0042D13C File Offset: 0x0042B33C
		public void method_1()
		{
			if (this.AnimationEventsStateBehaviours != null)
			{
				foreach (GInterface137 ginterface in this.AnimationEventsStateBehaviours)
				{
					ginterface.EventsContainer.UnsetEventsConsumer(this);
				}
				this.AnimationEventsStateBehaviours.Clear();
			}
		}

		// Token: 0x06006A27 RID: 27175 RVA: 0x001BEAF9 File Offset: 0x001BCCF9
		public void ReceiveEvent(AnimationEvent animationEvent, IAnimator animator, in AnimatorStateInfoWrapper animatorStateInfo, float normalizedTime)
		{
			if (this.EmitType == AnimationEventsEmitter.EEmitType.EmitOnDemand)
			{
				this.Logger.EventPuttedToDelayedEventsQueue(animationEvent, animator, animatorStateInfo, normalizedTime);
				this.DelayedEvents.Enqueue(new AnimationEventsEmitter.Struct254(animationEvent, animator, ref animatorStateInfo, normalizedTime));
				return;
			}
			this.method_3(animationEvent, animator, animatorStateInfo, normalizedTime);
		}

		// Token: 0x06006A28 RID: 27176 RVA: 0x001BEB35 File Offset: 0x001BCD35
		public void method_2(string functionName, int functionNameHash, AnimationEventParameter parameter, int stateShortNameHash)
		{
			this.EventsSequenceData_1.AddAnimationEventToDebugQueue(functionName, stateShortNameHash, true);
			if (this.OnEventAction != null)
			{
				this.OnEventAction(functionNameHash, parameter);
				return;
			}
			this.Logger.WarnNoHandler(functionName);
		}

		// Token: 0x06006A29 RID: 27177 RVA: 0x0042D1A8 File Offset: 0x0042B3A8
		public void EmitEvents()
		{
			if (this.EmitType != AnimationEventsEmitter.EEmitType.EmitOnDemand)
			{
				this.Logger.LogError("Wrong AnimationEventsEmmiter using, it must have EmitType == EmitOnDemand", Array.Empty<object>());
			}
			while (this.DelayedEvents.Count > 0)
			{
				AnimationEventsEmitter.Struct254 @struct = this.DelayedEvents.Dequeue();
				AnimationEvent animationEvent = @struct.AnimationEvent;
				IAnimator animator = @struct.Animator;
				float normalizedTime = @struct.NormalizedTime;
				AnimatorStateInfoWrapper stateInfo = @struct.StateInfo;
				this.method_3(animationEvent, animator, stateInfo, normalizedTime);
			}
		}

		// Token: 0x06006A2A RID: 27178 RVA: 0x0042D214 File Offset: 0x0042B414
		public void method_3(AnimationEvent @event, IAnimator animator, in AnimatorStateInfoWrapper stateInfo, float normalizedTime)
		{
			bool flag = @event.IsConditionsSucceed(animator);
			this.Logger.TraceEventTestPassed(@event, flag, normalizedTime, animator, stateInfo);
			if (flag)
			{
				this.method_2(@event.FunctionName, @event.FunctionNameHash, @event.Parameter, stateInfo.shortNameHash);
				return;
			}
			this.EventsSequenceData_1.AddAnimationEventToDebugQueue(@event.FunctionName, stateInfo.shortNameHash, false);
		}

		// Token: 0x04005D5E RID: 23902
		[NonSerialized]
		public AnimationEventsEmitter.GClass715 Logger;

		// Token: 0x04005D5F RID: 23903
		[NonSerialized]
		public IAnimator Animator;

		// Token: 0x04005D61 RID: 23905
		[NonSerialized]
		public AnimationEventsEmitter.EEmitType EmitType;

		// Token: 0x04005D62 RID: 23906
		[NonSerialized]
		public Queue<AnimationEventsEmitter.Struct254> DelayedEvents = new Queue<AnimationEventsEmitter.Struct254>();

		// Token: 0x04005D63 RID: 23907
		[NonSerialized]
		public HashSet<GInterface137> AnimationEventsStateBehaviours = new HashSet<GInterface137>();

		// Token: 0x04005D64 RID: 23908
		[NonSerialized]
		public AnimationEventsSequenceData EventsSequenceData_1 = new AnimationEventsSequenceData();

		// Token: 0x0200278B RID: 10123
		public class GClass715 : LoggerClass
		{
			// Token: 0x06011CC8 RID: 72904 RVA: 0x0023949F File Offset: 0x0023769F
			public GClass715(AnimationEventsEmitter animationEventsEmitter, LoggerMode loggerMode, string distinctId = "undefined") : base("anim-events-emitter", loggerMode, false)
			{
				this.AnimationEventsEmitter_0 = animationEventsEmitter;
				this.String_0 = animationEventsEmitter.Animator.name;
				this.String_1 = distinctId;
			}

			// Token: 0x06011CC9 RID: 72905 RVA: 0x002394CD File Offset: 0x002376CD
			public void WarnNoHandler(string functionName)
			{
				this.Log(LogLevel.Warn, "<color=red>There is no handler for event '{0}' in '{1}'</color>", new object[]
				{
					functionName,
					this.String_0
				});
			}

			// Token: 0x06011CCA RID: 72906 RVA: 0x00673B74 File Offset: 0x00671D74
			public void TraceEventTestPassed(AnimationEvent e, bool conditionsPassed, float normalizedTime, IAnimator animator, in AnimatorStateInfoWrapper stateInfo)
			{
				if (base.IsEnabled(LogLevel.Trace))
				{
					if (conditionsPassed)
					{
						base.Log("[{0}][Firing {1}::{2}({3}):{4}][nt:{5}][{6}][{7}]", "<b>[{0}]</b>[<color=blue>Firing <b>{1}::{2}({3}):{4}</b></color>][nt:{5}][{6}][{7}]", LogLevel.Trace, new object[]
						{
							Time.frameCount,
							animator.GetStateName(stateInfo),
							e.FunctionName,
							e.Parameter,
							e.Time,
							normalizedTime,
							animator,
							this.String_1
						});
						return;
					}
					if (!e.Enabled)
					{
						base.Log("[{0}][Disabled {1}::{2}({3}):{4}][nt:{5}][{6}][{7}]", "<b>[{0}]</b>[<color=red>Disabled {1}::{2}({3}):{4}</color>][nt:{5}][{6}][{7}]", LogLevel.Trace, new object[]
						{
							Time.frameCount,
							animator.GetStateName(stateInfo),
							e.FunctionName,
							e.Parameter,
							e.Time,
							normalizedTime,
							animator,
							this.String_1
						});
						return;
					}
					EventCondition eventCondition = null;
					for (int i = 0; i < e.EventConditions.Count; i++)
					{
						if (!e.EventConditions[i].IsSucceed(animator))
						{
							eventCondition = e.EventConditions[i];
							IL_12F:
							base.Log("[{0}][Condition failed:{1}::{2}({3}):{4} | condition:{5}][nt:{6}][{7}][{8}]", "<b>[{0}]</b>[<color=red>Condition failed:{1}::{2}({3}):{4} | condition:{5}</color>][nt:{6}][{7}][{8}]", LogLevel.Trace, new object[]
							{
								Time.frameCount,
								animator.GetStateName(stateInfo),
								e.FunctionName,
								e.Parameter,
								e.Time,
								eventCondition.ToString(animator),
								normalizedTime,
								animator,
								this.String_1
							});
							return;
						}
					}
					goto IL_12F;
				}
			}

			// Token: 0x06011CCB RID: 72907 RVA: 0x00673D28 File Offset: 0x00671F28
			public void EventPuttedToDelayedEventsQueue(AnimationEvent e, IAnimator animator, in AnimatorStateInfoWrapper stateInfo, float normalizedTime)
			{
				base.Log("[{0}][Delayed event: {1}::{2}({3})[{4}]][stinf.nt: {5}][{6}][{7}]", "<b>[{0}]</b>[<color=yellow>Delayed event:</color> <b>{1}::{2}({3})[{4}][stinf.nt: {5}]</b>][{6}][{7}]", LogLevel.Trace, new object[]
				{
					Time.frameCount,
					this.AnimationEventsEmitter_0.Animator.GetStateName(stateInfo),
					e.FunctionName,
					e.Parameter,
					e.Time,
					stateInfo.normalizedTime,
					this.String_0,
					this.String_1
				});
			}

			// Token: 0x0400E58F RID: 58767
			[NonSerialized]
			public AnimationEventsEmitter AnimationEventsEmitter_0;

			// Token: 0x0400E590 RID: 58768
			[NonSerialized]
			public string String_0;

			// Token: 0x0400E591 RID: 58769
			[NonSerialized]
			public string String_1;
		}

		// Token: 0x0200278C RID: 10124
		public enum EEmitType
		{
			// Token: 0x0400E593 RID: 58771
			EmitOnAnimatorUpdate,
			// Token: 0x0400E594 RID: 58772
			EmitOnDemand
		}

		// Token: 0x0200278D RID: 10125
		public struct Struct254
		{
			// Token: 0x06011CCC RID: 72908 RVA: 0x002394F2 File Offset: 0x002376F2
			public Struct254(AnimationEvent animationEvent, IAnimator animator, in AnimatorStateInfoWrapper stateInfo, float normalizedTime)
			{
				this = default(AnimationEventsEmitter.Struct254);
				this.Animator = animator;
				this.NormalizedTime = normalizedTime;
				this.AnimationEvent = animationEvent;
				this.StateInfo = stateInfo;
			}

			// Token: 0x0400E595 RID: 58773
			public readonly IAnimator Animator;

			// Token: 0x0400E596 RID: 58774
			public readonly float NormalizedTime;

			// Token: 0x0400E597 RID: 58775
			public readonly AnimationEvent AnimationEvent;

			// Token: 0x0400E598 RID: 58776
			public readonly AnimatorStateInfoWrapper StateInfo;
		}
	}
}
