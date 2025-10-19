using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using NLog;
using UnityEngine;

namespace AnimationEventSystem
{
	// Token: 0x02000D80 RID: 3456
	[Serializable]
	public class AnimationEventsContainer : ICloneable
	{
		// Token: 0x06006A10 RID: 27152 RVA: 0x001BE99D File Offset: 0x001BCB9D
		public virtual void ResetCache()
		{
			this.PreviousLoop = false;
			this.PreviousNormalizedTime = 0f;
		}

		// Token: 0x06006A11 RID: 27153 RVA: 0x001BE9B1 File Offset: 0x001BCBB1
		public void SetEventsConsumer([NotNull] IEventsConsumer consumer)
		{
			if (this.EventsConsumer != null)
			{
				AnimationEventsContainer.Logger.LogError("Attempting to set events consumer '{0}' while it's '{1}' already set", new object[]
				{
					consumer,
					this.EventsConsumer
				});
			}
			this.EventsConsumer = consumer;
			this.HasEventsAndConsumerCache = this.method_1();
		}

		// Token: 0x06006A12 RID: 27154 RVA: 0x001BE9F0 File Offset: 0x001BCBF0
		public void UnsetEventsConsumer([NotNull] IEventsConsumer consumer)
		{
			if (this.EventsConsumer != consumer)
			{
				AnimationEventsContainer.Logger.LogError("Attempting to unset events consumer '{0}', while it's not equal to new one'{1}'", new object[]
				{
					consumer,
					this.EventsConsumer
				});
			}
			this.EventsConsumer = null;
			this.HasEventsAndConsumerCache = this.method_1();
		}

		// Token: 0x06006A13 RID: 27155 RVA: 0x001BEA30 File Offset: 0x001BCC30
		public object Clone()
		{
			return new AnimationEventsContainer();
		}

		// Token: 0x06006A14 RID: 27156 RVA: 0x001BEA37 File Offset: 0x001BCC37
		public void OnStateEnter(IAnimator animator, in AnimatorStateInfoWrapper stateInfo, int layerIndex, List<AnimationEvent> animationEvents)
		{
			this.method_0(animator, stateInfo, layerIndex, AnimationEventsContainer.EUpdateType.OnEnter, animationEvents);
		}

		// Token: 0x06006A15 RID: 27157 RVA: 0x001BEA45 File Offset: 0x001BCC45
		public void OnStateUpdate(IAnimator animator, in AnimatorStateInfoWrapper stateInfo, int layerIndex, List<AnimationEvent> animationEvents)
		{
			this.method_0(animator, stateInfo, layerIndex, AnimationEventsContainer.EUpdateType.OnUpdate, animationEvents);
		}

		// Token: 0x06006A16 RID: 27158 RVA: 0x001BEA53 File Offset: 0x001BCC53
		public void OnStateExit(IAnimator animator, in AnimatorStateInfoWrapper stateInfo, int layerIndex, List<AnimationEvent> animationEvents)
		{
			this.method_0(animator, stateInfo, layerIndex, AnimationEventsContainer.EUpdateType.OnExit, animationEvents);
		}

		// Token: 0x06006A17 RID: 27159 RVA: 0x0042CDB0 File Offset: 0x0042AFB0
		public void method_0(IAnimator animator, in AnimatorStateInfoWrapper stateInfo, int layerIndex, AnimationEventsContainer.EUpdateType updateType, List<AnimationEvent> animationEvents)
		{
			if (updateType == AnimationEventsContainer.EUpdateType.OnExit && this.PreviousAnimator != animator && this.PreviousAnimator != null)
			{
				AnimationEventsContainer.Logger.DebugAnimatorsSwitch(this.PreviousAnimator, animator, stateInfo, layerIndex, updateType);
				this.PreviousAnimator = animator;
				return;
			}
			this.PreviousAnimator = animator;
			AnimationEventsContainer.Logger.LogEventsCheck(animator, stateInfo, layerIndex, updateType, this.PreviousNormalizedTime);
			if (!this.HasEventsAndConsumerCache)
			{
				return;
			}
			int num = (int)this.PreviousNormalizedTime;
			int num2 = (int)stateInfo.normalizedTime;
			float previousNormalizedTime = (this.PreviousLoop || num <= 0) ? (this.PreviousNormalizedTime - (float)num) : 1f;
			float normalizedTime = stateInfo.normalizedTime - (float)num2;
			if (animator.IsInTransition(layerIndex) && animator.GetNextAnimatorStateInfo(layerIndex).fullPathHash != stateInfo.fullPathHash)
			{
				this.method_2(animator, stateInfo, previousNormalizedTime, 0.99999f, animationEvents);
				this.PreviousNormalizedTime = 0.99999f;
				return;
			}
			if (stateInfo.loop)
			{
				if (updateType == AnimationEventsContainer.EUpdateType.OnExit && num2 == 1 && (num2 < num || this.PreviousNormalizedTime > stateInfo.normalizedTime))
				{
					this.method_2(animator, stateInfo, previousNormalizedTime, 1.00001f, animationEvents);
				}
				else if (num == num2)
				{
					this.method_2(animator, stateInfo, previousNormalizedTime, normalizedTime, animationEvents);
				}
				else if (num < num2)
				{
					this.method_2(animator, stateInfo, previousNormalizedTime, 1.00001f, animationEvents);
					if (updateType != AnimationEventsContainer.EUpdateType.OnExit)
					{
						this.method_2(animator, stateInfo, 0f, normalizedTime, animationEvents);
					}
				}
				this.PreviousNormalizedTime = stateInfo.normalizedTime;
			}
			else
			{
				float num3 = Mathf.Clamp01(this.PreviousNormalizedTime);
				float num4 = Mathf.Clamp01(stateInfo.normalizedTime);
				if (num == 0 && num2 == 0)
				{
					if (num3 != num4)
					{
						this.method_2(animator, stateInfo, num3, num4, animationEvents);
					}
				}
				else if (num == 0 && num2 > 0 && num3 < 1f)
				{
					this.method_2(animator, stateInfo, previousNormalizedTime, 1.00001f, animationEvents);
				}
				this.PreviousNormalizedTime = Mathf.Clamp(stateInfo.normalizedTime, 0f, 0.99999f);
				if (updateType == AnimationEventsContainer.EUpdateType.OnExit)
				{
					this.PreviousNormalizedTime = 0f;
				}
			}
			this.PreviousLoop = stateInfo.loop;
		}

		// Token: 0x06006A18 RID: 27160 RVA: 0x001BEA61 File Offset: 0x001BCC61
		public bool method_1()
		{
			return this.EventsConsumer != null;
		}

		// Token: 0x06006A19 RID: 27161 RVA: 0x0042CF94 File Offset: 0x0042B194
		public void method_2(IAnimator animator, in AnimatorStateInfoWrapper stateInfo, float previousNormalizedTime, float normalizedTime, List<AnimationEvent> animationEvents)
		{
			if (animator == null)
			{
				Debug.LogError("Can't check events time animator is null");
				return;
			}
			if (animationEvents == null)
			{
				Debug.LogError(string.Format("Can't check events time {0} is null, {1}:{2}", "animationEvents", "animator", animator));
				return;
			}
			int count = animationEvents.Count;
			for (int i = 0; i < count; i++)
			{
				AnimationEvent animationEvent = animationEvents[i];
				if (animationEvent == null)
				{
					Debug.LogError(string.Format("Can't check events time {0}[{1}] is null, {2}:{3}", new object[]
					{
						"animationEvent",
						i,
						"animator",
						animator
					}));
				}
				else if (animationEvent.IsTimeToFire(previousNormalizedTime, normalizedTime))
				{
					AnimationEventsContainer.Logger.LogEventTimeCheck(animationEvent, previousNormalizedTime, normalizedTime);
					this.method_3(animationEvent, animator, stateInfo, normalizedTime);
				}
			}
		}

		// Token: 0x06006A1A RID: 27162 RVA: 0x001BEA6E File Offset: 0x001BCC6E
		public void method_3(AnimationEvent @event, IAnimator animator, in AnimatorStateInfoWrapper stateInfo, float normalizedTime)
		{
			if (this.EventsConsumer != null)
			{
				this.EventsConsumer.ReceiveEvent(@event, animator, stateInfo, normalizedTime);
			}
		}

		// Token: 0x04005D55 RID: 23893
		[NonSerialized]
		public const float ALMOST_ONE = 0.99999f;

		// Token: 0x04005D56 RID: 23894
		[NonSerialized]
		public const float A_BIT_GREATER_THAN_ONE = 1.00001f;

		// Token: 0x04005D57 RID: 23895
		[NonSerialized]
		public const float MIN_DIFF = 1E-05f;

		// Token: 0x04005D58 RID: 23896
		[NonSerialized]
		public static AnimationEventsContainer.Class392 Logger = new AnimationEventsContainer.Class392();

		// Token: 0x04005D59 RID: 23897
		[NonSerialized]
		public bool PreviousLoop;

		// Token: 0x04005D5A RID: 23898
		[NonSerialized]
		public float PreviousNormalizedTime;

		// Token: 0x04005D5B RID: 23899
		[NonSerialized]
		public IAnimator PreviousAnimator;

		// Token: 0x04005D5C RID: 23900
		[NonSerialized]
		public IEventsConsumer EventsConsumer;

		// Token: 0x04005D5D RID: 23901
		[NonSerialized]
		public bool HasEventsAndConsumerCache;

		// Token: 0x02002789 RID: 10121
		public enum EUpdateType
		{
			// Token: 0x0400E58B RID: 58763
			OnEnter,
			// Token: 0x0400E58C RID: 58764
			OnUpdate,
			// Token: 0x0400E58D RID: 58765
			OnExit
		}

		// Token: 0x0200278A RID: 10122
		public class Class392 : LoggerClass
		{
			// Token: 0x06011CC3 RID: 72899 RVA: 0x00673928 File Offset: 0x00671B28
			public Class392() : base("anim-events-container", LoggerMode.Add, false)
			{
			}

			// Token: 0x06011CC4 RID: 72900 RVA: 0x0067395C File Offset: 0x00671B5C
			public void LogEventsCheck(IAnimator animator, in AnimatorStateInfoWrapper stateInfo, int layerIndex, AnimationEventsContainer.EUpdateType updateType, float previousNormalizedTime)
			{
				if (this.method_3(stateInfo, updateType))
				{
					this.Struct253_0.stateHash = stateInfo.fullPathHash;
					this.Struct253_0.UpdateType = updateType;
					LogLevel trace = LogLevel.Trace;
					string stateName = animator.GetStateName(stateInfo);
					if (animator.IsInTransition(layerIndex))
					{
						AnimatorStateInfoWrapper currentAnimatorStateInfo = animator.GetCurrentAnimatorStateInfo(layerIndex);
						AnimatorStateInfoWrapper nextAnimatorStateInfo = animator.GetNextAnimatorStateInfo(layerIndex);
						base.Log("[{0}][{1}::{2}:({7}:{3})][{4} -> {5}][{6}]", "<b>[{0}][{1}::{2}:({7}:{3})]</b><color=cyan>[{4} -> {5}]</color>[{6}]", trace, new object[]
						{
							Time.frameCount,
							stateName,
							updateType,
							stateInfo.normalizedTime,
							animator.GetStateName(currentAnimatorStateInfo),
							animator.GetStateName(nextAnimatorStateInfo),
							animator,
							previousNormalizedTime
						});
						return;
					}
					base.Log("[{0}][{1}::{2}:({3}:{4})][{5}]", "<b>[{0}][{1}::{2}:({3}:{4})]</b>[{5}]", trace, new object[]
					{
						Time.frameCount,
						stateName,
						updateType,
						previousNormalizedTime,
						stateInfo.normalizedTime,
						animator
					});
				}
			}

			// Token: 0x06011CC5 RID: 72901 RVA: 0x00673A70 File Offset: 0x00671C70
			public bool method_3(in AnimatorStateInfoWrapper stateInfo, AnimationEventsContainer.EUpdateType updateType)
			{
				return base.IsEnabled(LogLevel.Trace) || (base.IsEnabled(LogLevel.Debug) && (this.Struct253_0.stateHash != stateInfo.fullPathHash || this.Struct253_0.UpdateType != updateType));
			}

			// Token: 0x06011CC6 RID: 72902 RVA: 0x00673AC0 File Offset: 0x00671CC0
			public void DebugAnimatorsSwitch(IAnimator previousAnimator, IAnimator animator, in AnimatorStateInfoWrapper stateInfo, int layerIndex, AnimationEventsContainer.EUpdateType updateType)
			{
				if (base.IsEnabled(LogLevel.Debug))
				{
					string stateName = animator.GetStateName(stateInfo);
					base.Log("[{0}][{1}:{2}][Animator switched: {3} -> {4}][{4}]", "[{0}][{1}:{2}][Animator switched: {3} -> {4}][{4}]", LogLevel.Debug, new object[]
					{
						Time.frameCount,
						stateName,
						updateType,
						previousAnimator,
						animator
					});
				}
			}

			// Token: 0x06011CC7 RID: 72903 RVA: 0x00673B20 File Offset: 0x00671D20
			public void LogEventTimeCheck(AnimationEvent animationEvent, float previousNormalizedTime, float normalizedTime)
			{
				if (base.IsEnabled(LogLevel.Debug))
				{
					this.Log(LogLevel.Trace, "[events container][time-check][{0}] {1} [{2}:{3}]", new object[]
					{
						Time.frameCount,
						animationEvent,
						previousNormalizedTime,
						normalizedTime
					});
				}
			}

			// Token: 0x0400E58E RID: 58766
			[NonSerialized]
			public AnimationEventsContainer.Class392.Struct253 Struct253_0 = new AnimationEventsContainer.Class392.Struct253
			{
				stateHash = 0
			};

			// Token: 0x02003975 RID: 14709
			public struct Struct253
			{
				// Token: 0x04012799 RID: 75673
				public int stateHash;

				// Token: 0x0401279A RID: 75674
				public AnimationEventsContainer.EUpdateType UpdateType;
			}
		}
	}
}
