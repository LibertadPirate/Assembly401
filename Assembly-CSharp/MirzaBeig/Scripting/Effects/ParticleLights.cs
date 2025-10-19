using System;
using System.Collections.Generic;
using UnityEngine;

namespace MirzaBeig.Scripting.Effects
{
	// Token: 0x02000C8D RID: 3213
	[RequireComponent(typeof(ParticleSystem))]
	[Serializable]
	public class ParticleLights : MonoBehaviour
	{
		// Token: 0x06006391 RID: 25489 RVA: 0x001BA585 File Offset: 0x001B8785
		public void Awake()
		{
		}

		// Token: 0x06006392 RID: 25490 RVA: 0x001BA587 File Offset: 0x001B8787
		public void Start()
		{
			this.ps = base.GetComponent<ParticleSystem>();
			this.template = new GameObject();
			this.template.transform.SetParent(base.transform);
			this.template.name = "Template";
		}

		// Token: 0x06006393 RID: 25491 RVA: 0x001BA5C6 File Offset: 0x001B87C6
		public void Update()
		{
		}

		// Token: 0x06006394 RID: 25492 RVA: 0x0041C518 File Offset: 0x0041A718
		public void LateUpdate()
		{
			ParticleSystem.Particle[] array = new ParticleSystem.Particle[this.ps.particleCount];
			int particles = this.ps.GetParticles(array);
			if (this.lights.Count != particles)
			{
				for (int i = 0; i < this.lights.Count; i++)
				{
					UnityEngine.Object.Destroy(this.lights[i].gameObject);
				}
				this.lights.Clear();
				for (int j = 0; j < particles; j++)
				{
					GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.template, base.transform);
					gameObject.name = "- " + (j + 1).ToString();
					this.lights.Add(gameObject.AddComponent<Light>());
				}
			}
			bool flag = this.ps.main.simulationSpace == ParticleSystemSimulationSpace.World;
			for (int k = 0; k < particles; k++)
			{
				ParticleSystem.Particle particle = array[k];
				Light light = this.lights[k];
				light.range = particle.GetCurrentSize(this.ps) * this.scale;
				light.color = Color.Lerp(this.colour, particle.GetCurrentColor(this.ps), this.colourFromParticle);
				light.intensity = this.intensity;
				light.shadows = this.shadows;
				light.transform.position = (flag ? particle.position : this.ps.transform.TransformPoint(particle.position));
			}
		}

		// Token: 0x040058C6 RID: 22726
		private ParticleSystem ps;

		// Token: 0x040058C7 RID: 22727
		private List<Light> lights = new List<Light>();

		// Token: 0x040058C8 RID: 22728
		public float scale = 2f;

		// Token: 0x040058C9 RID: 22729
		[Range(0f, 8f)]
		public float intensity = 8f;

		// Token: 0x040058CA RID: 22730
		public Color colour = Color.white;

		// Token: 0x040058CB RID: 22731
		[Range(0f, 1f)]
		public float colourFromParticle = 1f;

		// Token: 0x040058CC RID: 22732
		public LightShadows shadows;

		// Token: 0x040058CD RID: 22733
		private GameObject template;
	}
}
