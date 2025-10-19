using System;
using UnityEngine;

// Token: 0x020016C9 RID: 5833
public class GClass2789
{
	// Token: 0x0600B76C RID: 46956 RVA: 0x001F0A42 File Offset: 0x001EEC42
	public GClass2789(GInterface313 kinematicModel)
	{
		this.Ginterface313_0 = kinematicModel;
	}

	// Token: 0x17001D3D RID: 7485
	// (get) Token: 0x0600B76D RID: 46957 RVA: 0x001F0A51 File Offset: 0x001EEC51
	public Vector3 Velocity
	{
		get
		{
			return this.Ginterface313_0.Velocity;
		}
	}

	// Token: 0x17001D3E RID: 7486
	// (get) Token: 0x0600B76E RID: 46958 RVA: 0x001F0A5E File Offset: 0x001EEC5E
	public Vector3 Acceleration
	{
		get
		{
			return this.Ginterface313_0.Acceleration;
		}
	}

	// Token: 0x0600B76F RID: 46959 RVA: 0x001F0A6B File Offset: 0x001EEC6B
	public void Tick()
	{
		this.Ginterface313_0.Tick();
	}

	// Token: 0x040092D9 RID: 37593
	[NonSerialized]
	public GInterface313 Ginterface313_0;
}
