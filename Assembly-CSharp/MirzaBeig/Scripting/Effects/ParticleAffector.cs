using System;
using System.Collections.Generic;
using UnityEngine;

namespace MirzaBeig.Scripting.Effects
{
	// Token: 0x02000C84 RID: 3204
	public abstract class ParticleAffector : MonoBehaviour
	{
		// Token: 0x17000E17 RID: 3607
		// (get) Token: 0x0600633F RID: 25407 RVA: 0x001BA258 File Offset: 0x001B8458
		public float scaledRadius
		{
			get
			{
				return this.radius * base.transform.lossyScale.x;
			}
		}

		// Token: 0x06006340 RID: 25408 RVA: 0x001BA271 File Offset: 0x001B8471
		public virtual void Awake()
		{
		}

		// Token: 0x06006341 RID: 25409 RVA: 0x001BA273 File Offset: 0x001B8473
		public virtual void Start()
		{
			this.particleSystem_0 = base.GetComponent<ParticleSystem>();
		}

		// Token: 0x06006342 RID: 25410 RVA: 0x001BA281 File Offset: 0x001B8481
		public virtual void PerParticleSystemSetup()
		{
		}

		// Token: 0x06006343 RID: 25411 RVA: 0x001BA283 File Offset: 0x001B8483
		public virtual Vector3 GetForce()
		{
			return Vector3.zero;
		}

		// Token: 0x06006344 RID: 25412 RVA: 0x001BA28A File Offset: 0x001B848A
		public virtual void Update()
		{
		}

		// Token: 0x06006345 RID: 25413 RVA: 0x001BA28C File Offset: 0x001B848C
		public void AddParticleSystem(ParticleSystem particleSystem)
		{
			this._particleSystems.Add(particleSystem);
		}

		// Token: 0x06006346 RID: 25414 RVA: 0x001BA29A File Offset: 0x001B849A
		public void RemoveParticleSystem(ParticleSystem particleSystem)
		{
			this._particleSystems.Remove(particleSystem);
		}

		// Token: 0x06006347 RID: 25415 RVA: 0x00418690 File Offset: 0x00416890
		public virtual void LateUpdate()
		{
			this.float_0 = this.scaledRadius;
			this.float_1 = this.float_0 * this.float_0;
			this.float_2 = this.force * Time.deltaTime;
			this.vector3_0 = base.transform.position + this.offset;
			if (this._particleSystems.Count != 0)
			{
				if (this.list_0.Count != this._particleSystems.Count)
				{
					this.list_0.Clear();
					this.list_0.AddRange(this._particleSystems);
				}
				else
				{
					for (int i = 0; i < this._particleSystems.Count; i++)
					{
						this.list_0[i] = this._particleSystems[i];
					}
				}
			}
			else if (this.particleSystem_0)
			{
				if (this.list_0.Count == 1)
				{
					this.list_0[0] = this.particleSystem_0;
				}
				else
				{
					this.list_0.Clear();
					this.list_0.Add(this.particleSystem_0);
				}
			}
			else
			{
				this.list_0.Clear();
				this.list_0.AddRange(GClass870.FindUnityObjectsOfType<ParticleSystem>());
			}
			this.parameters = default(ParticleAffector.GetForceParameters);
			this.int_0 = this.list_0.Count;
			if (this.particle_0 == null || this.particle_0.Length < this.int_0)
			{
				this.particle_0 = new ParticleSystem.Particle[this.int_0][];
				this.mainModule_0 = new ParticleSystem.MainModule[this.int_0];
				this.renderer_0 = new Renderer[this.int_0];
				this.float_3 = new float[this.int_0];
				for (int j = 0; j < this.int_0; j++)
				{
					this.mainModule_0[j] = this.list_0[j].main;
					this.renderer_0[j] = this.list_0[j].GetComponent<Renderer>();
					this.float_3[j] = this.list_0[j].externalForces.multiplier;
				}
			}
			for (int k = 0; k < this.int_0; k++)
			{
				if (this.renderer_0[k].isVisible || this.alwaysUpdate)
				{
					int maxParticles = this.mainModule_0[k].maxParticles;
					if (this.particle_0[k] == null || this.particle_0[k].Length < maxParticles)
					{
						this.particle_0[k] = new ParticleSystem.Particle[maxParticles];
					}
					this.currentParticleSystem = this.list_0[k];
					this.PerParticleSystemSetup();
					int particles = this.currentParticleSystem.GetParticles(this.particle_0[k]);
					ParticleSystemSimulationSpace simulationSpace = this.mainModule_0[k].simulationSpace;
					ParticleSystemScalingMode scalingMode = this.mainModule_0[k].scalingMode;
					Transform transform = this.currentParticleSystem.transform;
					Transform customSimulationSpace = this.mainModule_0[k].customSimulationSpace;
					if (simulationSpace == ParticleSystemSimulationSpace.World)
					{
						for (int l = 0; l < particles; l++)
						{
							this.parameters.particlePosition = this.particle_0[k][l].position;
							this.parameters.scaledDirectionToAffectorCenter.x = this.vector3_0.x - this.parameters.particlePosition.x;
							this.parameters.scaledDirectionToAffectorCenter.y = this.vector3_0.y - this.parameters.particlePosition.y;
							this.parameters.scaledDirectionToAffectorCenter.z = this.vector3_0.z - this.parameters.particlePosition.z;
							this.parameters.distanceToAffectorCenterSqr = this.parameters.scaledDirectionToAffectorCenter.sqrMagnitude;
							if (this.parameters.distanceToAffectorCenterSqr < this.float_1)
							{
								float time = this.parameters.distanceToAffectorCenterSqr / this.float_1;
								float num = this.scaleForceByDistance.Evaluate(time);
								Vector3 vector = this.GetForce();
								float num2 = this.float_2 * num * this.float_3[k];
								vector.x *= num2;
								vector.y *= num2;
								vector.z *= num2;
								Vector3 velocity = this.particle_0[k][l].velocity;
								velocity.x += vector.x;
								velocity.y += vector.y;
								velocity.z += vector.z;
								this.particle_0[k][l].velocity = velocity;
							}
						}
					}
					else
					{
						Vector3 b = Vector3.zero;
						Quaternion rotation = Quaternion.identity;
						Vector3 vector2 = Vector3.one;
						Transform transform2 = transform;
						if (simulationSpace != ParticleSystemSimulationSpace.Local)
						{
							if (simulationSpace != ParticleSystemSimulationSpace.Custom)
							{
								throw new NotSupportedException(string.Format("Unsupported scaling mode '{0}'.", simulationSpace));
							}
							transform2 = customSimulationSpace;
							b = transform2.position;
							rotation = transform2.rotation;
							vector2 = transform2.localScale;
						}
						else
						{
							b = transform2.position;
							rotation = transform2.rotation;
							vector2 = transform2.localScale;
						}
						for (int m = 0; m < particles; m++)
						{
							this.parameters.particlePosition = this.particle_0[k][m].position;
							if (simulationSpace == ParticleSystemSimulationSpace.Local || simulationSpace == ParticleSystemSimulationSpace.Custom)
							{
								switch (scalingMode)
								{
								case ParticleSystemScalingMode.Hierarchy:
									this.parameters.particlePosition = transform2.TransformPoint(this.particle_0[k][m].position);
									break;
								case ParticleSystemScalingMode.Local:
									this.parameters.particlePosition = Vector3.Scale(this.parameters.particlePosition, vector2);
									this.parameters.particlePosition = rotation * this.parameters.particlePosition;
									this.parameters.particlePosition = this.parameters.particlePosition + b;
									break;
								case ParticleSystemScalingMode.Shape:
									this.parameters.particlePosition = rotation * this.parameters.particlePosition;
									this.parameters.particlePosition = this.parameters.particlePosition + b;
									break;
								default:
									throw new NotSupportedException(string.Format("Unsupported scaling mode '{0}'.", scalingMode));
								}
							}
							this.parameters.scaledDirectionToAffectorCenter.x = this.vector3_0.x - this.parameters.particlePosition.x;
							this.parameters.scaledDirectionToAffectorCenter.y = this.vector3_0.y - this.parameters.particlePosition.y;
							this.parameters.scaledDirectionToAffectorCenter.z = this.vector3_0.z - this.parameters.particlePosition.z;
							this.parameters.distanceToAffectorCenterSqr = this.parameters.scaledDirectionToAffectorCenter.sqrMagnitude;
							if (this.parameters.distanceToAffectorCenterSqr < this.float_1)
							{
								float time2 = this.parameters.distanceToAffectorCenterSqr / this.float_1;
								float num3 = this.scaleForceByDistance.Evaluate(time2);
								Vector3 vector3 = this.GetForce();
								float num4 = this.float_2 * num3 * this.float_3[k];
								vector3.x *= num4;
								vector3.y *= num4;
								vector3.z *= num4;
								if (simulationSpace == ParticleSystemSimulationSpace.Local || simulationSpace == ParticleSystemSimulationSpace.Custom)
								{
									switch (scalingMode)
									{
									case ParticleSystemScalingMode.Hierarchy:
										vector3 = transform2.InverseTransformVector(vector3);
										break;
									case ParticleSystemScalingMode.Local:
										vector3 = Quaternion.Inverse(rotation) * vector3;
										vector3 = Vector3.Scale(vector3, new Vector3(1f / vector2.x, 1f / vector2.y, 1f / vector2.z));
										break;
									case ParticleSystemScalingMode.Shape:
										vector3 = Quaternion.Inverse(rotation) * vector3;
										break;
									default:
										throw new NotSupportedException(string.Format("Unsupported scaling mode '{0}'.", scalingMode));
									}
								}
								Vector3 velocity2 = this.particle_0[k][m].velocity;
								velocity2.x += vector3.x;
								velocity2.y += vector3.y;
								velocity2.z += vector3.z;
								this.particle_0[k][m].velocity = velocity2;
							}
						}
					}
					this.currentParticleSystem.SetParticles(this.particle_0[k], particles);
				}
			}
		}

		// Token: 0x06006348 RID: 25416 RVA: 0x001BA2A9 File Offset: 0x001B84A9
		public void OnApplicationQuit()
		{
		}

		// Token: 0x06006349 RID: 25417 RVA: 0x001BA2AB File Offset: 0x001B84AB
		public virtual void OnDrawGizmosSelected()
		{
			Gizmos.color = Color.green;
			Gizmos.DrawWireSphere(base.transform.position + this.offset, this.scaledRadius);
		}

		// Token: 0x0600634A RID: 25418 RVA: 0x00418F24 File Offset: 0x00417124
		public ParticleAffector()
		{
		}

		// Token: 0x0400586A RID: 22634
		[Header("Common Controls")]
		public float radius = float.PositiveInfinity;

		// Token: 0x0400586B RID: 22635
		public float force = 5f;

		// Token: 0x0400586C RID: 22636
		public Vector3 offset = Vector3.zero;

		// Token: 0x0400586D RID: 22637
		private float float_0;

		// Token: 0x0400586E RID: 22638
		private float float_1;

		// Token: 0x0400586F RID: 22639
		private float float_2;

		// Token: 0x04005870 RID: 22640
		private Vector3 vector3_0;

		// Token: 0x04005871 RID: 22641
		private float[] float_3;

		// Token: 0x04005872 RID: 22642
		public AnimationCurve scaleForceByDistance = new AnimationCurve(new Keyframe[]
		{
			new Keyframe(0f, 1f),
			new Keyframe(1f, 1f)
		});

		// Token: 0x04005873 RID: 22643
		private ParticleSystem particleSystem_0;

		// Token: 0x04005874 RID: 22644
		public List<ParticleSystem> _particleSystems;

		// Token: 0x04005875 RID: 22645
		private int int_0;

		// Token: 0x04005876 RID: 22646
		private List<ParticleSystem> list_0 = new List<ParticleSystem>();

		// Token: 0x04005877 RID: 22647
		private ParticleSystem.Particle[][] particle_0;

		// Token: 0x04005878 RID: 22648
		private ParticleSystem.MainModule[] mainModule_0;

		// Token: 0x04005879 RID: 22649
		private Renderer[] renderer_0;

		// Token: 0x0400587A RID: 22650
		protected ParticleSystem currentParticleSystem;

		// Token: 0x0400587B RID: 22651
		protected ParticleAffector.GetForceParameters parameters;

		// Token: 0x0400587C RID: 22652
		public bool alwaysUpdate;

		// Token: 0x02002752 RID: 10066
		public struct GetForceParameters
		{
			// Token: 0x0400E438 RID: 58424
			public float distanceToAffectorCenterSqr;

			// Token: 0x0400E439 RID: 58425
			public Vector3 scaledDirectionToAffectorCenter;

			// Token: 0x0400E43A RID: 58426
			public Vector3 particlePosition;
		}
	}
}
