using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT.GameTriggers
{
	// Token: 0x02001BE6 RID: 7142
	public class HandlerAnimator : MonoBehaviour, GInterface457
	{
		// Token: 0x0600D895 RID: 55445 RVA: 0x0057BC34 File Offset: 0x00579E34
		public bool method_0(Animator target)
		{
			AnimatorSync animatorSync;
			return target.TryGetComponent<AnimatorSync>(out animatorSync);
		}

		// Token: 0x0600D896 RID: 55446 RVA: 0x0057BC4C File Offset: 0x00579E4C
		public void OnValidate()
		{
			if (this._animatorActions == null)
			{
				this._animatorActions = Array.Empty<HandlerAnimator.AnimatorAction>();
			}
			if (this._target == null)
			{
				return;
			}
			AnimatorSync animatorSync;
			if (this._target.TryGetComponent<AnimatorSync>(out animatorSync))
			{
				return;
			}
			Debug.LogError("[" + this._target.transform.GetFullPath(false) + "] should have one AnimatorSync component!");
		}

		// Token: 0x0600D897 RID: 55447 RVA: 0x0057BCB0 File Offset: 0x00579EB0
		public void Start()
		{
			if (this._target == null)
			{
				return;
			}
			if (this._animatorActions == null)
			{
				return;
			}
			HandlerAnimator.AnimatorAction[] animatorActions = this._animatorActions;
			for (int i = 0; i < animatorActions.Length; i++)
			{
				HandlerAnimator.Class2567 @class = new HandlerAnimator.Class2567();
				@class.handlerAnimator_0 = this;
				@class.animatorAction = animatorActions[i];
				GClass3592.Instance.Subscribe(@class.animatorAction.TriggerId, new Action(@class.method_0));
			}
		}

		// Token: 0x17002518 RID: 9496
		// (get) Token: 0x0600D898 RID: 55448 RVA: 0x0020770B File Offset: 0x0020590B
		public IEnumerable<string> InputTriggerIds
		{
			get
			{
				return this._animatorActions.Select(new Func<HandlerAnimator.AnimatorAction, string>(HandlerAnimator.Class2565.class2565_0.method_0));
			}
		}

		// Token: 0x17002519 RID: 9497
		// (get) Token: 0x0600D899 RID: 55449 RVA: 0x00207737 File Offset: 0x00205937
		public IEnumerable<string> OutputTriggerIds
		{
			get
			{
				yield break;
			}
		}

		// Token: 0x0600D89A RID: 55450 RVA: 0x0057BD28 File Offset: 0x00579F28
		public bool TryRenameId(string oldId, string newId)
		{
			HandlerAnimator.Class2566 @class = new HandlerAnimator.Class2566();
			@class.oldId = oldId;
			List<HandlerAnimator.AnimatorAction> list = this._animatorActions.ToList<HandlerAnimator.AnimatorAction>();
			HandlerAnimator.AnimatorAction item = list.Find(new Predicate<HandlerAnimator.AnimatorAction>(@class.method_0));
			if (item.Equals(null))
			{
				return false;
			}
			list.Remove(item);
			item.TriggerId = newId;
			list.Add(item);
			this._animatorActions = list.ToArray();
			return true;
		}

		// Token: 0x1700251A RID: 9498
		// (get) Token: 0x0600D89B RID: 55451 RVA: 0x00207740 File Offset: 0x00205940
		public GameObject GameObject
		{
			get
			{
				return base.gameObject;
			}
		}

		// Token: 0x1700251B RID: 9499
		// (get) Token: 0x0600D89C RID: 55452 RVA: 0x00207748 File Offset: 0x00205948
		public bool IsClientAuthority
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400A60B RID: 42507
		[SerializeField]
		private HandlerAnimator.AnimatorAction[] _animatorActions;

		// Token: 0x0400A60C RID: 42508
		[SerializeField]
		private Animator _target;

		// Token: 0x02003294 RID: 12948
		[Serializable]
		public struct AnimatorAction
		{
			// Token: 0x060144FE RID: 83198 RVA: 0x006EA2B4 File Offset: 0x006E84B4
			public void Execute(Animator animator)
			{
				if (animator == null)
				{
					return;
				}
				if (!string.IsNullOrEmpty(this.BoolAction.Name))
				{
					animator.SetBool(this.BoolAction.Name, this.BoolAction.Value);
				}
				if (!string.IsNullOrEmpty(this.IntAction.Name))
				{
					animator.SetInteger(this.IntAction.Name, this.IntAction.Value);
				}
				if (!string.IsNullOrEmpty(this.FloatAction.Name))
				{
					animator.SetFloat(this.FloatAction.Name, this.FloatAction.Value);
				}
				if (!string.IsNullOrEmpty(this.AnimationTriggerAction.TriggerName))
				{
					animator.SetTrigger(this.AnimationTriggerAction.TriggerName);
				}
			}

			// Token: 0x04010F92 RID: 69522
			public string TriggerId;

			// Token: 0x04010F93 RID: 69523
			public HandlerAnimator.AnimatorActionBool BoolAction;

			// Token: 0x04010F94 RID: 69524
			public HandlerAnimator.AnimatorActionInt IntAction;

			// Token: 0x04010F95 RID: 69525
			public HandlerAnimator.AnimatorActionFloat FloatAction;

			// Token: 0x04010F96 RID: 69526
			public HandlerAnimator.AnimatorActionTrigger AnimationTriggerAction;
		}

		// Token: 0x02003295 RID: 12949
		[Serializable]
		public struct AnimatorActionTrigger
		{
			// Token: 0x04010F97 RID: 69527
			public string TriggerName;
		}

		// Token: 0x02003296 RID: 12950
		[Serializable]
		public struct AnimatorActionBool
		{
			// Token: 0x04010F98 RID: 69528
			public string Name;

			// Token: 0x04010F99 RID: 69529
			public bool Value;
		}

		// Token: 0x02003297 RID: 12951
		[Serializable]
		public struct AnimatorActionInt
		{
			// Token: 0x04010F9A RID: 69530
			public string Name;

			// Token: 0x04010F9B RID: 69531
			public int Value;
		}

		// Token: 0x02003298 RID: 12952
		[Serializable]
		public struct AnimatorActionFloat
		{
			// Token: 0x04010F9C RID: 69532
			public string Name;

			// Token: 0x04010F9D RID: 69533
			public float Value;
		}

		// Token: 0x02003299 RID: 12953
		[CompilerGenerated]
		[Serializable]
		public class Class2565
		{
			// Token: 0x06014501 RID: 83201 RVA: 0x00254ECB File Offset: 0x002530CB
			public string method_0(HandlerAnimator.AnimatorAction animationAction)
			{
				return animationAction.TriggerId;
			}

			// Token: 0x04010F9E RID: 69534
			public static readonly HandlerAnimator.Class2565 class2565_0 = new HandlerAnimator.Class2565();

			// Token: 0x04010F9F RID: 69535
			public static Func<HandlerAnimator.AnimatorAction, string> func_0;
		}

		// Token: 0x0200329A RID: 12954
		[CompilerGenerated]
		public class Class2566
		{
			// Token: 0x06014503 RID: 83203 RVA: 0x00254EDB File Offset: 0x002530DB
			public bool method_0(HandlerAnimator.AnimatorAction action)
			{
				return action.TriggerId.Equals(this.oldId);
			}

			// Token: 0x04010FA0 RID: 69536
			public string oldId;
		}

		// Token: 0x0200329B RID: 12955
		[CompilerGenerated]
		public class Class2567
		{
			// Token: 0x06014505 RID: 83205 RVA: 0x00254EF6 File Offset: 0x002530F6
			public void method_0()
			{
				this.animatorAction.Execute(this.handlerAnimator_0._target);
			}

			// Token: 0x04010FA1 RID: 69537
			public HandlerAnimator.AnimatorAction animatorAction;

			// Token: 0x04010FA2 RID: 69538
			public HandlerAnimator handlerAnimator_0;
		}
	}
}
