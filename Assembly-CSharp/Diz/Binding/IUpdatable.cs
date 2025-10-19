using System;

namespace Diz.Binding
{
	// Token: 0x02000EB9 RID: 3769
	public interface IUpdatable<in T> where T : IUpdatable<T>
	{
		// Token: 0x06007440 RID: 29760
		bool Compare(T other);

		// Token: 0x06007441 RID: 29761
		void UpdateFromAnotherItem(T other);
	}
}
