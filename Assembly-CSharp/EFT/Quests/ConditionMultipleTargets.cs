using System;
using System.Collections.Generic;

namespace EFT.Quests
{
	// Token: 0x02002153 RID: 8531
	public abstract class ConditionMultipleTargets : Condition
	{
		// Token: 0x060109E7 RID: 68071 RVA: 0x0022CEB9 File Offset: 0x0022B0B9
		public override List<object> IdentityFields()
		{
			List<object> list = base.IdentityFields();
			list.AddRange(this.target);
			return list;
		}

		// Token: 0x060109E8 RID: 68072 RVA: 0x0022CECD File Offset: 0x0022B0CD
		public ConditionMultipleTargets()
		{
		}

		// Token: 0x0400CC38 RID: 52280
		public string[] target;
	}
}
