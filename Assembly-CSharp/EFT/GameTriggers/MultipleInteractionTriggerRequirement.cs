using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.GameTriggers
{
	// Token: 0x02001BFB RID: 7163
	[Serializable]
	public struct MultipleInteractionTriggerRequirement : ITriggerRequirement, IDisposable
	{
		// Token: 0x0600D947 RID: 55623 RVA: 0x0057CF68 File Offset: 0x0057B168
		public void Start()
		{
			if (this._requirementInteractionIds != null && this._requirementInteractionIds.Length != 0)
			{
				this.RequirementInteractionIdsHashes = this._requirementInteractionIds.Where(new Func<string, bool>(MultipleInteractionTriggerRequirement.Class2593.class2593_0.method_0)).Select(new Func<string, int>(MultipleInteractionTriggerRequirement.Class2593.class2593_0.method_1)).ToArray<int>();
				this.SatisfiedInteractionIds = new List<int>();
				Singleton<GameWorld>.Instance.TriggersEmitter.Subscribe(new Action<TriggerEvent>(this.method_0));
				return;
			}
		}

		// Token: 0x0600D948 RID: 55624 RVA: 0x0057D018 File Offset: 0x0057B218
		public void method_0(TriggerEvent triggerEvent)
		{
			MultipleInteractionTriggerRequirement.Struct950 @struct;
			@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
			@struct.multipleInteractionTriggerRequirement_0 = this;
			@struct.triggerEvent = triggerEvent;
			@struct.int_0 = -1;
			@struct.asyncVoidMethodBuilder_0.Start<MultipleInteractionTriggerRequirement.Struct950>(ref @struct);
		}

		// Token: 0x0600D949 RID: 55625 RVA: 0x0057D05C File Offset: 0x0057B25C
		public bool method_1(string id)
		{
			if (string.IsNullOrEmpty(id))
			{
				return true;
			}
			int stableHashCode = id.GetStableHashCode();
			foreach (int num in this.SatisfiedInteractionIds)
			{
				if (num.Equals(stableHashCode))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600D94A RID: 55626 RVA: 0x00207EEB File Offset: 0x002060EB
		public bool Check(InventoryController inventoryController, SkillManager skillManager)
		{
			return this.method_2();
		}

		// Token: 0x0600D94B RID: 55627 RVA: 0x0057D0CC File Offset: 0x0057B2CC
		public bool method_2()
		{
			if (this._requirementInteractionIds == null)
			{
				return true;
			}
			foreach (string id in this._requirementInteractionIds)
			{
				if (!this.method_1(id))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600D94C RID: 55628 RVA: 0x00207EF3 File Offset: 0x002060F3
		public bool TryRedeem(InventoryController inventoryController, SkillManager skillManager)
		{
			return this.Check(inventoryController, skillManager);
		}

		// Token: 0x0600D94D RID: 55629 RVA: 0x0057D108 File Offset: 0x0057B308
		public void Dispose()
		{
			foreach (Action action in this.Unsub)
			{
				if (action != null)
				{
					action();
				}
			}
			this.Unsub.Clear();
		}

		// Token: 0x0400A667 RID: 42599
		[SerializeField]
		public string _triggerId;

		// Token: 0x0400A668 RID: 42600
		[SerializeField]
		public string[] _requirementInteractionIds;

		// Token: 0x0400A669 RID: 42601
		[SerializeField]
		public bool _isAutoTurnOff;

		// Token: 0x0400A66A RID: 42602
		[SerializeField]
		public int _secondsTurnOffDelay;

		// Token: 0x0400A66B RID: 42603
		[NonSerialized]
		public List<int> SatisfiedInteractionIds;

		// Token: 0x0400A66C RID: 42604
		[NonSerialized]
		public List<Action> Unsub;

		// Token: 0x0400A66D RID: 42605
		[NonSerialized]
		public int[] RequirementInteractionIdsHashes;

		// Token: 0x020032D0 RID: 13008
		[CompilerGenerated]
		[Serializable]
		public class Class2593
		{
			// Token: 0x060145F3 RID: 83443 RVA: 0x00255650 File Offset: 0x00253850
			public bool method_0(string elem)
			{
				return !string.IsNullOrEmpty(elem);
			}

			// Token: 0x060145F4 RID: 83444 RVA: 0x0025565B File Offset: 0x0025385B
			public int method_1(string element)
			{
				return element.GetStableHashCode();
			}

			// Token: 0x04011040 RID: 69696
			public static readonly MultipleInteractionTriggerRequirement.Class2593 class2593_0 = new MultipleInteractionTriggerRequirement.Class2593();

			// Token: 0x04011041 RID: 69697
			public static Func<string, bool> func_0;

			// Token: 0x04011042 RID: 69698
			public static Func<string, int> func_1;
		}
	}
}
