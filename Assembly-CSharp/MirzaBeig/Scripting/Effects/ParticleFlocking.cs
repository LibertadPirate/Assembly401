using System;
using UnityEngine;

namespace MirzaBeig.Scripting.Effects
{
	// Token: 0x02000C87 RID: 3207
	[RequireComponent(typeof(ParticleSystem))]
	public class ParticleFlocking : MonoBehaviour
	{
		// Token: 0x0600635B RID: 25435 RVA: 0x001BA37E File Offset: 0x001B857E
		public void Start()
		{
			this.particleSystem_0 = base.GetComponent<ParticleSystem>();
			this.mainModule_0 = this.particleSystem_0.main;
		}

		// Token: 0x0600635C RID: 25436 RVA: 0x001BA39D File Offset: 0x001B859D
		public void OnBecameVisible()
		{
			this.bool_0 = true;
		}

		// Token: 0x0600635D RID: 25437 RVA: 0x001BA3A6 File Offset: 0x001B85A6
		public void OnBecameInvisible()
		{
			this.bool_0 = false;
		}

		// Token: 0x0600635E RID: 25438 RVA: 0x00419500 File Offset: 0x00417700
		public void method_0()
		{
			int num = this.voxelsPerAxis * this.voxelsPerAxis * this.voxelsPerAxis;
			this.gstruct118_0 = new ParticleFlocking.GStruct118[num];
			float num2 = this.voxelVolume / (float)this.voxelsPerAxis;
			float num3 = num2 / 2f;
			float num4 = this.voxelVolume / 2f;
			Vector3 position = base.transform.position;
			int num5 = 0;
			for (int i = 0; i < this.voxelsPerAxis; i++)
			{
				float x = -num4 + num3 + (float)i * num2;
				for (int j = 0; j < this.voxelsPerAxis; j++)
				{
					float y = -num4 + num3 + (float)j * num2;
					for (int k = 0; k < this.voxelsPerAxis; k++)
					{
						float z = -num4 + num3 + (float)k * num2;
						this.gstruct118_0[num5].particleCount = 0;
						this.gstruct118_0[num5].bounds = new Bounds(position + new Vector3(x, y, z), Vector3.one * num2);
						num5++;
					}
				}
			}
		}

		// Token: 0x0600635F RID: 25439 RVA: 0x00419620 File Offset: 0x00417820
		public void LateUpdate()
		{
			if (this.alwaysUpdate || this.bool_0)
			{
				if (this.useVoxels)
				{
					int num = this.voxelsPerAxis * this.voxelsPerAxis * this.voxelsPerAxis;
					if (this.gstruct118_0 == null || this.gstruct118_0.Length < num)
					{
						this.method_0();
					}
				}
				int maxParticles = this.mainModule_0.maxParticles;
				if (this.particle_0 == null || this.particle_0.Length < maxParticles)
				{
					this.particle_0 = new ParticleSystem.Particle[maxParticles];
					this.vector3_0 = new Vector3[maxParticles];
					if (this.useVoxels)
					{
						for (int i = 0; i < this.gstruct118_0.Length; i++)
						{
							this.gstruct118_0[i].particles = new int[maxParticles];
						}
					}
				}
				this.float_0 += Time.deltaTime;
				if (this.float_0 >= this.delay)
				{
					float num2 = this.float_0;
					this.float_0 = 0f;
					this.particleSystem_0.GetParticles(this.particle_0);
					int particleCount = this.particleSystem_0.particleCount;
					float d = this.cohesion * num2;
					float num3 = this.separation * num2;
					for (int j = 0; j < particleCount; j++)
					{
						this.vector3_0[j] = this.particle_0[j].position;
					}
					if (this.useVoxels)
					{
						int num4 = this.gstruct118_0.Length;
						float num5 = this.voxelVolume / (float)this.voxelsPerAxis;
						int k = 0;
						IL_1F1:
						while (k < particleCount)
						{
							for (int l = 0; l < num4; l++)
							{
								if (this.gstruct118_0[l].bounds.Contains(this.vector3_0[k]))
								{
									this.gstruct118_0[l].particles[this.gstruct118_0[l].particleCount] = k;
									ParticleFlocking.GStruct118[] array = this.gstruct118_0;
									int num6 = l;
									array[num6].particleCount = array[num6].particleCount + 1;
									IL_1EB:
									k++;
									goto IL_1F1;
								}
							}
							goto IL_1EB;
						}
						for (int m = 0; m < num4; m++)
						{
							if (this.gstruct118_0[m].particleCount > 1)
							{
								for (int n = 0; n < this.gstruct118_0[m].particleCount; n++)
								{
									Vector3 a = this.vector3_0[this.gstruct118_0[m].particles[n]];
									Vector3 a2;
									if (this.voxelLocalCenterFromBounds)
									{
										a2 = this.gstruct118_0[m].bounds.center - this.vector3_0[this.gstruct118_0[m].particles[n]];
									}
									else
									{
										for (int num7 = 0; num7 < this.gstruct118_0[m].particleCount; num7++)
										{
											if (num7 != n)
											{
												a += this.vector3_0[this.gstruct118_0[m].particles[num7]];
											}
										}
										a /= (float)this.gstruct118_0[m].particleCount;
										a2 = a - this.vector3_0[this.gstruct118_0[m].particles[n]];
									}
									float sqrMagnitude = a2.sqrMagnitude;
									a2.Normalize();
									Vector3 vector = Vector3.zero;
									vector += a2 * d;
									vector -= a2 * ((1f - sqrMagnitude / num5) * num3);
									Vector3 velocity = this.particle_0[this.gstruct118_0[m].particles[n]].velocity;
									velocity.x += vector.x;
									velocity.y += vector.y;
									velocity.z += vector.z;
									this.particle_0[this.gstruct118_0[m].particles[n]].velocity = velocity;
								}
								this.gstruct118_0[m].particleCount = 0;
							}
						}
					}
					else
					{
						float num8 = this.maxDistance * this.maxDistance;
						for (int num9 = 0; num9 < particleCount; num9++)
						{
							int num10 = 1;
							Vector3 a3 = this.vector3_0[num9];
							for (int num11 = 0; num11 < particleCount; num11++)
							{
								if (num11 != num9)
								{
									Vector3 vector2;
									vector2.x = this.vector3_0[num9].x - this.vector3_0[num11].x;
									vector2.y = this.vector3_0[num9].y - this.vector3_0[num11].y;
									vector2.z = this.vector3_0[num9].z - this.vector3_0[num11].z;
									if (Vector3.SqrMagnitude(vector2) <= num8)
									{
										num10++;
										a3 += this.vector3_0[num11];
									}
								}
							}
							if (num10 != 1)
							{
								a3 /= (float)num10;
								Vector3 a4 = a3 - this.vector3_0[num9];
								float sqrMagnitude2 = a4.sqrMagnitude;
								a4.Normalize();
								Vector3 vector3 = Vector3.zero;
								vector3 += a4 * d;
								vector3 -= a4 * ((1f - sqrMagnitude2 / num8) * num3);
								Vector3 velocity2 = this.particle_0[num9].velocity;
								velocity2.x += vector3.x;
								velocity2.y += vector3.y;
								velocity2.z += vector3.z;
								this.particle_0[num9].velocity = velocity2;
							}
						}
					}
					this.particleSystem_0.SetParticles(this.particle_0, particleCount);
				}
			}
		}

		// Token: 0x06006360 RID: 25440 RVA: 0x00419C48 File Offset: 0x00417E48
		public void OnDrawGizmosSelected()
		{
			float num = this.voxelVolume / (float)this.voxelsPerAxis;
			float num2 = num / 2f;
			float num3 = this.voxelVolume / 2f;
			Vector3 position = base.transform.position;
			Gizmos.color = Color.red;
			Gizmos.DrawWireCube(position, Vector3.one * this.voxelVolume);
			Gizmos.color = Color.white;
			for (int i = 0; i < this.voxelsPerAxis; i++)
			{
				float x = -num3 + num2 + (float)i * num;
				for (int j = 0; j < this.voxelsPerAxis; j++)
				{
					float y = -num3 + num2 + (float)j * num;
					for (int k = 0; k < this.voxelsPerAxis; k++)
					{
						float z = -num3 + num2 + (float)k * num;
						Gizmos.DrawWireCube(position + new Vector3(x, y, z), Vector3.one * num);
					}
				}
			}
		}

		// Token: 0x0400588C RID: 22668
		[Header("N^2 Mode Settings")]
		public float maxDistance = 0.5f;

		// Token: 0x0400588D RID: 22669
		[Header("Forces")]
		public float cohesion = 0.5f;

		// Token: 0x0400588E RID: 22670
		public float separation = 0.25f;

		// Token: 0x0400588F RID: 22671
		[Header("Voxel Mode Settings")]
		public bool useVoxels = true;

		// Token: 0x04005890 RID: 22672
		public bool voxelLocalCenterFromBounds = true;

		// Token: 0x04005891 RID: 22673
		public float voxelVolume = 8f;

		// Token: 0x04005892 RID: 22674
		public int voxelsPerAxis = 5;

		// Token: 0x04005893 RID: 22675
		private int int_0;

		// Token: 0x04005894 RID: 22676
		private ParticleFlocking.GStruct118[] gstruct118_0;

		// Token: 0x04005895 RID: 22677
		private ParticleSystem particleSystem_0;

		// Token: 0x04005896 RID: 22678
		private ParticleSystem.Particle[] particle_0;

		// Token: 0x04005897 RID: 22679
		private Vector3[] vector3_0;

		// Token: 0x04005898 RID: 22680
		private ParticleSystem.MainModule mainModule_0;

		// Token: 0x04005899 RID: 22681
		[Header("General Performance Settings")]
		[Range(0f, 1f)]
		public float delay;

		// Token: 0x0400589A RID: 22682
		private float float_0;

		// Token: 0x0400589B RID: 22683
		public bool alwaysUpdate;

		// Token: 0x0400589C RID: 22684
		private bool bool_0;

		// Token: 0x02002754 RID: 10068
		public struct GStruct118
		{
			// Token: 0x0400E441 RID: 58433
			public Bounds bounds;

			// Token: 0x0400E442 RID: 58434
			public int[] particles;

			// Token: 0x0400E443 RID: 58435
			public int particleCount;
		}
	}
}
