using System;
using EFT.Counters;
using Newtonsoft.Json;
using UnityEngine;

namespace EFT.Quests
{
	// Token: 0x0200215D RID: 8541
	public class ConditionStatistic : ConditionOneTarget
	{
		// Token: 0x17002C1B RID: 11291
		// (get) Token: 0x060109FE RID: 68094 RVA: 0x00634A44 File Offset: 0x00632C44
		[JsonIgnore]
		public SessionCountersClass.SessionCounterIdentifierValueClass Counter
		{
			get
			{
				if (this.byTag)
				{
					throw new Exception("wrong call Counter");
				}
				SessionCountersClass.SessionCounterIdentifierValueClass result;
				if ((result = this.Counter_1) == null)
				{
					result = (this.Counter_1 = SessionCounterTypesAbstractClass.GetCounter(this.target));
				}
				return result;
			}
		}

		// Token: 0x17002C1C RID: 11292
		// (get) Token: 0x060109FF RID: 68095 RVA: 0x00634A84 File Offset: 0x00632C84
		[JsonIgnore]
		public CounterTag CounterTag
		{
			get
			{
				if (!this.byTag)
				{
					throw new Exception("wrong call CounterTag");
				}
				if (this.CounterTag_1 == null)
				{
					CounterTag value;
					if (Enum.TryParse<CounterTag>(this.target, out value))
					{
						this.CounterTag_1 = new CounterTag?(value);
					}
					else
					{
						Debug.LogErrorFormat("cant parse {0}", new object[]
						{
							this.target
						});
						this.CounterTag_1 = new CounterTag?(CounterTag.Exp);
					}
				}
				return this.CounterTag_1.Value;
			}
		}

		// Token: 0x0400CC40 RID: 52288
		[NonSerialized]
		public SessionCountersClass.SessionCounterIdentifierValueClass Counter_1;

		// Token: 0x0400CC41 RID: 52289
		[NonSerialized]
		public CounterTag? CounterTag_1;

		// Token: 0x0400CC42 RID: 52290
		public bool byTag;
	}
}
