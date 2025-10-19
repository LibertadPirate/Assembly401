using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cutscene;
using EFT.GlobalEvents;
using UnityEngine;

namespace EFT.NPC
{
	// Token: 0x02001365 RID: 4965
	public class NPCReactionController : MonoBehaviour
	{
		// Token: 0x06009F12 RID: 40722 RVA: 0x004DE0E8 File Offset: 0x004DC2E8
		public void Awake()
		{
			this._animatorEventsReceiver.Initialize(this._npcAnimator);
			this._animatorEventsReceiver.OnCurrentAnimationEnded += this.method_2;
			this._animatorEventsReceiver.OnNeedChangeObjectVisibility += this.method_4;
			this.coroutine_0 = base.StartCoroutine(this.method_5());
			this.lipSyncPlayer_0 = LipSyncPlayer.GetPlayer(this._npcAnimator.gameObject);
			this.lipSyncPlayer_0.OnStartPlay += this.method_0;
			this.lipSyncPlayer_0.OnStopPlay += this.method_1;
			if (this._eventsReacting != null)
			{
				this._eventsReacting.OnNeedReactOnEvent += this.AddReactionInQueue;
			}
			foreach (NPCReactionController.ObjectWithID objectWithID in this._objectsForToggleVisibility)
			{
				this.dictionary_0.Add(objectWithID.ID, objectWithID.gameObject);
			}
		}

		// Token: 0x06009F13 RID: 40723 RVA: 0x001E1B58 File Offset: 0x001DFD58
		public void OnDestroy()
		{
			if (this.coroutine_0 != null)
			{
				base.StopCoroutine(this.coroutine_0);
				this.coroutine_0 = null;
			}
			this.gclass835_0.Dispose();
		}

		// Token: 0x06009F14 RID: 40724 RVA: 0x004DE208 File Offset: 0x004DC408
		public void AddReactionInQueue(int eventID, ReactionOnEvent eventReaction)
		{
			GClass2400 gclass = this.gclass835_0.Withdraw();
			gclass.SetUp(GClass2399.Instance.GetActionOnEndFeedback(eventID), eventReaction.animationBoolNames, eventReaction.animationTriggerNames, eventReaction.animationInt, eventReaction.lipSyncData, eventReaction.clearReactionQueue);
			this.queue_0.Enqueue(gclass);
		}

		// Token: 0x06009F15 RID: 40725 RVA: 0x001E1B80 File Offset: 0x001DFD80
		public void method_0()
		{
			this.bool_0 = true;
		}

		// Token: 0x06009F16 RID: 40726 RVA: 0x001E1B89 File Offset: 0x001DFD89
		public void method_1()
		{
			this.bool_0 = false;
			Action action = this.action_0;
			if (action != null)
			{
				action();
			}
			this.action_0 = null;
		}

		// Token: 0x06009F17 RID: 40727 RVA: 0x004DE25C File Offset: 0x004DC45C
		public void method_2()
		{
			if (this.gclass2400_0 != null)
			{
				foreach (string name in this.gclass2400_0.AnimationBoolNames)
				{
					this._npcAnimator.SetBool(name, false);
				}
				if (this.gclass2400_0.AudioReactionEnded && this.bool_0)
				{
					this.action_0 = new Action(this.method_7);
					return;
				}
				this.method_6();
			}
		}

		// Token: 0x06009F18 RID: 40728 RVA: 0x001E1BAA File Offset: 0x001DFDAA
		public void method_3()
		{
			if (this.gclass2400_0.OnEndAudioReaction())
			{
				bool clearReactionQueue = this.gclass2400_0.ClearReactionQueue;
				this.gclass835_0.Return(this.gclass2400_0);
				this.gclass2400_0 = null;
				if (clearReactionQueue)
				{
					this.queue_0.Clear();
				}
			}
		}

		// Token: 0x06009F19 RID: 40729 RVA: 0x004DE2F4 File Offset: 0x004DC4F4
		public void method_4(int objectID, bool visible)
		{
			GameObject gameObject;
			if (this.dictionary_0.TryGetValue(objectID, out gameObject))
			{
				gameObject.SetActive(visible);
			}
		}

		// Token: 0x06009F1A RID: 40730 RVA: 0x001E1BE9 File Offset: 0x001DFDE9
		public IEnumerator method_5()
		{
			NPCReactionController.Class1859 @class = new NPCReactionController.Class1859(0);
			@class.npcreactionController_0 = this;
			return @class;
		}

		// Token: 0x06009F1B RID: 40731 RVA: 0x001E1BF8 File Offset: 0x001DFDF8
		public void TestChangeIdleAnimationNumber()
		{
			this.CurrentIdleAnimationNumber++;
			if (this.CurrentIdleAnimationNumber >= 3)
			{
				this.CurrentIdleAnimationNumber = 0;
			}
			this._npcAnimator.SetInteger("IdleType", this.CurrentIdleAnimationNumber);
		}

		// Token: 0x06009F1D RID: 40733 RVA: 0x004DE384 File Offset: 0x004DC584
		[CompilerGenerated]
		public void method_6()
		{
			if (this.gclass2400_0 != null && this.gclass2400_0.OnEndAnimReaction())
			{
				bool clearReactionQueue = this.gclass2400_0.ClearReactionQueue;
				this.gclass835_0.Return(this.gclass2400_0);
				this.gclass2400_0 = null;
				if (clearReactionQueue)
				{
					this.queue_0.Clear();
				}
			}
		}

		// Token: 0x06009F1E RID: 40734 RVA: 0x001E1C2E File Offset: 0x001DFE2E
		[CompilerGenerated]
		public void method_7()
		{
			this.method_6();
		}

		// Token: 0x06009F1F RID: 40735 RVA: 0x001E1C36 File Offset: 0x001DFE36
		[CompilerGenerated]
		public void method_8(string clipName)
		{
			this.gclass2400_0.AudioReactionName = clipName;
		}

		// Token: 0x06009F20 RID: 40736 RVA: 0x001E1C44 File Offset: 0x001DFE44
		[CompilerGenerated]
		public void method_9()
		{
			this.method_3();
		}

		// Token: 0x04008106 RID: 33030
		[SerializeField]
		private Animator _npcAnimator;

		// Token: 0x04008107 RID: 33031
		[SerializeField]
		private NPCGlobalEventsReacting _eventsReacting;

		// Token: 0x04008108 RID: 33032
		[SerializeField]
		private NPCAnimationsEventReceiver _animatorEventsReceiver;

		// Token: 0x04008109 RID: 33033
		[SerializeField]
		private List<NPCReactionController.ObjectWithID> _objectsForToggleVisibility = new List<NPCReactionController.ObjectWithID>();

		// Token: 0x0400810A RID: 33034
		private LipSyncPlayer lipSyncPlayer_0;

		// Token: 0x0400810B RID: 33035
		private GClass835<GClass2400> gclass835_0 = new GClass835<GClass2400>(4, new Func<GClass2400>(NPCReactionController.Class1858.class1858_0.method_0), null, null);

		// Token: 0x0400810C RID: 33036
		private Queue<GClass2400> queue_0 = new Queue<GClass2400>();

		// Token: 0x0400810D RID: 33037
		private NPCReactionController.EProcessQueueState eprocessQueueState_0;

		// Token: 0x0400810E RID: 33038
		private WaitForEndOfFrame waitForEndOfFrame_0 = new WaitForEndOfFrame();

		// Token: 0x0400810F RID: 33039
		private GClass2400 gclass2400_0;

		// Token: 0x04008110 RID: 33040
		private Coroutine coroutine_0;

		// Token: 0x04008111 RID: 33041
		private Dictionary<int, GameObject> dictionary_0 = new Dictionary<int, GameObject>();

		// Token: 0x04008112 RID: 33042
		private bool bool_0;

		// Token: 0x04008113 RID: 33043
		private Action action_0;

		// Token: 0x04008114 RID: 33044
		[HideInInspector]
		public int CurrentIdleAnimationNumber;

		// Token: 0x02002CFF RID: 11519
		public enum EProcessQueueState
		{
			// Token: 0x0400FC68 RID: 64616
			Waiting,
			// Token: 0x0400FC69 RID: 64617
			HandlingQueue
		}

		// Token: 0x02002D00 RID: 11520
		[Serializable]
		public class ObjectWithID
		{
			// Token: 0x0400FC6A RID: 64618
			public int ID;

			// Token: 0x0400FC6B RID: 64619
			public GameObject gameObject;
		}

		// Token: 0x02002D01 RID: 11521
		[CompilerGenerated]
		[Serializable]
		public class Class1858
		{
			// Token: 0x0601326C RID: 78444 RVA: 0x00247FFC File Offset: 0x002461FC
			public GClass2400 method_0()
			{
				return new GClass2400();
			}

			// Token: 0x0400FC6C RID: 64620
			public static readonly NPCReactionController.Class1858 class1858_0 = new NPCReactionController.Class1858();

			// Token: 0x0400FC6D RID: 64621
			public static Func<GClass2400> func_0;
		}
	}
}
