using System;
using System.Threading.Tasks;
using Diz.Binding;

// Token: 0x02000A2A RID: 2602
public interface GInterface62<T> : IBindable<T>
{
	// Token: 0x06005472 RID: 21618
	Task<T> Set(T t);
}
