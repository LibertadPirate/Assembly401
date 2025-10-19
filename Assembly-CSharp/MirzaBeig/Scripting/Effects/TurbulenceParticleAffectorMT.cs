using System;
using System.Threading;
using UnityEngine;

namespace MirzaBeig.Scripting.Effects
{
	// Token: 0x02000C82 RID: 3202
	[Serializable]
	public class TurbulenceParticleAffectorMT : MonoBehaviour
	{
		// Token: 0x0600632C RID: 25388 RVA: 0x001BA1AF File Offset: 0x001B83AF
		public void Awake()
		{
		}

		// Token: 0x0600632D RID: 25389 RVA: 0x00416B84 File Offset: 0x00414D84
		public void Start()
		{
			this.particleSystem = base.GetComponent<ParticleSystem>();
			this.randomX = UnityEngine.Random.Range(-32f, 32f);
			this.randomY = UnityEngine.Random.Range(-32f, 32f);
			this.randomZ = UnityEngine.Random.Range(-32f, 32f);
			this.t = new Thread(new ThreadStart(this.method_0));
			this.t.Start();
			this.isDoneAssigning = true;
		}

		// Token: 0x0600632E RID: 25390 RVA: 0x00416C08 File Offset: 0x00414E08
		public void LateUpdate()
		{
			object obj = this.locker;
			lock (obj)
			{
				if (!this.processing && this.isDoneAssigning)
				{
					this.particles = new ParticleSystem.Particle[this.particleSystem.particleCount];
					this.particleSystem.GetParticles(this.particles);
					float time = Time.time;
					this.deltaTime = Time.deltaTime;
					this.offsetX = time * this.speed * this.randomX;
					this.offsetY = time * this.speed * this.randomY;
					this.offsetZ = time * this.speed * this.randomZ;
					this.processing = true;
					this.isDoneAssigning = false;
				}
			}
			if (this.t.ThreadState == ThreadState.Stopped)
			{
				this.t = new Thread(new ThreadStart(this.method_0));
				this.t.Start();
			}
			obj = this.locker;
			lock (obj)
			{
				if (!this.processing && !this.isDoneAssigning)
				{
					this.particleSystem.SetParticles(this.particles, this.particles.Length);
					this.isDoneAssigning = true;
				}
			}
		}

		// Token: 0x0600632F RID: 25391 RVA: 0x00416D68 File Offset: 0x00414F68
		public void method_0()
		{
			object obj = this.locker;
			lock (obj)
			{
				if (this.processing)
				{
					for (int i = 0; i < this.particles.Length; i++)
					{
						ParticleSystem.Particle particle = this.particles[i];
						Vector3 position = particle.position;
						Vector3 vector = new Vector3(Noise.perlin(this.offsetX + position.x, this.offsetX + position.y, this.offsetX + position.z), Noise.perlin(this.offsetY + position.x, this.offsetY + position.y, this.offsetY + position.z), Noise.perlin(this.offsetZ + position.x, this.offsetZ + position.y, this.offsetZ + position.z)) * this.force;
						vector *= this.deltaTime;
						particle.velocity += vector;
						this.particles[i] = particle;
					}
					this.processing = false;
				}
			}
		}

		// Token: 0x06006330 RID: 25392 RVA: 0x001BA1B1 File Offset: 0x001B83B1
		public void OnDisable()
		{
		}

		// Token: 0x06006331 RID: 25393 RVA: 0x001BA1B3 File Offset: 0x001B83B3
		public void OnApplicationQuit()
		{
		}

		// Token: 0x04005858 RID: 22616
		public float force = 1f;

		// Token: 0x04005859 RID: 22617
		public float speed = 1f;

		// Token: 0x0400585A RID: 22618
		private ParticleSystem particleSystem;

		// Token: 0x0400585B RID: 22619
		private ParticleSystem.Particle[] particles;

		// Token: 0x0400585C RID: 22620
		private float randomX;

		// Token: 0x0400585D RID: 22621
		private float randomY;

		// Token: 0x0400585E RID: 22622
		private float randomZ;

		// Token: 0x0400585F RID: 22623
		private float offsetX;

		// Token: 0x04005860 RID: 22624
		private float offsetY;

		// Token: 0x04005861 RID: 22625
		private float offsetZ;

		// Token: 0x04005862 RID: 22626
		private float deltaTime;

		// Token: 0x04005863 RID: 22627
		private Thread t;

		// Token: 0x04005864 RID: 22628
		private readonly object locker = new object();

		// Token: 0x04005865 RID: 22629
		private bool processing;

		// Token: 0x04005866 RID: 22630
		private bool isDoneAssigning;
	}
}
