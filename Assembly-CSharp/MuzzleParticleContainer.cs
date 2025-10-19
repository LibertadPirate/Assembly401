using System;
using UnityEngine;

// Token: 0x020008C1 RID: 2241
public class MuzzleParticleContainer : MonoBehaviour
{
	// Token: 0x17000AD3 RID: 2771
	// (get) Token: 0x060048CC RID: 18636 RVA: 0x001A83EC File Offset: 0x001A65EC
	public ParticleSystem RootParticleSystem
	{
		get
		{
			return this.particleSystem_0;
		}
	}

	// Token: 0x17000AD4 RID: 2772
	// (get) Token: 0x060048CD RID: 18637 RVA: 0x001A83F4 File Offset: 0x001A65F4
	public MuzzleParticleContainer.GStruct68[] MuzzleParticleData
	{
		get
		{
			return this.gstruct68_0;
		}
	}

	// Token: 0x17000AD5 RID: 2773
	// (get) Token: 0x060048CE RID: 18638 RVA: 0x001A83FC File Offset: 0x001A65FC
	public EMuzzleParticlePivot Pivot
	{
		get
		{
			return this._pivot;
		}
	}

	// Token: 0x060048CF RID: 18639 RVA: 0x0039C280 File Offset: 0x0039A480
	public void Awake()
	{
		this.particleSystem_0 = base.GetComponent<ParticleSystem>();
		ParticleSystem[] componentsInChildren = this.particleSystem_0.GetComponentsInChildren<ParticleSystem>(true);
		if (componentsInChildren != null && componentsInChildren.Length != 0)
		{
			this.gstruct68_0 = new MuzzleParticleContainer.GStruct68[componentsInChildren.Length];
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				ParticleSystem particleSystem = componentsInChildren[i];
				ParticleSystemRenderer component = particleSystem.GetComponent<ParticleSystemRenderer>();
				this.gstruct68_0[i] = new MuzzleParticleContainer.GStruct68
				{
					System = particleSystem,
					Renderer = component,
					Material = component.material
				};
			}
			return;
		}
	}

	// Token: 0x04003E63 RID: 15971
	private ParticleSystem particleSystem_0;

	// Token: 0x04003E64 RID: 15972
	private MuzzleParticleContainer.GStruct68[] gstruct68_0;

	// Token: 0x04003E65 RID: 15973
	[SerializeField]
	private EMuzzleParticlePivot _pivot;

	// Token: 0x02002578 RID: 9592
	public struct GStruct68
	{
		// Token: 0x0400DCE6 RID: 56550
		public ParticleSystem System;

		// Token: 0x0400DCE7 RID: 56551
		public ParticleSystemRenderer Renderer;

		// Token: 0x0400DCE8 RID: 56552
		public Material Material;
	}
}
