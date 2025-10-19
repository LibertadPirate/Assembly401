using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT.GameTriggers
{
	// Token: 0x02001BF8 RID: 7160
	public class HandlerTriggerState : MonoBehaviour, GInterface457
	{
		// Token: 0x0600D937 RID: 55607 RVA: 0x00207EA1 File Offset: 0x002060A1
		public void Start()
		{
			GClass3592.Instance.Subscribe(this._triggerId, new Action(this.method_0));
		}

		// Token: 0x0600D938 RID: 55608 RVA: 0x0057CE9C File Offset: 0x0057B09C
		public void method_0()
		{
			foreach (string triggerId in this._controlledTriggerId)
			{
				GClass3592.Instance.SetTriggerState(triggerId, this._targetState);
			}
		}

		// Token: 0x0600D939 RID: 55609 RVA: 0x0057CED4 File Offset: 0x0057B0D4
		public bool TryRenameId(string oldId, string newId)
		{
			HandlerTriggerState.Class2590 @class = new HandlerTriggerState.Class2590();
			@class.oldId = oldId;
			bool result = false;
			if (string.IsNullOrEmpty(@class.oldId))
			{
				return false;
			}
			if (string.IsNullOrEmpty(newId))
			{
				return false;
			}
			if (this._triggerId.Equals(@class.oldId))
			{
				this._triggerId = newId;
				result = true;
			}
			List<string> list = this._controlledTriggerId.ToList<string>();
			int num = list.FindIndex(new Predicate<string>(@class.method_0));
			if (num != -1)
			{
				list.RemoveAt(num);
				list.Insert(num, newId);
				this._controlledTriggerId = list.ToArray();
				result = true;
			}
			return result;
		}

		// Token: 0x17002549 RID: 9545
		// (get) Token: 0x0600D93A RID: 55610 RVA: 0x00207EBF File Offset: 0x002060BF
		public IEnumerable<string> InputTriggerIds
		{
			get
			{
				HandlerTriggerState.Class2591 @class = new HandlerTriggerState.Class2591(-2);
				@class.handlerTriggerState_0 = this;
				return @class;
			}
		}

		// Token: 0x1700254A RID: 9546
		// (get) Token: 0x0600D93B RID: 55611 RVA: 0x00207ECF File Offset: 0x002060CF
		public IEnumerable<string> OutputTriggerIds
		{
			get
			{
				yield break;
			}
		}

		// Token: 0x1700254B RID: 9547
		// (get) Token: 0x0600D93C RID: 55612 RVA: 0x00207ED8 File Offset: 0x002060D8
		public bool IsClientAuthority
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700254C RID: 9548
		// (get) Token: 0x0600D93D RID: 55613 RVA: 0x00207EDB File Offset: 0x002060DB
		public GameObject GameObject
		{
			get
			{
				return base.gameObject;
			}
		}

		// Token: 0x0400A664 RID: 42596
		[SerializeField]
		protected string _triggerId;

		// Token: 0x0400A665 RID: 42597
		[SerializeField]
		private string[] _controlledTriggerId;

		// Token: 0x0400A666 RID: 42598
		[SerializeField]
		private bool _targetState;

		// Token: 0x020032CD RID: 13005
		[CompilerGenerated]
		public class Class2590
		{
			// Token: 0x060145E0 RID: 83424 RVA: 0x002555B8 File Offset: 0x002537B8
			public bool method_0(string elem)
			{
				return elem.Equals(this.oldId);
			}

			// Token: 0x04011036 RID: 69686
			public string oldId;
		}
	}
}
