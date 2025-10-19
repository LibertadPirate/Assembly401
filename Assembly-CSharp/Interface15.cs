using System;
using UnityEngine.Rendering;

// Token: 0x02001549 RID: 5449
public interface Interface15 : Interface14, IDisposable
{
	// Token: 0x0600ACFC RID: 44284
	void DrawDistantShadow(CommandBuffer commandBuffer, uint impostorsPerFrame, out int impostorsRest);

	// Token: 0x0600ACFD RID: 44285
	void OnPreCull(CommandBuffer commandBuffer);

	// Token: 0x0600ACFE RID: 44286
	void Refresh();

	// Token: 0x0600ACFF RID: 44287
	void EnablesChanged();
}
