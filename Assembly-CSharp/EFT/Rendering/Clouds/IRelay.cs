using System;

namespace EFT.Rendering.Clouds
{
	// Token: 0x02001314 RID: 4884
	public interface IRelay<in TJ>
	{
		// Token: 0x06009CD7 RID: 40151
		void Init(TJ original);

		// Token: 0x06009CD8 RID: 40152
		void Relay(TJ original);
	}
}
