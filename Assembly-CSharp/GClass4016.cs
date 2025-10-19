using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.Quests;

// Token: 0x0200212F RID: 8495
public abstract class GClass4016
{
	// Token: 0x06010969 RID: 67945 RVA: 0x00632F38 File Offset: 0x00631138
	public static bool CompareConditions<TTestArgument>(this ELogicalCompareMethod compareMethod, IEnumerable<GInterface515<TTestArgument>> collection, TTestArgument context)
	{
		GClass4016.Class3551<TTestArgument> @class = new GClass4016.Class3551<TTestArgument>();
		@class.context = context;
		if (collection == null)
		{
			throw new ArgumentNullException("collection");
		}
		if (compareMethod == ELogicalCompareMethod.And)
		{
			return collection.All(new Func<GInterface515<TTestArgument>, bool>(@class.method_0));
		}
		if (compareMethod != ELogicalCompareMethod.Or)
		{
			throw new ArgumentOutOfRangeException("compareMethod", compareMethod, "Unknown compare method");
		}
		return collection.Any(new Func<GInterface515<TTestArgument>, bool>(@class.method_1));
	}

	// Token: 0x0200388D RID: 14477
	[CompilerGenerated]
	public class Class3551<T>
	{
		// Token: 0x06015856 RID: 88150 RVA: 0x0026226F File Offset: 0x0026046F
		public bool method_0(GInterface515<T> item)
		{
			return item.Test(this.context);
		}

		// Token: 0x06015857 RID: 88151 RVA: 0x0026227D File Offset: 0x0026047D
		public bool method_1(GInterface515<T> item)
		{
			return item.Test(this.context);
		}

		// Token: 0x0401247D RID: 74877
		public T context;
	}
}
