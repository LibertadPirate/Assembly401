using System;
using System.Threading.Tasks;

// Token: 0x02001FC3 RID: 8131
public interface GInterface494<T> where T : struct, Enum
{
	// Token: 0x170029D1 RID: 10705
	// (get) Token: 0x0600FA9F RID: 64159
	bool Closed { get; }

	// Token: 0x170029D2 RID: 10706
	// (get) Token: 0x0600FAA0 RID: 64160
	T ScreenType { get; }

	// Token: 0x0600FAA1 RID: 64161
	Task<bool> TryCloseScreen();
}
