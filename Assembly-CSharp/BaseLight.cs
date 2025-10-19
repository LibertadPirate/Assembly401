using System;

// Token: 0x02000858 RID: 2136
public class BaseLight : UpdateInEditorSystemComponent<BaseLight>
{
	// Token: 0x0600450B RID: 17675 RVA: 0x001A59B0 File Offset: 0x001A3BB0
	public override void ManualUpdate(float deltaTime)
	{
	}

	// Token: 0x040038E1 RID: 14561
	[GAttribute13(0f)]
	public float m_Intensity = 0.8f;
}
