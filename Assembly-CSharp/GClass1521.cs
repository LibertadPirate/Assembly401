using System;
using System.Runtime.CompilerServices;
using System.Threading;
using JetBrains.Annotations;

// Token: 0x02000E7A RID: 3706
public abstract class GClass1521
{
	// Token: 0x0600729A RID: 29338 RVA: 0x00450700 File Offset: 0x0044E900
	[CanBeNull]
	public static IProgress<TResult> Select<TResult, TSource>([CanBeNull] this IProgress<TSource> progress, Func<TResult, TSource> selector)
	{
		GClass1521.Class1021<TResult, TSource> @class = new GClass1521.Class1021<TResult, TSource>();
		@class.progress = progress;
		@class.selector = selector;
		if (@class.progress != null)
		{
			return new GClass1519<TResult>(new Action<TResult>(@class.method_0), default(CancellationToken));
		}
		return null;
	}

	// Token: 0x02002840 RID: 10304
	[CompilerGenerated]
	public class Class1021<T, U>
	{
		// Token: 0x06011F79 RID: 73593 RVA: 0x0023B44E File Offset: 0x0023964E
		public void method_0(T x)
		{
			this.progress.Report(this.selector(x));
		}

		// Token: 0x0400E7B6 RID: 59318
		public IProgress<U> progress;

		// Token: 0x0400E7B7 RID: 59319
		public Func<T, U> selector;
	}
}
