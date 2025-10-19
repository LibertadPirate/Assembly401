using System;
using System.Collections;
using System.Collections.Generic;
using EFT.GlobalEvents;
using UnityEngine;

namespace EFT.NPC
{
	// Token: 0x0200135F RID: 4959
	public class AnimationIntRandomizerByTimer : MonoBehaviour
	{
		// Token: 0x06009EBA RID: 40634 RVA: 0x001E17FB File Offset: 0x001DF9FB
		public void Awake()
		{
			if (!this.fullRandom)
			{
				this.method_0();
			}
			this._startWorkFilter.OnFilterPassed += this.method_1;
			this._stopWorkFilter.OnFilterPassed += this.method_2;
		}

		// Token: 0x06009EBB RID: 40635 RVA: 0x001E1839 File Offset: 0x001DFA39
		public void OnDestroy()
		{
			this.method_3(false);
			this._startWorkFilter.OnFilterPassed -= this.method_1;
			this._stopWorkFilter.OnFilterPassed -= this.method_2;
		}

		// Token: 0x06009EBC RID: 40636 RVA: 0x004DDD10 File Offset: 0x004DBF10
		public void method_0()
		{
			this.list_0.Clear();
			for (int i = (int)this._randomValueFromTo.x; i <= (int)this._randomValueFromTo.y; i++)
			{
				this.list_0.Add(i);
			}
		}

		// Token: 0x06009EBD RID: 40637 RVA: 0x001E1870 File Offset: 0x001DFA70
		public void method_1(BaseEventFilter ef, GClass3542 ev)
		{
			this.method_3(true);
		}

		// Token: 0x06009EBE RID: 40638 RVA: 0x001E1879 File Offset: 0x001DFA79
		public void method_2(BaseEventFilter ef, GClass3542 ev)
		{
			this.method_3(false);
		}

		// Token: 0x06009EBF RID: 40639 RVA: 0x001E1882 File Offset: 0x001DFA82
		public void method_3(bool toggle)
		{
			if (toggle)
			{
				if (this.coroutine_0 == null)
				{
					this.coroutine_0 = base.StartCoroutine(this.method_5());
					return;
				}
			}
			else if (this.coroutine_0 != null)
			{
				base.StopCoroutine(this.coroutine_0);
				this.coroutine_0 = null;
			}
		}

		// Token: 0x06009EC0 RID: 40640 RVA: 0x004DDD58 File Offset: 0x004DBF58
		public void method_4()
		{
			if (this.fullRandom)
			{
				this._targetAnimator.SetInteger(this._paramForRandomize, (int)UnityEngine.Random.Range(this._randomValueFromTo.x, this._randomValueFromTo.y + 1f));
			}
			else
			{
				if (this.list_0.Count == 0)
				{
					this.method_0();
				}
				int index = UnityEngine.Random.Range(0, this.list_0.Count);
				this._targetAnimator.SetInteger(this._paramForRandomize, this.list_0[index]);
				this.list_0.RemoveAt(index);
			}
			this.coroutine_0 = base.StartCoroutine(this.method_5());
		}

		// Token: 0x06009EC1 RID: 40641 RVA: 0x001E18BD File Offset: 0x001DFABD
		public IEnumerator method_5()
		{
			AnimationIntRandomizerByTimer.Class1856 @class = new AnimationIntRandomizerByTimer.Class1856(0);
			@class.animationIntRandomizerByTimer_0 = this;
			return @class;
		}

		// Token: 0x040080E6 RID: 32998
		[SerializeField]
		private Animator _targetAnimator;

		// Token: 0x040080E7 RID: 32999
		[SerializeField]
		private Vector2 _randomizeMinMaxSeconds;

		// Token: 0x040080E8 RID: 33000
		[SerializeField]
		private string _paramForRandomize;

		// Token: 0x040080E9 RID: 33001
		[SerializeField]
		private int _defaultValue;

		// Token: 0x040080EA RID: 33002
		[SerializeField]
		private Vector2 _randomValueFromTo;

		// Token: 0x040080EB RID: 33003
		[Header("If false - fills list and randomize from it repeatedly")]
		[SerializeField]
		private bool fullRandom;

		// Token: 0x040080EC RID: 33004
		[SerializeField]
		private BaseEventFilter _startWorkFilter;

		// Token: 0x040080ED RID: 33005
		[SerializeField]
		private BaseEventFilter _stopWorkFilter;

		// Token: 0x040080EE RID: 33006
		private Coroutine coroutine_0;

		// Token: 0x040080EF RID: 33007
		private List<int> list_0 = new List<int>();
	}
}
