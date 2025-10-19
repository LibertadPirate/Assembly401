using System;
using System.Threading;
using UnityEngine;

namespace MirzaBeig.Scripting.Effects
{
	// Token: 0x02000C81 RID: 3201
	[Serializable]
	public class ParticleAffectorMT : MonoBehaviour
	{
		// Token: 0x06006325 RID: 25381 RVA: 0x001BA180 File Offset: 0x001B8380
		public void Awake()
		{
		}

		// Token: 0x06006326 RID: 25382 RVA: 0x00416848 File Offset: 0x00414A48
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

		// Token: 0x06006327 RID: 25383 RVA: 0x004168CC File Offset: 0x00414ACC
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

		// Token: 0x06006328 RID: 25384 RVA: 0x00416A2C File Offset: 0x00414C2C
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

		// Token: 0x06006329 RID: 25385 RVA: 0x001BA182 File Offset: 0x001B8382
		public void OnDisable()
		{
		}

		// Token: 0x0600632A RID: 25386 RVA: 0x001BA184 File Offset: 0x001B8384
		public void OnApplicationQuit()
		{
		}

		// Token: 0x04005849 RID: 22601
		public float force = 1f;

		// Token: 0x0400584A RID: 22602
		public float speed = 1f;

		// Token: 0x0400584B RID: 22603
		private ParticleSystem particleSystem;

		// Token: 0x0400584C RID: 22604
		private ParticleSystem.Particle[] particles;

		// Token: 0x0400584D RID: 22605
		private float randomX;

		// Token: 0x0400584E RID: 22606
		private float randomY;

		// Token: 0x0400584F RID: 22607
		private float randomZ;

		// Token: 0x04005850 RID: 22608
		private float offsetX;

		// Token: 0x04005851 RID: 22609
		private float offsetY;

		// Token: 0x04005852 RID: 22610
		private float offsetZ;

		// Token: 0x04005853 RID: 22611
		private float deltaTime;

		// Token: 0x04005854 RID: 22612
		private Thread t;

		// Token: 0x04005855 RID: 22613
		private readonly object locker = new object();

		// Token: 0x04005856 RID: 22614
		private bool processing;

		// Token: 0x04005857 RID: 22615
		private bool isDoneAssigning;
	}
}
