using System;

namespace EFT.Animations
{
	// Token: 0x020016D1 RID: 5841
	public interface IEffector
	{
		// Token: 0x0600B7A0 RID: 47008
		void Initialize(PlayerSpring playerSpring);

		// Token: 0x0600B7A1 RID: 47009
		void Process(float deltaTime);

		// Token: 0x0600B7A2 RID: 47010
		string DebugOutput();
	}
}
